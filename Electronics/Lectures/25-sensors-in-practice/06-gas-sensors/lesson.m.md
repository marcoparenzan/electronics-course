# 25.6 Gas sensors

**Question.** A heated metal-oxide element changes its resistance by a power law of the concentration of a gas, over a range of one hundred. How is that read with a load resistor, which resistor gives the largest swing, how is the concentration found from the voltage, how long does the sensor take to warm up, and how wrong is the result when the humidity moves the resistance by ten per cent?

**You need:** [chapter 1.2](../../01-circuits-constant-in-time/02-resistance-and-real-resistors/lesson.m.md) (resistance and divider) and [chapter 18.1](../../18-sensors-measurement-and-tolerances/01-reading-a-thermistor/lesson.m.md) (reading a sensor with a divider). **You get:** the power-law sensor, its divider and the load that maximises the swing, the inversion with the error of the converter, the effect of a drift of the resistance, the heater and the warm-up, and an alarm with a hysteresis.

## The circuit

The sensing element in series with a load resistor from the supply; the heater is a separate resistor of the same package.

| Symbol | Meaning | Value |
|---|---|---|
| $R_{s}(c)$ | resistance of the element in the gas | $R_{100}(c/100\,\mathrm{ppm})^{-m}$ |
| $R_{100}$ | at 100 ppm | 20 kΩ |
| $m$ | slope on the log-log plot | $\log_{10}4$ = 0.602 (the resistance falls to a quarter at 1000 ppm) |
| $R_L$ | load | 10 kΩ |
| $V_{cc}$ | supply of the divider | 5 V |
| $R_h$ | heater | 33 Ω from 5 V |
| $\tau$ | warm-up | 30 s, with the resistance starting five times higher |
| ADC | 12 bit | 1.22 mV |

The law, the values and the warm-up are **chosen for the lesson**: the real curves are given in a datasheet for each gas, with a strong cross-sensitivity to the others.

```matlab
schematic({
  'vsource 0,3 0,8 5 V'
  'wire 0,8 4,8'
  'resistor 4,8 4,5 Rs(c) 20 kohm'
  'resistor 4,5 4,3 RL 10 kohm'
  'wire 0,3 4,3'
  'ground 0,3'
}, 'The sensing element and its load: the output is across the load')
```

![Figure 1](lesson.m_images/cell-001-1.svg)

## Equations

**Sensor.** Over a range of concentrations, $R_s = R_{100}\,(c/100)^{-m}$ with $c$ in ppm: a straight line on a log-log plot; the resistance falls as the gas increases.

**Divider.** $V_{out} = V_{cc}\,R_L/(R_s + R_L)$. The swing between two concentrations is largest for $R_L$ equal to the *geometric* mean of the two resistances, $R_L = \sqrt{R_{s1}R_{s2}}$.

**Inversion.**

$$c = 100\left(\frac{R_s}{R_{100}}\right)^{-1/m},\qquad R_s = R_L\left(\frac{V_{cc}}{V_{out}} - 1\right) \tag{1}$$

A relative error $\varepsilon$ of $R_s$ gives a relative error $(1+\varepsilon)^{-1/m} - 1$ of $c$, **larger** than $\varepsilon$ because $1/m = 1.66$.

**Warm-up.** The heater $P = V^2/R_h$ brings the element to its temperature with a time constant $\tau$ and the resistance settles as $R_s(t) = R_{s\infty}(1 + 4e^{-t/\tau})$.

## Compute

The sensor, the load that gives the largest swing, the inversion and its errors, the heater and the warm-up, and the alarm.

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
R100 = 20e3;  m = log10(4);  RL = 10e3;  Vcc = 5;
Rs = @(c) R100*(c/100).^(-m);
Vo = @(c, RLv) Vcc*RLv./(Rs(c) + RLv);
cinv = @(V) 100*((RL*(Vcc./V - 1))/R100).^(-1/m);
for c = [10 30 100 300 1000]
  printf('%5d ppm: Rs = %7.0f ohm, output %.3f V, inverse %.1f ppm\n', c, Rs(c), Vo(c, RL), cinv(Vo(c, RL)))
