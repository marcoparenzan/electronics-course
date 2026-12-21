# 13.9 State space

**Question.** Can we put the poles of an unstable system wherever we like?

**You need:** [chapter 4.10](../../04-poles-zeros-and-frequency-response/10-poles-of-a-circuit-from-its-matrix/lesson.m.md). **You get:** poles as eigenvalues, controllability, state feedback on an inverted pendulum.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $a = g/l$ | gravity over length | 9.81 s⁻² |
| $b$ | friction | 0.5 s⁻¹ |
| poles | wanted | $-4 \pm 4j$ |

```ndsharp
Schematic("State feedback: the whole state is fed back",
    "terminal 0,2 @left r",
    "box 0,2 2,2 r-Kx",
    "box 2,2 4,2 plant",
    "terminal 5,2 @right x",
    "wire 4,2 5,2",
    "wire 4.5,2 4.5,0.5",
    "box 4.5,0.5 2.5,0.5 K",
    "wire 2.5,0.5 1,0.5",
    "wire 1,0.5 1,1.62");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

$$\dot x = Ax + Bu, \qquad x = \begin{bmatrix}\theta\\ \dot\theta\end{bmatrix}, \quad A = \begin{bmatrix}0 & 1\\ a & -b\end{bmatrix}, \quad B = \begin{bmatrix}0\\1\end{bmatrix} \tag{1}$$

The poles are the eigenvalues of $A$. With $u = -Kx$ they become the eigenvalues of $A - BK$. If the **controllability matrix** $[B\ \ AB]$ has full rank they can be placed anywhere, for instance with Ackermann's formula

$$K = \begin{bmatrix}0 & 1\end{bmatrix} [B\ \ AB]^{-1} \phi(A) \tag{2}$$

where $\phi$ is the wanted characteristic polynomial.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
string Z(Complex z) => $"{z.Real:F4}{z.Imaginary:+0.0000;-0.0000}j";
double a = 9.81, b = 0.5;
var A = Matrix([0, 1], [a, -b]);
double[] B = [0, 1];
var openPoles = Eigenvalues(A);
Console.WriteLine($"openPoles = {Show(Real(openPoles))}");
var AB = Multiply(A, B);
var Co = Matrix([B[0], AB[0]], [B[1], AB[1]]);
var r = MatrixRank(Co);
Console.WriteLine($"r = {r}");
var phi = Poly(new Complex(-4, 4), new Complex(-4, -4));
Console.WriteLine($"phi = {Show(phi)}");
var A2 = Multiply(A, A);
var phiA = new double[2, 2];
for (int m = 0; m < 2; m++)
    for (int n = 0; n < 2; n++)
        phiA[m, n] = phi[0]*A2[m, n] + phi[1]*A[m, n] + phi[2]*(m == n ? 1 : 0);
var CoInv = Inverse(Co);
var K = new[] { CoInv[1, 0]*phiA[0, 0] + CoInv[1, 1]*phiA[1, 0], CoInv[1, 0]*phiA[0, 1] + CoInv[1, 1]*phiA[1, 1] };
Console.WriteLine($"K = {Show(K)}");
var closedPoles = Eigenvalues(Matrix([A[0, 0] - B[0]*K[0], A[0, 1] - B[0]*K[1]], [A[1, 0] - B[1]*K[0], A[1, 1] - B[1]*K[1]]));
Console.WriteLine($"closedPoles = [{string.Join(" ", closedPoles.Select(Z))}]");
```

```text
openPoles = [2.8921 -3.3921]
r = 2
phi = [1.0000 8.0000 32.0000]
K = [41.8100 7.5000]
closedPoles = [-4.0000+4.0000j -4.0000-4.0000j]
```

### On the nonlinear pendulum

```ndsharp
double[] F(double t, double[] x) => new[] { x[1], a*Sin(x[0]) - b*x[1] - (K[0]*x[0] + K[1]*x[1]) };
double[] Free(double t, double[] x) => new[] { x[1], a*Sin(x[0]) - b*x[1] };

var first = Ode(F, 0, 3, new[] { 0.8, 0 }, rtol: 1e-8, maxStep: 0.01);
var second = Ode(Free, 0, 3, new[] { 0.01, 0 }, rtol: 1e-8, maxStep: 0.01);
var x1 = first.Y;
var x2 = second.Y;
NewFigure();
Plot(first.T, x1[0], Blue, 2, label: "with feedback");
Plot(second.T, x2[0], Orange, 2, label: "without");
Legend("upper left"); XLabel("time (s)"); YLabel("angle from upright (rad)"); Title("Holding the pendulum up");
ShowFigure();
var torque = x1[0].Map(x1[1], (p, q) => Abs(K[0]*p + K[1]*q)).Max();
Console.WriteLine($"torque = {torque:F4}");
```

![Figure 2](lesson.cs_images/cell-008-1.png)

```text
torque = 33.4480
```

## Check

The eigenvalues of $A - BK$ are the wanted ones, and the nonlinear pendulum is held upright.

```ndsharp
Check(Real(openPoles).Max() > 0, "unstable");
Check(r == 2, "controllable");
var imag = Imag(closedPoles).OrderBy(v => v).ToArray();
Check(Abs(imag[0] + 4) < 1e-9 && Abs(imag[1] - 4) < 1e-9 && closedPoles.All(p => Abs(p.Real + 4) < 1e-9), "placed");
Check(Abs(x1[0][^1]) < 1e-3 && Abs(x2[0]).Max() > 1, "holds");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Yes, if the system is controllable. The price is actuator effort: faster poles need larger gains.

## Limits

- **All states must be measured**, or estimated by an observer (not treated here).
- Designed on the linear model, it works only near the upright position.

## Exercises

1. Gains by hand?
2. Effect of doubling the pole speed on $k_1$?
3. When is a system not controllable?

### Solutions

```ndsharp
Console.WriteLine($"1.  k2 = 8 - b = {8 - b:F1}, k1 = 32 + a = {32 + a:F2}");
Console.WriteLine($"2.  k1 = {128 + a:F2}");
Console.WriteLine("3.  when some mode is not reached by the input");
```

```text
1.  k2 = 8 - b = 7.5, k1 = 32 + a = 41.81
2.  k1 = 137.81
3.  when some mode is not reached by the input
```

## Summary

- Poles are eigenvalues; feedback moves them.

**Next:** [chapter 13.10](../10-sampling/lesson.m.md).

**Further reading** (not consulted while writing this lesson). K. Ogata, *Modern Control Engineering*, 5th ed., Pearson, 2010.
