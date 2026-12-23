# 25.3 Capacitive proximity and touch

**Question.** A finger, or a hand a few centimetres away, adds a fraction of a picofarad to a copper pad. How is that read with a resistor and a timer, how far away can the hand be before it is lost in the noise of the measurement, and how does the circuit tell a hand from the slow drift of the temperature?

**You need:** [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md) (the RC time constant) and [chapter 18.3](../../18-sensors-measurement-and-tolerances/03-averaging-and-the-noise-floor/lesson.m.md) (averaging). **You get:** the charge time of the pad, the counts of a timer, the range at which a hand is seen with averaging, and a baseline tracker with hysteresis that follows the drift and ignores the touch.

## The circuit

A pad charged through a resistor from a supply, and a comparator (the input of a logic pin) with a threshold at half the supply; a timer counts the time to reach it.

| Symbol | Meaning | Value |
|---|---|---|
| $R$ | charging resistor | 1 MΩ |
| $C_0$ | pad, track and pin, no hand | 10 pF |
| $\Delta C(d)$ | added by a hand at the distance $d$ | $2\ \mathrm{pF}/(1 + d/5\ \mathrm{mm})^2$ (touch: 2 pF) |
| $f_{clk}$ | timer clock | 16 MHz |
| $\sigma$ | noise of one reading | 1.5 counts (chosen) |
| $N$ | readings averaged | 16 |
| $\alpha$ | baseline tracker | 1/64 per reading |

The law $\Delta C(d)$, the noise and the drift are **chosen for the lesson**: a real pad depends on its shape, its ground plane and the dielectric over it.

```matlab
schematic({
  'vsource 0,3 0,8 5 V'
  'wire 0,8 4,8'
  'resistor 4,8 8,8 R 1 Mohm'
  'capacitor 8,8 8,3 C0 + dC'
  'wire 0,3 8,3'
  'ground 0,3'
}, 'A pad: its capacitance sets the time to reach half the supply')
```

![Figure 1](lesson.m_images/cell-001-1.svg)

## Equations

**Charge time.** The pad charges as $v = V_{cc}(1 - e^{-t/RC})$ and reaches half the supply at

$$t = RC\ln 2 \tag{1}$$

so a change $\Delta C$ gives $\Delta t = R\,\Delta C\ln 2$, and a timer at $f_{clk}$ counts $\Delta n = f_{clk}R\,\Delta C\ln 2$: here 11.1 counts per picofarad.

**Range.** With $N$ readings averaged the noise is $\sigma/\sqrt N$; a hand is detected when its signal is at least $k$ times that noise (here $k = 6$):

$$f_{clk}R\ln2\ \Delta C(d_{max}) = k\,\sigma/\sqrt N \tag{2}$$

**Tracking.** The baseline follows the reading with a slow filter, $b \leftarrow b + \alpha(n - b)$, but *only* when no touch is present; a touch is declared above $b + T_{on}$ and released below $b + T_{off}$ (hysteresis), so the baseline follows the drift of the temperature (slow) and not the hand (fast).

## Compute

The counts, the range, and a simulation of a drift and two touches with and without the tracker.

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
R = 1e6;  C0 = 10e-12;  fclk = 16e6;  sig = 1.5;  N = 16;  k = 6;
dC = @(d) 2e-12./(1 + d/5).^2;
cnt = @(C) fclk*R*C*log(2);
printf('charge time %.2f us, with a touch %.2f us; counts %.1f and %.1f (difference %.1f, %.2f counts per pF)\n', R*C0*log(2)*1e6, R*(C0 + 2e-12)*log(2)*1e6, cnt(C0), cnt(C0 + 2e-12), cnt(2e-12), cnt(1e-12))
for d = [0 5 10 20 40]
  printf('hand at %2d mm: dC = %.3f pF, signal %.2f counts\n', d, dC(d)*1e12, cnt(dC(d)))
end
sn = sig/sqrt(N);  need = k*sn;
d = 0;  while cnt(dC(d)) > need
  d = d + 0.01;
end
printf('noise of the average %.3f counts; threshold %.2f counts; hand detected up to %.1f mm; with a single reading (threshold %.1f counts) %.1f mm\n', sn, need, d, k*sig, 5*(sqrt(cnt(2e-12)/(k*sig)) - 1))
M = 2000;  nb = zeros(1, M);  nt = zeros(1, M);  st = zeros(1, M);  st2 = zeros(1, M);  bb = zeros(1, M);
b = cnt(C0);  on = 0;  on2 = 0;  b0 = floor(cnt(C0));  Ton = 6;  Toff = 3;  al = 1/64;
for i = 1:M
  C = C0 + 0.0008e-12*i;
  if (i >= 400 && i <= 600) || (i >= 1500 && i <= 1700)
    C = C + 2e-12;
  end
  n = floor(cnt(C));
  nt(i) = n;
  if on == 0 && n - b > Ton
    on = 1;
  elseif on == 1 && n - b < Toff
    on = 0;
  end
  if on == 0
    b = b + al*(n - b);
  end
  st(i) = on;  bb(i) = b;
  if on2 == 0 && n - b0 > Ton
    on2 = 1;
  elseif on2 == 1 && n - b0 < Toff
    on2 = 0;
  end
  st2(i) = on2;
