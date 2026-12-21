# 4.3 The transfer function

**Question.** Two equal RC low-pass filters are connected one after the other. Is the result the product of the two?

**You need:** [chapter 4.2](../02-the-laplace-transform/lesson.m.md) and [chapter 1.4](../../01-circuits-constant-in-time/04-series-parallel-voltage-divider/lesson.m.md) (loading). **You get:** $H(s)$, a ratio of polynomials that describes a circuit for every input.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $H(s)$ | output over input, at zero initial conditions | |
| $R, C$ | each section | 1 kΩ, 1 µF |
| $\tau = RC$ | | 1 ms |

```ndsharp
Schematic("Two RC sections in a row",
    "acsource 0,3 0,0 @left V_{in}",
    "resistor 0,3 3,3 R",
    "capacitor 3,3 3,0 @left C",
    "resistor 3,3 6,3 R",
    "capacitor 6,3 6,0 C",
    "wire 0,0 3,0",
    "wire 3,0 6,0",
    "voltage 7.5,2.6 7.5,0.4 v_{out}");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

### The definition

With zero initial conditions, every element is an impedance in $s$: $R$, $sL$, $1/(sC)$. All of part 1 holds with these, and the answer is

$$H(s) = \frac{V_{out}(s)}{V_{in}(s)} = \frac{b_0 s^m + \dots + b_m}{a_0 s^n + \dots + a_n} \tag{1}$$

Two facts follow. Put $s = j\omega$ and we get the **frequency response** (chapter 3.4). Multiply by $V_{in}(s)$ and we get the response to **any** input.

### One section

$$H_1(s) = \frac{1}{1 + s\tau} \tag{2}$$

### Two sections

The second loads the first: we cannot multiply. Nodal analysis at the middle node $x$ and at the output:

$$\frac{V_{in} - X}{R} = sCX + \frac{X - V_o}{R}, \qquad \frac{X - V_o}{R} = sCV_o$$

From the second, $X = (1 + s\tau)V_o$. Put it in the first:

$$H_2(s) = \frac{1}{(s\tau)^2 + 3 s\tau + 1} \tag{3}$$

The product $H_1^2 = 1/(s\tau+1)^2$ has a 2 where (3) has a 3. That extra 1 is the loading.

With a buffer between the sections (chapter 10.1) the product would be right.

## Compute

Polynomials as vectors of coefficients, highest power first. `polyval` evaluates, `conv` multiplies.

```ndsharp
var j = Complex.ImaginaryOne;
double tau = 1e-3;
double[] num = { 1 };
double[] one = { tau, 1 };
var twoProduct = Convolve(one, one);                    // H1 squared
double[] twoLoaded = { tau*tau, 3 * tau, 1 };           // (3)
Console.WriteLine("two_product = " + Show(twoProduct, "G6"));
Console.WriteLine("two_loaded = " + Show(twoLoaded, "G6"));

Complex H(double[] b, double[] a, Complex s) => PolyVal(b, s) / PolyVal(a, s);

var f = Logspace(0, 4, 401);
var s = f.Map(x => j * 2 * PI * x);
```

```text
two_product = [1E-06 0.002 1]
two_loaded = [1E-06 0.003 1]
```

```ndsharp
NewFigure();
Semilogx(f, Db(s.Map(x => H(num, twoLoaded, x))), Blue, 2, label: "real circuit, (3)");
Semilogx(f, Db(s.Map(x => H(num, twoProduct, x))), Orange, 2, label: "product of two sections");
Legend("lower left");
XLabel("frequency (Hz)"); YLabel("gain (dB)"); Title("Loading is not a detail");
ShowFigure();
```

![Figure 2](lesson.cs_images/cell-006-1.png)

```ndsharp
Console.WriteLine($"at 159 Hz:  loaded {H(num, twoLoaded, j/tau).Magnitude:F2}, product {H(num, twoProduct, j/tau).Magnitude:F2}");
```

```text
at 159 Hz:  loaded 0.33, product 0.50
```

## Check

**First:** (3) against the circuit solver. **Second:** the step response from (3) against the simulator. **Third:** at $s=0$ the gain is 1: capacitors are open at DC.

For the step, $V_o = H_2(s)/s$. The denominator has two real roots $p_1, p_2$, and partial fractions (chapter 4.5 in general) give

$$v(t) = 1 + \frac{e^{p_1 t}}{\tau^2\,p_1 (p_1 - p_2)} + \frac{e^{p_2 t}}{\tau^2\,p_2 (p_2 - p_1)} \tag{4}$$

```ndsharp
var r = CircuitAc(new[] { "V1 in 0 1", "R1 in x 1k", "C1 x 0 1u", "R2 x out 1k", "C2 out 0 1u" }, f);
Check(r.NodeVoltages["out"].Map(s, (a, x) => (a - H(num, twoLoaded, x)).Magnitude).Max() < 1e-12, "ac");

var p = Roots(twoLoaded);
Complex p1 = p[0], p2 = p[1];
var sim = CircuitTran(new[] { "V1 in 0 step(0,1,0)", "R1 in x 1k", "C1 x 0 1u", "R2 x out 1k", "C2 out 0 1u" }, 1e-6, 15e-3);
var step = sim.Time.Map(t => (1 + Complex.Exp(p1 * t) / (tau*tau * p1 * (p1 - p2)) + Complex.Exp(p2 * t) / (tau*tau * p2 * (p2 - p1))).Real);     // (4)
Check(Abs(sim.NodeVoltages["out"].Map(step, (a, b) => a - b)).Max() < 1e-4, "step");
Check((H(num, twoLoaded, 0) - 1).Magnitude == 0, "gain at zero frequency");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

No. The real pair has $s^2\tau^2 + 3s\tau + 1$, not $(s\tau+1)^2$: at the corner frequency it gives 0.33 instead of 0.50.

## Limits

- **$H(s)$ is for linear circuits** with constant parts.
- **It hides what happens inside**: internal voltages may be large while the output is small.
- **Initial conditions are left out**; add them as in chapter 4.2.

## Exercises

1. Find $H(s)$ of the RC high-pass (C first, R to ground).
2. Make the second section 10 kΩ and 0.1 µF. How close is it to the product?
3. What is $H(s)$ of a series RLC with the output on R?

### Solutions

```ndsharp
Console.WriteLine("1.  s tau / (1 + s tau)");
var r2 = CircuitAc(new[] { "V1 in 0 1", "R1 in x 1k", "C1 x 0 1u", "R2 x out 10k", "C2 out 0 0.1u" }, 1 / (2 * PI * tau));
Console.WriteLine($"2.  {r2.NodeVoltages["out"][0].Magnitude:F3} against 0.500 for the product");
Console.WriteLine("3.  s R C / (s^2 L C + s R C + 1)");
```

```text
1.  s tau / (1 + s tau)
2.  0.476 against 0.500 for the product
3.  s R C / (s^2 L C + s R C + 1)
```

## Summary

- $H(s)$ is a ratio of polynomials, obtained with impedances in $s$.
- $H(j\omega)$ is the frequency response.
- Cascaded sections load each other: solve the whole circuit.

**Next:** [chapter 4.4](../04-poles-and-zeros/lesson.m.md) reads the circuit from the roots of those polynomials.

**Further reading** (not consulted while writing this lesson). Any introduction to signals and systems; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on filters.
