# 31.2 Choosing a part: from a requirement to a table of specifications

**Question.** A catalogue has hundreds of op amps: how is a requirement turned into limits on the specifications, and how is each candidate checked against them (offset, bias current, drift, noise, bandwidth)? Which part passes at room temperature, which one over the temperature range, and what does the choice cost?

**You need:** [chapter 31.1](../01-reading-a-datasheet-limits-derating-and-spread/lesson.m.md) (reading a data sheet) and [chapter 10.6](../../10-operational-amplifiers/06-dc-errors/lesson.m.md) (dc errors). **You get:** the dc error, the noise and the gain error of an amplifier of gain 100 for five candidate parts, the pass or fail against each limit at 25 °C and at 65 °C, and the cost of the part that passes.

## The circuit

A non-inverting amplifier of gain 100 for a source of 10 kΩ and a full-scale input of 10 mV, band 0 to 20 kHz.

| Requirement | Limit |
|---|---|
| dc error at the input (offset and bias current in 10 kΩ) | ≤ 50 µV (0.5 % of 10 mV) |
| gain error at 20 kHz | ≤ 0.5 % |
| noise in 20 kHz, referred to the input | ≤ 3 µV rms |
| temperature range | 25 °C and 65 °C (+40 K) |

| part | $V_{os}$ (µV) | drift (µV/K) | $I_b$ (nA) | GBW (MHz) | $e_n$ (nV/√Hz) | price |
|---|---|---|---|---|---|---|
| A | 5000 | 10 | 200 | 1 | 30 | 0.30 |
| B | 500 | 3 | 10 | 10 | 8 | 1.20 |
| C | 50 | 0.5 | 1 | 5 | 12 | 2.50 |
| D | 25 | 0.5 | 2 | 50 | 4 | 4.00 |
| E | 5 | 0.02 | 1 | 25 | 15 | 6.00 |

The five parts are **invented for the lesson**: their values are in the range of real parts but they are not any part (and the limits are maxima, as the data sheet would give them).

## Equations

**DC error.** Referred to the input, with the source resistance $R_s$, at a temperature rise $\Delta T$:

$$e_{dc} = V_{os} + I_bR_s + (\text{drift})\,\Delta T \tag{1}$$

**Gain error.** The closed-loop gain $G$ falls with the frequency as $1/\sqrt{1 + (fG/\mathrm{GBW})^2}$, so at $f$

$$\epsilon_{gain} = 1 - \frac{1}{\sqrt{1 + (fG/\mathrm{GBW})^2}} \tag{2}$$

**Noise.** The source resistance adds its thermal noise $e_R = \sqrt{4kTR_s}$ (12.9 nV/√Hz at 10 kΩ) to that of the op amp, and in the band $B$: $v_n = \sqrt{e_n^2 + e_R^2}\sqrt{B}$.

## Compute

```ndsharp
double rs = 1e4, G = 100, f = 20e3, B = 20e3, dT = 40, er = 12.9e-9;
// columns: Vos (uV), drift (uV/K), Ib (nA), GBW (MHz), en (nV/rtHz), price
double[,] P = { { 5000, 10, 200, 1, 30, 0.3 }, { 500, 3, 10, 10, 8, 1.2 }, { 50, 0.5, 1, 5, 12, 2.5 }, { 25, 0.5, 2, 50, 4, 4.0 }, { 5, 0.02, 1, 25, 15, 6.0 } };
string names = "ABCDE";
Console.WriteLine("part  dc 25C (uV)  dc 65C (uV)  noise (uV)  gain err (%)  25C  65C");
var pass25 = new bool[5]; var pass65 = new bool[5];
for (int k = 0; k < 5; k++)
{
    double dc25 = P[k, 0] + P[k, 2]*1e-9*rs*1e6, dc65 = dc25 + P[k, 1]*dT;
    double vn = Math.Sqrt(Math.Pow(P[k, 4]*1e-9, 2) + er*er)*Math.Sqrt(B)*1e6;
    double ge = 100*(1 - 1/Math.Sqrt(1 + Math.Pow(f*G/(P[k, 3]*1e6), 2)));
    pass25[k] = dc25 <= 50 && vn <= 3 && ge <= 0.5;
    pass65[k] = dc65 <= 50 && vn <= 3 && ge <= 0.5;
    Console.WriteLine($"  {names[k]}   {dc25,11:0.0}  {dc65,11:0.0}  {vn,10:0.00}  {ge,12:0.00}  {(pass25[k] ? "yes" : "no"),3}  {(pass65[k] ? "yes" : "no"),3}");
}
var fv = Logspace(2, 6, 60);
NewFigure();
Semilogx(fv, fv.Map(x => 40 - 10*Math.Log10(1 + Math.Pow(x*G/(P[1, 3]*1e6), 2))), "#8c8c8c", 2, label: "B");
Semilogx(fv, fv.Map(x => 40 - 10*Math.Log10(1 + Math.Pow(x*G/(P[3, 3]*1e6), 2))), "#2a78d6", 2, label: "D");
Semilogx(fv, fv.Map(x => 40 - 10*Math.Log10(1 + Math.Pow(x*G/(P[4, 3]*1e6), 2))), "#eb6834", 2, label: "E");
XLabel("frequency (Hz)"); YLabel("closed-loop gain (dB)");
Title("Gain of 100: parts B (gray), D (blue) and E (orange)");
ShowFigure();
```

