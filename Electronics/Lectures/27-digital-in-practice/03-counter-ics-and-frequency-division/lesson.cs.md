# 27.3 Counter ICs and frequency division

**Question.** A ripple counter is a chain of flip-flops that each divide by two: what are the states that appear while it counts, how long does it take to settle and why does a decoder on it glitch? How much faster is a synchronous counter, what does it take to divide a 32 768 Hz crystal down to one second or a 10 MHz clock to a hertz, and why is the reset-on-N trick a divider with a hole in it?

**You need:** [chapter 12.5](../../12-digital-electronics/05-counters-and-state-machines/lesson.m.md) (counters and state machines) and [chapter 27.2](../02-speed-power-and-timing-of-cmos/lesson.m.md) (delay and timing). **You get:** the transient states of a ripple counter and the spikes they make on a decoder, the maximum clock of a ripple and of a synchronous counter, the chain of dividers from a crystal, the width of the glitch of an asynchronous reset, and the duty cycle of an odd divider.

## The circuit

A 4-bit ripple counter: the clock goes to the first flip-flop and each other flip-flop is clocked by the output of the one before.

| Symbol | Meaning | Value |
|---|---|---|
| $t_{ff}$ | delay of a flip-flop, clock to output | 15 ns |
| $t_{and}$ | delay of a gate | 5 ns |
| $t_{su}$ | setup of the decoder or the next register | 10 ns |
| $f_{xtal}$ | watch crystal | 32 768 Hz |
| $f_{clk}$ | clock of a system | 10 MHz |
| $t_{rst}$ | gate and reset delay of an asynchronous clear | 25 ns |

The delays are of the kind of a 74HC counter, **chosen for the lesson**.

```ndsharp
Schematic("The clock into a counter: an output driving the first stage",
    "vsource 0,3 0,8 5 V",
    "wire 0,8 2,8",
    "resistor 2,8 5,8 Ro 50",
    "capacitor 5,8 5,3 CL clk",
    "wire 0,3 5,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Ripple counter.** Bit $k$ toggles when bit $k-1$ falls, one $t_{ff}$ later. The count $n \to n+1$ passes through as many states as there are bits that toggle, that is the number of trailing ones of $n$ plus one; the output is valid only after $N\,t_{ff}$ in the worst case.

**Maximum clock.** A ripple counter needs the clock period to exceed the settling time of the register plus the setup of whatever reads it, $T > N\,t_{ff} + t_{su}$. A synchronous counter has all the flip-flops on the same clock and a carry made of gates: $T > t_{ff} + t_{carry} + t_{su}$, with $t_{carry}$ growing as $(N-1)t_{and}$ for a chain and as $\lceil\log_2N\rceil\,t_{and}$ for a look-ahead.

**Division.** A chain of $m$ stages divides by $2^m$; $32\,768 = 2^{15}$, so 15 stages give 1 Hz. A decade counter divides by 10; seven decades take 10 MHz to 1 Hz.

**Duty cycle.** A divider by $N$ made of a counter that is high for one clock has a duty cycle $1/N$; for an odd $N$ a duty of 50 % needs both edges: high for $N/2$ clocks.

## Compute

The transient states of a 4-bit ripple counter, the clocks, the chain from the crystal, the reset glitch and the odd divider.

```ndsharp
double tff = 15e-9, tand = 5e-9, tsu = 10e-9; int Nb = 4;
int[] vis = new int[16], tog = new int[16]; var seq7 = new List<int>();
for (int n = 0; n < 16; n++)
{
    int s = n, k = 0; bool go = true; var lst = new List<int>();
    while (k < Nb && go)
    {
        int b = (s >> k) & 1; s ^= 1 << k; lst.Add(s);
        if (b == 0) go = false;
        k++;
    }
    tog[n] = lst.Count;
    for (int q = 0; q < lst.Count - 1; q++) vis[lst[q]]++;
    if (n == 7) seq7 = lst;
}
int mx = tog.Max();
Console.WriteLine($"7 -> 8 passes through the states [{string.Join(", ", seq7.Take(seq7.Count - 1))}] and ends in {seq7[^1]}; settling time up to {mx} x {tff*1e9:F0} ns = {mx*tff*1e9:F0} ns");
Console.WriteLine($"transient states in a cycle of 16 counts: {tog.Sum() - 16} ({(tog.Sum() - 16)/16.0:F2} per count); states seen in transit: [{string.Join(", ", Enumerable.Range(0, 16).Where(i => vis[i] > 0))}]");
Console.WriteLine($"decoding state 6 (0110) glitches {vis[6]} time(s) per cycle, state 0 {vis[0]} time(s), state 4 {vis[4]} time(s)");
foreach (int N in new[] { 4, 8, 16 })
{
    double fr = 1/(N*tff + tsu), fc = 1/(tff + (N - 1)*tand + tsu), fl = 1/(tff + Math.Ceiling(Math.Log2(N))*tand + tsu);
    Console.WriteLine($"{N,2} bits: ripple {fr*1e-6:F1} MHz, synchronous with a carry chain {fc*1e-6:F1} MHz, with look-ahead {fl*1e-6:F1} MHz");
}
Console.WriteLine($"crystal 32768 Hz / 2^15 = {32768/Math.Pow(2, 15):F3} Hz; of 20 ppm: {86400*20e-6:F2} s per day; 10 MHz needs {Math.Round(Math.Log10(10e6))} decade stages for 1 Hz and {Math.Round(Math.Log10(10e6/1e3))} for 1 kHz");
double trst = 25e-9;
foreach (double f in new[] { 1e6, 10e6 })
    Console.WriteLine($"divide by 10 with an asynchronous clear at 1010, clock {f*1e-6:F0} MHz: state 10 lasts {trst*1e9:F0} ns = {100*trst*f:F1} % of the {1e9/f:F0} ns period");
