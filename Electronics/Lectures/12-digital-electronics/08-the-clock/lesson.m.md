# 12.8 The clock

**Question.** A chip needs a steady square wave to pace it. What must that wave guarantee, and what does a square wave do to the rest of the circuit?

**You need:** [chapter 12.4](../04-latches-and-flip-flops/lesson.m.md), [chapter 12.5](../05-counters-and-state-machines/lesson.m.md) and [chapter 3.10](../../03-complex-numbers-and-alternating-current/10-fourier/lesson.m.md). **You get:** period, frequency and duty cycle, the speed limit set by the delays between two flip-flops, and the spectrum of a square wave with real edges.

## The circuit

Two flip-flops with logic between them, paced by one clock.

| Symbol | Meaning | Value |
|---|---|---|
| $T,\ f$ | period, frequency | $f = 1/T$ |
| $D$ | duty cycle, the fraction of the period spent high | |
| $t_{cq}$ | clock to output delay of a flip-flop | 20 ns |
| $t_{logic}$ | delay of the logic between the two flip-flops | 25 ns |
| $t_{su}$ | setup time (chapter 12.4) | 15 ns |
| $t_{skew}$ | the clock reaches the two flip-flops at slightly different times | 2 ns |
| $t_w$ | shortest high or low pulse the flip-flop accepts | 12 ns |
| $t_r$ | rise and fall time of the clock | |

The delays are of the order of size of a slow CMOS family. They are chosen for this lesson and are not those of a datasheet.

```matlab
schematic({
  'terminal -1,3 @left D'
  'wire -1,3 0,3'
  'box 0,3 2,3 flip-flop A'
  'wire 2,3 4,3'
  'box 4,3 6,3 logic'
  'wire 6,3 8,3'
  'box 8,3 10,3 flip-flop B'
  'wire 10,3 11,3'
  'terminal 11,3 @right Q'
  'terminal 0,0.5 @left clock'
  'wire 0,0.5 1,0.5'
  'wire 1,0.5 9,0.5'
  'wire 1,0.5 1,2.6'
  'wire 9,0.5 9,2.6'
}, 'Data leaves A at one clock edge and must reach B before the next')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

A clock is a periodic square wave. Its three numbers are

$$f = \frac{1}{T}, \qquad D = \frac{t_{high}}{T} \tag{1}$$

**Speed limit.** Data leaves flip-flop A at one edge, crosses the logic and must be stable at B one setup time before the next edge. The period must hold the whole trip:

$$T \;\ge\; t_{cq} + t_{logic} + t_{su} + t_{skew} \tag{2}$$

**Pulse width.** A flip-flop also needs the clock to stay high, and to stay low, for at least $t_w$:

$$\min(D,\,1-D)\;T \;\ge\; t_w \tag{3}$$

**Spectrum.** A square wave of amplitude $A$ and duty cycle $D$ is the sum of its average and of harmonics of the clock frequency:

$$v(t) = AD + \sum_{k\ge 1}\frac{2A}{\pi k}\,\sin(\pi k D)\,\cos(2\pi k f t) \tag{4}$$

At $D = 1/2$ the even harmonics vanish, because $\sin(\pi k/2) = 0$ for even $k$. A real edge takes a time $t_r$. A rise and a fall of that duration multiply the $k$-th harmonic by a second sinc:

$$c_k = 2AD\;\mathrm{sinc}(kD)\;\mathrm{sinc}\!\left(\frac{k\,t_r}{T}\right), \qquad \mathrm{sinc}(x) = \frac{\sin\pi x}{\pi x} \tag{5}$$

Up to about $k \approx T/(\pi t_r)$ the harmonics fall as $1/k$; above it, as $1/k^2$. A slower edge puts less energy at high frequency, and so does less harm to the neighbours of the clock wire.

## Compute

The delays first: the limit (2), and the duty cycles that (3) allows at four clock frequencies.

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
```

```matlab
tcq = 20e-9;  tlogic = 25e-9;  tsu = 15e-9;  tskew = 2e-9;  tw = 12e-9;
Tmin = tcq + tlogic + tsu + tskew;
fmax = 1/Tmin
f = [1e6 10e6 16e6 40e6];
T = 1./f;
slack_ns = 1e9*(T - Tmin)
Dmin = tw./T;
allowed = [Dmin; 1 - Dmin]
```

```text
fmax = 1.6129e+07
slack_ns =

  938.0000   38.0000    0.5000  -37.0000

allowed =

    0.0120    0.1200    0.1920    0.4800
    0.9880    0.8800    0.8080    0.5200
```

Now the spectrum, from the samples of one period. The Fourier transform of those samples gives the harmonics directly, and (4) predicts them.

### Two duty cycles

```matlab
N = 4096;  k = 1:12;
harm = @(x) abs(fft(x))*2/numel(x);
square = @(D) double(mod((0:N-1)/N, 1) < D);
analytic = @(D) 2*abs(sin(pi*k*D))./(pi*k);
H50 = harm(square(0.5));  H25 = harm(square(0.25));
h50 = H50(k+1);  h25 = H25(k+1);
a50 = analytic(0.5);  a25 = analytic(0.25);
table = [k; h50; a50; h25; a25]'
figure('Position', [0 0 620 520])
subplot(2,1,1); stem(k, h50); ylabel('amplitude'); title('Duty cycle 50 %: only the odd harmonics')
subplot(2,1,2); stem(k, h25); ylabel('amplitude'); xlabel('harmonic number'); title('Duty cycle 25 %: the even ones appear, but not every fourth')
```

