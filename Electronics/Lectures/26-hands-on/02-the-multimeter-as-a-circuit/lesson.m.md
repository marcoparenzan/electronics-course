# 26.2 The multimeter as a circuit

**Question.** A meter is not an ideal voltmeter: it has an input resistance, and as an ammeter it adds a resistance of its own. How much does it change what it measures? What do "3½ digits" and "±(0.5 % + 2 digits)" mean for a small reading, why does a resistance of one ohm read wrong with two wires, and why does a meter that only averages read a square wave or a pulse train wrong?

**You need:** [chapter 1.2](../../01-circuits-constant-in-time/02-resistance-and-real-resistors/lesson.m.md) (the divider) and [chapter 3.5](../../03-complex-numbers-and-alternating-current/05-power-in-ac/lesson.m.md) (the RMS value). **You get:** the loading error of a voltmeter and the burden of an ammeter, the resolution and the accuracy of a digital meter on its ranges, the error of a two-wire ohm measurement, the response of an averaging and of a true-RMS meter to different waveforms, and the rejection of the mains by an integrating converter.

## The circuit

A divider of two resistors, measured by a meter that is a resistance in parallel with the lower one.

| Symbol | Meaning | Value |
|---|---|---|
| $R_{in}$ | input resistance of the voltage ranges | 10 MΩ (or 1 GΩ on the best range) |
| $R_{sh}$ | shunt of the current ranges | 1 Ω (200 mA), 10 Ω (20 mA) |
| range, digits | 3½ digits: counts up to 1999 | 2 V and 200 mV |
| accuracy | ± (% of reading + digits) | ±(0.5 % + 2 digits) |
| $R_{lead}$ | resistance of one test lead | 0.3 Ω |
| $T$ | integration time of the converter | 100 ms |

The values are those of a common handheld meter, **chosen for the lesson**.

```matlab
schematic({
  'vsource 0,3 0,8 10 V'
  'wire 0,8 4,8'
  'resistor 4,8 4,5 R1 1 Mohm'
  'resistor 4,5 4,3 R2 1 Mohm'
  'wire 0,3 4,3'
  'ground 0,3'
}, 'The divider that the meter measures across R2')
```

![Figure 1](lesson.m_images/cell-001-1.svg)

## Equations

**Loading.** The meter is in parallel with the resistor it measures, so the reading is

$$V_m = V_s\,\frac{R_2\parallel R_{in}}{R_1 + R_2\parallel R_{in}} \tag{1}$$

and the error is small only for a source resistance far below $R_{in}$. As an ammeter the meter is in series and adds $R_{sh}$: $I_m = V/(R + R_{sh})$.

**Accuracy.** The error is $\pm(p\,\%\ \text{of reading} + d\ \text{digits})$, a digit being the value of the last place of the range: for a small reading on a large range the digits are the larger part.

**Waveforms.** An averaging meter measures the mean of $|v|$ and multiplies by $\pi/(2\sqrt2) = 1.1107$ (right for a sine only); a true-RMS meter measures $\sqrt{\overline{v^2}}$. The **crest factor** is the peak over the RMS; a meter is specified up to a crest factor of three or so.

**Integrating converter.** Integrating a signal over $T$ attenuates a disturbance of frequency $f$ by $|\mathrm{sinc}(\pi fT)| = |\sin(\pi fT)/(\pi fT)|$: zero at the multiples of $1/T$, so a time of five periods of the mains cancels it.

## Compute

The loading of the voltmeter, the burden of the ammeter, the accuracy on a range, the ohms with two and four wires, the waveforms and the rejection of the mains.

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
par = @(a, b) a*b/(a + b);
for R = [1e5 1e6 1e7]
  for Rin = [10e6 1e9]
    Vm = 10*par(R, Rin)/(R + par(R, Rin));
    printf('divider of two %.1f Mohm, meter %4.0f Mohm: reads %.4f V instead of 5 (error %.2f %%)\n', R*1e-6, Rin*1e-6, Vm, 100*(Vm/5 - 1))
  end
end
for Rsh = [1 10]
  Im = 3.3/(330 + Rsh);
  printf('ammeter with %2d ohm in a loop of 3.3 V and 330 ohm: reads %.3f mA instead of 10 (error %.2f %%), burden %.1f mV\n', Rsh, Im*1e3, 100*(Im/0.01 - 1), Im*Rsh*1e3)
end
for rd = [1.5 0.1]
  for rng = [2 0.2]
    if rd < rng
      dg = rng/2000;  err = 0.005*rd + 2*dg;
      printf('reading %.1f V on the %.1f V range: resolution %.4f V, accuracy +-%.4f V = +-%.2f %%\n', rd, rng, dg, err, 100*err/rd)
    end
  end
end
Rl = 0.3;
for Rx = [1 10 100]
  printf('resistor of %3d ohm, two wires: reads %.2f ohm (error %.1f %%); four wires: %.2f ohm\n', Rx, Rx + 2*Rl, 100*2*Rl/Rx, Rx)
