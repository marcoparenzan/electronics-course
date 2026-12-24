# 28.14 Debouncing a button: counter and RC

**Question.** A button that bounces for 6 ms gives a microcontroller a dozen edges. How many samples in a row must agree before the firmware accepts a change, what delay does that cost, and when is an RC and a Schmitt trigger on the pin the cheaper answer?

**You need:** [chapter 22.5](../../22-components-and-wiring/05-switches-and-contact-bounce/lesson.m.md) (contact bounce and the RC) and [chapter 28.7](../07-inside-a-microcontroller-cycles-memory-and-peripherals/lesson.m.md) (cycles and interrupts). **You get:** the raw samples of a bouncing press and release, the output of a counter filter for each depth $N$ with its delay, the time constants of the hardware RC, and the cost of taking an interrupt on every edge.

## The circuit

A button to ground with a pull-up (internal, 45 kΩ) on a pin; the firmware samples the pin every millisecond. A press bounces five times, a release four times, with the instants below (in ms, measured by an oscilloscope of the model).

| Symbol | Meaning | Value |
|---|---|---|
| press edges | toggle instants | 10, 10.4, 11.1, 11.5, 13.0, 13.6, 16.2 ms |
| release edges | toggle instants | 100, 100.7, 101.5, 103.2, 106 ms |
| $T_s$ | sampling period | 1 ms |
| $N$ | depth of the counter | 1 … 12 |
| $R, C$ | the hardware filter | 10 kΩ, 100 nF |
| Schmitt | thresholds | 0.3 and 0.7 of the supply |
| ISR | cycles to enter and leave | 60 cycles at 160 MHz |

The instants are **chosen for the lesson**; they are made to look like a real contact (a few bounces in the first 6 ms) but a real button has other values.

## Equations

**Counter filter.** At each sample the counter moves by one toward the raw level, between 0 and $N$; the output goes high when $c = N$ and low when $c = 0$, and otherwise holds:

$$c_k = \mathrm{clamp}\big(c_{k-1} + (2x_k - 1),\ 0,\ N\big) \tag{1}$$

The delay is at least $N\,T_s$ (the time to count up from 0 for a clean input), and the filter rejects any bounce in which the contact stays closed for fewer than about $N\,T_s/2$ in a row.

**RC with a Schmitt trigger.** The capacitor charges from 0 and crosses 0.7 of the supply after

$$t_{0.7} = \tau\ln\frac{1}{1 - 0.7} = 1.204\,\tau \tag{2}$$

and is discharged to 0.3 in the same time; the hysteresis stops the output from chattering as the voltage crosses slowly the threshold.

**Interrupt cost.** Every edge costs $n_{cyc}/f_{clk}$ of the processor time.

## Compute

```ndsharp
var tp = new[] { 10, 10.4, 11.1, 11.5, 13.0, 13.6, 16.2 };
var tr = new[] { 100, 100.7, 101.5, 103.2, 106 };
var tg = tp.Concat(tr).ToArray();
var k = Arange(0.0, 150.0, 1.0);
var raw = k.Select(t => (double)(tg.Count(x => x <= t) % 2)).ToArray();
int rawChanges = 0;
for (int i = 1; i < raw.Length; i++) if (raw[i] != raw[i - 1]) rawChanges++;
Console.WriteLine($"toggles of the contact: {tg.Length}; edges seen by an ISR: {tg.Length}; raw samples that change: {rawChanges}");
Console.WriteLine();
Console.WriteLine("N   output edges   press delay (ms)   release delay (ms)");
var out8 = new double[150];
foreach (var N in new[] { 1, 2, 3, 5, 8, 12 })
{
    int c = 0, o = 0;
    var outv = new double[150];
    for (int i = 0; i < 150; i++)
    {
        c = Math.Min(Math.Max(c + 2*(int)raw[i] - 1, 0), N);
        if (c == N) o = 1;
        if (c == 0) o = 0;
        outv[i] = o;
    }
    var ed = new List<int>();
    for (int i = 1; i < 150; i++) if (outv[i] != outv[i - 1]) ed.Add(i);
    if (ed.Count == 2)
        Console.WriteLine($"{N,-2}  {ed.Count,-12}   {ed[0] - 10,-16}   {ed[1] - 100}");
    else
        Console.WriteLine($"{N,-2}  {ed.Count,-12}   {"-",-16}   -");
    if (N == 8) out8 = outv;
}
Console.WriteLine();
double tau = 10e3*100e-9;
Console.WriteLine($"RC: tau = {tau*1e3:0.0} ms, t(0.7) = t(0.3) = {tau*Math.Log(1/0.3)*1e3:0.00} ms");
Console.WriteLine("R (kohm)   C (nF)   tau (ms)   delay (ms)");
foreach (var (r, c_) in new[] { (1.0, 100.0), (10, 100), (10, 470), (47, 100) })
{
    var tt = r*1e3*c_*1e-9;
    Console.WriteLine($"{r,-9:0.##}   {c_,-6:0.##}   {tt*1e3,-8:0.00}   {tt*Math.Log(1/0.3)*1e3:0.00}");
}
double tisr = 60/160e6;
Console.WriteLine($"ISR on each of the {tg.Length} edges: {tg.Length*tisr*1e6:0.00} us, {100*tg.Length*tisr/20e-3:0.0000} % of a 20 ms window");
NewFigure();
Plot(k, raw, "#8c8c8c", 1, label: "raw");
Plot(k, out8.Select(v => v*0.9).ToArray(), "#2a78d6", 2, label: "filtered, N = 8");
XLim(0, 20);
XLabel("time (ms)"); YLabel("level");
Title("Raw samples (gray) and the filtered output (blue), N = 8");
ShowFigure();
```

