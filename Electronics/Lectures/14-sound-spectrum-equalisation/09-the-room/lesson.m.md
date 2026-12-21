# 14.9 The room

**Question.** Can we measure what a room does to a sound, and undo it?

**You need:** [chapter 14.2](../02-from-fourier-to-the-fft/lesson.m.md) and [chapter 14.8](../08-the-equaliser/lesson.m.md). **You get:** impulse response from a sweep, reverberation time, convolution and the limits of correction.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $f_s$ | | 8000 Hz |
| $RT_{60}$ | reverberation time of the model room | 0.4 s |
| sweep | exponential, 50 to 3800 Hz | 1 s |

## Equations

A linear room is described by its **impulse response** $h$: the output is $y = x * h$, and in frequency $Y = XH$. Playing a sweep $x$ that covers the band and recording $y$,

$$h = \mathcal F^{-1}\!\left\{\frac{Y X^*}{|X|^2 + \epsilon}\right\} \tag{1}$$

The **reverberation time** $RT_{60}$ is the time for the level to fall 60 dB; a decaying tail $e^{-t/\tau}$ in pressure has $RT_{60} = 3\ln(10)\,\tau$. It is read on Schroeder's backward integral $E(t) = \int_t^\infty h^2$.

The model room here is invented: a direct sound, two echoes and a random tail.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
fs = 8000;  RT = 0.4;  tau = RT/(3*log(10));
randn('seed', 3);  t = (0:fs/2-1)/fs;
h = 0.08*randn(size(t)).*exp(-t/tau);  h(1:40) = 0;
h(1) = 1;  h(97) = h(97) + 0.6;  h(241) = h(241) - 0.4;
T = 1;  ts = (0:T*fs-1)/fs;  f1 = 50;  f2 = 3800;  k = log(f2/f1);
x = sin(2*pi*f1*T/k*(exp(ts*k/T) - 1));
y = conv(x, h);
```

```matlab
N = 2^14;
X = fft([x zeros(1, N - numel(x))]);  Y = fft([y zeros(1, N - numel(y))]);
he = real(ifft(Y.*conj(X)./(abs(X).^2 + 1e-3)));
he = he(1:numel(h));
figure('Position', [0 0 620 520])
subplot(2,1,1); plot(1e3*t, h, 'Color', gray); ylabel('true'); title('Impulse response, true and measured')
subplot(2,1,2); plot(1e3*t, he, 'Color', blue); ylabel('from the sweep'); xlabel('time (ms)')
match = sum(h.*he)/sqrt(sum(h.^2)*sum(he.^2))
```

```text
match = 1.0000
```

![Figure 1](lesson.m_images/cell-006-1.png)

### Reverberation time

```matlab
E = fliplr(cumsum(fliplr(h(400:end).^2)));  L = 10*log10(E/E(1));  tl = (0:numel(L)-1)/fs;
i = find(L < -5, 1);  j = find(L < -25, 1);
RT60 = 60*(tl(j) - tl(i))/(L(i) - L(j))
figure; plot(tl, L, 'Color', blue, 'LineWidth', 2); xlabel('time (s)'); ylabel('dB'); title('Energy decay'); ylim([-50 0])
```

```text
RT60 = 0.4036
```

![Figure 2](lesson.m_images/cell-008-1.png)

### Listen

Three short notes, dry and then in the room.

```matlab
n = (0:fs/8-1)/fs;  env = exp(-n/0.02);  gap = zeros(1, fs/4);
dry = [sin(2*pi*440*n).*env gap sin(2*pi*554*n).*env gap sin(2*pi*659*n).*env gap];
wet = conv(dry, h);
soundsc(dry, fs)
soundsc(wet, fs)
```

[Listen (WAV)](lesson.m_images/cell-010-1.wav)

[Listen (WAV)](lesson.m_images/cell-010-2.wav)

### Trying to undo it

```matlab
H = fft([h zeros(1, N - numel(h))]);
range_dB = 20*log10(max(abs(H))/min(abs(H)))
```

```text
range_dB = 45.7636
```

## Check

The sweep recovers the response; the reverberation time is the one built into the model.

```matlab
assert(match > 0.95, '(1)')
assert(abs(RT60/RT - 1) < 0.2, 'RT60')
assert(range_dB > 20, 'deep holes')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Measure: yes, within the band of the sweep. Undo: only in part. The response has deep notches, and inverting them would need enormous gain that is right at one spot in the room only.

## Limits

- **Correction is local**: moving the head changes the response.
- Equalise broad features below a few hundred hertz; treat the rest with absorbers.

## Exercises

1. $\tau$ for $RT_{60} = 0.4$ s?
2. Delay of an echo from a wall 2 m farther?
3. Why a sweep and not a click?

### Solutions

```matlab
printf('1.  %.1f ms\n', 1e3*tau)
printf('2.  %.1f ms\n', 1e3*2/343)
printf('3.  the sweep puts much more energy into the room: better signal to noise\n')
```

```text
1.  57.9 ms
2.  5.8 ms
3.  the sweep puts much more energy into the room: better signal to noise
```

## Summary

- $y = x * h$; measure $h$, understand before correcting.

**Next:** part 15, power electronics.

**Further reading** (not consulted while writing this lesson). J. O. Smith III, *Mathematics of the Discrete Fourier Transform* and *Introduction to Digital Filters*, W3K Publishing, 2007.
