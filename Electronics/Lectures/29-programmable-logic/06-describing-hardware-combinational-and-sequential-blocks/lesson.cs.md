# 29.6 Describing hardware: assign, case and clocked blocks

**Question.** A hardware description language states what a circuit *is*, not a sequence of instructions. How is a combinational block written (a selector, a decoder for a seven-segment display) and what table does it become? How is a clocked block written (a counter with enable and reset) and how does it differ from the same lines read as a program? What does the tool put in the device for each?

**You need:** [chapter 29.1](../01-lookup-tables-and-logic-cells/lesson.m.md) (lookup tables) and [chapter 29.3](../03-registers-state-machines-and-clocked-simulation/lesson.m.md) (registers and state machines). **You get:** a multiplexer and a seven-segment decoder as truth tables, a 4-bit counter with synchronous reset and enable simulated over 20 cycles, and the number of cells each uses.

## The circuit

The descriptions are given in the style of a hardware language (the text is the model that the cells compute; no tool reads it):

```
assign y = sel ? b : a;                       // multiplexer: combinational
always @* case (d) 0: seg = 7'h3F; 1: seg = 7'h06; ... endcase   // decoder
always @(posedge clk)                         // clocked block
  if (rst) q <= 0; else if (en) q <= q + 1;   // counter, 4 bits
```

| Item | Description | Size |
|---|---|---|
| multiplexer | two 4-bit words and a select | 9 inputs, 4 outputs |
| decoder | BCD digit to seven segments (common cathode) | 4 inputs, 7 outputs |
| counter | 4 bits, synchronous reset, enable | 4 flip-flops |
| LUT | inputs per cell | 4 |

The code above is **illustrative**; the lesson computes what such a description means.

## Equations

**Combinational block.** Its outputs are a function of the present inputs only (`assign`, or `always @*` with every case covered): it becomes a truth table of $2^n$ rows and each output bit one function of the inputs; if a case is *not* covered the tool must keep the old value, and it adds a latch (an error in most designs).

**Clocked block.** `always @(posedge clk)` with non-blocking assignments (`<=`) reads all the right-hand sides before the edge (chapter 29.3). The counter is $q^+ = 0$ if `rst`, $(q + 1) \bmod 16$ if `en`, else $q$.

**Cost.** Each output bit of a function of $n \le 4$ inputs is one LUT (chapter 29.1); the clocked block adds one flip-flop per bit, and the LUT before it makes the next state.

## Compute

```ndsharp
int bad = 0;
for (int a = 0; a < 16; a++)
    for (int b = 0; b < 16; b++)
        for (int s = 0; s < 2; s++)
        {
            int y = (1 - s)*a + s*b, rf = s == 0 ? a : b;
            if (y != rf) bad++;
        }
Console.WriteLine($"multiplexer: {bad} mismatches in {16*16*2} inputs");
int[] seg = { 0x3F, 0x06, 0x5B, 0x4F, 0x66, 0x6D, 0x7D, 0x07, 0x7F, 0x6F };
var lit = seg.Select(x => System.Numerics.BitOperations.PopCount((uint)x)).ToArray();
Console.WriteLine("segments lit for 0..9: [" + string.Join(" ", lit) + $"], total {lit.Sum()}");
Console.WriteLine($"digit 8 lights all 7; digit 1 only {lit[1]}: codes 0x{seg[8]:X2} and 0x{seg[1]:X2}");
var rst = new int[20]; rst[0] = 1;
var en = Enumerable.Repeat(1, 20).ToArray(); en[0] = 0; en[4] = 0; en[5] = 0;
int q = 0; var trace = new int[20];
for (int t = 0; t < 20; t++)
{
    if (rst[t] == 1) q = 0; else if (en[t] == 1) q = (q + 1) % 16;
    trace[t] = q;
}
Console.WriteLine("counter trace: [" + string.Join(" ", trace) + "]");
int enabled = en.Skip(1).Sum();
Console.WriteLine($"enabled cycles after the reset: {enabled}, final value {q}, wraps {enabled/16} time(s)");
int cost = 0;
for (int k = 0; k < 4; k++) { int n = k + 3; cost += n <= 4 ? 1 : (1 << (n - 4 + 1)) - 1; }
Console.WriteLine($"counter: 4 flip-flops and at most {cost} LUTs by the generic bound; decoder: 7 LUTs");
var tv = Arange(1, 21.0);
NewFigure();
Plot(tv, trace.Select(x => (double)x).ToArray(), "#2a78d6", 2, label: "q");
XLabel("clock cycle"); YLabel("counter value");
Title("Counter with reset in the first cycle and enable off in cycles 5 and 6");
ShowFigure();
```

