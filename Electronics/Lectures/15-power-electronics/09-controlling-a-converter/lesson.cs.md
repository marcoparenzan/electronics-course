# 15.9 Controlling a converter

**Question.** How do we keep the output at 12 V when the load doubles?

**You need:** [chapter 13.6](../../13-automatic-control/06-tuning-a-pid/lesson.m.md) and [chapter 15.8](../08-the-averaged-model/lesson.m.md). **You get:** a current loop inside a voltage loop, designed pole by pole, under load steps.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}, V_r$ | | 24 V, 12 V |
| $L, C$ | | 100 µH, 220 µF |
| load | | 6 Ω, then 3 Ω |
| bandwidths | current, voltage | 15 kHz, 3 kHz |

```ndsharp
Schematic("Cascade: the voltage loop sets the current reference",
    "terminal 0,2 @left V_r",
    "box 0,2 2,2 PI_v",
    "box 2,2 4,2 P_i",
    "box 4,2 6,2 buck",
    "terminal 7,2 @right v_o",
    "wire 6,2 7,2");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Averaged buck: $L\dot i = dV_{in} - v$, $C\dot v = i - v/R$.

**Inner loop** (current), proportional, with the output voltage fed forward:

$$d = \frac{v + L\omega_i(i_r - i)}{V_{in}} \;\Rightarrow\; \dot i = \omega_i(i_r - i) \tag{1}$$

The inductor has become a current source. **Outer loop** (voltage), PI, sees only the capacitor:

$$i_r = C\omega_v (V_r - v) + C\omega_v\frac{\omega_v}{4}\int (V_r - v)\,dt \tag{2}$$

Keep $\omega_i$ ten times $\omega_v$, and $\omega_i$ well below the switching frequency. Limiting $i_r$ protects the switch for free.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double Vin = 24, Vr = 12, L = 100e-6, C = 220e-6;
double wi = 2*PI*15e3, wv = 2*PI*3e3, imax = 6;
```

```ndsharp
(double[] T, double[] V, double[] I, double[] D) Run(bool closed)
{
    var h = 1e-6;
    var n = 10000;
    double[] i = Zeros(n), v = Zeros(n), d = Zeros(n);
    var t = Arange(n).Map(k => k*h);
    double x = 2.0, y = 12.0, I = 2.0, u = 0.5;
    for (int k = 0; k < n; k++)
    {
        var now = k*h;
        var R = now > 3e-3 && now < 7e-3 ? 3.0 : 6.0;
        if (closed)
        {
            var e = Vr - y;
            var ir = C*wv*e + I;
            if (Abs(ir) < imax) I = I + C*wv*wv/4*e*h;
            ir = Max(-imax, Min(imax, ir));
            u = Max(0, Min(1, (y + L*wi*(ir - x))/Vin));
        }
        else u = 0.5;
        i[k] = x; v[k] = y; d[k] = u;
        x = x + h*(u*Vin - y)/L;
        y = y + h*(x - y/R)/C;
    }
    return (t, v, i, d);
}

var (t, v, i, d) = Run(true);
var vo = Run(false).V;
```

```ndsharp
var ms = t.Map(x => 1e3*x);
NewFigure(6.2, 5.6);
Subplot(3, 1, 1); Plot(ms, vo, "#8c8c8c", label: "fixed duty"); Plot(ms, v, Blue, 2, label: "controlled"); YLabel("output (V)"); Title("Load doubles at 3 ms, returns at 7 ms"); Legend();
Subplot(3, 1, 2); Plot(ms, i, Orange, 2); YLabel("current (A)");
Subplot(3, 1, 3); Plot(ms, d, "#8c8c8c"); YLabel("duty"); XLabel("time (ms)");
ShowFigure();
var deviation = new[] { vo.Max(x => Abs(x - 12)), v.Max(x => Abs(x - 12)) };
Console.WriteLine($"deviation = {Show(deviation)}");
var peakCurrent = i.Max();
Console.WriteLine($"peakCurrent = {peakCurrent:F4}");
```

![Figure 2](lesson.cs_images/cell-008-1.png)

```text
deviation = [1.2394 0.3746]
peakCurrent = 4.1963
```

## Check

The controlled output stays close to 12 V, returns to it exactly, and the current respects its limit.

```ndsharp
Check(deviation[1] < deviation[0]/2, "better than open loop");
Check(Abs(v[6899] - 12) < 0.01 && Abs(v[^1] - 12) < 0.01, "no error");
Check(peakCurrent < imax*1.05, "current limit");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

With two nested loops: a fast one that makes the inductor obey, a slower one that asks it for the current the load needs.

## Limits

- **Averaged plant**: sampling and PWM delay reduce the usable bandwidth.
- For a boost, $\omega_v$ must also stay well below the right-half-plane zero.

## Exercises

1. Proportional gain of the voltage loop in A/V?
2. Gain of the current loop in duty per ampere?
3. What happens with a short circuit?

### Solutions

```ndsharp
Console.WriteLine($"1.  {C*wv:F2}");
Console.WriteLine($"2.  {L*wi/Vin:F3}");
Console.WriteLine($"3.  the current stops at {imax:G6} A, the voltage collapses, nothing burns");
```

```text
1.  4.15
2.  0.393
3.  the current stops at 6 A, the voltage collapses, nothing burns
```

## Summary

- Cascade control: inside fast, outside slow.

**Next:** [chapter 15.10](../10-isolated-converters/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