end
r1 = sum(diff(st) > 0);  r2 = sum(diff(st2) > 0);  f2 = sum(st2);
printf('tracker: %d touches reported, baseline ends at %.1f counts (reading %d); fixed baseline: %d touch, ON for %d of %d readings and never released (%d readings ON at the end)\n', r1, bb(M), nt(M), r2, f2, M, sum(st2(1800:end)))
figure
plot(1:M, nt, 'Color', gray, 'LineWidth', 1); hold on
plot(1:M, bb + Ton, 'Color', blue, 'LineWidth', 2)
plot(1:M, b0 + Ton + 0*nt, 'Color', orange, 'LineWidth', 2)
xlabel('reading'); ylabel('counts'); title('Capacitive touch: the baseline follows the drift, a fixed threshold does not'); legend('reading', 'tracked threshold', 'fixed threshold')
```

```text
charge time 6.93 us, with a touch 8.32 us; counts 110.9 and 133.1 (difference 22.2, 11.09 counts per pF)
hand at  0 mm: dC = 2.000 pF, signal 22.18 counts
hand at  5 mm: dC = 0.500 pF, signal 5.55 counts
hand at 10 mm: dC = 0.222 pF, signal 2.46 counts
hand at 20 mm: dC = 0.080 pF, signal 0.89 counts
hand at 40 mm: dC = 0.025 pF, signal 0.27 counts
noise of the average 0.375 counts; threshold 2.25 counts; hand detected up to 10.7 mm; with a single reading (threshold 9.0 counts) 2.8 mm
tracker: 2 touches reported, baseline ends at 127.6 counts (reading 128); fixed baseline: 1 touch, ON for 1601 of 2000 readings and never released (201 readings ON at the end)
```

![Figure 2](lesson.m_images/cell-004-1.png)

The pad of 10 pF charges to half the supply in 6.93 µs; a finger of 2 pF raises it to 8.32 µs, 110.9 to 133.1 counts of the 16 MHz clock: **22.2 counts, 11.1 per picofarad**. A hand at 5 mm gives 0.5 pF (5.6 counts), at 10 mm 2.5 counts, at 20 mm 0.9 counts. The average of 16 readings has a noise of 0.375 counts, and the threshold of six times that (2.25 counts) is crossed up to **10.7 mm**; with a single reading (threshold 9 counts) the range is **2.8 mm**. In the simulation of 2000 readings, with a drift of 1.6 pF and two touches, the tracker reports **2 touches** and ends with a baseline of 127.6 counts (reading 128); the fixed baseline reports a single touch that starts at the first one and *never ends* (ON for 1601 readings), because the drift alone has passed the threshold.

## Check

```matlab
assert(abs(cnt(2e-12) - 22.2) < 0.1 && abs(cnt(1e-12) - 11.09) < 0.01 && abs(R*C0*log(2)*1e6 - 6.93) < 0.01, 'counts of the pad')
assert(abs(d - 10.7) < 0.1 && abs(sn - 0.375) < 1e-9 && abs(5*(sqrt(cnt(2e-12)/(k*sig)) - 1) - 2.8) < 0.1, 'range with and without averaging')
assert(abs(dC(5)*1e12 - 0.5) < 1e-9 && abs(dC(10)*1e12 - 2/9) < 1e-9, 'law with the distance')
assert(r1 == 2 && r2 == 1 && sum(st2(1800:end)) == 201, 'tracker and fixed baseline')
assert(abs(bb(M) - nt(M)) < 1 && sum(st) < 500, 'the baseline follows the drift')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

A touch pad is a capacitor of some ten picofarads that a finger changes by one or two; with a resistor of a megohm and a timer the change becomes tens of counts, and averaging 16 readings lowers the noise to a quarter, which gives a hand detected at 1 cm. The reading drifts with the temperature, the humidity and the dirt by as much as the touch itself, so the baseline must follow it slowly (and stop following it while a touch is present), and the threshold has a hysteresis: a fixed threshold ends up "pressed" for ever.

## Limits

- The law of the distance is a model; a real pad has a shape, a ground plane and a shield (a driven guard) that decide the field, and a dielectric over the pad changes the sensitivity.
- Mains and radio interference add to the reading and are not white noise: they are removed by synchronising the readings or by a median, more than by averaging.
- A touch through water or a thick overlay changes the whole baseline; real controllers raise the threshold and sense in the other mode (mutual capacitance, in a grid).
- The tracker rule (frozen during the touch) fails when something stays on the pad: a long touch is taken as the baseline by a timeout, and the first thing a user notices is a button that is "stuck".
- A resistor of a megohm is sensitive to leakage and moisture; for a longer lead the stray capacitance lowers the relative change.

## Exercises

1. By how much does the charge time change for 0.3 pF added to a pad of 10 pF with 1 MΩ?
2. If $N$ is 64 instead of 16, how far is the hand seen (same $k$, $\sigma$)?
3. How many readings does the baseline take to follow a step of 10 counts to within 1 count with $\alpha$ = 1/64?

### Solutions

1. $\Delta t = 10^6\cdot0.3\cdot10^{-12}\cdot0.693 = 0.208$ µs (3.3 counts at 16 MHz).
2. The noise is $1.5/8 = 0.1875$ counts and the threshold 1.125 counts: $5(\sqrt{22.18/1.125} - 1) = 17.2$ mm.
3. $(1 - 1/64)^n = 0.1$, so $n = \ln0.1/\ln(63/64) = 147$ readings.
