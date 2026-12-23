# 25.3 Capacitive proximity and touch

**Question.** A finger, or a hand a few centimetres away, adds a fraction of a picofarad to a copper pad. How is that read with a resistor and a timer, how far away can the hand be before it is lost in the noise of the measurement, and how does the circuit tell a hand from the slow drift of the temperature?

**You need:** [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md) (the RC time constant) and [chapter 18.3](../../18-sensors-measurement-and-tolerances/03-averaging-and-the-noise-floor/lesson.m.md) (averaging). **You get:** the charge time of the pad, the counts of a timer, the range at which a hand is seen with averaging, and a baseline tracker with hysteresis that follows the drift and ignores the touch.

## The circuit

A pad charged through a resistor from a supply, and a comparator (the input of a logic pin) with a threshold at half the supply; a timer counts the time to reach it.

| Symbol | Meaning | Value |
|---|---|---|
| $R$ | charging resistor | 1 MΩ |
| $C_0$ | pad, track and pin, no hand | 10 pF |
| $\Delta C(d)$ | added by a hand at the distance $d$ | $2\ \mathrm{pF}/(1 + d/5\ \mathrm{mm})^2$ (touch: 2 pF) |
| $f_{clk}$ | timer clock | 16 MHz |
| $\sigma$ | noise of one reading | 1.5 counts (chosen) |
| $N$ | readings averaged | 16 |
| $\alpha$ | baseline tracker | 1/64 per reading |

The law $\Delta C(d)$, the noise and the drift are **chosen for the lesson**: a real pad depends on its shape, its ground plane and the dielectric over it.

```ndsharp
Schematic("A pad: its capacitance sets the time to reach half the supply",
    "vsource 0,3 0,8 5 V",
    "wire 0,8 4,8",
    "resistor 4,8 8,8 R 1 Mohm",
    "capacitor 8,8 8,3 C0 + dC",
    "wire 0,3 8,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Charge time.** The pad charges as $v = V_{cc}(1 - e^{-t/RC})$ and reaches half the supply at

$$t = RC\ln 2 \tag{1}$$

so a change $\Delta C$ gives $\Delta t = R\,\Delta C\ln 2$, and a timer at $f_{clk}$ counts $\Delta n = f_{clk}R\,\Delta C\ln 2$: here 11.1 counts per picofarad.

**Range.** With $N$ readings averaged the noise is $\sigma/\sqrt N$; a hand is detected when its signal is at least $k$ times that noise (here $k = 6$):

$$f_{clk}R\ln2\ \Delta C(d_{max}) = k\,\sigma/\sqrt N \tag{2}$$

**Tracking.** The baseline follows the reading with a slow filter, $b \leftarrow b + \alpha(n - b)$, but *only* when no touch is present; a touch is declared above $b + T_{on}$ and released below $b + T_{off}$ (hysteresis), so the baseline follows the drift of the temperature (slow) and not the hand (fast).

## Compute

The counts, the range, and a simulation of a drift and two touches with and without the tracker.

```ndsharp
double R = 1e6, C0 = 10e-12, fclk = 16e6, sig = 1.5, k = 6; int N = 16;
double dC(double d) => 2e-12/Math.Pow(1 + d/5, 2);
double cnt(double C) => fclk*R*C*Math.Log(2);
Console.WriteLine($"charge time {R*C0*Math.Log(2)*1e6:F2} us, with a touch {R*(C0 + 2e-12)*Math.Log(2)*1e6:F2} us; counts {cnt(C0):F1} and {cnt(C0 + 2e-12):F1} (difference {cnt(2e-12):F1}, {cnt(1e-12):F2} counts per pF)");
foreach (int dd in new[] { 0, 5, 10, 20, 40 })
    Console.WriteLine($"hand at {dd,2} mm: dC = {dC(dd)*1e12:F3} pF, signal {cnt(dC(dd)):F2} counts");
