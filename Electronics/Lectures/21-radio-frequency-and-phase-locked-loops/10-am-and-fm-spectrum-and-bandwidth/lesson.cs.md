# 21.10 AM and FM: spectrum and bandwidth

**Question.** A radio station puts a voice on a carrier either by changing its amplitude (AM) or its frequency (FM). How much of an AM transmitter's power carries the voice, how wide is each kind of signal, and why does an FM broadcast station need 200 kHz of spectrum for 15 kHz of audio?

**You need:** [lesson 21.4](../04-mixers-and-the-image-frequency/lesson.m.md) (mixers) and [lesson 3.10](../../03-complex-numbers-and-alternating-current/10-fourier/lesson.m.md) (Fourier). **You get:** the power in the sidebands of AM against the modulation index, the amplitudes of the FM sidebands from Bessel functions, Carson's bandwidth against the bandwidth that holds 99 % of the power, and the carrier null used to calibrate a deviation.

## The circuit

A carrier at $f_c$ is modulated by a tone at $f_m$. In AM its amplitude follows $1 + m\cos(2\pi f_m t)$; in FM its frequency swings by $\pm\Delta f$ around $f_c$.

| Symbol | Meaning | Value |
|---|---|---|
| AM | modulation index | 0.3, 0.7, 1 |
| AM | audio band | 5 kHz |
| FM broadcast | deviation, top audio frequency | 75 kHz, 15 kHz |
| FM narrow-band | deviation, top audio frequency | 2.5 kHz, 3 kHz |

The values are **chosen for the lesson**, in the range of broadcast and two-way radio.

## Equations

**AM.** $\left[1 + m\cos\omega_m t\right]\cos\omega_c t = \cos\omega_c t + \tfrac m2\cos(\omega_c+\omega_m)t + \tfrac m2\cos(\omega_c-\omega_m)t$: a carrier and two sidebands of amplitude $m/2$. The sidebands carry

$$\frac{P_{sb}}{P_{tot}} = \frac{m^2/2}{1 + m^2/2} \tag{1}$$

and the bandwidth is $2 f_m$.

**FM.** With the modulation index $\beta = \Delta f/f_m$, $\cos(\omega_c t + \beta\sin\omega_m t) = \sum_n J_n(\beta)\cos(\omega_c + n\omega_m)t$: lines at every multiple of $f_m$, with amplitudes given by the Bessel functions

$$J_n(\beta) = \sum_{k=0}^{\infty} \frac{(-1)^k}{k!\,(k+n)!}\left(\frac{\beta}{2}\right)^{2k+n} \tag{2}$$

The total power does not change with modulation, $\sum J_n^2 = 1$. Most of it lies within Carson's rule:

$$B_C = 2(\Delta f + f_m) \tag{3}$$

The carrier vanishes where $J_0(\beta) = 0$, first at $\beta$ = 2.405.

## Compute

```ndsharp
double Besj(int n, double x)
{
    double t = Math.Pow(x/2, n); for (int i = 2; i <= n; i++) t /= i;
    double j = t;
    for (int k = 1; k <= 60; k++) { t = -t*(x/2)*(x/2)/(k*(k + n)); j += t; }
    return j;
}
Console.WriteLine("AM index  sideband power (%)  bandwidth (kHz)");
foreach (var m in new[] { 0.3, 0.7, 1 }) Console.WriteLine($"{m,-8:0.0}  {100*(m*m/2)/(1 + m*m/2),-18:0.0}  {2*5}");
foreach (var (df, fm) in new[] { (75e3, 15e3), (2.5e3, 3e3) })
{
    var b = df/fm;
    var J = Enumerable.Range(0, 21).Select(n => Besj(n, b)).ToArray();
    var p = J[0]*J[0]; int nn = 0;
    while (p < 0.99) { nn++; p += 2*J[nn]*J[nn]; }
    Console.WriteLine($"FM: deviation {df/1e3:0.0} kHz, audio {fm/1e3:0} kHz, index {b:0.00}: Carson {2*(df + fm)/1e3:0} kHz, 99% power in {2*nn*fm/1e3:0} kHz ({nn} pairs); sum of J^2 = {J[0]*J[0] + 2*J.Skip(1).Sum(x => x*x):0.000000}");
}
Console.WriteLine($"broadcast FM, index 5: J0 = {Besj(0, 5):0.000}, J1 = {Besj(1, 5):0.000}, J2 = {Besj(2, 5):0.000}, J3 = {Besj(3, 5):0.000}, J4 = {Besj(4, 5):0.000}, J5 = {Besj(5, 5):0.000}");
double lo = 2, hi = 3, x0 = 0;
for (int it = 0; it < 60; it++) { x0 = (lo + hi)/2; if (Besj(0, x0) > 0) lo = x0; else hi = x0; }
Console.WriteLine($"first carrier null at index {x0:0.0000}: with a 1 kHz tone the deviation is {x0:0.000} kHz");
var bv = Linspace(0, 10, 300);
NewFigure();
Plot(bv, bv.Map(b => Besj(0, b)), "#2a78d6", 2, label: "J0");
Plot(bv, bv.Map(b => Besj(1, b)), "#eb6834", 2, label: "J1");
Plot(bv, bv.Map(b => Besj(2, b)), "#8c8c8c", 2, label: "J2");
XLabel("modulation index"); YLabel("amplitude");
Title("FM line amplitudes: carrier J0 (blue), first J1 (orange), second J2 (gray)");
ShowFigure();
```