foreach (int N in new[] { 3, 5, 7 })
    Console.WriteLine($"divide by {N}: duty {100.0/N:F1} % with a counter, {50:F0} % with the two-edge trick");
double[] Nbits = Arange(2, 17).Select(x => (double)x).ToArray();
NewFigure();
Plot(Nbits, Nbits.Map(n => 1/(n*tff + tsu)*1e-6), Orange, 2, label: "ripple");
Plot(Nbits, Nbits.Map(n => 1/(tff + (n - 1)*tand + tsu)*1e-6), "#8c8c8c", 2, label: "synchronous, chain");
Plot(Nbits, Nbits.Map(n => 1/(tff + Math.Ceiling(Math.Log2(n))*tand + tsu)*1e-6), Blue, 2, label: "synchronous, look-ahead");
XLabel("bits"); YLabel("maximum clock (MHz)"); Title("Counters: ripple, synchronous chain and look-ahead"); Legend();
ShowFigure();
```

```text
7 -> 8 passes through the states [6, 4, 0] and ends in 8; settling time up to 4 x 15 ns = 60 ns
transient states in a cycle of 16 counts: 14 (0.88 per count); states seen in transit: [0, 2, 4, 6, 8, 10, 12, 14]
decoding state 6 (0110) glitches 1 time(s) per cycle, state 0 3 time(s), state 4 2 time(s)
 4 bits: ripple 14.3 MHz, synchronous with a carry chain 25.0 MHz, with look-ahead 28.6 MHz
 8 bits: ripple 7.7 MHz, synchronous with a carry chain 16.7 MHz, with look-ahead 25.0 MHz
