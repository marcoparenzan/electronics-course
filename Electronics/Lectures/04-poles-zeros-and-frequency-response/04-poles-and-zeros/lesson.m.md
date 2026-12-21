# 4.4 Poles and zeros

**Question.** A sensor signal is ruined by 50 Hz from the mains. How do we remove exactly that frequency and keep the rest?

**You need:** [chapter 4.3](../03-the-transfer-function/lesson.m.md). **You get:** poles and zeros, the picture of $\lvert H(s)\rvert$ over the plane, and the frequency response as a cut through it.

## The circuit

A notch: a series $LC$ branch from the output to ground shorts its resonance frequency.

| Symbol | Meaning | Value |
|---|---|---|
| $R$ | series resistor | 1 kΩ |
| $L, C$ | series branch | 1 H, 10.13 µF |
| $r$ | resistance of the coil | 20 Ω |

```matlab
schematic({
  'acsource 0,4 0,0 @left V_{in}'
  'resistor 0,4 3,4 R'
  'resistor 3,4 3,2.6 @left r'
  'inductor 3,2.6 3,1.3 @left L'
  'capacitor 3,1.3 3,0 @left C'
  'wire 3,4 5,4'
  'wire 0,0 3,0'
  'voltage 5,3.6 5,0.4 v_{out}'
}, 'A notch filter')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### Factored form

A polynomial is the product of its roots:

$$H(s) = K\,\frac{(s - z_1)\cdots(s - z_m)}{(s - p_1)\cdots(s - p_n)} \tag{1}$$

The $z_i$ are the **zeros**, where $H = 0$. The $p_i$ are the **poles**, where $H$ is infinite: the natural frequencies of the circuit (chapter 4.1). Apart from $K$, the list of poles and zeros **is** the circuit seen from outside.

### The geometry

At $s = j\omega$, each factor $(j\omega - p)$ is an arrow from the pole to the point on the axis. So

$$\lvert H(j\omega)\rvert = \lvert K\rvert\,\frac{\prod \text{distances to the zeros}}{\prod \text{distances to the poles}} \tag{2}$$

Near a zero on the axis the gain drops to nothing; near a pole close to the axis it peaks. The angle of $H$ is the sum of the zeros' angles minus the poles'.

### Our notch

The branch has impedance $r + sL + 1/(sC)$, and the divider gives

$$H(s) = \frac{LC s^2 + rCs + 1}{LC s^2 + (R + r) C s + 1} \tag{3}$$

The zeros are near $\pm j/\sqrt{LC}$ and lie close to the axis. The poles share the same magnitude but have a much larger real part.

### Stability

A pole with positive real part means a natural response that grows. A circuit of passive parts has all poles in the left half plane.

## Compute

```matlab
R = 1e3;  r = 20;  L = 1;  C = 1/(L*(2*pi*50)^2)
num = [L*C r*C 1];
den = [L*C (R+r)*C 1];
z = roots(num)
p = roots(den)
```

```text
C = 1.0132e-05
z =

   -10.0000 + 314.0001i
   -10.0000 - 314.0001i

p =

  -911.7511
  -108.2489
```

### The surface over the plane, seen from above

Colours are $\lvert H\rvert$ in dB over the plane $s = \sigma + j\omega$; crosses are poles, dots are zeros.

```matlab
blue = [0.165 0.471 0.839];
sg = linspace(-1200, 200, 281);  wg = linspace(-600, 600, 241);
[S, W] = meshgrid(sg, wg);
s = S + 1j*W;
G = 20*log10(abs(polyval(num, s)./polyval(den, s)));
figure('Position', [0 0 620 520])
contourf(sg, wg, max(-40, min(30, G)), -40:5:30)
colorbar; hold on
plot(real(p), imag(p), 'kx', 'MarkerSize', 10)
plot(real(z), imag(z), 'ko', 'MarkerSize', 8)
plot([0 0], [-600 600], 'k', 'LineWidth', 1.5)
xlabel('real part of s'); ylabel('imaginary part of s'); title('|H(s)| in dB; the line is the frequency axis')
```

![Figure 2](lesson.m_images/cell-007-1.png)

### The cut along the axis

```matlab
f = linspace(1, 150, 1491);
H = polyval(num, 1j*2*pi*f)./polyval(den, 1j*2*pi*f);
figure
plot(f, 20*log10(abs(H)), 'Color', blue, 'LineWidth', 2)
xlabel('frequency (Hz)'); ylabel('gain (dB)'); title('The frequency response is one slice of the surface')
printf('at 50 Hz: %.1f dB;  at 10 Hz: %.2f dB\n', 20*log10(abs(polyval(num,1j*2*pi*50)/polyval(den,1j*2*pi*50))), 20*log10(abs(polyval(num,1j*2*pi*10)/polyval(den,1j*2*pi*10))))
```

```text
at 50 Hz: -34.2 dB;  at 10 Hz: -1.64 dB
```

![Figure 3](lesson.m_images/cell-009-1.png)

## Check

**First:** formula (2) by distances equals the polynomial ratio. **Second:** (3) against the circuit solver. **Third:** all poles have negative real part, and at 50 Hz the gain is $r/(R+r)$.

```matlab
w = 2*pi*[5 30 50 120];
for k = 1:4
  geo = prod(abs(1j*w(k) - z))/prod(abs(1j*w(k) - p));
  assert(abs(geo - abs(polyval(num, 1j*w(k))/polyval(den, 1j*w(k)))) < 1e-9, '(2)')
end
lib = circuit_ac({'V1 in 0 1', 'R1 in out 1k', 'R2 out a 20', 'L1 a b 1', sprintf('C1 b 0 %.12g', C)}, f);
assert(max(abs(lib.v(strcmp('out', lib.nodes), :) - H)) < 1e-10, 'library')
assert(all(real(p) < 0), 'stable')
assert(abs(abs(polyval(num, 1j*2*pi*50)/polyval(den, 1j*2*pi*50)) - r/(R+r)) < 1e-9, 'depth')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Place zeros on the frequency axis at 50 Hz. Our passive notch reaches −34 dB there, limited by the resistance of the coil, and is wide: it also weakens neighbouring frequencies.

## Limits

- **The coil of 1 H is big and poor**; active filters (chapter 11.3) do this better.
- **A narrow notch must be tuned**: the mains frequency moves slightly, and so do L and C.
- **The zeros are not exactly on the axis** because of $r$.

## Exercises

1. Poles and zeros of $H = s/(s+100)$?
2. What happens to the depth if $r$ halves?
3. A circuit has poles at $-1 \pm 10j$. Where is its frequency response largest, approximately?

### Solutions

```matlab
printf('1.  one zero at 0, one pole at -100\n')
printf('2.  depth %.1f dB instead of %.1f dB\n', 20*log10(10/1010), 20*log10(20/1020))
printf('3.  near 10 rad/s, about %.2f Hz\n', 10/(2*pi))
```

```text
1.  one zero at 0, one pole at -100
2.  depth -40.1 dB instead of -34.2 dB
3.  near 10 rad/s, about 1.59 Hz
```

## Summary

- Zeros make $H = 0$, poles make it infinite.
- $\lvert H(j\omega)\rvert$ is a ratio of distances.
- Poles of a passive circuit lie in the left half plane.

**Next:** [chapter 4.5](../05-from-poles-to-time-response/lesson.m.md) reads the time response from the poles.

**Further reading** (not consulted while writing this lesson). Any introduction to signals and systems or to filter design.
