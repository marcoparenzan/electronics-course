# 3.6 Resonance and Q

**Question.** A radio must pick one station at 1 MHz out of many spaced 9 kHz apart. Can a coil and a capacitor do it, and how good must they be?

**You need:** [chapter 3.3](../03-impedance/lesson.m.md) and [chapter 2.5](../../02-circuits-with-memory/05-rlc-oscillation-and-damping/lesson.m.md). **You get:** resonance, bandwidth and the quality factor.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $L$ | coil | 250 µH |
| $C$ | tuning capacitor | chosen for 1 MHz |
| $R$ | losses of the coil, in series | chosen by $Q$ |
| $\omega_0$ | resonance frequency | $1/\sqrt{LC}$ |
| $Q$ | quality factor | $\omega_0 L/R$ |

```matlab
schematic({
  'acsource 0,3 0,0 @left V'
  'resistor 0,3 2.5,3 R'
  'inductor 2.5,3 5,3 L'
  'capacitor 5,3 5,0 C'
  'wire 5,0 0,0'
  'voltage 6.5,2.6 6.5,0.4 v_C'
}, 'A series resonant circuit')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### The impedance

$$Z(\omega) = R + j\left(\omega L - \frac{1}{\omega C}\right) \tag{1}$$

The two reactances are opposite. They cancel at

$$\omega_0 = \frac{1}{\sqrt{LC}} \tag{2}$$

where $Z = R$, the smallest value: the current is largest.

### Sharpness

Put $\omega = \omega_0(1 + \delta)$ with small $\delta$. Then $\omega L - 1/(\omega C) \approx 2\omega_0 L\,\delta$, so

$$\frac{I(\omega)}{I(\omega_0)} = \frac{1}{1 + j\,2Q\delta}, \qquad Q = \frac{\omega_0 L}{R} = \frac{1}{\omega_0 C R} \tag{3}$$

The current falls by $\sqrt2$ (half power) when $2Q\delta = \pm1$. The width between those two points is

$$\Delta f = \frac{f_0}{Q} \tag{4}$$

### The voltages inside

At resonance the capacitor voltage is $I_0/(\omega_0 C) = Q V$: it is $Q$ times larger than the source. The coil's voltage is equal and opposite.

### The parallel circuit

A coil and capacitor side by side do the dual: at resonance the impedance is **largest**, and the current from the source smallest, while a current $Q$ times larger circulates between them.

## Compute

```matlab
L = 250e-6;  f0 = 1e6;  w0 = 2*pi*f0;
C = 1/(w0^2*L)                          % from (2)
df = 9e3;                                % station spacing
```

```text
C = 1.0132e-10
```

```matlab
f = linspace(0.94e6, 1.06e6, 1201);
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
colors = {blue, orange, [0 0 0]};
figure; hold on
Qs = [20 100 300];
for k = 1:3
  R = w0*L/Qs(k);
  Z = R + 1j*(2*pi*f*L - 1./(2*pi*f*C));
  plot(f/1e6, R./abs(Z), 'Color', colors{k}, 'LineWidth', 2)
end
plot([1 1] + df/1e6, [0 1], 'k:')
plot([1 1] - df/1e6, [0 1], 'k:')
legend('Q = 20', 'Q = 100', 'Q = 300', 'the neighbours', 'Location', 'northeast')
xlabel('frequency (MHz)'); ylabel('current, relative to the peak'); title('Sharper with higher Q')
```

![Figure 2](lesson.m_images/cell-006-1.png)

```matlab
for Q = Qs
  R = w0*L/Q;
  other = R/abs(R + 1j*(2*pi*(f0 + df)*L - 1/(2*pi*(f0 + df)*C)));
  printf('Q = %3d: bandwidth %.1f kHz, neighbour station reduced to %.1f%%\n', Q, f0/Q/1000, 100*other)
end
```

```text
Q =  20: bandwidth 50.0 kHz, neighbour station reduced to 94.1%
Q = 100: bandwidth 10.0 kHz, neighbour station reduced to 48.7%
Q = 300: bandwidth 3.3 kHz, neighbour station reduced to 18.3%
```

## Check

**First:** bandwidth (4) against the exact half-power points found numerically. **Second:** the circuit solver and $v_C = QV$ at resonance. **Third:** simulate in time and watch the amplitude grow.

```matlab
Q = 100;  R = w0*L/Q;
half = @(f) R/abs(R + 1j*(2*pi*f*L - 1/(2*pi*f*C))) - 1/sqrt(2);
low = fzero(half, [0.97e6 f0]);  high = fzero(half, [f0 1.03e6]);
assert(abs((high - low)/(f0/Q) - 1) < 1e-3, 'bandwidth')

lib = circuit_ac({'V1 a 0 1', sprintf('R1 a b %.12g', R), sprintf('L1 b c %.12g', L), sprintf('C1 c 0 %.12g', C)}, f0);
vc = lib.v(strcmp('c', lib.nodes));
assert(abs(abs(vc) - Q) < 1e-6, 'voltage multiplies by Q')

sim = circuit_tran({'V1 a 0 sin(0,1,1meg)', sprintf('R1 a b %.12g', R), sprintf('L1 b c %.12g', L), sprintf('C1 c 0 %.12g', C)}, 5e-9, 300e-6);
out = sim.v(strcmp('c', sim.nodes), :);
printf('amplitude after %d cycles: %.1f V, steady value %d V\n', 300, max(out(end-400:end)), Q)
assert(abs(max(out(end-400:end)) - Q)/Q < 0.02, 'simulation')
disp('all checks passed')
```

```text
amplitude after 300 cycles: 100.0 V, steady value 100 V
all checks passed
```

```matlab
figure
plot(sim.t(1:12:end)*1e6, out(1:12:end), 'Color', blue)
xlabel('time (us)'); ylabel('capacitor voltage (V)'); title('Q = 100: it takes about Q cycles to build up')
```

![Figure 3](lesson.m_images/cell-010-1.png)

### Answer

One tuned circuit with $Q$ = 100 lets the neighbour station through at 49%: not enough. $Q$ = 300 reduces it to 18%. Radios use several tuned circuits, or move all stations to one fixed frequency and filter there.

## Limits

- **Coil losses rise with frequency**, so $Q$ is not constant; real air or ferrite coils give 50 to 300.
- **The load across the circuit lowers $Q$** (chapter 1.4 in another form).
- **High $Q$ also means slow**: the circuit needs about $Q$ cycles to follow a change.
- Formula (3) is an approximation near resonance.

## Exercises

1. A circuit resonates at 10 kHz with $L$ = 10 mH. Which $C$?
2. With $R$ = 20 Ω, what is its $Q$ and bandwidth?
3. With 1 V in, what is the capacitor voltage at resonance?

### Solutions

```matlab
Cx = 1/((2*pi*1e4)^2*10e-3);
printf('1.  %.1f nF\n', 1e9*Cx)
Qx = 2*pi*1e4*10e-3/20;
printf('2.  Q = %.1f, %.0f Hz\n', Qx, 1e4/Qx)
printf('3.  %.1f V\n', Qx)
```

```text
1.  25.3 nF
2.  Q = 31.4, 318 Hz
3.  31.4 V
```

## Summary

- $\omega_0 = 1/\sqrt{LC}$.
- $Q = \omega_0 L/R$; bandwidth $f_0/Q$.
- At resonance the voltages on L and C are $Q$ times the source.

**Next:** [chapter 3.7](../07-decibels-and-logarithmic-scales/lesson.m.md) gives a scale on which such curves become readable.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, chapter 2, for the subject. The radio numbers are made up for this lesson.