```text
multiplexer: 0 mismatches in 512 inputs
segments lit for 0..9: [6 2 5 5 4 5 6 3 7 6], total 49
digit 8 lights all 7; digit 1 only 2: codes 0x7F and 0x06
counter trace: [0 1 2 3 3 3 4 5 6 7 8 9 10 11 12 13 14 15 0 1]
enabled cycles after the reset: 17, final value 1, wraps 1 time(s)
counter: 4 flip-flops and at most 12 LUTs by the generic bound; decoder: 7 LUTs
```

![Figure 1](lesson.cs_images/cell-002-1.png)

The multiplexer written as an arithmetic selection agrees with the plain `sel ? b : a` for all **512** inputs. The decoder table lights 6, 2, 5, 5, 4, 5, 6, 3, 7 and 6 segments for the digits 0 to 9 (**49** in all; the digit 8 is 0x7F and the digit 1 is 0x06). The counter with reset in the first cycle and enable off in cycles 1, 5 and 6 goes 0 1 2 3 3 3 4 … 15 0 1: **17** enabled cycles after the reset, it wraps once and ends at **1**. By the generic bound of chapter 29.1 the next-state logic needs at most **12** LUTs, and the decoder 7.

## Check

```ndsharp
Check(bad == 0 && lit.Sum() == 49 && lit[8] == 7 && lit[1] == 2, "mux and decoder");
Check(trace.SequenceEqual(new[] { 0, 1, 2, 3, 3, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 0, 1 }), "counter trace");
Check(enabled == 17 && q == 1 && cost == 12, "cycles and cost");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A description is read as a circuit: `assign` and `always @*` give a function of the inputs (a table, a LUT per output bit), and `always @(posedge clk)` gives registers whose next-state function is what stands on the right of `<=`. The counter is not a loop that counts: it is four flip-flops and the logic that makes $q + 1$ unless reset or disabled, and it does the 17 enabled steps one per edge. The two rules that make descriptions work are to cover every case of a combinational block (otherwise a latch is inferred) and to use non-blocking assignments in clocked blocks (chapter 29.3). The cost is read from the description before the tool is run: 7 LUTs for the decoder, 4 flip-flops and some LUTs for the counter.

## Limits

- The text of the description is not parsed: the cells compute the meaning of three small descriptions, and the check of the multiplexer compares two formulas of the same function, as a first testbench does (chapter 29.5).
- The cost of the counter is a generic upper bound; a real tool uses the carry chain (chapter 29.2) and needs one LUT per bit.
- The decoder assumes digits 0 to 9; the codes 10 to 15 are *not covered* in this table, which in a real description needs a `default` branch (blank display) to avoid a latch.
- A synchronous reset, as here, needs the clock to act; an asynchronous reset acts at once but must be released in step with the clock.
- Delays, initial values and the fan-out of the enable signal are not modelled.

## Exercises

1. How many segments are lit by the decimal digits 0 to 9 if the digit 7 is shown with its extra segment (0x27)?
2. What is the counter value after 40 enabled cycles after the reset?
3. How many flip-flops does a decade counter (0 to 9, wrap) need?

### Solutions

1. 0x27 has 4 segments instead of 3: the total is 50.
2. $40 \bmod 16 = 8$.
3. 4, since $2^3 < 10 \le 2^4$.
