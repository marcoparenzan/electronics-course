# 21.8 A receiver budget: the gain of the first stage, noise against linearity

**Question.** Chapter 21.6 says that a high gain in the first stage lowers the noise of the whole receiver; chapter 21.7 says that a strong signal makes products in every stage. How do the two combine? What is the third-order intercept of a chain, and what does a higher LNA gain do to the noise figure and to the dynamic range of the receiver?

**You need:** [chapter 21.6](../06-noise-figure-and-the-friis-formula/lesson.m.md) (noise figure and Friis) and [chapter 21.7](../07-intermodulation-compression-and-the-intercept-point/lesson.m.md) (intermodulation and the intercept point). **You get:** the cascade of the input intercept points, the noise figure and the intercept of the receiver for an LNA of 0 to 30 dB of gain, and the dynamic range of each choice.

## The circuit

The three stages of chapter 21.6, with their input intercept points (the LNA gain is varied).

| Stage | Gain (dB) | NF (dB) | IIP3 (dBm) |
|---|---|---|---|
| LNA | 0 to 30 | 1.5 | −5 |
| mixer | −7 | 8 | +10 |
| IF amplifier | 30 | 4 | 0 |

| Symbol | Meaning | Value |
|---|---|---|
| $B$ | bandwidth | 200 kHz |

The intercepts are **chosen for the lesson**.

## Equations

**Cascade of the intercept.** The input intercept of the chain, in linear power (mW), is

$$\frac{1}{\mathrm{IIP3}_{tot}} = \frac{1}{\mathrm{IIP3}_1} + \frac{G_1}{\mathrm{IIP3}_2} + \frac{G_1G_2}{\mathrm{IIP3}_3} \tag{1}$$

(the later stages are referred to the input by *dividing* by the gain before them: the opposite of the noise in equation 21.6-1, where the gain before reduces the noise of a stage and here it raises its distortion at the input).

**Dynamic range.** With the noise floor $N = -174 + 10\log B + \mathrm{NF}$ the spurious-free range is $\tfrac23(\mathrm{IIP3}_{tot} - N)$.

## Compute

```matlab
iip = [-5 10 0];  nfdb = [1.5 8 4];  g2 = -7;  g3 = 30;  B = 200e3;
disp('LNA gain (dB)   NF (dB)   IIP3 (dBm)   floor (dBm)   SFDR (dB)')
best = 0;  bg = 0;
for gl = [0 5 10 15 20 25 30]
  g = 10.^([gl g2 g3]/10);  f = 10.^(nfdb/10);  ip = 10.^(iip/10);
  ft = f(1) + (f(2)-1)/g(1) + (f(3)-1)/(g(1)*g(2));
  it = 1/(1/ip(1) + g(1)/ip(2) + g(1)*g(2)/ip(3));
  nf = 10*log10(ft);  ii = 10*log10(it);
  fl = -174 + 10*log10(B) + nf;
  sf = 2/3*(ii - fl);
  if sf > best, best = sf;  bg = gl; end
  printf('%13d   %7.2f   %10.2f   %11.1f   %9.1f\n', gl, nf, ii, fl, sf)
end
printf('best SFDR %.1f dB with an LNA gain of %d dB\n', best, bg)
gv = 0:1:30;
sfv = zeros(size(gv));
for i = 1:length(gv)
  g = 10.^([gv(i) g2 g3]/10);  f = 10.^(nfdb/10);  ip = 10.^(iip/10);
  ft = f(1) + (f(2)-1)/g(1) + (f(3)-1)/(g(1)*g(2));
  it = 1/(1/ip(1) + g(1)/ip(2) + g(1)*g(2)/ip(3));
  sfv(i) = 2/3*(10*log10(it) - (-174 + 10*log10(B) + 10*log10(ft)));
end
figure
plot(gv, sfv, 'Color', [0.165 0.471 0.839], 'LineWidth', 2)
xlabel('LNA gain (dB)'), ylabel('spurious-free dynamic range (dB)')
title('More gain lowers the noise but also the intercept: an optimum')
```

