# 18.6 Sources of noise: thermal, shot and flicker

**Question.** Where does the noise floor of chapter 18.3 come from? How large is the thermal noise of a resistor, the shot noise of a current and the $1/f$ noise of a device, and how are they added and integrated over a bandwidth? How much of the noise of an amplifier in the audio band is white and how much is flicker?

**You need:** [chapter 18.3](../03-averaging-and-the-noise-floor/lesson.m.md) (averaging and the noise floor) and [chapter 3.7](../../03-complex-numbers-and-alternating-current/07-decibels-and-logarithmic-scales/lesson.m.md) (decibels and logarithmic scales). **You get:** the voltage noise of a resistor against its value and temperature, the current noise of a dc current, the white and flicker parts of the voltage noise of an amplifier from 0.1 Hz to 20 kHz, and the rule for adding independent noises.

## The circuit

There is no circuit: three kinds of noise are computed for a resistor, for a junction and for an amplifier input.

| Symbol | Meaning | Value |
|---|---|---|
| $T$ | temperature | 300 K |
| $R$ | resistors | 1 kΩ, 10 kΩ, 1 MΩ |
| $I$ | dc current through a junction | 1 mA |
| $e_n$, $f_c$ | white voltage noise and flicker corner of an amplifier | 10 nV/√Hz, 1 kHz |
| band | from $f_l$ to $f_h$ | 0.1 Hz to 20 kHz |

The amplifier is **chosen for the lesson**; the constants are those of physics: $k = 1.380649\cdot10^{-23}$ J/K, $q = 1.602\cdot10^{-19}$ C.

## Equations

**Thermal (Johnson) noise.** A resistor has an open-circuit voltage noise of spectral density $e_R = \sqrt{4kTR}$ (V/√Hz) and, in a bandwidth $B$, $v_n = \sqrt{4kTR\,B}$.

**Shot noise.** A dc current $I$ crossing a barrier has a current noise $i_n = \sqrt{2qI}$ (A/√Hz), $\sqrt{2qIB}$ in $B$.

**Flicker noise.** Below the corner $f_c$ the density grows as $1/f$:

$$e_n^2(f) = e_{n0}^2\left(1 + \frac{f_c}{f}\right) \tag{1}$$

and in a band $f_l$ to $f_h$ the mean square is $e_{n0}^2\left[(f_h - f_l) + f_c\ln(f_h/f_l)\right]$.

**Adding.** Independent noises add as powers: $v_{tot} = \sqrt{v_1^2 + v_2^2 + \dots}$, so 10 nV and 1 nV make 10.05 nV, and the largest one decides.

## Compute

```ndsharp
double k = 1.380649e-23, T = 300, q = 1.602e-19, B = 20e3;
Console.WriteLine("R (kohm)   density (nV/rtHz)   in 20 kHz (uV)");
foreach (var r in new[] { 1e3, 1e4, 1e6 })
{
    var e = Math.Sqrt(4*k*T*r);
    Console.WriteLine($"{r/1e3,-10:0.###}  {e*1e9,17:0.00}   {e*Math.Sqrt(B)*1e6,13:0.00}");
}
Console.WriteLine($"10 kohm at 300 K and at 350 K: {Math.Sqrt(4*k*300*1e4)*1e9:0.00} and {Math.Sqrt(4*k*350*1e4)*1e9:0.00} nV/rtHz");
double ish = Math.Sqrt(2*q*1e-3);
Console.WriteLine($"shot noise of 1 mA: {ish*1e12:0.0} pA/rtHz, {ish*Math.Sqrt(B)*1e9:0.00} nA in 20 kHz ({ish*Math.Sqrt(B)/1e-3:0.00e+00} of the current)");
double en = 10e-9, fc = 1e3, fl = 0.1, fh = 20e3;
double w = en*en*(fh - fl), fli = en*en*fc*Math.Log(fh/fl);
Console.WriteLine($"amplifier: white {Math.Sqrt(w)*1e6:0.00} uV, flicker {Math.Sqrt(fli)*1e6:0.00} uV, total {Math.Sqrt(w + fli)*1e6:0.00} uV");
Console.WriteLine($"flicker is {100*fli/(w + fli):0} % of the noise power");
Console.WriteLine($"10 nV and 1 nV together: {Math.Sqrt(10*10 + 1*1):0.000} nV");
var f = Logspace(-1, 5, 80);
NewFigure();
Loglog(f, f.Map(x => en*Math.Sqrt(1 + fc/x)*1e9), "#2a78d6", 2, label: "white + 1/f");
Loglog(f, f.Map(x => en*1e9), "#8c8c8c", 1, label: "white");
XLabel("frequency (Hz)"); YLabel("voltage noise (nV/rtHz)");
Title("Amplifier noise: white floor and 1/f rise");
ShowFigure();
```