double sn = sig/Math.Sqrt(N), need = k*sn, d = 0;
while (cnt(dC(d)) > need) d += 0.01;
Console.WriteLine($"noise of the average {sn:F3} counts; threshold {need:F2} counts; hand detected up to {d:F1} mm; with a single reading (threshold {k*sig:F1} counts) {5*(Math.Sqrt(cnt(2e-12)/(k*sig)) - 1):F1} mm");
int M = 2000; double[] nt = new double[M], bb = new double[M]; int[] st = new int[M], st2 = new int[M];
double b = cnt(C0), b0 = Math.Floor(cnt(C0)), Ton = 6, Toff = 3, al = 1.0/64; int on = 0, on2 = 0;
for (int i = 1; i <= M; i++)
{
    double C = C0 + 0.0008e-12*i;
    if ((i >= 400 && i <= 600) || (i >= 1500 && i <= 1700)) C += 2e-12;
    double n = Math.Floor(cnt(C)); nt[i-1] = n;
    if (on == 0 && n - b > Ton) on = 1; else if (on == 1 && n - b < Toff) on = 0;
    if (on == 0) b += al*(n - b);
    st[i-1] = on; bb[i-1] = b;
    if (on2 == 0 && n - b0 > Ton) on2 = 1; else if (on2 == 1 && n - b0 < Toff) on2 = 0;
    st2[i-1] = on2;
}
int r1 = 0, r2 = 0, f2 = 0, tail = 0;
for (int i = 1; i < M; i++) { if (st[i] > st[i-1]) r1++; if (st2[i] > st2[i-1]) r2++; }
for (int i = 0; i < M; i++) f2 += st2[i];
for (int i = 1799; i < M; i++) tail += st2[i];
Console.WriteLine($"tracker: {r1} touches reported, baseline ends at {bb[M-1]:F1} counts (reading {(int)nt[M-1]}); fixed baseline: {r2} touch, ON for {f2} of {M} readings and never released ({tail} readings ON at the end)");
double[] xs = Arange(1, M + 1);
NewFigure();
Plot(xs, nt, "#8c8c8c", 1, label: "reading");
Plot(xs, bb.Map(x => x + Ton), Blue, 2, label: "tracked threshold");
Plot(xs, xs.Map(x => b0 + Ton), Orange, 2, label: "fixed threshold");
XLabel("reading"); YLabel("counts"); Title("Capacitive touch: the baseline follows the drift, a fixed threshold does not"); Legend();
ShowFigure();
```

```text
charge time 6.93 us, with a touch 8.32 us; counts 110.9 and 133.1 (difference 22.2, 11.09 counts per pF)
hand at  0 mm: dC = 2.000 pF, signal 22.18 counts
hand at  5 mm: dC = 0.500 pF, signal 5.55 counts
hand at 10 mm: dC = 0.222 pF, signal 2.46 counts
hand at 20 mm: dC = 0.080 pF, signal 0.89 counts
hand at 40 mm: dC = 0.025 pF, signal 0.27 counts
noise of the average 0.375 counts; threshold 2.25 counts; hand detected up to 10.7 mm; with a single reading (threshold 9.0 counts) 2.8 mm
tracker: 2 touches reported, baseline ends at 127.6 counts (reading 128); fixed baseline: 1 touch, ON for 1601 of 2000 readings and never released (201 readings ON at the end)
```

![Figure 2](lesson.cs_images/cell-004-1.png)

The pad of 10 pF charges to half the supply in 6.93 µs; a finger of 2 pF raises it to 8.32 µs, 110.9 to 133.1 counts of the 16 MHz clock: **22.2 counts, 11.1 per picofarad**. A hand at 5 mm gives 0.5 pF (5.6 counts), at 10 mm 2.5 counts, at 20 mm 0.9 counts. The average of 16 readings has a noise of 0.375 counts, and the threshold of six times that (2.25 counts) is crossed up to **10.7 mm**; with a single reading (threshold 9 counts) the range is **2.8 mm**. In the simulation of 2000 readings, with a drift of 1.6 pF and two touches, the tracker reports **2 touches** and ends with a baseline of 127.6 counts (reading 128); the fixed baseline reports a single touch that starts at the first one and *never ends* (ON for 1601 readings), because the drift alone has passed the threshold.

## Check

```ndsharp
Check(Abs(cnt(2e-12) - 22.2) < 0.1 && Abs(cnt(1e-12) - 11.09) < 0.01 && Abs(R*C0*Math.Log(2)*1e6 - 6.93) < 0.01, "counts of the pad");
Check(Abs(d - 10.7) < 0.1 && Abs(sn - 0.375) < 1e-9 && Abs(5*(Math.Sqrt(cnt(2e-12)/(k*sig)) - 1) - 2.8) < 0.1, "range with and without averaging");
Check(Abs(dC(5)*1e12 - 0.5) < 1e-9 && Abs(dC(10)*1e12 - 2.0/9) < 1e-9, "law with the distance");
Check(r1 == 2 && r2 == 1 && tail == 201, "tracker and fixed baseline");
Check(Abs(bb[M-1] - nt[M-1]) < 1 && st.Sum() < 500, "the baseline follows the drift");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A touch pad is a capacitor of some ten picofarads that a finger changes by one or two; with a resistor of a megohm and a timer the change becomes tens of counts, and averaging 16 readings lowers the noise to a quarter, which gives a hand detected at 1 cm. The reading drifts with the temperature, the humidity and the dirt by as much as the touch itself, so the baseline must follow it slowly (and stop following it while a touch is present), and the threshold has a hysteresis: a fixed threshold ends up "pressed" for ever.

## Limits

- The law of the distance is a model; a real pad has a shape, a ground plane and a shield (a driven guard) that decide the field, and a dielectric over the pad changes the sensitivity.
- Mains and radio interference add to the reading and are not white noise: they are removed by synchronising the readings or by a median, more than by averaging.
- A touch through water or a thick overlay changes the whole baseline; real controllers raise the threshold and sense in the other mode (mutual capacitance, in a grid).
- The tracker rule (frozen during the touch) fails when something stays on the pad: a long touch is taken as the baseline by a timeout, and the first thing a user notices is a button that is "stuck".
- A resistor of a megohm is sensitive to leakage and moisture; for a longer lead the stray capacitance lowers the relative change.

## Exercises

1. By how much does the charge time change for 0.3 pF added to a pad of 10 pF with 1 MΩ?
2. If $N$ is 64 instead of 16, how far is the hand seen (same $k$, $\sigma$)?
3. How many readings does the baseline take to follow a step of 10 counts to within 1 count with $\alpha$ = 1/64?

### Solutions

1. $\Delta t = 10^6\cdot0.3\cdot10^{-12}\cdot0.693 = 0.208$ µs (3.3 counts at 16 MHz).
2. The noise is $1.5/8 = 0.1875$ counts and the threshold 1.125 counts: $5(\sqrt{22.18/1.125} - 1) = 17.2$ mm.
3. $(1 - 1/64)^n = 0.1$, so $n = \ln0.1/\ln(63/64) = 147$ readings.
