# 8.2 High-frequency response

**Question.** At what frequency does a transistor stop amplifying?

**You need:** [chapter 6.8](../../06-transistors/08-small-signal-models/lesson.m.md) and [chapter 4.3](../../04-poles-zeros-and-frequency-response/03-the-transfer-function/lesson.m.md). **You get:** the internal capacitances and the transition frequency $f_T$.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $C_\pi$ | base-emitter capacitance | 60 pF |
| $C_\mu$ | base-collector capacitance | 4 pF |
| $g_m, \beta$ | | 40 mA/V, 150 |

```ndsharp
Schematic("Current gain with the output shorted",
    "isource 0,0 0,3 @left i_b",
    "wire 0,3 4,3",
    "resistor 2,3 2,0 r_{pi}",
    "capacitor 4,3 4,0 C_{pi}",
    "capacitor 4,3 6,3 C_{mu}",
    "icontrolled 6,3 6,0 g_m v",
    "wire 6,3 8,3",
    "wire 8,3 8,0",
    "wire 0,0 8,0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

The junctions store charge: capacitances $C_\pi$ (large, forward biased) and $C_\mu$ (small). With the collector shorted to ground for the signal, both are in parallel at the base and

$$\beta(j\omega) = \frac{g_m - j\omega C_\mu}{1/r_\pi + j\omega (C_\pi + C_\mu)} \tag{1}$$

A pole at $f_\beta = \dfrac{1}{2\pi r_\pi (C_\pi + C_\mu)}$, and the gain falls to 1 at about

$$f_T = \frac{g_m}{2\pi (C_\pi + C_\mu)} = \beta f_\beta \tag{2}$$

$f_T$ is the figure of merit in data sheets. $C_\pi \approx g_m \tau_F + C_{je}$, so $f_T$ first rises with current and then saturates at $1/(2\pi\tau_F)$.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
double gm = 40e-3, b0 = 150;
var rpi = b0 / gm;
double Cp = 60e-12, Cm = 4e-12;
var fb = 1 / (2*PI*rpi*(Cp + Cm));
var fT = gm / (2*PI*(Cp + Cm));
Console.WriteLine($"f_beta = {fb/1e3:F0} kHz, f_T = {fT/1e6:F0} MHz");
```

```text
f_beta = 663 kHz, f_T = 99 MHz
```

```ndsharp
var f = Logspace(4, 9, 500);
string[] net = { "I1 0 b ac(1,0)", $"R1 b 0 {rpi:G9}", $"C1 b 0 {Cp:G9}", $"C2 b c {Cm:G9}", "G1 c 0 b 0 40m", "V1 c 0 0" };
var a = CircuitAc(net, f);
var ic = Abs(a.Currents["V1"]);
var fu = f[Find(ic, x => x < 1)[0]];
Console.WriteLine($"current gain is 1 at {fu/1e6:F0} MHz");
NewFigure();
Loglog(f, ic, Blue, 2, label: "current gain");
Loglog(f, f.Map(x => fT/x), Orange, style: "--", label: "f_T / f");
YLim(0.1, 300);
Legend("lower left"); XLabel("frequency (Hz)"); YLabel("|beta|"); Title("Gain-bandwidth of one transistor");
ShowFigure();
```

```text
current gain is 1 at 102 MHz
```

![Figure 2](lesson.cs_images/cell-007-1.png)

```ndsharp
double tau = 400e-12, Cje = 8e-12;
var I = Logspace(-5, -2, 200);
var ft = I.Map(x => (x/Vt) / (2*PI*(x/Vt*tau + Cje + Cm)));
NewFigure();
Semilogx(I.Map(x => 1e3*x), ft.Map(x => x/1e6), Blue, 2);
XLabel("collector current (mA)"); YLabel("f_T (MHz)"); Title("f_T depends on the bias");
ShowFigure();
```

![Figure 3](lesson.cs_images/cell-008-1.png)

## Check

The solver against (1), and the unity-gain frequency against (2).

```ndsharp
var j = Complex.ImaginaryOne;
var H = f.Map(x => (gm - j*2*PI*x*Cm) / (1/rpi + j*2*PI*x*(Cp + Cm)));
var err = ic.Map(H, (i, h) => Abs(i - h.Magnitude) / h.Magnitude).Max();
Console.WriteLine($"err = {err:0.0000e+00}");
Check(err < 1e-4, "(1)");
Check(Abs(fu/fT - 1) < 0.03, "(2)");
Console.WriteLine("all checks passed");
```

```text
err = 6.3042e-16
all checks passed
```

### Answer

At $f_T$, here about 100 MHz, the current gain is 1. Already at $f_\beta$, below 1 MHz, it starts to fall.

## Limits

- **Base resistance and package inductance** matter at high frequency.
- **A circuit is usually much slower than its transistors**, because of chapter 8.3.

## Exercises

1. Current gain at 10 MHz?
2. $f_T$ if the current is such that $g_m = 4$ mA/V, same capacitances?
3. Why is $\beta(\infty)$ in (1) negative?

### Solutions

```ndsharp
Console.WriteLine($"1.  about {fT/10e6:F1}");
Console.WriteLine($"2.  {4e-3/(2*PI*(Cp + Cm))/1e6:F0} MHz");
Console.WriteLine("3.  the signal passes straight through C_mu, in the other direction: the right-half-plane zero of chapter 4.9");
```

```text
1.  about 9.9
2.  10 MHz
3.  the signal passes straight through C_mu, in the other direction: the right-half-plane zero of chapter 4.9
```

## Summary

- Two capacitances give a pole in the current gain.
- $f_T = g_m/2\pi(C_\pi + C_\mu)$.

**Next:** [chapter 8.3](../03-the-miller-effect/lesson.m.md): why 4 pF can matter more than 60.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