16 bits: ripple 4.0 MHz, synchronous with a carry chain 10.0 MHz, with look-ahead 22.2 MHz
crystal 32768 Hz / 2^15 = 1.000 Hz; of 20 ppm: 1.73 s per day; 10 MHz needs 7 decade stages for 1 Hz and 4 for 1 kHz
divide by 10 with an asynchronous clear at 1010, clock 1 MHz: state 10 lasts 25 ns = 2.5 % of the 1000 ns period
divide by 10 with an asynchronous clear at 1010, clock 10 MHz: state 10 lasts 25 ns = 25.0 % of the 100 ns period
divide by 3: duty 33.3 % with a counter, 50 % with the two-edge trick
divide by 5: duty 20.0 % with a counter, 50 % with the two-edge trick
divide by 7: duty 14.3 % with a counter, 50 % with the two-edge trick
```

![Figure 2](lesson.cs_images/cell-004-1.png)

The count from 7 to 8 passes through **0110, 0100 and 0000** before it reaches 1000, and the output is valid only after 4 × 15 = **60 ns**. In a cycle of 16 counts there are 14 transient states (all the even ones occur): a decoder of state 0 spikes **3 times** per cycle, one of state 4 twice and one of state 6 once. The maximum clock of 4 bits is 14.3 MHz as a ripple, 25.0 MHz as a synchronous counter with a carry chain and 28.6 MHz with look-ahead; at 16 bits **4.0 MHz, 10.0 MHz and 22.2 MHz**. A crystal of 32 768 Hz gives exactly 1 Hz after 15 stages, and an error of 20 ppm is **1.73 s a day**; 10 MHz takes seven decades to 1 Hz. A divide-by-10 made by clearing a binary counter at 1010 shows the state 10 for 25 ns: 2.5 % of the period at 1 MHz and **25 % at 10 MHz**. The counter-based divide by 3, 5 or 7 has a duty cycle of 33.3, 20.0 and 14.3 %.

## Check

```ndsharp
Check(seq7.SequenceEqual(new[] { 6, 4, 0, 8 }) && mx == 4 && tog.Sum() - 16 == 14, "ripple sequence");
Check(vis[6] == 1 && vis[0] == 3 && vis[4] == 2 && Enumerable.Range(0, 8).All(i => vis[2*i + 1] == 0), "transient states are even");
Check(Abs(1/(4*tff + tsu)*1e-6 - 14.29) < 0.01 && Abs(1/(tff + 15*tand + tsu)*1e-6 - 10) < 1e-9 && Abs(1/(tff + 4*tand + tsu)*1e-6 - 22.22) < 0.01, "clock limits");
Check(Abs(86400*20e-6 - 1.728) < 1e-9 && 32768/Math.Pow(2, 15) == 1, "crystal");
Check(Abs(100*25e-9*10e6 - 25) < 1e-9 && Abs(100.0/3 - 33.33) < 0.01, "reset glitch and duty");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A ripple counter is the cheapest and the slowest: each stage waits for the one before, so the count takes up to $N\,t_{ff}$ to settle and passes through false numbers (0110, 0100, 0000 on the way from 7 to 8): a decoder on its outputs makes spikes and a register that reads it at the wrong time reads a wrong value. A synchronous counter has all the flip-flops on one clock and only the carry grows with the number of bits; with a look-ahead the period is almost independent of it. A crystal is divided by powers of two (15 stages for a watch crystal to one second) and its error comes through intact: 20 ppm is two seconds a day. A divider that resets on a decoded state has a hole at that state (a glitch of 25 ns, a quarter of the period at 10 MHz), and the synchronous reload does the same without it; an odd divider needs both clock edges for a 50 % duty.

## Limits

- The ripple model has equal delays for all the stages and no delay in the gate that decodes; with different delays the spikes are narrower or wider, and some may not reach the threshold at all, which is why a glitch that cannot be seen once can appear on another board.
- The look-ahead formula counts a tree of gates of two inputs; the real cost of the wide gates and the fan-out of the clock is more.
- A crystal drifts with the temperature (the tuning-fork type has a parabola of −0.034 ppm per K² around 25 °C), ageing and the load capacitors (chapter 12.14 for the crystal oscillator).
- The glitch of the asynchronous reset depends on the gate that decodes and the reset delay of the flip-flops, and it may not clear all of the flip-flops (the slowest may stay set): a known cause of a divider that fails once in a while.
- A programmable counter ("divide by N" with a preset) is the heart of a frequency synthesiser (chapter 21.5); the same remarks apply to its speed.

## Exercises

1. How many stages and which crystal divide 4 194 304 Hz to 1 Hz?
2. What is the highest clock of a 12-bit synchronous counter with a carry chain?
3. In the ripple counter, from which count to which one is the longest transient and what states does it pass?

### Solutions

1. $4\,194\,304 = 2^{22}$, so 22 stages.
2. $T = 15 + 11\cdot5 + 10 = 80$ ns, i.e. 12.5 MHz.
3. From 7 to 8 (and from 15 to 0): four toggles; 7→8 passes 0110, 0100, 0000 and ends in 1000.
