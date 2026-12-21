# 9.3 Feedback, bandwidth and distortion

**Question.** Feedback costs gain. What else does it buy?

**You need:** [chapter 9.1](../01-negative-feedback/lesson.m.md) and [chapter 7.7](../../07-one-transistor-amplifiers/07-distortion/lesson.m.md). **You get:** wider bandwidth and less distortion, both by $1+T$.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $A_0, f_p$ | open-loop gain and pole | 1000, 1 kHz |
| $\beta$ | | 0 to 0.1 |

## Equations

With a one-pole amplifier $A(s) = A_0/(1 + s/\omega_p)$, equation (1) of chapter 9.1 gives

$$A_f(s) = \frac{A_0/(1+A_0\beta)}{1 + s/[\omega_p (1 + A_0\beta)]} \tag{1}$$

Gain divided by $1+T$, bandwidth multiplied by it: the **product stays** $A_0 f_p$.

For a curved amplifier $y = g(x)$, with feedback the output solves

$$y = g(u - \beta y) \tag{2}$$

The distortion of the amplifier is divided by about $1+T$, at the same output level. It does nothing once the amplifier saturates: there the loop gain is zero.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
A0 = 1000;  fp = 1e3;  betas = [0 0.009 0.099];
f = logspace(1, 7, 400);
figure; hold on
for k = 1:3
  H = A0./(1 + 1j*f/fp);  Hf = H./(1 + H*betas(k));
  semilogx(f, 20*log10(abs(Hf)), 'Color', blue, 'LineWidth', 2)
  bw(k) = f(find(abs(Hf) < abs(Hf(1))/sqrt(2), 1));  g0(k) = abs(Hf(1));
end
xlabel('frequency (Hz)'); ylabel('gain (dB)'); title('Less gain, more bandwidth')
printf('gain %6.0f   bandwidth %7.0f Hz   product %.2f MHz\n', [g0; bw; g0.*bw/1e6])
```

```text
gain   1000   bandwidth    1035 Hz   product 1.04 MHz
gain    100   bandwidth   10175 Hz   product 1.02 MHz
gain     10   bandwidth  103523 Hz   product 1.04 MHz
```

![Figure 1](lesson.m_images/cell-005-1.png)

### Distortion

An amplifier of gain 100 that compresses, $g(x) = \tanh(100x + 0.15) - \tanh 0.15$, driven for the same output of 0.5.

```matlab
g = @(x) tanh(100*x + 0.15) - tanh(0.15);
N = 256;  th = 2*pi*(0:N-1)/N;
% open loop: find the input for an output amplitude of 0.5
x = atanh(0.5*sin(th) + tanh(0.15)) - 0.15;  x = x/100;       % exact inverse
X = abs(fft(x));
x1 = (2*X(2)/N)*sin(th);                                      % the same input without its distortion
y1 = g(x1);
function y = closed(u, beta, g)
  for n = 1:numel(u)
    y(n) = fzero(@(v) v - g(u(n) - beta*v), [-2 2]);
  end
end
beta = 0.09;
T = 100*(1 - tanh(0.15)^2)*beta;
u = x1*(1 + T);
y2 = closed(u, beta, g);
thd = @(y) norm(abs(fft(y - mean(y)))(3:8))/abs(fft(y - mean(y)))(2);
printf('open loop THD %.2f%%;  closed loop %.3f%%;  1 + T = %.1f\n', 100*thd(y1), 100*thd(y2), 1 + T)
```

```text
open loop THD 4.29%;  closed loop 0.669%;  1 + T = 9.8
```

```matlab
function d = residue(y, th)
  X = fft(y)*2/numel(y);
  d = y - real(X(1))/2 - real(X(2)*exp(1j*th));          % what is left without mean and fundamental
end
figure; plot(th/(2*pi), residue(y1, th), 'Color', orange, 'LineWidth', 2); hold on
plot(th/(2*pi), residue(y2, th), 'Color', blue, 'LineWidth', 2)
legend('open loop', 'with feedback'); xlabel('periods'); ylabel('distortion'); title('What is left after removing the sine')
```

![Figure 2](lesson.m_images/cell-008-1.png)

## Check

The constant product from (1), and the distortion improved by about $1+T$.

```matlab
assert(max(abs(g0.*bw/(A0*fp) - 1)) < 0.05, '(1)')
ratio = thd(y1)/thd(y2)
assert(ratio > 0.6*(1+T) && ratio < 1.6*(1+T), 'distortion')
disp('all checks passed')
```

```text
ratio = 6.4187
all checks passed
```

### Answer

Bandwidth and linearity. The bandwidth grows by exactly the factor lost in gain; the distortion falls by a factor of the same order, here somewhat less than $1+T$ because the loop gain changes over the wave.

## Limits

- **Two or more poles** make the closed loop peak or oscillate (9.4).
- **Noise at the input is not reduced** by feedback.
- **Saturation and slew rate** are not cured.

## Exercises

1. Bandwidth at a closed gain of 100 with $GBW = 1$ MHz?
2. Why feed back around the output stage in particular?
3. Distortion 2% open loop, $T = 99$: closed loop?

### Solutions

```matlab
printf('1.  10 kHz\n2.  it distorts most, and feedback divides what happens inside the loop\n3.  about %.2f%%\n', 2/100)
```

```text
1.  10 kHz
2.  it distorts most, and feedback divides what happens inside the loop
3.  about 0.02%
```

## Summary

- Gain × bandwidth constant.
- Distortion divided by $1+T$ while the amplifier is linear enough.

**Next:** [chapter 9.4](../04-loop-gain-when-feedback-oscillates/lesson.m.md): the danger.

**Further reading** (not consulted while writing this lesson). Any text on feedback control or on analogue electronics.