```text
LNA gain (dB)   NF (dB)   IIP3 (dBm)   floor (dBm)   SFDR (dB)
            0     11.55        -5.39        -109.4        69.4
            5      7.39        -6.14        -113.6        71.6
           10      4.32        -7.89        -116.7        72.5
           15      2.60       -11.02        -118.4        71.6
           20      1.88       -15.20        -119.1        69.3
           25      1.62       -19.91        -119.4        66.3
           30      1.54       -24.81        -119.5        63.1
best SFDR 72.5 dB with an LNA gain of 10 dB
```

![Figure 1](lesson.m_images/cell-002-1.png)

With an LNA gain of 0 dB the receiver has a noise figure of 11.55 dB and an intercept of −5.39 dBm; with 20 dB, 1.88 dB and **−15.20 dBm**; with 30 dB, 1.54 dB and −24.81 dBm. The spurious-free dynamic range is 69.4, 71.6, **72.5**, 71.6, 69.3, 66.3 and 63.1 dB for 0, 5, 10, 15, 20, 25 and 30 dB: it has a maximum at **10 dB** of LNA gain, where the noise figure is 4.32 dB, not at the gain that gives the best sensitivity.

## Check

```matlab
assert(abs(best - 72.5) < 0.05 && bg == 10, 'optimum SFDR')
assert(abs(sfv(1) - 69.4) < 0.05 && abs(sfv(31) - 63.1) < 0.05 && all(sfv <= best + 0.1), 'curve')
g = 10.^([20 g2 g3]/10);  ip = 10.^(iip/10);
assert(abs(10*log10(1/(1/ip(1) + g(1)/ip(2) + g(1)*g(2)/ip(3))) + 15.20) < 0.01, 'intercept with 20 dB')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

The gain of the first stage works in two opposite directions: it hides the noise of the later stages (equation 21.6-1) and it magnifies their distortion, since a strong signal is amplified before it reaches them (equation 1). The dynamic range, the distance between the weakest and the strongest signal the receiver can handle without spurious products, has an optimum gain (10 dB here) with a noise figure much worse than the best (4.3 against 1.5 dB). A receiver for weak signals in a quiet band takes more gain at the front; one in a crowded band, with strong neighbours, takes less gain and a better filter before the amplifier.

## Limits

- Only the third-order products of two tones are considered; blocking (a strong signal that desensitises the receiver) and reciprocal mixing (phase noise of the oscillator) are not in the budget.
- The intercepts are those of the stages as if they were independent; a stage driven near its compression changes its gain and its noise, and the cascade formula for the intercept assumes in-phase addition of the products (the pessimistic case).
- The filters between the stages (not drawn) reduce the strong signals before the later stages and change the optimum; the selectivity before the LNA is the real defence.
- The values of the stages are chosen, not those of parts, and the optimum shown applies to these numbers only.
- The noise floor is for a bandwidth of 200 kHz and the SFDR rule of 2/3 is for two tones in that band.

## Exercises

1. What is the SFDR if the mixer has IIP3 = +20 dBm instead of +10, LNA gain 10 dB?
2. What is the intercept of two stages, each with IIP3 = 0 dBm and gain 10 dB (the first), referred to the input?
3. Why does an attenuator of 6 dB before a stage raise the input intercept of that stage by 6 dB?

### Solutions

1. The intercept of the chain goes from −7.89 to −7.21 dBm and the SFDR from 72.5 to 73.0 dB (the same program with `iip(2) = 20`): the mixer is not the limit, the LNA is.
2. $1/\mathrm{IIP3} = 1 + 10/1 = 11$ mW⁻¹, so −10.4 dBm.
3. The level at the stage is 6 dB lower for the same level at the input, so the input must be 6 dB higher to reach the same distortion.