```text
R (kohm)   density (nV/rtHz)   in 20 kHz (uV)
1                        4.07            0.58
10                      12.87            1.82
1000                   128.72           18.20
10 kohm at 300 K and at 350 K: 12.87 and 13.90 nV/rtHz
shot noise of 1 mA: 17.9 pA/rtHz, 2.53 nA in 20 kHz (2.53e-06 of the current)
amplifier: white 1.41 uV, flicker 1.10 uV, total 1.79 uV
flicker is 38 % of the noise power
10 nV and 1 nV together: 10.050 nV
```

![Figure 1](lesson.cs_images/cell-002-1.png)

A resistor of 1 kΩ has **4.07 nV/√Hz**, 10 kΩ has 12.87 and 1 MΩ has 128.72: the noise grows as $\sqrt R$ (a factor 100 in resistance, 10 in voltage); in 20 kHz that is 0.58, 1.82 and **18.20 µV**. Heating the 10 kΩ from 300 to 350 K raises it from 12.87 to 13.90 nV/√Hz (+8 %). A current of 1 mA has a shot noise of **17.9 pA/√Hz**, 2.53 nA in 20 kHz (2.5 parts per million). The amplifier has 1.41 µV of white noise and 1.10 µV of flicker noise from 0.1 Hz to 20 kHz, **1.79 µV** in all, and the flicker is 38 % of the noise power.

## Check

```ndsharp
Check(Abs(Math.Sqrt(4*k*T*1e3)*1e9 - 4.07) < 0.01 && Abs(Math.Sqrt(4*k*T*1e6)*1e9 - 128.7) < 0.1 && Abs(Math.Sqrt(4*k*T*1e4*B)*1e6 - 1.82) < 0.01, "thermal");
Check(Abs(Math.Sqrt(4*k*350*1e4)/Math.Sqrt(4*k*300*1e4) - Math.Sqrt(350.0/300)) < 1e-12, "temperature");
Check(Abs(ish*1e12 - 17.9) < 0.05 && Abs(ish*Math.Sqrt(B)*1e9 - 2.53) < 0.01, "shot");
Check(Abs(Math.Sqrt(w)*1e6 - 1.41) < 0.01 && Abs(Math.Sqrt(fli)*1e6 - 1.10) < 0.01 && Abs(Math.Sqrt(w + fli)*1e6 - 1.79) < 0.01, "flicker");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Thermal noise comes from the resistor itself: it depends on $R$, $T$ and the bandwidth only, and a resistor of 1 MΩ in a band of 20 kHz gives 18 µV, more than a small signal. Shot noise comes from the discreteness of the charge crossing a junction and grows with the square root of the current. Flicker noise has a density that rises at low frequency and adds a large part to the total when the band reaches down to a fraction of a hertz (38 % here); averaging (chapter 18.3) removes the white part but not the flicker, which is why a slow drift can be a noise limit. Independent noises add in power, so the largest term decides, and to lower the noise one lowers the resistors, the temperature or the bandwidth.

## Limits

- The constants are exact only for an ideal resistor and a non-degenerate junction; carbon and thin-film resistors add an excess ($1/f$) noise when a dc current flows in them, not in these numbers.
- The flicker is a model with one corner; real devices have a slope close to, not equal to, $-1$, and the corner varies from 1 Hz to 10 kHz with the device.
- The thermal noise is that of the open circuit; the noise that reaches a load depends on the circuit around the resistor (chapter 18.7).
- The shot noise of a metal resistor is suppressed and is not the formula above; the formula is for a barrier (a diode, a photodiode).
- The integral of $1/f$ down to a very low $f_l$ keeps growing, the logarithm: it is the duration of the observation that sets the lower limit.

## Exercises

1. What is the noise of a resistor of 100 kΩ in 10 kHz at 300 K?
2. What resistor makes 1 µV in 20 kHz?
3. What current has a shot noise of 1 nA in 20 kHz?

### Solutions

1. $\sqrt{4\cdot1.38\cdot10^{-23}\cdot300\cdot10^5\cdot10^4} = 4.07\,\mu$V.
2. $R = (1\,\mu\mathrm{V})^2/(4kTB) = 1\,\mathrm{k}\Omega\cdot(1.0/0.58)^2 = 3.0$ kΩ.
3. $I = i_n^2/(2qB) = 10^{-18}/(2\cdot1.602\cdot10^{-19}\cdot2\cdot10^4) = 0.16$ mA.