```text
toggles of the contact: 12; edges seen by an ISR: 12; raw samples that change: 10

N   output edges   press delay (ms)   release delay (ms)
1   10             -                  -
2   4              -                  -
3   2              9                  8
5   2              11                 10
8   2              14                 13
12  2              18                 17

RC: tau = 1.0 ms, t(0.7) = t(0.3) = 1.20 ms
R (kohm)   C (nF)   tau (ms)   delay (ms)
1           100      0.10       0.12
10          100      1.00       1.20
10          470      4.70       5.66
47          100      4.70       5.66
ISR on each of the 12 edges: 4.50 us, 0.0225 % of a 20 ms window
```

![Figure 1](lesson.cs_images/cell-002-1.png)

The contact toggles 12 times (7 on the press, 5 on the release) and the sampled pin changes **10** times; an interrupt on every edge would be called 12 times (4.5 µs, a negligible 0.02 % of 20 ms, but 12 *events* for the program, which must not count them as 12 presses). The counter filter with $N=1$ is no filter (10 output edges); with $N=2$ it still lets 4 edges through; from $N=3$ it gives **exactly 2 edges**, one for the press and one for the release, with a delay of 9 ms and 8 ms; with $N=5$ the delay is 11 ms, with $N=8$ 14 ms and with $N=12$ 18 ms. The RC of 10 kΩ and 100 nF (τ = 1.0 ms) gives only 1.2 ms of delay and does not hide a bounce of 6 ms; 10 kΩ with 470 nF (τ = 4.7 ms) delays the edge by 5.7 ms.

## Check

```ndsharp
Check(tg.Length == 12 && rawChanges == 10, "raw");
int cc = 0, oo = 0, n3 = 0, prev = 0;
for (int i = 0; i < 150; i++)
{
    cc = Math.Min(Math.Max(cc + 2*(int)raw[i] - 1, 0), 3);
    if (cc == 3) oo = 1;
    if (cc == 0) oo = 0;
    if (oo != prev) n3++;
    prev = oo;
}
Check(n3 == 2, "N = 3 gives two edges");
int n8 = 0;
for (int i = 1; i < 150; i++) if (out8[i] != out8[i - 1]) n8++;
Check(n8 == 2, "N = 8 gives two edges");
Check(Abs(tau*Math.Log(1/0.3)*1e3 - 1.204) < 0.001, "RC");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Debouncing is a decision about *time*: the contact is accepted when it has stayed in a state longer than the bounce lasts. The counter does it in firmware with one byte and one comparison per sample, the delay is the price (about $N\,T_s$), and the depth is chosen from the longest bounce measured on the actual button (here 6 ms, so $N\ge3$ at 1 kHz, with margin 5 to 8). The hardware RC with a Schmitt trigger does the same with a resistor and a capacitor, uses no CPU and no timer, and is the right answer for an *interrupt* or a wake-up pin: a button that wakes a sleeping processor cannot wait for a sampling loop, but must not wake it twelve times. A filter on a pin without hysteresis (a plain input) is not enough, because the slow edge sits in the dead zone and the input chatters.

## Limits

- The bounce pattern is one example; a worn or cheap contact has longer and less regular bounces, and the depth must be set from measurements.
- The sampling of 1 kHz is assumed to be free of aliasing with the bounce (bounces of 100 µs can be missed or caught at random); the filter works because it needs a long steady level, not because it sees all edges.
- Only a button is considered; a rotary encoder (two channels) needs a state machine, not a counter.
- The internal pull-up of 45 kΩ is a weak source: with the RC it makes a slow charge and a noise-sensitive line, and the leakage of the pin is neglected.
- The electrostatic discharge on a button the user touches (series resistor and protection) is not discussed (chapter 22).

## Exercises

1. With $T_s = 5$ ms, how many samples are needed to reject the 6 ms bounce, and what is the delay?
2. Which capacitance with 10 kΩ gives a delay of 10 ms?
3. How many interrupts does a press-and-release produce with a counter filter implemented in the ISR (one per bouncing edge)?

### Solutions

1. The bounce spans 1 or 2 samples, so $N = 3$ is enough for this pattern, with a delay of about 15 ms; but the bounce is under-sampled and the margin is poor.
2. $\tau = 10\,\mathrm{ms}/1.204 = 8.3$ ms, $C = 830$ nF (take 1 µF for a delay of 12 ms).
3. 12, one per edge of the contact: the filter in the ISR saves nothing in the number of interrupts; it only removes the false presses. For fewer interrupts use the RC, or switch the interrupt off and let a timer sample.
