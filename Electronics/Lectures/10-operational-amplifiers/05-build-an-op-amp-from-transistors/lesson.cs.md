# 10.5 Build an op-amp from transistors

**Question.** Does the three-stage design of chapter 10.4 work when every transistor is in the simulator?

**You need:** [chapter 10.4](../04-inside-the-op-amp/lesson.m.md). **You get:** a complete op-amp of six transistors: offset, open-loop response, phase margin, step response.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| supplies | | ±10 V |
| $I_1, I_2, I_3$ | tail, second stage, output | 200 µA, 1 mA, 2 mA |
| $C_c$ | | 30 pF |

```ndsharp
Schematic("Left to right: mirror Q3 Q4 over pair Q1 Q2, gain stage Q5, follower Q6",
    "wire 0,7 10,7",
    "pnp 2,5.5 @mirror",
    "pnp 4,5.5",
    "wire 2,6.5 2,7",
    "wire 4,6.5 4,7",
    "wire 2,4.5 3,4.5",
    "wire 3,4.5 3,5.5",
    "npn 2,3",
    "npn 4,3 @mirror",
    "wire 2,4 2,4.5",
    "wire 4,4 4,4.5",
    "wire 2,2 4,2",
    "isource 3,2 3,0 I_1",
    "wire 4,4.5 6.5,4.5",
    "wire 6,4.5 6,3",
    "capacitor 6,3 7.5,3 C_c",
    "pnp 7.5,4.5",
    "wire 7.5,5.5 7.5,7",
    "wire 7.5,3.5 7.5,2.5",
    "isource 7.5,2.5 7.5,0 I_2",
    "wire 7.5,3 8.5,3",
    "npn 9.5,3",
    "wire 9.5,4 9.5,7",
    "isource 9.5,2 9.5,0 I_3",
    "wire 9.5,2 10.5,2",
    "wire 0,0 10,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

The input on Q2 is the non-inverting one, that on Q1 the inverting one. Transistor capacitances are added as parts, since the model has none: 2 pF across each collector junction of the signal path, and $C_c$ from the output of the first stage to that of the second.

**Measuring the open loop.** A DC open loop drifts into a rail. The trick: feed back through a huge inductor and drive the inverting input through a huge capacitor. At DC the loop is closed; at any signal frequency it is open:

$$A(j\omega) = -\frac{v_o}{v_s} \tag{1}$$

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
string[] core = { "V1 p 0 10", "V2 n 0 -10", "Q1 m inv e npn bf=150 va=80", "Q2 x ninv e npn bf=150 va=80", "I1 e n 200u",
                  "Q3 m m p pnp bf=150 va=80", "Q4 x m p pnp bf=150 va=80", "Q5 y x p pnp bf=150 va=80", "I2 y n 1m",
                  "Q6 p y o npn bf=150 va=80", "I3 o n 2m", "C1 x y 30p", "C2 x 0 2p", "C3 y 0 2p", "R9 o 0 10k" };
string[] With(params string[] extra) => core.Concat(extra).ToArray();
var follower = With("V3 ninv 0 0", "V4 inv o 0");
var d = CircuitDc(follower);
var offset = d.NodeVoltages["o"];
Console.WriteLine($"offset = {offset:F4}");
Console.WriteLine($"currents: Q2 {1e6*d.Parts["Q2"].Current:F1} uA, Q5 {-1e3*d.Parts["Q5"].Current:F3} mA");
```

```text
offset = -0.0013
currents: Q2 101.8 uA, Q5 1.012 mA
```

### Open loop

```ndsharp
var f = Logspace(-1, 8, 500);
var a = CircuitAc(With("V3 ninv 0 0", "L1 o inv 1000000", "C9 inv s 1000", "V5 s 0 ac(1,0)"), f);
var A = a.NodeVoltages["o"].Map(v => -v);
var ph = Degrees(UnwrappedPhase(A));
var mag = Abs(A);
var k = Find(mag, x => x < 1)[0];
var A0 = mag[0];
var fu = f[k];
var PM = 180 + ph[k];
Console.WriteLine($"DC gain {A0:F0} ({20*Log10(A0):F0} dB), unity gain at {fu/1e6:F2} MHz, phase margin {PM:F0} degrees");
```

```text
DC gain 51699 (94 dB), unity gain at 20.64 MHz, phase margin 84 degrees
```

```ndsharp
NewFigure(6.2, 6);
Subplot(2, 1, 1); Semilogx(f, Db(A), Blue, 2); YLabel("gain (dB)"); Title("Measured open loop");
Subplot(2, 1, 2); Semilogx(f, ph, Blue, 2); YLabel("phase (degrees)"); XLabel("frequency (Hz)");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-009-1.png)

### A large step, as a follower

The capacitors start empty, so the circuit is given 3 µs to settle before the step.

```ndsharp
var t = CircuitTran(With("V3 ninv 0 step(-2,2,3u)", "V4 inv o 0"), 5e-9, 6e-6);
var o = t.NodeVoltages["o"];
NewFigure();
Plot(t.Time.Map(x => 1e6*x), o, Blue, 2);
XLabel("time (us)"); YLabel("output (V)"); Title("Slewing, then settling");
ShowFigure();
var ja = Find(o.Length, n => t.Time[n] > 3e-6 && o[n] > -1)[0];
var jb = Find(o.Length, n => t.Time[n] > 3e-6 && o[n] > 1)[0];
var SR = 2/(t.Time[jb] - t.Time[ja])/1e6;
Console.WriteLine($"SR = {SR:F4}");
```

![Figure 3](lesson.cs_images/cell-011-1.png)

```text
SR = 6.4516
```

## Check

The measured values against the estimates of chapter 10.4.

```ndsharp
var gm1 = 100e-6/Vt;
Check(Abs(offset) < 0.05, "offset");
Check(A0 > 1e4, "gain");
Check(Abs(fu/(gm1/(2*PI*32e-12)) - 1) < 0.25, "GBW");
Check(SR > 3 && SR < 9, "slew rate");
Check(PM > 45, "stable");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

It works: large DC gain, a unity-gain frequency near $g_{m1}/2\pi C_c$, a comfortable phase margin, and a slew rate near $I_1/C_c$.

## Limits

- **The current sources are ideal**: a real chip makes them with mirrors.
- **No temperature or mismatch**, so the offset is far smaller than in reality.
- **The output cannot sink more than $I_3$.**

## Exercises

1. What limits the positive swing?
2. Effect of doubling $C_c$?
3. Input current at the inverting input?

### Solutions

```ndsharp
Console.WriteLine($"1.  the saturation of Q5 and the base-emitter drop of Q6: about {10 - 0.2 - 0.7:F1} V");
Console.WriteLine("2.  half the bandwidth and half the slew rate, more phase margin");
Console.WriteLine($"3.  about {1e9*100e-6/150:F0} nA");
```

```text
1.  the saturation of Q5 and the base-emitter drop of Q6: about 9.1 V
2.  half the bandwidth and half the slew rate, more phase margin
3.  about 667 nA
```

## Summary

- Six transistors and three current sources make an op-amp.
- The simulator confirms the estimates.

**Next:** [chapter 10.6](../06-dc-errors/lesson.m.md).

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on operational amplifiers.
