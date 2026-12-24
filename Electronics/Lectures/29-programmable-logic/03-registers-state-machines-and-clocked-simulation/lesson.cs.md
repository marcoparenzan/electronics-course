# 29.3 Hardware description: registers, state machines and the clock

**Question.** A hardware description says what every register takes at the next clock edge, all at once. What goes wrong if the registers are updated one after the other, as in a program? How is a state machine (a detector of the sequence 1-0-1) written as a table of states, and does it find the same sequences as a direct search of the stream? What does the output of a Moore machine cost in latency?

**You need:** [chapter 29.1](../01-lookup-tables-and-logic-cells/lesson.m.md) (lookup tables) and [chapter 12.5](../../12-digital-electronics/05-counters-and-state-machines/lesson.m.md) (counters and state machines). **You get:** the simulation of a 3-stage shift register with simultaneous (non-blocking) and with sequential (blocking) updates, a state machine as a transition table, and its comparison with a search of the overlapping pattern 1-0-1 in a stream of 32 bits.

## The circuit

A register $q$ takes at each edge the value computed from the old values of all the registers. In a hardware description language this is the **non-blocking** assignment: every right-hand side is read before any register changes.

| Symbol | Meaning | Value |
|---|---|---|
| stages | shift register | 3 |
| states | detector of 1-0-1 | S0 (nothing), S1 (1), S2 (10), S3 (101) |
| stream | input bits | 32 bits, a fixed pattern |

The stream is **chosen for the lesson**.

## Equations

**Simultaneous update.** For a shift register $q_1 \leftarrow d,\; q_2 \leftarrow q_1,\; q_3 \leftarrow q_2$, with all right-hand sides taken from the old state: a bit reaches $q_3$ after 3 edges. With the updates in sequence (blocking, $q_1$ first) $q_2$ reads the *new* $q_1$ and the bit reaches $q_3$ after 1 edge: the three registers collapse into one.

**State machine.** The next state is a function of the present state and the input, $s^+ = \delta(s, x)$; for a **Moore** machine the output depends on the state only, $y = [s = S3]$, so it appears **one edge after** the last bit of the pattern, and for a **Mealy** machine ($y = [s = S2 \wedge x = 1]$) in the same cycle as that bit.

| state | $x = 0$ | $x = 1$ |
|---|---|---|
| S0 | S0 | S1 |
| S1 | S2 | S1 |
| S2 | S0 | S3 |
| S3 | S2 | S1 |

(The overlap: after 1-0-1 the last 1 is also the start of the next 1-0-1, so S3 with 1 goes to S1.)

## Compute

```ndsharp
int[] d = { 1, 0, 0, 0, 0, 0 };
var q = new int[3]; int nb = 0;
for (int t = 1; t <= 6; t++)
{
    q = new[] { d[t - 1], q[0], q[1] };
    if (q[2] == 1 && nb == 0) nb = t;
}
q = new int[3]; int bl = 0;
for (int t = 1; t <= 6; t++)
{
    q[0] = d[t - 1]; q[1] = q[0]; q[2] = q[1];
    if (q[2] == 1 && bl == 0) bl = t;
}
Console.WriteLine($"1 reaches the third register after {nb} edges (non-blocking) and after {bl} (blocking)");

int[] x = { 1,0,1,1,0,1,0,1,0,0,1,0,1,1,1,0,1,0,1,1,0,0,1,0,1,0,1,0,0,1,1,0 };
int[,] tab = { { 1, 2 }, { 3, 2 }, { 1, 4 }, { 3, 2 } };
int s = 1;
var ymoore = new int[32]; var ymealy = new int[32];
for (int t = 0; t < 32; t++)
{
    ymoore[t] = s == 4 ? 1 : 0;
    ymealy[t] = (s == 3 && x[t] == 1) ? 1 : 0;
    s = tab[s - 1, x[t]];
}
int direct = 0;
for (int t = 0; t < 30; t++) if (x[t] == 1 && x[t + 1] == 0 && x[t + 2] == 1) direct++;
Console.WriteLine($"detections: Moore {ymoore.Sum()}, Mealy {ymealy.Sum()}, direct search {direct}");
int firstm = Array.IndexOf(ymealy, 1) + 1, firstd = Array.IndexOf(ymoore, 1) + 1;
Console.WriteLine($"first detection: Mealy at bit {firstm}, Moore at bit {firstd} (one edge later)");
Console.WriteLine("stream: [" + string.Join(" ", x) + "]");
```

```text
1 reaches the third register after 3 edges (non-blocking) and after 1 (blocking)
detections: Moore 8, Mealy 8, direct search 8
first detection: Mealy at bit 3, Moore at bit 4 (one edge later)
stream: [1 0 1 1 0 1 0 1 0 0 1 0 1 1 1 0 1 0 1 1 0 0 1 0 1 0 1 0 0 1 1 0]
```

A single 1 at the input reaches the third register after **3** edges with simultaneous updates and after **1** with sequential ones: the shift register of three stages is, in the second case, a wire. The table machine finds **8** patterns 1-0-1 in the stream of 32 bits (overlaps included), as the direct search; the Mealy output is high during bit 3 (the last bit of the first pattern) and the Moore output during bit **4**, one cycle later.

## Check

```ndsharp
Check(nb == 3 && bl == 1, "shift register");
Check(ymoore.Sum() == 8 && ymealy.Sum() == 8 && direct == 8, "detections");
Check(firstm == 3 && firstd == 4, "latency");
Check(Enumerable.Range(0, 31).All(i => ymealy[i] == ymoore[i + 1]), "Moore is Mealy delayed by one cycle");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A register takes its next value from the *old* values of all the others: that is what makes a shift register a delay line and what the non-blocking assignment of the hardware languages states; written as sequential statements it describes another circuit (a wire), and the simulation shows it at once. A state machine is a table: one row per state, one column per input, and its output is either a function of the state (Moore, one cycle after the event, but glitch-free because it comes out of registers) or of the state and the input (Mealy, in the same cycle). Here both find the 8 overlapping patterns of the stream.

## Limits

- The language is not shown: the cells are a model of the semantics of a clocked description (all registers change together), not a Verilog or VHDL simulator, which has events, delta cycles and more types.
- The stream is a fixed 32-bit pattern; a test of a real machine needs the exhaustive streams of a given length, or a reference model, as in chapter 29.5.
- The encoding of the states (binary, one-hot) changes the number of flip-flops and the depth of the next-state logic, not the behaviour; it is a decision of the tool.
- The inputs are taken as synchronous: an input that comes from outside must be synchronised by two registers first, and its metastability is not modelled.
- Reset is not drawn: all the registers start at 0 in the model, which a real device does through a configuration or a reset.

## Exercises

1. After how many edges does a 1 reach the fourth stage of a non-blocking shift register of 4 stages?
2. How many patterns 1-0-1 does the stream have if the overlap is not allowed (S3 with 1 goes to S0)?
3. What is the Moore output for the first detection if the output is registered again?

### Solutions

1. After 4 edges.
2. Counting 1-0-1 from the left, without reusing the last 1: the stream gives 5 (a search that skips 3 bits after each match).
3. At bit 5, one more cycle: a registered output costs one cycle for each stage.