end
n = 20000;  tt = (0:n-1)/n;
wv = {sin(2*pi*tt), sign(sin(2*pi*tt)), 4*abs(tt - 0.5) - 1, 5*(tt < 0.1)};
wn = {'sine', 'square', 'triangle', 'pulses 10 %'};
for k = 1:4
  w = wv{k};  rms = sqrt(mean(w.^2));  av = 1.1107*mean(abs(w));
  printf('%-12s true RMS %.4f, averaging meter %.4f (error %+.1f %%), crest factor %.2f\n', wn{k}, rms, av, 100*(av/rms - 1), max(abs(w))/rms)
end
T = 0.1;
for f = [50 49 45 25]
  a = max(abs(sin(pi*f*T)/(pi*f*T)), 1e-12);
  printf('mains at %3d Hz through a time of %.1f s: attenuation %.4f (%.1f dB)\n', f, T, a, 20*log10(a))
end
Rs = logspace(3, 8, 60);
figure
semilogx(Rs, 100*(par(Rs, 10e6)./Rs - 1), 'Color', orange, 'LineWidth', 2); hold on
semilogx(Rs, 100*(par(Rs, 1e9)./Rs - 1), 'Color', blue, 'LineWidth', 2)
xlabel('resistance measured across (ohm)'); ylabel('error of a lone resistor (%)'); title('Loading of the meter on a resistor'); legend('10 Mohm', '1 Gohm')
ff = 40:0.2:60;
figure
semilogy(ff, abs(sin(pi*ff*T)./(pi*ff*T)) + 1e-6, 'Color', blue, 'LineWidth', 2)
xlabel('frequency of the disturbance (Hz)'); ylabel('attenuation'); title('Integration over 100 ms: the mains is cancelled at 50 Hz')
```

```text
divider of two 0.1 Mohm, meter   10 Mohm: reads 4.9751 V instead of 5 (error -0.50 %)
divider of two 0.1 Mohm, meter 1000 Mohm: reads 4.9998 V instead of 5 (error -0.00 %)
divider of two 1.0 Mohm, meter   10 Mohm: reads 4.7619 V instead of 5 (error -4.76 %)
divider of two 1.0 Mohm, meter 1000 Mohm: reads 4.9975 V instead of 5 (error -0.05 %)
divider of two 10.0 Mohm, meter   10 Mohm: reads 3.3333 V instead of 5 (error -33.33 %)
divider of two 10.0 Mohm, meter 1000 Mohm: reads 4.9751 V instead of 5 (error -0.50 %)
ammeter with  1 ohm in a loop of 3.3 V and 330 ohm: reads 9.970 mA instead of 10 (error -0.30 %), burden 10.0 mV
ammeter with 10 ohm in a loop of 3.3 V and 330 ohm: reads 9.706 mA instead of 10 (error -2.94 %), burden 97.1 mV
reading 1.5 V on the 2.0 V range: resolution 0.0010 V, accuracy +-0.0095 V = +-0.63 %
reading 0.1 V on the 2.0 V range: resolution 0.0010 V, accuracy +-0.0025 V = +-2.50 %
reading 0.1 V on the 0.2 V range: resolution 0.0001 V, accuracy +-0.0007 V = +-0.70 %
resistor of   1 ohm, two wires: reads 1.60 ohm (error 60.0 %); four wires: 1.00 ohm
resistor of  10 ohm, two wires: reads 10.60 ohm (error 6.0 %); four wires: 10.00 ohm
resistor of 100 ohm, two wires: reads 100.60 ohm (error 0.6 %); four wires: 100.00 ohm
sine         true RMS 0.7071, averaging meter 0.7071 (error -0.0 %), crest factor 1.41
square       true RMS 1.0000, averaging meter 1.1106 (error +11.1 %), crest factor 1.00
triangle     true RMS 0.5774, averaging meter 0.5554 (error -3.8 %), crest factor 1.73
pulses 10 %  true RMS 1.5811, averaging meter 0.5554 (error -64.9 %), crest factor 3.16
mains at  50 Hz through a time of 0.1 s: attenuation 0.0000 (-240.0 dB)
mains at  49 Hz through a time of 0.1 s: attenuation 0.0201 (-33.9 dB)
mains at  45 Hz through a time of 0.1 s: attenuation 0.0707 (-23.0 dB)
mains at  25 Hz through a time of 0.1 s: attenuation 0.1273 (-17.9 dB)
```

![Figure 2](lesson.m_images/cell-004-1.png)

![Figure 3](lesson.m_images/cell-004-2.png)

A divider of two 1 MΩ resistors from 10 V should read 5 V; a meter of 10 MΩ reads **4.762 V (−4.76 %)**, one of 1 GΩ 4.9975 V (−0.05 %); with two 10 MΩ the 10 MΩ meter gives 3.333 V, **−33 %**. An ammeter with 10 Ω of shunt in a loop of 3.3 V and 330 Ω reads 9.706 mA instead of 10 (−2.94 %) and takes 97 mV; with 1 Ω the error is −0.30 %. On the 2 V range a reading of 1.5 V has ±9.5 mV (0.63 %) and one of 0.1 V ±2.5 mV (**2.5 %**); the 0.2 V range gives ±0.7 mV for the same 0.1 V (0.70 %). A resistor of 1 Ω measured with two wires of 0.3 Ω reads 1.60 Ω (**60 %**), 10 Ω reads 10.60 (6 %), 100 Ω 100.60 (0.6 %). The averaging meter reads the sine right, the square wave **11.1 % high**, the triangle 3.8 % low and a train of pulses with 10 % duty **64.9 % low** (the crest factor of this one is 3.16, beyond what a handheld meter accepts). A time of 100 ms cancels the mains at 50 Hz; at 49 Hz the attenuation is 0.020 (−33.9 dB), at 45 Hz 0.071 (−23.0 dB).

## Check

```matlab
assert(abs(10*par(1e6, 10e6)/(1e6 + par(1e6, 10e6)) - 4.7619) < 1e-4 && abs(100*(10*par(1e7, 10e6)/(1e7 + par(1e7, 10e6))/5 - 1) + 33.33) < 0.01, 'loading')
assert(abs(3.3/340*1e3 - 9.706) < 0.001 && abs(100*(3.3/340/0.01 - 1) + 2.94) < 0.01, 'burden')
assert(abs(0.005*1.5 + 2*2/2000 - 0.0095) < 1e-12 && abs(100*(0.005*0.1 + 2*0.2/2000)/0.1 - 0.70) < 1e-9, 'accuracy and range')
assert(abs(100*2*Rl/1 - 60) < 1e-9, 'two-wire ohms')
w = wv{2};  assert(abs(1.1107*mean(abs(w))/sqrt(mean(w.^2)) - 1.1107) < 1e-3, 'square wave')
w = wv{4};  assert(abs(sqrt(mean(w.^2)) - 5*sqrt(0.1)) < 1e-3 && abs(1.1107*mean(abs(w))/sqrt(mean(w.^2)) - 1 + 0.649) < 0.002, 'pulses')
assert(abs(abs(sin(pi*49*T)/(pi*49*T)) - 0.0201) < 1e-4 && abs(abs(sin(pi*45*T)/(pi*45*T)) - 0.0707) < 1e-4, 'mains rejection')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

