# 15.14 Three-phase systems and the three-phase inverter

**Question.** Why is industrial power delivered on three wires 120 degrees apart?

**You need:** [chapter 3.5](../../03-complex-numbers-and-alternating-current/05-power-in-ac/lesson.m.md) and [chapter 15.12](../12-pulse-width-modulation/lesson.m.md). **You get:** balanced phases, constant power, line voltages and the three-leg inverter.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V$ | phase amplitude | 325 V |
| $I, \varphi$ | current and its lag | 10 A, 30° |
| $V_{dc}$ | inverter supply | 650 V |
| $f_c$ | carrier | 5 kHz |

## Equations

$$v_k = V\cos\!\left(\omega t - k\tfrac{2\pi}{3}\right), \quad k = 0,1,2 \tag{1}$$

For a balanced system the three voltages sum to zero, so no return wire is needed, and the instantaneous power is **constant**:

$$p(t) = \sum_k v_ki_k = \tfrac32 VI\cos\varphi \tag{2}$$

The **line** voltage between two phases is $\sqrt3$ times larger than the phase voltage.

A three-leg inverter with sinusoidal PWM gives a line fundamental of $\frac{\sqrt3}{2}mV_{dc}$. Adding to all references the same third harmonic, or $-\tfrac12(\max+\min)$, cancels between lines and allows $m$ up to $2/\sqrt3$: 15% more.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double V = 325, I = 10, phi = PI/6, f = 50;
var N = 1 << 15;
var t = Arange(N).Map(k => k/N*0.02);
var w = 2*PI*f;
var v = new[] { 0, 1, 2 }.Map(k => t.Map(x => V*Cos(w*x - k*2*PI/3)));
var i = new[] { 0, 1, 2 }.Map(k => t.Map(x => I*Cos(w*x - k*2*PI/3 - phi)));
var p = Enumerable.Range(0, N).Select(q => v[0][q]*i[0][q] + v[1][q]*i[1][q] + v[2][q]*i[2][q]).ToArray();
var total = Enumerable.Range(0, N).Select(q => v[0][q] + v[1][q] + v[2][q]).ToArray();
```

```ndsharp
var ms = t.Map(x => 1e3*x);
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Plot(ms, v[0], Blue, 2); Plot(ms, v[1], Orange, 2); Plot(ms, v[2], "#8c8c8c", 2); YLabel("V"); Title("Three phases and their power");
Subplot(2, 1, 2); Plot(ms, v[0].Map(i[0], (a, b) => a*b), Blue, label: "one phase"); Plot(ms, p, Black, 2, label: "sum"); YLabel("W"); XLabel("time (ms)"); Legend();
ShowFigure();
var line = v[0].Map(v[1], (a, b) => a - b);
var ratio = line.Max()/V;
Console.WriteLine($"ratio = {ratio:F4}");
```

![Figure 1](lesson.cs_images/cell-006-1.png)

```text
ratio = 1.7321
```

### The inverter

```ndsharp
var Vdc = 650.0;
var tri = t.Map(x => 4*Abs((x*5000) % 1 - 0.5) - 1);

(double Fund, double Sat) LineFund(double m, bool inject)
{
    var r = new[] { 0, 1, 2 }.Map(k => t.Map(x => m*Cos(2*PI*50*x - k*2*PI/3)));
    if (inject)
    {
        var z = Enumerable.Range(0, N).Select(q => -0.5*(Max(r[0][q], Max(r[1][q], r[2][q])) + Min(r[0][q], Min(r[1][q], r[2][q])))).ToArray();
        r = r.Map(row => row.Map(z, (a, b) => a + b));
    }
    var sat = r.Max(row => Abs(row).Max());
    var leg = new[] { 0, 1 }.Map(k => r[k].Map(tri, (a, c) => Vdc/2*(2*(a > c ? 1.0 : 0.0) - 1)));
    var X = Abs(Spectrum(leg[0].Map(leg[1], (a, b) => a - b))).Map(a => a*2/t.Length);
    return (X[1], sat);
}

var (plain, s1) = LineFund(1, false);
var (boosted, s2) = LineFund(2/Sqrt(3), true);
Console.WriteLine(Show(new[] { plain, Sqrt(3)/2*Vdc }, "F8"));
Console.WriteLine(Show(new[] { boosted, Vdc }, "F8"));
var peakReference = new[] { s1, s2 };
Console.WriteLine($"peakReference = {Show(peakReference)}");
```

```text
[563.13928681 562.91651246]
[650.48492195 650.00000000]
peakReference = [1.0000 1.0000]
```

## Check

Power is constant, the line voltage is $\sqrt3$ times the phase one, and injection gives 15% more without saturating.

```ndsharp
Check(Abs(total).Max() < 1e-9, "sum");
Check(p.Max(x => Abs(x - 1.5*V*I*Cos(phi))) < 1e-6, "(2)");
Check(Abs(ratio - Sqrt(3)) < 1e-4, "line");
Check(Abs(plain/(Sqrt(3)/2*Vdc) - 1) < 0.01 && Abs(boosted/Vdc - 1) < 0.01 && s2 < 1 + 1e-9, "inverter");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Constant power means constant torque in motors and no pulsation to store; three wires carry what would need six.

## Limits

- **Balanced** was assumed; unbalance brings back a ripple at 100 Hz and a neutral current.

## Exercises

1. Line rms for 230 V phase rms?
2. Total power in our load?
3. DC voltage needed for 400 V rms line, with injection?

### Solutions

```ndsharp
Console.WriteLine($"1.  {230*Sqrt(3):F0} V");
Console.WriteLine($"2.  {1.5*V*I*Cos(phi)/1e3:F2} kW");
Console.WriteLine($"3.  {400*Sqrt(2):F0} V");
```

```text
1.  398 V
2.  4.22 kW
3.  566 V
```

## Summary

- Three phases: constant power, $\sqrt3$ between lines.

**Next:** [chapter 15.15](../15-clarke-park-and-space-vectors/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