```text
part  dc 25C (uV)  dc 65C (uV)  noise (uV)  gain err (%)  25C  65C
  A        7000.0       7400.0        4.62         55.28   no   no
  B         600.0        720.0        2.15          1.94   no   no
  C          60.0         80.0        2.49          7.15   no   no
  D          45.0         65.0        1.91          0.08  yes   no
  E          15.0         15.8        2.80          0.32  yes  yes
```

![Figure 1](lesson.cs_images/cell-002-1.png)

The dc error at the input is 7 000, 600, 60, 45 and **15 µV** at 25 °C for A to E, and 7 400, 720, 80, 65 and 15.8 µV at 65 °C; the noise is 4.62, 2.15, 2.49, 1.91 and 2.80 µV; the gain error at 20 kHz is **55.28 %**, 1.94 %, 7.15 %, 0.08 % and 0.32 %. Part A fails everything, B fails the offset and the bandwidth, C the offset and the bandwidth, **D passes at 25 °C only** (45 µV, then 65 µV when the drift of 40 K is added) and **E passes in both cases**, at a price of 6.00 against 4.00 for D.

## Check

```ndsharp
Check(Abs(P[0, 0] + P[0, 2]*1e-9*rs*1e6 - 7000) < 1e-9 && Abs(P[3, 0] + P[3, 2]*1e-9*rs*1e6 - 45) < 1e-9 && Abs(P[4, 0] + P[4, 2]*1e-9*rs*1e6 - 15) < 1e-9, "dc errors");
Check(Abs(100*(1 - 1/Math.Sqrt(1 + Math.Pow(f*G/(P[3, 3]*1e6), 2))) - 0.08) < 0.005 && Abs(100*(1 - 1/Math.Sqrt(1 + Math.Pow(f*G/(P[4, 3]*1e6), 2))) - 0.32) < 0.005 && Abs(100*(1 - 1/Math.Sqrt(1 + Math.Pow(f*G/(P[0, 3]*1e6), 2))) - 55.28) < 0.01, "gain error");
Check(Abs(Math.Sqrt(Math.Pow(4e-9, 2) + er*er)*Math.Sqrt(B)*1e6 - 1.91) < 0.005 && Abs(45 + P[3, 1]*dT - 65) < 1e-9, "noise and drift");
Check(Abs(100*(1 - 1/Math.Sqrt(1 + Math.Pow(f*G/(P[2, 3]*1e6), 2))) - 7.15) < 0.01, "part C");
Check(!pass25[0] && !pass25[1] && !pass25[2] && pass25[3] && pass25[4] && !pass65[3] && pass65[4], "verdicts");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The requirement becomes a limit on each specification, and each candidate is checked against *all* of them with the worst-case (maximum) values and over the whole temperature range: a part that is excellent in one column (D: bandwidth and noise) fails another when the conditions change (its drift takes it from 45 to 65 µV). Here the only part that passes everywhere is E, the dearest, and the cost of the margin is explicit: 6.00 against 4.00 for D, which works only on the bench. If no part passes, the requirement is what changes (a lower gain per stage, a lower source resistance, a chopped input), not the reading of the table.

## Limits

- The five parts are invented; real catalogues give also the common-mode rejection, the supply, the input range, the slew rate and the stability with a capacitive load, none of which is in the table.
- The noise has only the white part of the voltage noise; the flicker noise and the current noise (important for a source of 10 kΩ with a bipolar input) are not included.
- The limits (50 µV, 0.5 %, 3 µV) are chosen for the example and would come from the error budget of the whole system (chapter 18.4).
- The bias current is taken as a maximum with a source resistance of 10 kΩ and no compensation; an equal resistor in the other input halves the effect of the *difference* of the currents.
- The price is a catalogue price for one piece; the cost of a part includes its availability and the second source.

## Exercises

1. What is the gain error of part B at 20 kHz if the gain is 10?
2. What source resistance lets part C meet the dc limit at 25 °C?
3. How many degrees of rise does part D tolerate before the dc limit?

### Solutions

1. $1 - 1/\sqrt{1 + (20\,\mathrm{kHz}\cdot10/10\,\mathrm{MHz})^2} = 0.02$ %.
2. $50 - 50 = 0$: part C has 50 µV of offset alone, so the offset alone is at the limit and only a source of 0 Ω would meet it.
3. $(50 - 45)/0.5 = 10$ K.