end
RLg = [1 3 10 30 100]*1e3;
for k = 1:5
  printf('load %3.0f kohm: swing between 100 and 1000 ppm %.3f V\n', RLg(k)*1e-3, Vo(1000, RLg(k)) - Vo(100, RLg(k)))
end
printf('geometric mean of Rs(100) and Rs(1000): %.0f ohm\n', sqrt(Rs(100)*Rs(1000)))
lsb = Vcc/4096;
for c = [30 300 1000]
  V = Vo(c, RL);
  printf('%4d ppm: one converter step changes the result by %+.2f %%\n', c, 100*(cinv(V + lsb)/c - 1))
end
printf('resistance 10 %% high: concentration %.1f %% off; 10 %% low: %+.1f %%; 1 %% high: %.2f %%\n', 100*(1.1^(-1/m) - 1), 100*(0.9^(-1/m) - 1), 100*(1.01^(-1/m) - 1))
Ph = 5^2/33;  tau = 30;
printf('heater: %.3f W, %.0f mA; battery of 2000 mAh lasts %.1f h; warm-up to 5 %% of the final resistance in %.0f s\n', Ph, 5/33*1e3, 2000/(5/33*1e3), tau*log(4/0.05))
Va = Vo(400, RL);  Vr = Vo(300, RL);
printf('alarm at 400 ppm: %.3f V (releases at 300 ppm: %.3f V; hysteresis %.0f mV)\n', Va, Vr, 1e3*(Va - Vr))
c = logspace(1, 3.2, 60);
figure
loglog(c, Rs(c), 'Color', blue, 'LineWidth', 2); hold on
loglog(c, 1.1*Rs(c), 'Color', gray, 'LineWidth', 1)
loglog(c, 0.9*Rs(c), 'Color', gray, 'LineWidth', 1)
xlabel('concentration (ppm)'); ylabel('resistance (ohm)'); title('Gas sensor: power law and a drift of +-10 %'); legend('Rs', '+10 %', '-10 %')
figure
semilogx(c, Vo(c, 3e3), 'Color', gray, 'LineWidth', 2); hold on
semilogx(c, Vo(c, 10e3), 'Color', blue, 'LineWidth', 2)
semilogx(c, Vo(c, 30e3), 'Color', orange, 'LineWidth', 2)
xlabel('concentration (ppm)'); ylabel('output (V)'); title('Output for three loads'); legend('3 kohm', '10 kohm', '30 kohm')
```

```text
   10 ppm: Rs =   80000 ohm, output 0.556 V, inverse 10.0 ppm
   30 ppm: Rs =   41289 ohm, output 0.975 V, inverse 30.0 ppm
  100 ppm: Rs =   20000 ohm, output 1.667 V, inverse 100.0 ppm
  300 ppm: Rs =   10322 ohm, output 2.460 V, inverse 300.0 ppm
 1000 ppm: Rs =    5000 ohm, output 3.333 V, inverse 1000.0 ppm
load   1 kohm: swing between 100 and 1000 ppm 0.595 V
load   3 kohm: swing between 100 and 1000 ppm 1.223 V
load  10 kohm: swing between 100 and 1000 ppm 1.667 V
load  30 kohm: swing between 100 and 1000 ppm 1.286 V
load 100 kohm: swing between 100 and 1000 ppm 0.595 V
geometric mean of Rs(100) and Rs(1000): 10000 ohm
  30 ppm: one converter step changes the result by +0.26 %
 300 ppm: one converter step changes the result by +0.16 %
