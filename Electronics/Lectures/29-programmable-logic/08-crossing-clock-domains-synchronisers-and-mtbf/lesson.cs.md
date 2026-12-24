# 29.8 Crossing clock domains: synchronisers and MTBF

**Question.** A button, a UART line or a signal from another clock domain changes at any moment, with no relation to the clock that samples it. Sooner or later it changes just inside a flip-flop's setup and hold window, and the flip-flop hangs between 0 and 1 for a while: it is metastable. How often does a single flip-flop fail, why does a second flip-flop in series make failures practically impossible, and how does the answer change at higher clock rates?

**You need:** [lesson 12.4](../../12-digital-electronics/04-latches-and-flip-flops/lesson.m.md) (flip-flops) and [lesson 29.4](../04-timing-closure-and-pipelining/lesson.m.md) (timing closure). **You get:** the mean time between failures of one, two and three flip-flops in series at 100, 200 and 500 MHz, and the MTBF against the time allowed for resolution.

## The circuit

An asynchronous signal changing about a million times a second enters a design clocked at $f_c$. With **one** flip-flop, its output goes straight into logic that uses most of the clock period, leaving only 10 % of it for a metastable state to resolve. With **two** (the standard synchroniser), the first flip-flop has a whole clock period, minus the second one's setup and clock-to-output times, to resolve before it is sampled again. A third flip-flop adds another such period.

| Symbol | Meaning | Value |
|---|---|---|
| $\tau$ | resolution time constant of the flip-flop | 50 ps |
| $T_0$ | metastability window parameter | 1 ns |
| $f_d$ | rate of changes of the asynchronous input | 1 MHz |
| $f_c$ | clock | 100, 200, 500 MHz |
| one flip-flop | time left for resolution | 10 % of the period |
| two flip-flops | lost per stage to setup and clock-to-output | 0.3 ns |

The values are **chosen for the lesson**: they are of the order of an older process; modern flip-flops are faster, which helps.

## Equations

A flip-flop that went metastable leaves that state with a probability that falls exponentially with the time $t_r$ it is given, with time constant $\tau$. The rate of entering it is proportional to how often the input changes and how often the clock samples, so the mean time between failures is

$$\mathrm{MTBF} = \frac{e^{t_r/\tau}}{T_0\, f_c\, f_d} \tag{1}$$

For one flip-flop $t_r = 0.1/f_c$; for a chain of $n$ flip-flops, $t_r = (n-1)\left(1/f_c - 0.3\ \mathrm{ns}\right)$. Every additional $\tau$ of resolution time multiplies the MTBF by $e$: 1 ns more with $\tau$ = 50 ps multiplies it by $e^{20} = 5\cdot10^{8}$.

## Compute

```ndsharp
double tau = 50e-12, T0 = 1e-9, fd = 1e6, yr = 3.156e7;
string G3(double x) => x.ToString("G3");
Console.WriteLine("clock (MHz)  flops  resolution (ns)  MTBF");
foreach (var fc in new[] { 100e6, 200e6, 500e6 })
    for (int nf = 1; nf <= 3; nf++)
    {
        var tr = nf == 1 ? 0.1/fc : (nf - 1)*(1/fc - 0.3e-9);
        var m = Math.Exp(tr/tau)/(T0*fc*fd);
        var s = m < 3600 ? G3(m) + " s" : (m < yr ? G3(m/3600) + " h" : G3(m/yr) + " years");
        Console.WriteLine($"{fc/1e6,-11}  {nf,-5}  {tr*1e9,-15:0.00}  {s}");
    }
Console.WriteLine($"1 ns more resolution multiplies the MTBF by {G3(Math.Exp(1e-9/tau))}");
Console.WriteLine($"age of the universe: {1.38e10:0.0E+0} years");
var trv = Linspace(0, 4e-9, 200);
NewFigure();
Semilogy(trv.Map(x => x*1e9), trv.Map(x => Math.Exp(x/tau)/(T0*100e6*fd)), "#2a78d6", 2, label: "100 MHz");
Semilogy(trv.Map(x => x*1e9), trv.Map(x => Math.Exp(x/tau)/(T0*500e6*fd)), "#eb6834", 2, label: "500 MHz");
Semilogy(new[] { 0.0, 4 }, new[] { yr, yr }, "#8c8c8c", 1, label: "one year");
XLabel("time allowed for resolution (ns)"); YLabel("MTBF (s)");
Title("Synchroniser MTBF at 100 MHz (blue) and 500 MHz (orange); one year dashed");
ShowFigure();
```

