# 19.2 Reflections and terminations

**Question.** A driver with a low output resistance sends a step on a line of 50 Ω and the end of the line is open. What does the receiver see, and what must be added to the circuit to make the voltage arrive once and stay?

**You need:** [chapter 19.1](../01-when-a-wire-is-a-line/lesson.m.md). **You get:** the reflection coefficient $\Gamma$ at each end, the *lattice* (bounce) method that follows a step back and forth along the line, and the two common cures: a series resistor at the source and a parallel resistor at the load.

## The circuit

The line of chapter 19.1 ($Z_0 = 50$ Ω, delay $T = 1.5$ ns) between a source $V_s$ with resistance $R_s$ and a load $R_L$. The line is drawn as the wire between the two dots.

| Symbol | Meaning | Value |
|---|---|---|
| $Z_0$, $T$ | the line | 50 Ω, 1.5 ns |
| $V_s$ | source step, from 0 | 1 V |
| $R_s$ | driver | 10 Ω, or 50 Ω with the series cure |
| $R_L$ | receiver | open (no load), or 50 Ω with the parallel cure |

The driver resistance of 10 Ω is **chosen for the lesson**, of the size of a fast logic output.

```ndsharp
Schematic("Source, line (the wire between the dots) and load",
    "terminal 0,6 @left V_s",
    "resistor 0,6 2,6 R_s",
    "dot 2,6",
    "wire 2,6 6,6",
    "dot 6,6",
    "resistor 6,6 6,3 R_L",
    "ground 6,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

A wave of voltage $f$ travelling along the line meets a resistor $R$. The resistor must satisfy Ohm's law with the total voltage $f + b$ and the total current $(f - b)/Z_0$, where $b$ is the wave sent back. Solving for $b$,

$$\Gamma = \frac{b}{f} = \frac{R - Z_0}{R + Z_0} \tag{1}$$

It is $0$ for $R = Z_0$ (nothing is reflected), $+1$ for an open end, $-1$ for a short circuit. The same holds at the source end, with $R_s$ in place of $R_L$ and $\Gamma_s$ in place of $\Gamma_L$.

At $t = 0$ the source sees only $Z_0$, so the first wave is

$$f_1 = V_s\,\frac{Z_0}{R_s + Z_0} \tag{2}$$

and the **lattice** is the repetition of three steps, one delay $T$ each: the wave $f_k$ arrives at the load and returns as $b_k = \Gamma_L f_k$; it arrives at the source and goes out again as $f_{k+1} = \Gamma_s b_k$. The load voltage is the sum of everything that has arrived:

$$v_L(k) = \sum_{j=1}^{k}\left(f_j + b_j\right) = \sum_{j=1}^{k}(1 + \Gamma_L)\,f_j, \qquad f_{j+1} = \Gamma_s\Gamma_L\, f_j \tag{3}$$

This is a geometric series. If $|\Gamma_s \Gamma_L| < 1$ it converges to $v_L(\infty) = V_s R_L/(R_s + R_L)$, the divider of chapter 1: the line has disappeared. On the way the voltage can overshoot: the first value is $(1 + \Gamma_L) f_1$, which for an open end and $R_s \ll Z_0$ is almost twice the final one.

## Compute

The lattice is a loop of one line per step. As a check the whole line is also simulated with the ladder of chapter 19.1 (60 pieces, edge of 50 ps; the step is $0.2\sqrt{LC}$, smaller than in 19.1, because a source of 10 Ω charges the first capacitor quickly and the explicit scheme needs $\Delta t < 2R_sC$) and the two are compared in the middle of each plateau, at 3, 6 and 9 ns.

```ndsharp
double Z0 = 50, T = 1.5e-9, Lp = 250e-9, Cp = 100e-12, len = 0.3;
int N = 60;
double[] Lattice(double Rs, double RL, int n)
{
    double gs = (Rs - Z0)/(Rs + Z0), gl = (RL - Z0)/(RL + Z0);
    double f = Z0/(Rs + Z0), acc = 0;
    var V = new double[n];
    for (int k = 0; k < n; k++) { double b = gl*f; acc += f + b; V[k] = acc; f = gs*b; }
    return V;
}
(double[] t, double[] vout) Ladder(double Rs, double RL, double tend)
{
    double L = Lp*len/N, C = Cp*len/N, dt = 0.2*Sqrt(L*C), tr = 0.05e-9;
    int n = (int)(tend/dt);
    var t = new double[n]; var vout = new double[n];
    var v = new double[N]; var i = new double[N + 1];
    for (int k = 0; k < n; k++)
    {
        t[k] = k*dt;
        double vs = Math.Min(1.0, t[k]/tr);
        i[0] = (vs - v[0])/Rs;
        i[N] = v[N - 1]/RL;
        for (int j = 0; j < N; j++) v[j] += dt/C*(i[j] - i[j + 1]);
        for (int j = 1; j < N; j++) i[j] += dt/L*(v[j - 1] - v[j]);
        vout[k] = v[N - 1];
    }
    return (t, vout);
}
var Vopen = Lattice(10, 1e9, 20);
var Vseries = Lattice(50, 1e9, 20);
var Vpar = Lattice(10, 50, 20);
Console.WriteLine("load voltage after each arrival, Rs = 10 ohm, open end:");
Console.WriteLine(string.Join(" ", Vopen.Take(6).Select(x => x.ToString("F4"))));
Console.WriteLine($"series cure (Rs = 50): {Vseries[0]:F4} {Vseries[1]:F4} {Vseries[2]:F4}; parallel cure (RL = 50): {Vpar[0]:F4} {Vpar[1]:F4}");
var (t, vl) = Ladder(10, 1e9, 10e-9);
for (int p = 1; p <= 3; p++)
{
    int k = Array.FindIndex(t, x => x >= 2*p*T);
    Console.WriteLine($"t = {2*p*T*1e9:F0} ns: lattice {Vopen[p-1]:F4}, ladder {vl[k]:F4}");
}
var tk = Enumerable.Range(1, 6).Select(k => (2*k - 1)*T*1e9).ToArray();
NewFigure();
Plot(t.Map(x => x*1e9), vl, "#8c8c8c", 1.5, label: "ladder, Rs = 10");
Plot(tk, Vopen.Take(6).ToArray(), Blue, 2, "o", label: "lattice, Rs = 10");
Plot(tk, Vseries.Take(6).ToArray(), Orange, 2, "o", label: "lattice, Rs = 50");
XLabel("time (ns)"); YLabel("load voltage (V)"); Title("An open end rings, a series resistor does not"); Legend();
ShowFigure();
```

```text
load voltage after each arrival, Rs = 10 ohm, open end:
1.6667 0.5556 1.2963 0.8025 1.1317 0.9122
series cure (Rs = 50): 1.0000 1.0000 1.0000; parallel cure (RL = 50): 0.8333 0.8333
t = 3 ns: lattice 1.6667, ladder 1.6701
t = 6 ns: lattice 0.5556, ladder 0.5236
t = 9 ns: lattice 1.2963, ladder 1.2673
```

![Figure 2](lesson.cs_images/cell-004-1.png)

With $R_s = 10$ Ω the first value at the receiver is $1.667$ V for a source of 1 V: a 67 % overshoot, then 0.556 V, 1.296 V, and so on, each deviation from the final value $-2/3$ of the one before ($\Gamma_s\Gamma_L = -2/3$). The receiver sees a signal that crosses its threshold several times. The ladder, which knows nothing about reflections and only obeys the circuit equations, gives the plateaus of the lattice within 0.03 V, with rounded corners.

With the **series cure** the driver and a 40 Ω resistor add to $Z_0$: $\Gamma_s = 0$, the wave that comes back is absorbed, and the receiver sees $1$ V at once (the open end doubles the half-amplitude wave). The price is that the *middle* of the line sees only 0.5 V until the reflection returns. With the **parallel cure**, $R_L = Z_0$ absorbs the wave at the end: no reflection at all, at the cost of a steady current $V/(R_s + R_L)$ and a divider that lowers the final voltage to $0.833$ V.

## Check

```ndsharp
Check(Abs(Vopen[0] - 2*Z0/(10 + Z0)) < 1e-6, "first value (1)(2)");
Check(Abs((Vopen[2] - 1)/(Vopen[1] - 1) + 2.0/3) < 1e-6 && Abs((Vopen[1] - 1)/(Vopen[0] - 1) + 2.0/3) < 1e-6, "ratio of (3)");
Check(Abs(Vopen[19] - 1) < 1e-2, "steady value is the divider");
Check(Abs(Vseries[0] - 1) < 1e-6 && Abs(Vseries[1] - 1) < 1e-6, "series cure");
Check(Abs(Vpar[0] - 50.0/60) < 1e-6 && Abs(Vpar[19] - 50.0/60) < 1e-6, "parallel cure");
for (int p = 1; p <= 3; p++)
{
    int k = Array.FindIndex(t, x => x >= 2*p*T);
    Check(Abs(vl[k] - Vopen[p-1]) < 0.08, "ladder and lattice agree on the plateaus");
}
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

