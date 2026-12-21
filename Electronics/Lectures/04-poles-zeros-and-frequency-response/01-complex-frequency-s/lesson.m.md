# 4.1 Complex frequency s

**Question.** A tuned circuit is struck once and rings. How long does it ring, and how many oscillations do we see?

**You need:** [chapter 3.2](../../03-complex-numbers-and-alternating-current/02-eulers-formula-and-phasors/lesson.m.md) (Euler's formula) and [chapter 2.5](../../02-circuits-with-memory/05-rlc-oscillation-and-damping/lesson.m.md) (RLC). **You get:** one number, $s$, that describes growth, decay and oscillation together.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $s = \sigma + j\omega$ | complex frequency | 1/s |
| $\sigma$ | rate of growth (negative: decay) | 1/s |
| $\omega$ | angular frequency of the oscillation | rad/s |
| $L, C, R$ | a coil, a capacitor, losses | 1 mH, 1 µF, 2 Ω |

```matlab
schematic({
  'capacitor 0,3 0,0 @left C'
  'resistor 0,3 3,3 R'
  'inductor 3,3 3,0 L'
  'wire 3,0 0,0'
}, 'A charged capacitor left to itself')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### One exponential for everything

With $s = \sigma + j\omega$, Euler's formula gives

$$e^{st} = e^{\sigma t}\,(\cos\omega t + j\sin\omega t) \tag{1}$$

The real part of $A e^{st}$ is an oscillation at $\omega$ inside an envelope $e^{\sigma t}$. $\sigma < 0$ dies away, $\sigma > 0$ grows, $\omega = 0$ does not oscillate. So each point of the plane of $s$ is a kind of behaviour.

### The natural response

Nothing drives the loop. Kirchhoff: $L\,di/dt + R i + \frac1C\int i\,dt = 0$. Try $i = I e^{st}$: a derivative gives a factor $s$, an integral $1/s$:

$$\left(sL + R + \frac{1}{sC}\right) I = 0 \tag{2}$$

For a current other than zero the bracket must vanish:

$$LC\,s^2 + RC\,s + 1 = 0 \tag{3}$$

The roots are the **natural frequencies** of the circuit. With complex roots $\sigma \pm j\omega_d$ the voltage is

$$v(t) = V_0\,e^{\sigma t}\left(\cos\omega_d t - \frac{\sigma}{\omega_d}\sin\omega_d t\right), \qquad \sigma = -\frac{R}{2L} \tag{4}$$

### How long, how many

The envelope falls by $e$ every $1/\lvert\sigma\rvert$ seconds and is below 1% after about $4.6/\lvert\sigma\rvert$. In that time there are $4.6\,f_d/\lvert\sigma\rvert$ oscillations, close to $1.5\,Q$ with $Q = \omega_0 L/R$ (chapter 3.6).

## Compute

```matlab
L = 1e-3;  C = 1e-6;  R = 2;  V0 = 1;
s = roots([L*C, R*C, 1])                      % (3)
sigma = real(s(1));  wd = abs(imag(s(1)));
t1 = log(100)/abs(sigma);                     % down to 1 per cent
Q = sqrt(L/C)/R;
printf('rings for %.2f ms, %.1f oscillations (1.5 Q = %.1f)\n', 1000*t1, t1*wd/(2*pi), 1.5*Q)
```

```text
s =

   -1000.0000 + 31606.9613i
   -1000.0000 - 31606.9613i

rings for 4.61 ms, 23.2 oscillations (1.5 Q = 23.7)
```

```matlab
t = linspace(0, 6e-3, 2001);
v = V0*exp(sigma*t).*(cos(wd*t) - sigma/wd*sin(wd*t));        % (4)
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
figure; hold on
plot(1000*t, v, 'Color', blue, 'LineWidth', 1.5)
plot(1000*t, V0*exp(sigma*t), 'Color', orange)
plot(1000*t, -V0*exp(sigma*t), 'Color', orange)
xlabel('time (ms)'); ylabel('capacitor voltage (V)'); title('A decaying oscillation and its envelope')
```

![Figure 2](lesson.m_images/cell-006-1.png)

### A map of behaviours

```matlab
figure('Position', [0 0 620 620])
u = linspace(0, 1, 300);
sigmas = [-4 0 2.5];  omegas = [0 25];
for row = 1:2
  for col = 1:3
    subplot(2, 3, (row-1)*3 + col)
    y = real(exp((sigmas(col) + 1j*omegas(row))*u));
    plot(u, y, 'Color', blue, 'LineWidth', 1.5)
    title(sprintf('s = %g + j%g', sigmas(col), omegas(row)))
  end
end
```

![Figure 3](lesson.m_images/cell-008-1.png)

## Check

**First:** (4) against simulator of chapter 2.7, through the library. **Second:** the roots satisfy (3). **Third:** count the zero crossings of the computed curve.

```matlab
assert(max(abs(L*C*s.^2 + R*C*s + 1)) < 1e-9, 'roots')
sim = circuit_tran({'C1 a 0 1u ic=1', 'R1 a b 2', 'L1 b 0 1m'}, 5e-7, 6e-3);
va = sim.v(strcmp('a', sim.nodes), :);
model = V0*exp(sigma*sim.t).*(cos(wd*sim.t) - sigma/wd*sin(wd*sim.t));
assert(max(abs(va - model)) < 1e-3, 'simulation')
w = v(t <= t1);
crossings = sum(w(1:end-1).*w(2:end) < 0);
assert(abs(crossings/2 - t1*wd/(2*pi)) <= 1, 'oscillations')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

4.6 ms, about 23 oscillations: $1.5\,Q$ with $Q = 16$.

## Limits

- **Real coils lose more at high frequency**, so $R$ is not constant.
- **A growing response** ($\sigma > 0$) needs a source of energy inside the circuit (chapter 9.4).
- Only linear circuits have exponential natural responses.

## Exercises

1. Where is $s$ for a constant voltage? For a pure 50 Hz sine?
2. A signal halves every 2 ms. What is $\sigma$?
3. Which $R$ makes our circuit stop oscillating?

### Solutions

```matlab
printf('1.  s = 0;  s = +j%.1f and -j%.1f\n', 2*pi*50, 2*pi*50)
printf('2.  %.1f per second\n', -log(2)/2e-3)
printf('3.  %.1f ohm\n', 2*sqrt(L/C))
```

```text
1.  s = 0;  s = +j314.2 and -j314.2
2.  -346.6 per second
3.  63.2 ohm
```

## Summary

- $e^{st}$ with $s = \sigma + j\omega$ covers decay, growth and oscillation.
- Natural frequencies are the roots of the circuit's polynomial.
- $\sigma$ says how fast it dies, $\omega$ how fast it swings.

**Next:** [chapter 4.2](../02-the-laplace-transform/lesson.m.md) uses $e^{st}$ to turn differential equations into algebra.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on transients; any introduction to signals and systems.