```text
table =

    1.0000    0.6366    0.6366    0.4502    0.4502
    2.0000    0.0000    0.0000    0.3183    0.3183
    3.0000    0.2122    0.2122    0.1501    0.1501
    4.0000    0.0000    0.0000    0.0000    0.0000
    5.0000    0.1273    0.1273    0.0900    0.0900
    6.0000    0.0000    0.0000    0.1061    0.1061
    7.0000    0.0909    0.0909    0.0643    0.0643
    8.0000    0.0000    0.0000    0.0000    0.0000
    9.0000    0.0707    0.0707    0.0500    0.0500
   10.0000    0.0000    0.0000    0.0637    0.0637
   11.0000    0.0579    0.0579    0.0409    0.0409
   12.0000    0.0000    0.0000    0.0000    0.0000
```

![Figure 2](lesson.m_images/cell-008-1.png)

### An edge that takes time

A clock with edges of $0.02\,T$, $0.1\,T$ and $0.2\,T$. The edge is a ramp, so the wave is a trapezoid. The odd harmonics follow (5); the amplitudes are in dB, with a floor at $-120$ dB where a harmonic vanishes.

```matlab
k = 1:2:99;  t = (0:N-1)/N;
edge = @(u, tr) min(max((u + tr/2)/tr, 0), 1);
trap = @(D, tr) edge(t - 0.25, tr) - edge(t - 0.25 - D, tr);
sinc_ = @(x) sin(pi*x)./(pi*x);
tr = [0.02 0.1 0.2];
for m = 1:3
  h = harm(trap(0.5, tr(m)));  h = h(k+1);
  c = 2*0.5*abs(sinc_(k*0.5).*sinc_(k*tr(m)));
  err(m) = max(abs(h - c));
  H(m, :) = h;
end
ideal = 2./(pi*k);
errors = err
figure
semilogx(k, 20*log10(ideal), 'Color', gray, 'LineWidth', 2); hold on
semilogx(k, 20*log10(max(H(1,:), 1e-6)), 'Color', blue, 'LineWidth', 2)
semilogx(k, 20*log10(max(H(2,:), 1e-6)), 'Color', orange, 'LineWidth', 2)
semilogx(k, 20*log10(max(H(3,:), 1e-6)), 'Color', 'k', 'LineWidth', 1.5)
xlabel('harmonic number'); ylabel('amplitude (dB)'); title('Slower edges remove the high harmonics')
legend('ideal edge', 'edge 0.02 T', 'edge 0.1 T', 'edge 0.2 T')
```

```text
errors =

   1.0e-06 *

    1.5303    0.0193    0.0841
```

![Figure 3](lesson.m_images/cell-010-1.png)

## Check

The sampled spectrum agrees with (4), the even harmonics vanish at 50 %, the trapezoid agrees with (5), and (2) and (3) fix the working range.

```matlab
assert(max(abs(h50 - a50)) < 1e-3, '(4), 50 %')
assert(max(abs(h25 - a25)) < 1e-3, '(4), 25 %')
assert(max(H50(3:2:13)) < 1e-9, 'even harmonics')
assert(max(err) < 2e-3, '(5)')
assert(all(slack_ns(1:3) > 0) && slack_ns(4) < 0, '(2)')
assert(abs(fmax - 1/62e-9) < 1, 'fmax')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

The clock has to be periodic, with high and low pulses that are long enough, and slow enough that data crosses the logic between two edges: with these delays at most 16 MHz. A square wave is a comb of odd harmonics, and the edges decide how far the comb extends.

## Limits

- **Skew** is a single number here. In a real board it depends on the wires and differs from pair to pair.
- The clock is **ideal in time**: no jitter, no drift. Chapter 12.12 gives it both.
- Delays depend on supply voltage, temperature and the individual chip; a design uses the worst case, not the typical one.
- The trapezoid has equal rise and fall; real edges are different and not straight.

## Exercises

1. At 10 MHz the duty cycle is 10 %. Does (3) hold?
2. What is the amplitude of the third harmonic relative to the fundamental at $D = 1/2$?
3. The clock has an edge of 5 ns at 10 MHz. Above which harmonic number does the spectrum fall as $1/k^2$?

### Solutions

```matlab
printf('1.  the high pulse is %.0f ns against %.0f ns needed: it is too short\n', 0.1*1e9/10e6, 1e9*tw)
printf('2.  %.3f, which is 1/3\n', h50(3)/h50(1))
printf('3.  above k = T/(pi tr) = %.1f\n', 1/10e6/(pi*5e-9))
```

```text
1.  the high pulse is 10 ns against 12 ns needed: it is too short
2.  0.333, which is 1/3
3.  above k = T/(pi tr) = 6.4
```

## Summary

- A clock is a period, a duty cycle and an edge; the delays between flip-flops set the shortest period, the setup of the flip-flop the shortest pulse.
- A square wave at 50 % has only odd harmonics, falling as $1/k$; the edge time sets where they start to fall faster.

**Next:** [chapter 12.9](../09-inside-the-555/lesson.m.md).