An open 50 Ω line driven by 10 Ω delivers $2Z_0/(R_s + Z_0) = 1.67$ V at its first step, then rings towards the final 1 V with a ratio $\Gamma_s\Gamma_L = -2/3$ at every round trip of $2T$. A series resistor that brings $R_s$ to $Z_0$ removes the source reflection (the receiver sees the full step at once and keeps it); a parallel resistor $R_L = Z_0$ removes the load reflection (no ringing, but a lower final value and a standing current).

## Limits

- The lattice assumes a **step** and a **resistive** termination; with a capacitive load (a gate, a connector) the reflection has a time constant and the lattice becomes a convolution.
- The ladder shows the same plateaus with rounded corners: a real line does so too, because of the edge time and of the losses, which are not in the model.
- Series termination works for one receiver at the end; with receivers along the line the intermediate ones see a half step for $T$.
- Driver resistances are not constant: a CMOS output changes its resistance with the voltage. 10 Ω is a simplification.

## Exercises

1. An ideal source ($R_s = 0$) drives an open line. What are the first four load voltages?
2. A driver of 20 Ω must drive the 50 Ω line with the series cure. How large is the resistor to add?
3. $R_s = 50$ Ω and $R_L = 150$ Ω. Give $\Gamma_L$, the first load voltage and the final one.

### Solutions

1. $\Gamma_s = -1$, $\Gamma_L = +1$, $f_1 = 1$: the load voltage is $2, 0, 2, 0$ and never settles (a lossless line with ideal ends rings for ever); the average is the final value 1 V.
2. $R_{series} = Z_0 - R_{out} = 30$ Ω.
3. $\Gamma_L = (150 - 50)/200 = 0.5$; $f_1 = 0.5$ V, so the first load voltage is $(1 + 0.5)\cdot 0.5 = 0.75$ V; since $\Gamma_s = 0$ there is no further reflection, and the final value $150/200 = 0.75$ V is reached at once.
