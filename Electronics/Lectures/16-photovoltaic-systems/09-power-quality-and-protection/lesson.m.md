# 16.9 Power quality and protection

**Question.** What must an inverter do when the grid disappears?

**You need:** [chapter 3.5](../../03-complex-numbers-and-alternating-current/05-power-in-ac/lesson.m.md) and [chapter 16.8](../08-the-grid-connected-inverter/lesson.m.md). **You get:** harmonics, reactive power and the detection of an island.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $S$ | inverter rating | 5 kVA |
| $P_L$ | local load, parallel RLC | 3 kW |
| $Q_f, f_0$ | its quality factor and resonance | 1, 50 Hz |
| limits | invented for the lesson | 0.85 to 1.1 of 230 V, 47.5 to 51.5 Hz |

```matlab
schematic({
  'isource 0,0 0,2 inverter'
  'wire 0,2 2,2'
  'resistor 2,2 2,0 R'
  'wire 2,2 3.5,2'
  'inductor 3.5,2 3.5,0 L'
  'wire 3.5,2 5,2'
  'capacitor 5,2 5,0 C'
  'switch 5,2 7,2 grid'
  'vsource 7,2 7,0 e'
  'wire 0,0 7,0'
}, 'Inverter, local load and the grid breaker')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

With harmonics $I_h$ and a sinusoidal voltage,

$$THD = \frac{\sqrt{\sum_{h>1}I_h^2}}{I_1}, \qquad PF = \frac{P}{S} = \frac{\cos\varphi_1}{\sqrt{1+THD^2}} \tag{1}$$

The rating limits $\sqrt{P^2+Q^2} \le S$.

If the breaker opens, the inverter goes on feeding the load: an **island**. It injects current in phase with the voltage, so voltage and frequency settle at

$$V = V_0\frac{P_{inv}}{P_L}, \qquad f = f_0 \tag{2}$$

If both stay within limits, nothing notices. **Frequency drift** adds a phase $\theta = k(f-50)$ to the current. The load needs $\varphi_Z(f) = -\theta$, with $\tan\varphi_Z = Q_f(f_0/f - f/f_0)$; when $k > 2Q_f/f_0$ the point 50 Hz becomes unstable.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
h = [1 3 5 7];
inverter = [1 0.02 0.02 0.01];
rectifier = [1 0.80 0.50 0.25];               % invented, a capacitor-input supply
thd = @(a) sqrt(sum(a(2:end).^2))/a(1);
THD = [thd(inverter) thd(rectifier)]
PF = 1./sqrt(1 + THD.^2)
```

```text
THD =

    0.0300    0.9760

PF =

    0.9996    0.7157
```

```matlab
t = linspace(0, 0.04, 800);
wave = @(a) sum((a'*ones(1,800)).*sin(h'*(2*pi*50*t)));
figure; plot(1e3*t, wave(inverter), 'Color', blue, 'LineWidth', 2); hold on; plot(1e3*t, wave(rectifier), 'Color', orange, 'LineWidth', 2); xlabel('time (ms)'); ylabel('current (per unit)'); legend('inverter', 'rectifier load'); title('Same fundamental, different distortion')
p = linspace(0, 5, 200);
figure; plot(p, sqrt(25 - p.^2), 'Color', blue, 'LineWidth', 2); xlabel('P (kW)'); ylabel('largest Q (kvar)'); title('Capability of a 5 kVA inverter')
Qat4 = sqrt(25 - 4^2)
```

```text
Qat4 = 3
```

![Figure 2](lesson.m_images/cell-007-1.png)

![Figure 3](lesson.m_images/cell-007-2.png)

### The non-detection zone

```matlab
[ratio, f0] = meshgrid(0.6:0.01:1.4, 45:0.1:55);
hidden = ratio >= 0.85 & ratio <= 1.1 & f0 >= 47.5 & f0 <= 51.5;
figure; imagesc(0.6:0.01:1.4, 45:0.1:55, double(hidden)); axis xy; xlabel('P inverter / P load'); ylabel('load resonance (Hz)'); title('Bright: the island is not detected by limits alone')
```

![Figure 4](lesson.m_images/cell-009-1.png)

### Frequency drift

```matlab
Qf = 1;  f0 = 50;  cycles = 25;
for s = 1:2
  k = (s - 1)*0.08;                           % rad per Hz
  f = 50.01;
  for n = 1:cycles
    hist(s, n) = f;
    tn = tan(k*(f - 50))/Qf;
    f = f0*(tn + sqrt(tn^2 + 4))/2;
    if f > 51.5, hist(s, n+1:cycles) = NaN; if n < cycles, hist(s, n+1) = f; end; break; end        % the protection opens
  end
end
figure; plot(1:cycles, hist(1,:), 'Color', gray, 'LineWidth', 2); hold on; plot(1:cycles, hist(2,:), 'Color', orange, 'LineWidth', 2); plot(1:cycles, 51.5*ones(1,cycles), '--', 'Color', blue); xlabel('cycle'); ylabel('Hz'); ylim([49.5 53]); legend('no drift', 'with drift', 'trip level'); title('A small error grows until the protection trips')
tripCycle = find(hist(2,:) > 51.5, 1)
```

```text
tripCycle = 9
```

![Figure 5](lesson.m_images/cell-011-1.png)

## Check

A matched load hides the island from the limits, and the drift method pushes the frequency out.

```matlab
assert(abs(THD(1) - 0.03) < 1e-9 && PF(1) > 0.999 && PF(2) < 0.75, '(1)')
assert(abs(Qat4 - 3) < 1e-9, 'capability')
assert(max(abs(hist(1,:) - 50)) < 0.02, 'island hidden')
assert(~isempty(tripCycle) && tripCycle < 20, 'detected')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Stop, within a short time. Limits on voltage and frequency catch mismatched islands; matched ones need an active method.

## Limits

- Real limits and times are set by the grid code of the country; those here are invented.
- Grid codes also ask the opposite: to **stay connected** through short dips.

## Exercises

1. $PF$ of a current with 10% THD in phase?
2. Island voltage when the inverter gives 80% of the load power?
3. Why is the drift harmless with the grid connected?

### Solutions

```matlab
printf('1.  %.4f\n', 1/sqrt(1.01))
printf('2.  %.0f V\n', 230*0.8)
printf('3.  the grid holds the frequency at 50 Hz\n')
```

```text
1.  0.9950
2.  184 V
3.  the grid holds the frequency at 50 Hz
```

## Summary

- Clean current, limited rating, and no islands.

**Next:** [chapter 16.10](../10-a-year-of-energy/lesson.m.md).

**Further reading** (not consulted while writing this lesson). A. Luque, S. Hegedus (eds.), *Handbook of Photovoltaic Science and Engineering*, 2nd ed., Wiley, 2011.
