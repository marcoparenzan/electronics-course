# 22.5 Switches and contact bounce

**Question.** A push button pulls a microcontroller input to ground. One press is read as twelve. How long do the contacts bounce, how much capacitor does a debouncing filter need, and what does a Schmitt input add? And when the switch opens a coil of 10 mH carrying 1 A, why does a spark appear, and how much does a resistor and a capacitor across the contact reduce it?

**You need:** [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md), [chapter 2.2](../../02-circuits-with-memory/02-the-inductor/lesson.m.md) and [chapter 22.3](../03-cables-and-connectors/lesson.m.md). **You get:** a switch as a source of a train of edges, the RC filter with the thresholds of a Schmitt input as a debouncer and the capacitor it requires, and the voltage across the opening contact of an inductive load with and without a snubber.

## The circuit

A pull-up resistor to 3.3 V, the push button to ground, a capacitor across the button and a Schmitt-trigger input. On the other side, a coil in series with a switch and a supply.

| Symbol | Meaning | Value |
|---|---|---|
| $V_{dd}$, $R_p$ | supply, pull-up | 3.3 V, 10 kΩ |
| $C$ | capacitor across the button | 0, 22 nF, 47 nF, 100 nF, 470 nF |
| $V_{TL}$, $V_{TH}$ | thresholds of the Schmitt input | 1.1 V, 2.2 V ($1/3$ and $2/3$ of $V_{dd}$) |
| bounce | contact closed during | 5.00–5.15, 5.30–5.50, 5.70–5.80, 6.10 ms; opened at 40.0 ms with 40.1–40.2, 40.5–40.6 ms |
| $V_s$, $R_l$, $L$ | the coil circuit | 12 V, 12 Ω, 10 mH (1 A) |
| snubber | $C_s$ and $R_s$ across the contact | 1 µF and 47 Ω |

The times of the bounce are **chosen for the lesson** (a bounce of about 1 ms is typical of a small button, but the pattern is different at every press); the thresholds are those of a typical Schmitt input.

