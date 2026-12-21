# 3.10 Fourier: every periodic signal is a sum of sines

**Question.** A square wave of 1 kHz goes through a RC low-pass with corner at 2 kHz. What comes out?

**You need:** [chapter 3.4](../04-ac-analysis/lesson.m.md), [chapter 3.2](../02-eulers-formula-and-phasors/lesson.m.md) and [chapter 2.7](../../02-circuits-with-memory/07-companion-models/lesson.m.md). **You get:** the Fourier series, the line spectrum, and a second way to solve a circuit driven by any periodic source.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $T$ | period | 1 ms |
| $f_1 = 1/T$ | fundamental frequency | 1 kHz |
| $b_n$ | amplitude of the $n$-th harmonic | |
| $R, C$ | the filter | 1 kΩ, 80 nF |

```matlab
schematic({
  'vsource 0,3 0,0 @left square'
  'resistor 0,3 3,3 R'
  'capacitor 3,3 3,0 C'
  'wire 3,0 0,0'
  'voltage 4.5,2.6 4.5,0.4 v_{out}'
}, 'A square wave into a low-pass')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### The series

A periodic signal of period $T$ with angular frequency $\omega_1 = 2\pi/T$ can be written as

$$x(t) = a_0 + \sum_{n=1}^{\infty} \big[a_n\cos n\omega_1 t + b_n \sin n\omega_1 t\big] \tag{1}$$

### Finding the coefficients

Over a whole period, sines and cosines of different $n$ are **orthogonal**: the average of their product is zero. Multiply (1) by $\sin m\omega_1 t$ and average; only one term survives:

$$a_n = \frac{2}{T}\int_0^T x\cos n\omega_1 t\,dt, \qquad b_n = \frac2T\int_0^T x\sin n\omega_1 t\,dt \tag{2}$$

### The square wave

Value $+1$ for half a period, $-1$ for the other. The integrals give $a_n = 0$ and

$$b_n = \frac{4}{\pi n}\ \text{ for odd } n, \qquad 0 \text{ for even } n \tag{3}$$

### Through the circuit

Linearity (chapter 1.6): filter each harmonic separately, with $H(j n\omega_1) = 1/(1 + j n\omega_1 RC)$, then add them.

$$y(t) = \sum_n b_n\,\lvert H_n\rvert\,\sin(n\omega_1 t + \arg H_n) \tag{4}$$

## Compute

### Building a square wave

```matlab
T = 1e-3;  w1 = 2*pi/T;
t = linspace(0, 2*T, 2001);
function y = square_sum(t, w1, N)
  y = zeros(size(t));
  for n = 1:2:N
    y = y + 4/(pi*n)*sin(n*w1*t);                        % (3)
  end
end

blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
square = sign(sin(w1*t));
figure('Position', [0 0 620 620])
subplot(2,1,1); hold on
plot(1000*t, square, 'k:')
plot(1000*t, square_sum(t, w1, 1), 'Color', orange, 'LineWidth', 1.5)
plot(1000*t, square_sum(t, w1, 5), 'Color', blue, 'LineWidth', 1.5)
plot(1000*t, square_sum(t, w1, 49), 'k', 'LineWidth', 1)
legend('square', 'up to n=1', 'n=5', 'n=49'); ylim([-1.5 1.9]); title('Adding odd harmonics')
subplot(2,1,2)
n = 1:15;  b = mod(n, 2).*4./(pi*n);
stem(n, b)
xlabel('harmonic number'); ylabel('amplitude'); title('Line spectrum')
```

![Figure 2](lesson.m_images/cell-005-1.png)

The bumps next to the jumps do not disappear with more terms: they get narrower. This is Gibbs' phenomenon, about 9% of the jump.

### Through the filter

```matlab
R = 1e3;  C = 80e-9;  N = 199;
y = zeros(size(t));
for n = 1:2:N
  H = 1/(1 + 1j*n*w1*R*C);
  y = y + 4/(pi*n)*abs(H)*sin(n*w1*t + angle(H));        % (4)
end
```

## Check

**First:** the coefficients (2) computed numerically against (3). **Second:** the filtered signal against simulator v2, which knows nothing of Fourier. The simulation is taken after the transient has died. **Third:** Parseval: the mean square of the wave equals the sum of $b_n^2/2$.

```matlab
tk = linspace(0, T, 200001);
for n = 1:5
  bn = 2/T*trapz(tk, sign(sin(w1*tk)).*sin(n*w1*tk));
  assert(abs(bn - mod(n,2)*4/(pi*n)) < 1e-4, 'coefficients')
end

sim = circuit_tran({'V1 a 0 pulse(-1,1,0,0.5m,1m)', 'R1 a b 1k', 'C1 b 0 80n'}, 1e-6, 10e-3);
out = sim.v(strcmp('b', sim.nodes), :);
last = sim.t >= 8e-3;
expect = interp1(t, y, mod(sim.t(last), T));
middle = abs(mod(sim.t(last), T/2) - T/4) < 0.15e-3;
err = max(abs(out(last)(middle) - expect(middle)))
assert(err < 0.02, 'simulation')

n = 1:2:100001;
assert(abs(sum((4./(pi*n)).^2/2) - 1) < 1e-5, 'Parseval')
disp('all checks passed')
```

```text
err = 0.0035
all checks passed
```

```matlab
figure; hold on
plot(1000*t, sign(sin(w1*t)), 'k:')
plot(1000*t, y, 'Color', blue, 'LineWidth', 2)
plot(1000*sim.t(sim.t <= 2e-3), sim.v(strcmp('b', sim.nodes), sim.t <= 2e-3), 'Color', orange)
legend('input', 'Fourier, steady state', 'simulation from rest')
xlabel('time (ms)'); ylabel('voltage (V)'); title('The same output, two ways')
```

![Figure 3](lesson.m_images/cell-010-1.png)

The two curves differ only at the start: the simulation begins with an empty capacitor, the series describes the steady state.

### Answer

A rounded square wave: each edge becomes an exponential with time constant 80 µs, short against the half period of 500 µs. The third harmonic is reduced to 55% and shifted, the higher ones more.

## Limits

- **Only periodic signals.** Others need the Fourier transform (chapter 4.2 and 14.2).
- **Only linear circuits** allow the harmonics to be treated one by one.
- **Real edges are not instantaneous**, so real high harmonics are smaller.
- **Truncating the series leaves Gibbs' bumps.**

## Exercises

1. The average of a signal that is 5 V for 30% of the period and 0 V otherwise?
2. What fraction of the power of the square wave is in the fundamental?
3. What is $\lvert H\rvert$ at the fifth harmonic in our filter?

### Solutions

```matlab
printf('1.  %.2f V\n', 0.3*5)
printf('2.  %.1f%%\n', 100*(4/pi)^2/2)
printf('3.  %.3f\n', abs(1/(1 + 1j*5*2*pi*1000*1e3*80e-9)))
```

```text
1.  1.50 V
2.  81.1%
3.  0.370
```

## Summary

- A periodic signal is a sum of sines at multiples of $f_1$.
- Coefficients come from averages of products.
- In a linear circuit each harmonic goes its own way.

**End of part 3.** Part 4 asks the same circuit about every complex frequency, and finds its poles and zeros.

**Further reading** (not consulted while writing this lesson). Standard Fourier analysis; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2.