```text
clock (MHz)  flops  resolution (ns)  MTBF
100          1      1.00             1.35 h
100          2      9.70             5.68E+71 years
100          3      19.40            1.02E+156 years
200          1      0.50             0.11 s
200          2      4.70             1.06E+28 years
200          3      9.40             7.03E+68 years
500          1      0.20             0.000109 s
500          2      1.70             37 years
500          3      3.40             2.16E+16 years
1 ns more resolution multiplies the MTBF by 4.85E+08
age of the universe: 1.4E+10 years
```

![Figure 1](lesson.cs_images/cell-002-1.png)

At 100 MHz a single flip-flop leaves 1 ns for resolution and fails on average every **1.35 hours**; at 200 MHz every 0.11 s; at 500 MHz every 0.1 ms. Two flip-flops give the first one nearly a whole period: at 100 MHz the MTBF becomes $5.7\cdot10^{71}$ years, at 200 MHz $10^{28}$ years, and even at 500 MHz, where only 1.7 ns is left, **37 years**, which is not enough for a product that ships in thousands; a third flip-flop brings it to $2\cdot10^{16}$ years. Each extra nanosecond of resolution multiplies the MTBF by $4.9\cdot10^8$.

## Check

```ndsharp
Check(Abs(Math.Exp(1e-9/tau)/(T0*100e6*fd)/3600 - 1.35) < 0.01, "one flip-flop at 100 MHz");
Check(Abs(Math.Exp(1.7e-9/tau)/(T0*500e6*fd)/yr - 37) < 0.5, "two flip-flops at 500 MHz");
Check(Abs(Math.Exp(20) - 4.85e8) < 0.01e8, "one nanosecond more");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Metastability cannot be prevented, only made rare. A flip-flop that samples a changing input can end up balanced between its two states, and it leaves that balance with a probability that grows exponentially with the time it is given. One flip-flop feeding logic directly leaves almost no time, and fails every few hours or seconds: a fault that appears rarely and never in the laboratory. A second flip-flop that does nothing but wait one clock period gives the first one a whole period to settle; since the MTBF is exponential in that time, it jumps from hours to far longer than the age of the universe. At high clock rates the period shrinks and the margin with it, so fast designs use three stages, or slower clocks at the boundary. The rules follow: synchronise every asynchronous input exactly once, through two or more flip-flops placed close together with nothing between them; never synchronise the bits of a bus separately (use a handshake or a FIFO with Gray-coded pointers).

## Limits

- $\tau$ and $T_0$ are illustrative; they depend on the process, the supply and the temperature, and vendors give them for their flip-flops.
- The input is taken as changing at random; a signal correlated with the clock can hit the window much more or much less often.
- Routing delay between the two flip-flops eats into the resolution time; synthesis tools must be told to keep them together.
- MTBF is for one synchroniser; a product with many of them, sold in many units, needs a correspondingly larger figure.
- Multi-bit crossings, pulse stretching and handshakes are only mentioned.

## Exercises

1. What MTBF does the two-flop synchroniser have at 500 MHz if $\tau$ halves to 25 ps?
2. How much resolution time gives 1000 years at 500 MHz with the parameters of the lesson?
3. If the asynchronous input changes ten times as often, what is the two-flop MTBF at 500 MHz?

### Solutions

1. $e^{68}/(5\cdot10^5)$ s, $2.2\cdot10^{16}$ years: halving $\tau$ squares the exponential.
2. $t_r = \tau\ln(\mathrm{MTBF}\,T_0 f_c f_d) = 1.86$ ns.
3. Ten times shorter: 3.7 years.
