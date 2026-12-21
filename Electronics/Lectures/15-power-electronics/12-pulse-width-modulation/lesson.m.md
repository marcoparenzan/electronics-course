# 15.12 Pulse width modulation

**Question.** How can two voltage levels make a sine wave?

**You need:** [chapter 14.2](../../14-sound-spectrum-equalisation/02-from-fourier-to-the-fft/lesson.m.md) and [chapter 15.11](../11-half-bridge-and-h-bridge/lesson.m.md). **You get:** sinusoidal PWM and its spectrum.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{dc}$ | | 400 V |
| $f_1$ | wanted frequency | 50 Hz |
| $f_c$ | carrier | 2 kHz, then 5 kHz |
| $m$ | modulation index | 0.8 |

## Equations

Compare a slow sine $m\sin 2\pi f_1t$ with a fast triangle between $-1$ and $1$. When the sine is above, the output is $+V_{dc}$, otherwise $-V_{dc}$ (**bipolar** PWM). The local average follows the sine, so the fundamental has amplitude

$$\hat v_1 = m V_{dc}, \qquad m \le 1 \tag{1}$$

The rest of the spectrum sits around the carrier and its multiples, far from $f_1$: easy to filter.

In **unipolar** PWM the two legs compare with $+$ and $-$ the sine; the output takes the values $+V_{dc}, 0, -V_{dc}$ and the first group of harmonics moves to $2f_c$.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
Vdc = 400;  f1 = 50;  m = 0.8;  N = 2^16;  t = (0:N-1)/N*0.02;
tri = @(fc) 4*abs(mod(t*fc, 1) - 0.5) - 1;
ref = m*sin(2*pi*f1*t);
bip = @(fc) Vdc*(2*(ref > tri(fc)) - 1);
uni = @(fc) Vdc*((ref > tri(fc)) - (-ref > tri(fc)));
spec = @(v) abs(fft(v))*2/numel(v);
```

```matlab
v = bip(2000);
figure('Position', [0 0 620 520])
subplot(2,1,1); plot(1e3*t, tri(2000), 'Color', gray); hold on; plot(1e3*t, ref, 'Color', blue, 'LineWidth', 2); ylabel('reference'); title('Carrier, reference and output')
subplot(2,1,2); plot(1e3*t, v, 'Color', orange); ylabel('V'); xlabel('time (ms)')
```

![Figure 1](lesson.m_images/cell-006-1.png)

### Spectra

```matlab
h = 0:250;                                   % harmonic numbers of 50 Hz
Sb = spec(bip(2000));  Su = spec(uni(2000));
figure('Position', [0 0 620 520])
subplot(2,1,1); stem(h*f1, Sb(h+1), 'Color', orange); ylabel('bipolar (V)'); title('Amplitude of each harmonic')
subplot(2,1,2); stem(h*f1, Su(h+1), 'Color', blue); ylabel('unipolar (V)'); xlabel('frequency (Hz)')
fundamental = [Sb(2) Su(2)]
low = [max(Sb(3:20)) max(Su(3:20))]
[~, kb] = max(Sb(20:60));  [~, ku] = max(Su(20:120));
firstGroup = [(kb + 18)*f1, (ku + 18)*f1]
```

```text
fundamental =

  320.0245  320.0245

low =

    0.1208    0.0794

firstGroup =

   2000   4050
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

The fundamental is $mV_{dc}$, the low harmonics are almost absent, and unipolar PWM moves the first group to twice the carrier.

```matlab
assert(max(abs(fundamental - m*Vdc)) < 2, '(1)')
assert(max(low) < 0.02*Vdc, 'clean at low frequency')
assert(firstGroup(1) == 2000 && abs(firstGroup(2) - 4000) <= 150, 'first group')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

The sine is in the average. Switching puts the error at high frequency, where a small filter removes it.

## Limits

- **Overmodulation** ($m > 1$) raises the fundamental but brings back low harmonics.
- Dead time (chapter 15.11) adds distortion not shown here.

## Exercises

1. Peak fundamental with $m = 0.5$?
2. Largest rms of the fundamental from 400 V dc?
3. Why choose $f_c$ a multiple of $f_1$?

### Solutions

```matlab
printf('1.  %d V\n', 0.5*Vdc)
printf('2.  %.0f V\n', Vdc/sqrt(2))
printf('3.  otherwise subharmonics appear\n')
```

```text
1.  200 V
2.  283 V
3.  otherwise subharmonics appear
```

## Summary

- PWM: the information is in the pulse widths.

**Next:** [chapter 15.13](../13-the-single-phase-inverter/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