```text
AM index  sideband power (%)  bandwidth (kHz)
0.3       4.3                 10
0.7       19.7                10
1.0       33.3                10
FM: deviation 75.0 kHz, audio 15 kHz, index 5.00: Carson 180 kHz, 99% power in 180 kHz (6 pairs); sum of J^2 = 1.000000
FM: deviation 2.5 kHz, audio 3 kHz, index 0.83: Carson 11 kHz, 99% power in 12 kHz (2 pairs); sum of J^2 = 1.000000
broadcast FM, index 5: J0 = -0.178, J1 = -0.328, J2 = 0.047, J3 = 0.365, J4 = 0.391, J5 = 0.261
first carrier null at index 2.4048: with a 1 kHz tone the deviation is 2.405 kHz
```

![Figure 1](lesson.cs_images/cell-002-1.png)

In AM the two sidebands carry only **4.3 %** of the power at $m$ = 0.3, 19.7 % at 0.7 and **33.3 %** even at full modulation: two thirds of an AM transmitter's power goes into the carrier, which carries no information. The bandwidth is twice the audio, 10 kHz for 5 kHz. Broadcast FM with 75 kHz of deviation and 15 kHz of audio has an index of 5; Carson's rule gives **180 kHz**, and six pairs of sidebands, also 180 kHz, hold 99 % of the power. At index 5 the carrier amplitude is only −0.178 and the strongest lines are the third and fourth pairs (0.365 and 0.391). The sum of the squared amplitudes is 1.000000: FM does not change the power, it only spreads it. A narrow-band two-way radio (2.5 kHz deviation, 3 kHz audio) needs 11 kHz by Carson, 12 kHz for 99 %. The carrier vanishes at an index of **2.4048**.

## Check

```ndsharp
Check(Abs(0.5/1.5 - 1.0/3) < 1e-12, "AM sideband power at m = 1");
Check(Abs(Besj(0, 2.4048)) < 1e-4 && Abs(Besj(1, 5) + 0.3276) < 1e-4, "Bessel values");
Check(Abs(Besj(0, 5)*Besj(0, 5) + 2*Enumerable.Range(1, 25).Sum(n => Besj(n, 5)*Besj(n, 5)) - 1) < 1e-9, "FM keeps the power");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

AM is simple to make and to receive, a diode is enough, but wasteful: the carrier takes at least two thirds of the power and the noise on the amplitude goes straight into the audio. FM keeps the amplitude constant, so a limiter in the receiver removes amplitude noise, and the transmitter can run its power stage in saturation. The price is bandwidth: the frequency swing creates sidebands at every multiple of the audio frequency, with amplitudes given by Bessel functions, and with a large index they spread over about $2(\Delta f + f_m)$. Broadcast FM spends 180 kHz on 15 kHz of audio and in exchange gets a much better signal-to-noise ratio once the signal is above the threshold. Narrow-band FM, with an index near 1, takes little more space than AM and is the choice of two-way radios. The zeros of $J_0$ are used in the laboratory: modulate with a known tone and raise the deviation until the carrier disappears on a spectrum analyser; the deviation is then 2.405 times the tone.

## Limits

- The modulation is a single tone; speech and music have many frequencies, and FM with several tones is not the sum of their spectra.
- Real FM broadcasts add a stereo pilot and subcarriers, which widen the occupied band.
- The 99 % bandwidth is one of several definitions; regulators use their own masks.
- The noise advantage of FM appears only above a threshold of about 10 dB of carrier-to-noise; below it FM is worse than AM.
- Single-sideband and digital modulations, which are more efficient than both, are not treated.

## Exercises

1. What fraction of the power is in the sidebands of AM at $m$ = 0.5?
2. What is Carson's bandwidth for a deviation of 5 kHz and audio up to 3 kHz?
3. With 75 kHz of deviation, which tone frequency makes the carrier disappear?

### Solutions

1. $0.125/1.125 = 11.1$ %.
2. $2(5 + 3) = 16$ kHz.
3. $f_m = 75/2.405 = 31.2$ kHz.