1000 ppm: one converter step changes the result by +0.18 %
resistance 10 % high: concentration -14.6 % off; 10 % low: +19.1 %; 1 % high: -1.64 %
heater: 0.758 W, 152 mA; battery of 2000 mAh lasts 13.2 h; warm-up to 5 % of the final resistance in 131 s
alarm at 400 ppm: 2.677 V (releases at 300 ppm: 2.460 V; hysteresis 216 mV)
```

![Figure 2](lesson.m_images/cell-004-1.png)

![Figure 3](lesson.m_images/cell-004-2.png)

The sensor goes from 80 kΩ at 10 ppm to 5 kΩ at 1000 ppm, and with a load of 10 kΩ the output goes from 0.556 V to 3.333 V (1.667 V at 100 ppm); the inversion brings each value back. The swing between 100 and 1000 ppm is 0.60 V for 1 kΩ, 1.22 V for 3 kΩ, **1.667 V for 10 kΩ**, 1.29 V for 30 kΩ and 0.60 V for 100 kΩ: the maximum is at the geometric mean of the two resistances, 10 000 Ω. One step of the 12-bit converter moves the result by 0.16 % to 0.26 %. A resistance that is 10 % high reads a concentration **14.6 % low**, one that is 10 % low reads **19.1 % high**, and 1 % gives 1.6 %: the error of the concentration is one and two thirds that of the resistance. The heater dissipates 0.758 W (152 mA), so a battery of 2000 mAh lasts 13.2 hours; the resistance is within 5 % of its final value after **131 s**. An alarm at 400 ppm is 2.677 V, with a release at 300 ppm of 2.460 V (216 mV of hysteresis).

## Check

```matlab
assert(abs(Rs(10) - 80000) < 1 && abs(Rs(1000) - 5000) < 1e-6 && abs(Vo(100, RL) - 5/3) < 1e-9, 'sensor and divider')
assert(abs(cinv(Vo(300, RL)) - 300) < 1e-9 && abs(cinv(Vo(30, RL)) - 30) < 1e-9, 'inversion')
swg = Vo(1000, RLg) - Vo(100, RLg);
assert(abs(max(swg) - swg(3)) < 1e-12 && abs(sqrt(Rs(100)*Rs(1000)) - RL) < 1e-6, 'the best load is the geometric mean')
assert(abs(100*(1.1^(-1/m) - 1) + 14.6) < 0.05 && abs(100*(0.9^(-1/m) - 1) - 19.1) < 0.05, 'effect of a 10 % drift')
assert(abs(tau*log(4/0.05) - 131.5) < 0.1 && abs(Va - 2.677) < 0.001 && Va > Vr, 'warm-up and alarm')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

A metal-oxide gas sensor is a resistor that falls as a power law of the concentration, here to a quarter over a decade, and a divider turns it into a voltage; the largest swing is with a load equal to the geometric mean of the resistances at the ends of the range (10 kΩ). The inversion is exact on the model, and the converter is not the problem (0.2 %): the sensor is, because the concentration error is 1.66 times the error of the resistance, so a drift of 10 % with the humidity or the age is **15 to 19 %** of the reading. That, the warm-up of two minutes and the 0.76 W of the heater are what decide how the sensor is used: for an alarm with a hysteresis, calibrated against a reference, and not as an instrument.

## Limits

- A real metal-oxide sensor responds to many gases, to the humidity and to the temperature, and its law is a power law only in a range; the heater temperature is the selectivity.
- The long-term drift (days) and the poisoning of the surface are not in the numbers; the sensor needs a calibration in the field and a baseline.
- An electrochemical cell gives a *current* (a transimpedance amplifier of chapter 24.3), a catalytic bead sits in a bridge (chapter 25.4) and an infrared sensor is a photodetector with a filter: other circuits, other limits.
- The warm-up as a single exponential is a model; the first reading after a long pause can be many minutes late.
- A safety alarm for a toxic or explosive gas must be a certified device; this lesson is for the circuit.

## Exercises

1. What does the sensor give at 500 ppm with a load of 10 kΩ?
2. What concentration is read if the resistance is 20 % high at 200 ppm?
3. What load maximises the swing between 10 and 100 ppm?

### Solutions

1. $R_s = 20\,000\cdot5^{-0.602} = 7\,589$ Ω and $V = 5\cdot10/17.589 = 2.84$ V.
2. At 200 ppm $R_s = 13\,176$ Ω; 20 % higher is 15 811 Ω, so $c = 100\cdot(15\,811/20\,000)^{-1.661} = 147.7$ ppm: **26 % low**.
3. The geometric mean of 80 000 Ω and 20 000 Ω: 40 kΩ.