```ndsharp
Schematic("A push button with a pull-up and a capacitor across it: the debouncer",
    "vsource 0,3 0,7 Vdd",
    "resistor 0,7 4,7 Rp",
    "wire 4,7 8,7",
    "capacitor 4,7 4,3 C",
    "switch 8,7 8,3 button",
    "wire 0,3 8,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**The pin.** When the contact is closed, the pin is at 0 V (the capacitor is discharged at once); when it is open the capacitor charges to $V_{dd}$ through $R_p$ with the time constant $\tau = R_pC$:

$$v(t) = V_{dd} - (V_{dd} - v_0)\,e^{-t/\tau} \tag{1}$$

**The Schmitt input** goes low when $v \le V_{TL}$ and high when $v \ge V_{TH}$: between them it keeps its state. After the first closure the input is low. A bounce opens the contact for a gap $g$ and the pin rises to $v_g = V_{dd}(1 - e^{-g/\tau})$; the bounce is hidden if this stays below $V_{TH}$ (the input does not change state), that is

$$\tau > \frac{g_{max}}{\ln\bigl(V_{dd}/(V_{dd}-V_{TH})\bigr)} = \frac{g_{max}}{1.10} \tag{2}$$

The same filter delays the true release by $\tau\ln\bigl(V_{dd}/(V_{dd}-V_{TH})\bigr) = 1.10\,\tau$. (Without the hysteresis a single threshold would be needed at $V_{TL}$ and the capacitor would have to be 2.7 times larger.)

**Opening an inductor.** At the instant of opening, the current $I_0 = V_s/R_l$ in the coil goes into whatever is across the contact. With a stray capacitance $C$ only, $\tfrac12 L I_0^2 = \tfrac12 C V^2$ gives

$$V_{peak} \approx I_0\sqrt{L/C} \tag{3}$$

(much more than the gap can withstand: the air breaks down, and the arc dissipates $\tfrac12 LI_0^2$ in the contact). A capacitor $C_s$ with a resistor $R_s$ in series across the contact takes the current: $V_{peak}$ is the sum of the supply and of the peak of $v_C + R_sI$.

## Compute

Both transitions of the button, with five values of $C$; then the coil.

```ndsharp
double Vdd = 3.3, Rp = 1e4, VTL = 1.1, VTH = 2.2, dt = 2e-6; int N = 25000;
double[,] iv = { { 5.0, 5.15 }, { 5.3, 5.5 }, { 5.7, 5.8 }, { 6.1, 40.0 }, { 40.1, 40.2 }, { 40.5, 40.6 } };
int[] cl = new int[N];
for (int k = 0; k < N; k++)
{
    double t0 = k*dt;
    for (int j = 0; j < 6; j++)
        if (t0 >= iv[j, 0]*1e-3 && t0 < iv[j, 1]*1e-3) cl[k] = 1;
}
double[] Pin(double tau)
{
    var v = new double[N]; double x = Vdd;
    for (int k = 0; k < N; k++)
    {
        if (cl[k] == 1) x = 0;
        else if (tau == 0) x = Vdd;
        else x = Vdd - (Vdd - x)*Math.Exp(-dt/tau);
        v[k] = x;
    }
    return v;
}
(int, double) Edges(double[] v)
{
    int s = 1, e = 0; double tl = 0;
    for (int k = 0; k < v.Length; k++)
    {
        if (s == 1 && v[k] <= VTL) { s = 0; e++; tl = (k + 1)*dt; }
        else if (s == 0 && v[k] >= VTH) { s = 1; e++; tl = (k + 1)*dt; }
    }
    return (e, tl);
}
foreach (double C in new[] { 0, 22e-9, 47e-9, 100e-9, 470e-9 })
{
    double tau = Rp*C; var (e, tl) = Edges(Pin(tau));
    Console.WriteLine($"C = {C*1e9,4:F0} nF: tau {tau*1e3:F2} ms, edges seen by the Schmitt input: {e,2}, last edge at {1e3*tl:F2} ms (release at 40.00-40.60 ms)");
}
double[] v0 = Pin(0), v1 = Pin(1e-3);
Console.WriteLine($"minimum tau from (2) for the longest gap of 0.3 ms: {0.3e-3/Math.Log(Vdd/(Vdd - VTH))*1e3:F2} ms (C = {0.3e-3/Math.Log(Vdd/(Vdd - VTH))/Rp*1e9:F0} nF); delay of the release {1e3*1e-3*Math.Log(Vdd/(Vdd - VTH)):F2} ms");
double Vs = 12, Rl = 12, L = 0.01, I0 = Vs/Rl;
Console.WriteLine($"stray 20 pF: peak {I0*Math.Sqrt(L/20e-12):F0} V (formula {I0*Math.Sqrt(L/20e-12):F0} V); energy to dissipate {0.5e3*L*I0*I0:F1} mJ");
double Snub(double Cs, double Rs)
{
    double iL = Vs/Rl, vc = 0, p = 0, h = 1e-8;
    for (int k = 0; k < 300000; k++)
    {
        double vsw = vc + Rs*iL;
        iL += h*(Vs - Rl*iL - vsw)/L;
        vc += h*iL/Cs;
        if (vsw > p) p = vsw;
    }
    return p;
}
foreach (double Rs in new[] { 0, 22, 47, 100 })
    Console.WriteLine($"snubber 1 uF + {Rs,3:F0} ohm: peak voltage across the contact {Snub(1e-6, Rs):F0} V");
