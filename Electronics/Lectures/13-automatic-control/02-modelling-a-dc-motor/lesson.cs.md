# 13.2 Modelling a plant: the DC motor

**Question.** How fast does a motor answer a step of voltage?

**You need:** [chapter 4.3](../../04-poles-zeros-and-frequency-response/03-the-transfer-function/lesson.m.md). **You get:** the two coupled equations, the transfer function and an equivalent circuit.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R, L$ | armature | 1 Ω, 2 mH |
| $K$ | torque and back-EMF constant | 0.05 |
| $J$ | inertia | 2·10⁻⁴ kg m² |
| $b$ | friction | 1·10⁻⁵ Nms |

```ndsharp
Schematic("Electrical side (left) and mechanical side (right), as a circuit",
    "vsource 0,2 0,0 @left v",
    "resistor 0,2 2,2 R",
    "inductor 2,2 4,2 L",
    "vcontrolled 4,2 4,0 Kω",
    "wire 0,0 4,0",
    "isource 6,0 6,2 Ki",
    "capacitor 8,2 8,0 J",
    "resistor 10,2 10,0 1/b",
    "wire 6,2 10,2",
    "wire 6,0 10,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

$$L\frac{di}{dt} = v - Ri - K\omega, \qquad J\frac{d\omega}{dt} = Ki - b\,\omega - T_L \tag{1}$$

Transforming with $T_L = 0$ and eliminating the current:

$$\frac{\Omega(s)}{V(s)} = \frac{K}{(Ls+R)(Js+b) + K^2} \tag{2}$$

Usually the electrical pole is much faster than the mechanical one, and $\tau_m \approx RJ/(K^2 + Rb)$.

**Analogy**: angular speed plays the part of a voltage, torque of a current, inertia of a capacitance, friction of a conductance.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
// exact response of b(s)/a(s) to a unit step on the time grid t
double[] TfStep(double[] b, double[] a, double[] t)
{
    var a0 = a[0];
    var an = a.Map(v => v/a0);
    int n = an.Length - 1;
    var bn = Concat(Zeros(n + 1 - b.Length), b.Map(v => v/a0));
    var h = t[1] - t[0];
    var M = new double[n + 1, n + 1];                // state matrix times the step, input as a last column
    for (int i = 0; i < n - 1; i++) M[i, i + 1] = h;
    for (int j = 0; j < n; j++) M[n - 1, j] = -an[n - j]*h;
    M[n - 1, n] = h;
    var C = new double[n];
    for (int i = 0; i < n; i++) C[i] = bn[n - i] - bn[0]*an[n - i];
    var Md = Expm(M);
    var x = new double[n];
    var y = new double[t.Length];
    for (int k = 0; k < t.Length; k++)
    {
        var next = new double[n];
        y[k] = bn[0];
        for (int i = 0; i < n; i++)
        {
            y[k] += C[i]*x[i];
            next[i] = Md[i, n];
            for (int j = 0; j < n; j++) next[i] += Md[i, j]*x[j];
        }
        x = next;
    }
    return y;
}
```

```ndsharp
double R = 1, L = 2e-3, K = 0.05, J = 2e-4, b = 1e-5;
var num = new[] { K };
var den = new[] { L*J, R*J + L*b, R*b + K*K };
var poles = Roots(den);
Console.WriteLine($"poles = {Show(Real(poles))}");
var taum = R*J/(K*K + R*b);
Console.WriteLine($"taum = {taum:F4}");
var t = Arange(1001).Map(k => k*5e-4);
var w = TfStep(num, den, t).Map(v => 12*v);
```

```text
poles = [-487.1695 -12.8805]
taum = 0.0797
```

```ndsharp
// the same as a circuit: omega is the voltage of node w
var c = CircuitTran(new[] { "V1 in 0 12", "R1 in x 1", "L1 x e 2m", "E1 e 0 w 0 0.05",
    "G1 0 w in x 0.05", "C1 w 0 200u", "R2 w 0 100k" }, 5e-4, 0.5);
var wc = c.NodeVoltages["w"];
NewFigure();
Plot(t, w, Blue, 2, label: "transfer function");
Plot(c.Time, wc, Orange, style: "--", label: "circuit");
Legend(); XLabel("time (s)"); YLabel("speed (rad/s)"); Title("A 12 V step");
ShowFigure();
var final = w[^1];
Console.WriteLine($"final = {final:F4}");
var t63 = t[Find(w, v => v > 0.632*final)[0]];
Console.WriteLine($"t63 = {t63:F4}");
```

![Figure 2](lesson.cs_images/cell-008-1.png)

```text
final = 238.6520
t63 = 0.0795
```

## Check

The circuit and the transfer function give the same curve; the speed reaches 63% after about the mechanical time constant.

```ndsharp
Check(wc.Map(w, (p, q) => Abs(p - q)).Max() < 0.01*final, "analogy");
Check(Abs(final - 12*K/(R*b + K*K)) < 1, "DC gain");
Check(Abs(t63/taum - 1) < 0.1, "time constant");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

In about 80 ms: the mechanical time constant $RJ/K^2$. The electrical one, $L/R$ = 2 ms, is hardly visible.

## Limits

- **Linear model**: no static friction, no saturation of the iron.
- The back-EMF is what limits the speed, not the friction.

## Exercises

1. Stall current at 12 V?
2. No-load speed in revolutions per minute?
3. What does doubling $J$ change?

### Solutions

```ndsharp
Console.WriteLine($"1.  {12/R:F0} A");
Console.WriteLine($"2.  {final*60/(2*PI):F0} rpm");
Console.WriteLine("3.  the time constant doubles, the final speed does not change");
```

```text
1.  12 A
2.  2279 rpm
3.  the time constant doubles, the final speed does not change
```

## Summary

- Two energy stores, two poles.
- Every physical plant can be written as an equivalent circuit.

**Next:** [chapter 13.3](../03-step-response-and-steady-state-error/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