A voltmeter is a resistor in parallel with the circuit: of 10 MΩ it is harmless on a few kΩ and wrong by 5 % on two megohms, and by a third on two 10 MΩ. An ammeter is a resistor in series: the burden of 100 mV on the small range is 3 % of a loop of 3.3 V, so a current is measured on the range with the least shunt that still has digits. The error is a percentage *plus digits*, and for a small reading on a large range the digits dominate (2.5 % for 0.1 V on 2 V): the smallest range that does not overflow is the best. Two wires add the leads to a small resistor (60 % for 1 Ω): the four-wire connection takes the leads out. An averaging meter is right only for a sine; for anything else, a square wave or a pulse train, one needs a true-RMS meter with a crest-factor margin. An integration time of a multiple of the mains period cancels it.

## Limits

- The values are those of a handheld meter of the lesson, not of a particular instrument; the datasheet gives the accuracy per range and per function, with a temperature coefficient and a calibration period.
- The input of a real meter has a capacitance (about 100 pF) and an AC range with a bandwidth of a few kHz, so an alternating measurement at high frequency is wrong in a way that is not in these numbers.
- The true-RMS meter has its own limits (the crest factor, the bandwidth, a dc-coupled or ac-coupled input), and a pulse train of 10 % is at the limit.
- A fast ripple on a dc voltage is not removed by an integration of 100 ms if its frequency is not a multiple of 10 Hz, and the rejection of the mains drops with the drift of its frequency.
- A meter on the current range of a circuit that can short (the "10 A" input on a voltage source) is a classic way to blow a fuse and to burn a lead: the test leads belong in the right sockets for the quantity measured.

## Exercises

1. A 10 MΩ meter measures the output of a divider of 470 kΩ and 470 kΩ. What does it read for 12 V?
2. On the 200 mV range (1999 counts, ±(0.5 % + 2 digits)) what is the accuracy at 150 mV?
3. What is the reading of an averaging meter for a square wave of ±5 V?

### Solutions

1. $R_2\parallel R_{in} = 449$ kΩ and $V = 12\cdot449/(470 + 449) = 5.86$ V, **2.3 % low**.
2. $\pm(0.75 + 0.2)$ mV $= \pm0.95$ mV = ±0.63 %.
3. $1.1107\cdot5 = 5.55$ V (the true RMS is 5 V).