double[] tm = Arange(0, N).Map(k => k*dt*1e3);
int i0 = 2400, i1 = 4500;
double[] ts = tm[i0..i1], s0 = v0[i0..i1], s1 = v1[i0..i1];
NewFigure();
Plot(ts, s0, Orange, 2, label: "no capacitor");
Plot(ts, s1, Blue, 2, label: "100 nF");
Plot(ts, ts.Map(x => VTH), "#8c8c8c", 1, label: "thresholds");
Plot(ts, ts.Map(x => VTL), "#8c8c8c", 1);
XLabel("time (ms)"); YLabel("voltage of the pin (V)"); Title("The bounce on the pin and after the filter (tau = 1 ms)"); Legend();
ShowFigure();
```

```text
C =    0 nF: tau 0.00 ms, edges seen by the Schmitt input: 12, last edge at 40.60 ms (release at 40.00-40.60 ms)
C =   22 nF: tau 0.22 ms, edges seen by the Schmitt input:  6, last edge at 40.84 ms (release at 40.00-40.60 ms)
C =   47 nF: tau 0.47 ms, edges seen by the Schmitt input:  2, last edge at 41.12 ms (release at 40.00-40.60 ms)
C =  100 nF: tau 1.00 ms, edges seen by the Schmitt input:  2, last edge at 41.70 ms (release at 40.00-40.60 ms)
C =  470 nF: tau 4.70 ms, edges seen by the Schmitt input:  2, last edge at 45.77 ms (release at 40.00-40.60 ms)
minimum tau from (2) for the longest gap of 0.3 ms: 0.27 ms (C = 27 nF); delay of the release 1.10 ms
stray 20 pF: peak 22361 V (formula 22361 V); energy to dissipate 5.0 mJ
snubber 1 uF +   0 ohm: peak voltage across the contact 103 V
snubber 1 uF +  22 ohm: peak voltage across the contact 90 V
snubber 1 uF +  47 ohm: peak voltage across the contact 83 V
snubber 1 uF + 100 ohm: peak voltage across the contact 100 V
```

![Figure 2](lesson.cs_images/cell-004-1.png)

Without a capacitor the Schmitt input sees 12 edges for one press and one release (4 falls and 3 rises at the closing, 3 and 2 at the opening, since the button also bounces when it is released). With 22 nF ($\tau$ = 0.22 ms) the longest gap of 0.3 ms charges the pin to 2.2 V, the threshold, and the input still sees 6 edges; with 47 nF ($\tau$ = 0.47 ms), 100 nF and 470 nF it sees exactly **two**. The cost is the delay: 1.1 ms with 100 nF, 5.2 ms with 470 nF, after the last bounce. Formula (2) gives the minimum: $\tau$ = 0.27 ms, 27 nF with the 10 kΩ pull-up (the margin of 100 nF covers a bounce longer than the one of the lesson). On the coil side, the stray capacitance of 20 pF would give 22 kV: the contact cannot stand it and an arc forms, which dissipates the 5 mJ of the field; with 1 µF and 47 Ω across the contact the voltage stays at 83 V: the contact sees at once the 12 V of the supply and the drop $R_sI_0 = 47$ V on the resistor, and the capacitor does the rest. A resistor of 100 Ω would already give 100 V: the resistor is a compromise between the first jump and the damping.

## Check

```ndsharp
Check(Edges(v0).Item1 == 12, "twelve edges without capacitor");
Check(Edges(Pin(1e-3)).Item1 == 2 && Edges(Pin(4.7e-3)).Item1 == 2, "two edges with 100 nF and 470 nF");
Check(Edges(Pin(0.22e-3)).Item1 > 2 && Edges(Pin(0.47e-3)).Item1 == 2, "too small a capacitor passes the bounce");
Check(Abs(1e3*Edges(v1).Item2 - 41.7) < 0.1, "delay of the release 1.1 tau");
Check(Abs(0.3e-3/Math.Log(Vdd/(Vdd - VTH))*1e3 - 0.27) < 0.01, "formula (2)");
Check(Snub(1e-6, 47) < 90 && Snub(1e-6, 47) < Snub(1e-6, 0) && I0*Math.Sqrt(L/20e-12) > 20000, "snubber");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A mechanical contact does not change state once: it bounces for about a millisecond, and a fast input reads each closure as a press. The cure in hardware is a low-pass filter with a Schmitt trigger: the capacitor must charge slowly enough that the longest gap of the bounce does not reach the upper threshold, $\tau > g_{max}/1.10$, which is 27 nF with the 10 kΩ pull-up (use 100 nF for margin); the price is a delay of $1.1\,\tau$ on the release. The cure in software is to read the pin again after a few milliseconds. When a contact opens an inductive load, the field energy $\tfrac12LI^2$ must go somewhere: into a spark, which erodes the contact and radiates noise, or into a snubber (R and C across the contact), or a diode (chapter 22.6) when the polarity is fixed.

## Limits

- The bounce pattern is random: its duration depends on the button, the force and the age. Measure it on the real part (an oscilloscope) before choosing $\tau$.
- A capacitor across the contact is discharged through the contact at each closure: with a big capacitor and a high voltage the inrush wears the contact; the pull-up here is 3.3 V.
- The arc voltage of a gap is not a fixed number: it depends on the distance and the speed of opening. The peak of formula (3) is only the trend; the real peak is the breakdown voltage of the gap.
- The snubber dissipates $\tfrac12LI_0^2$ per opening and $\tfrac12C_sV^2$ per closure; at 100 openings per second 5 mJ means 0.5 W in $R_s$ (choose its power).
- A mercury-wetted or a reed contact bounces differently; a solid-state switch does not bounce but has its own leakage and drop.

## Exercises

1. What $\tau$ and what $C$ (with a 4.7 kΩ pull-up) hide a gap of 0.8 ms with the thresholds of the lesson?
2. A 20 mH coil carries 2 A. What energy does the contact dissipate in an arc?
3. With a stray capacitance of 100 pF across it, what voltage would the same coil make at the opening, according to (3)?

### Solutions

1. $\tau > 0.8/1.10 = 0.73$ ms, so $C > 0.73\ \mathrm{ms}/4.7\ \mathrm{k\Omega} = 155$ nF (220 nF is the next standard value).
2. $\tfrac12\cdot0.02\cdot4 = 40$ mJ.
3. $V = 2\sqrt{0.02/100\cdot10^{-12}} = 2\sqrt{2\cdot10^8} = 28.3$ kV: in practice the contact breaks down at a few hundred volts and the arc takes over.
