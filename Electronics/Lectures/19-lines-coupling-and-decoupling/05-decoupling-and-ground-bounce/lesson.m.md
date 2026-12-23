# 19.5 Decoupling and ground bounce

**Question.** A chip draws its current in bursts of a nanosecond. The supply is 5 nH away. How much does the supply voltage dip, how many capacitors does it take to keep the dip inside the allowed ripple, and why does the ground of the chip move when its outputs switch?

**You need:** [chapter 2.5](../../02-circuits-with-memory/05-rlc-oscillation-and-damping/lesson.m.md), [chapter 3.8](../../03-complex-numbers-and-alternating-current/08-real-components-over-frequency/lesson.m.md) and [chapter 19.4](../04-coupling-between-circuits/lesson.m.md). **You get:** the capacitor as a series $R$–$L$–$C$ branch, the impedance of a supply network seen by the chip, its anti-resonances, the target impedance, the first droop $\Delta I\sqrt{L/C}$ and the ground bounce $L\,di/dt$.

## The circuit

The supply reaches the chip through a feed with an inductance $L_p$ and a resistance $R_p$. At the chip, in parallel, there are decoupling capacitors. The chip is a load that asks for a current step. In the drawing the load is a resistor; in the simulation it is a current.

| Symbol | Meaning | Value |
|---|---|---|
| $V_{dd}$, allowed ripple | supply and the ripple allowed on it | 3.3 V, 10 % |
| $\Delta I$ | burst of the chip | 1 A in 1 ns |
| $L_p$, $R_p$ | feed from the regulator | 5 nH, 10 mΩ |
| bulk | 10 µF, ESR 10 mΩ, ESL 5 nH | |
| middle | 1 µF, ESR 15 mΩ, ESL 2 nH | |
| small | 100 nF, ESR 20 mΩ, ESL 1 nH, $N$ in parallel | |

The ESR and ESL of the capacitors are **chosen for the lesson**, of the size of the parts of a data sheet; they are not those of a particular part.

```matlab
schematic({
  'terminal 0,8 @left V_dd'
  'resistor 0,8 2,8 R_p'
  'inductor 2,8 5,8 L_p'
  'dot 6,8'
  'wire 5,8 8,8'
  'capacitor 6,8 6,5 C'
  'ground 6,5'
  'resistor 8,8 8,5 load'
  'ground 8,5'
}, 'The supply, its feed and the decoupling capacitor at the chip')
```

![Figure 1](lesson.m_images/cell-001-1.svg)

## Equations

**The capacitor as a component.** A real capacitor is a series branch

$$Z_C(j\omega) = R_{ESR} + j\omega L_{ESL} + \frac{1}{j\omega C} \tag{1}$$

Below $f_r = 1/(2\pi\sqrt{L_{ESL}C})$ it is a capacitor, above it an inductor, and at $f_r$ its impedance is the ESR. For 100 nF and 1 nH, $f_r = 15.9$ MHz: a decoupling capacitor does nothing useful at 100 MHz, except through its inductance, which is why the ESL and the layout count more than the capacitance.

**The network seen by the chip** is the parallel of the branches (1). Between the self-resonance of a large capacitor and that of a small one, the large one is inductive and the small one capacitive: they form a parallel resonance with a peak of impedance, an *anti-resonance*, damped only by the ESR.

**Target impedance.** If the chip asks for $\Delta I$ and may tolerate a ripple $\Delta V$, the supply network must have an impedance below

$$Z_{target} = \frac{\Delta V}{\Delta I} \tag{2}$$

at every frequency of the burst, from the slowest repetition to $1/(\pi t_r)$.

**First droop.** A step $\Delta I$ drawn from the capacitor $C$ through the feed $L_p$ is the step response of an $LC$ circuit (chapter 2.5): the voltage falls by

$$\Delta V_{pk} \approx \Delta I\,\sqrt{\frac{L_p}{C}} \tag{3}$$

within a quarter of a period, $\tfrac{\pi}{2}\sqrt{L_pC}$. $N$ capacitors in parallel give $L_p/N$ and $NC$: the droop falls as $1/N$.

**Ground bounce.** When $n$ outputs switch together, the current $n\,\Delta I_o$ changes in $t_r$ in the inductance $L_g$ of the ground lead (a pin and its bond wire):

$$V_{bounce} = L_g\,\frac{n\,\Delta I_o}{t_r} \tag{4}$$

It lifts the ground of the chip above that of the board by this voltage, and a quiet output sees it as a pulse.

## Compute

The impedance of the network from 100 kHz to 100 MHz: first the bulk capacitor and $N$ small ones, then with the middle one too. For each configuration, the smallest $N$ that keeps $|Z|$ under the target of (2), $Z_{target} = \Delta V/\Delta I = 0.33\ \mathrm{V}/1\ \mathrm{A} = 0.33\ \Omega$.

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vdd = 3.3;  dI = 1;  Zt = 0.1*Vdd/dI;
function z = zb(C, R, L, w)
  z = R + 1i*w*L + 1./(1i*w*C);
end
function Z = pdn(w, N, three)
  Y = 1./zb(10e-6, 10e-3, 5e-9, w) + N./zb(100e-9, 20e-3, 1e-9, w);
  if three, Y = Y + 1./zb(1e-6, 15e-3, 2e-9, w); end
  Z = 1./Y;
end
f = logspace(5, 8, 1500);  w = 2*pi*f;
z1 = abs(zb(100e-9, 20e-3, 1e-9, w));  [zmin, imin] = min(z1);
printf('one 100 nF: minimum %.4f ohm at %.2f MHz (formula %.2f MHz); bulk alone resonates at %.3f MHz\n', zmin, f(imin)/1e6, 1/(2*pi*sqrt(1e-9*100e-9))/1e6, 1/(2*pi*sqrt(5e-9*10e-6))/1e6)
printf('target impedance %.3f ohm\n', Zt)
N2 = 0;  N3 = 0;
for N = 1:40
  if N2 == 0 && max(abs(pdn(w, N, 0))) < Zt, N2 = N; end
  if N3 == 0 && max(abs(pdn(w, N, 1))) < Zt, N3 = N; end
end
a1 = abs(pdn(w, 1, 0));  [pk1, ipk] = max(a1);
printf('bulk + 1 small: peak %.3f ohm at %.2f MHz (anti-resonance)\n', pk1, f(ipk)/1e6)
printf('smallest N under the target: two stages N = %d (peak %.3f), three stages N = %d (peak %.3f)\n', N2, max(abs(pdn(w, N2, 0))), N3, max(abs(pdn(w, N3, 1))))
figure
loglog(f/1e6, abs(pdn(w, 1, 0)), 'Color', gray, 'LineWidth', 1.5); hold on
loglog(f/1e6, abs(pdn(w, N2, 0)), 'Color', blue, 'LineWidth', 2)
loglog(f/1e6, abs(pdn(w, N3, 1)), 'Color', orange, 'LineWidth', 2)
loglog([0.1 100], [Zt Zt], 'Color', gray, 'LineStyle', '--')
xlabel('frequency (MHz)'); ylabel('|Z| seen by the chip (ohm)'); title('A ladder of values flattens the impedance'); legend('bulk + 1 small', 'bulk + N small', 'bulk + middle + N small', 'target')
```

```text
one 100 nF: minimum 0.0200 ohm at 15.90 MHz (formula 15.92 MHz); bulk alone resonates at 0.712 MHz
target impedance 0.330 ohm
bulk + 1 small: peak 1.378 ohm at 6.53 MHz (anti-resonance)
smallest N under the target: two stages N = 12 (peak 0.317), three stages N = 2 (peak 0.238)
```

![Figure 2](lesson.m_images/cell-004-1.png)

One capacitor of 100 nF has its minimum, the ESR of 20 mΩ, at 15.9 MHz. The bulk capacitor alone is capacitive up to 0.71 MHz and inductive above: with a single small capacitor in parallel the network has an anti-resonance of 1.38 Ω at 6.5 MHz, four times the target. Two stages need 12 small capacitors to get under 0.33 Ω; with a middle capacitor, which fills the gap with an ESL between the two, two small ones are enough. That is the reason why boards carry capacitors in **decades of values**, and why the number of the smallest ones is set by the inductance and not by the capacitance.

### The first droop

A burst of 1 A in 1 ns from the capacitors through the feed. The simulation steps $L\,di/dt = V_{dd} - R_p i - v$, $C\,dv/dt = i - i_{load}$ with 10 ps steps, for $N = 1$, 2 and 4 small capacitors (the feed inductance seen by the capacitors is $L_p/N$ and its resistance $R_p/N$).

```matlab
function [t, v] = droop(N, dI)
  L = 5e-9/N;  C = 100e-9*N;  Rp = 10e-3/N;  dt = 10e-12;  tr = 1e-9;
  n = 40000;  t = (0:n-1)*dt;  v = zeros(1, n);  v(1) = 3.3;  i = 0;
  for k = 1:n-1
    il = dI*min(1, t(k)/tr);
    i = i + dt/L*(3.3 - Rp*i - v(k));
    v(k+1) = v(k) + dt/C*(i - il);
  end
end
Ns = [1 2 4];  dr = zeros(1, 3);
for j = 1:3
  [t, v] = droop(Ns(j), dI);
  dr(j) = 3.3 - min(v);
  printf('N = %d: droop %.4f V (formula (3): %.4f V), lowest point at %.1f ns\n', Ns(j), dr(j), dI*sqrt(5e-9/Ns(j)/(100e-9*Ns(j))), t(find(v == min(v), 1))*1e9)
end
[tA, vA] = droop(1, dI);  [tB, vB] = droop(4, dI);
figure
plot(tA*1e9, vA, 'Color', blue, 'LineWidth', 2); hold on
plot(tB*1e9, vB, 'Color', orange, 'LineWidth', 2)
xlabel('time (ns)'); ylabel('supply at the chip (V)'); title('Four capacitors: a quarter of the droop'); legend('N = 1', 'N = 4')
```

```text
N = 1: droop 0.2258 V (formula (3): 0.2236 V), lowest point at 36.1 ns
N = 2: droop 0.1129 V (formula (3): 0.1118 V), lowest point at 36.1 ns
N = 4: droop 0.0564 V (formula (3): 0.0559 V), lowest point at 36.1 ns
```

![Figure 3](lesson.m_images/cell-006-1.png)

The droop agrees with (3) within about 1 % and falls to a half and a quarter with two and four capacitors. For one capacitor, $\sqrt{L_p/C} = 0.22\ \Omega$ is under the target of 0.33 Ω, so the first droop of 0.23 V is inside the allowed 0.33 V: the first droop is not what fails with one capacitor, the anti-resonance is.

### Ground bounce

Formula (4) for $L_g = 5$ nH of the ground lead and one output pin of 20 mA in 1 ns. The noise margin that the quiet outputs can tolerate is **chosen** as 0.55 V.

```matlab
Lg = 5e-9;  dIo = 20e-3;  tr = 1e-9;  margin = 0.55;
bounce = @(n, L) L*n*dIo/tr;
printf('8 outputs, Lg = 5 nH: %.3f V; two ground pins (2.5 nH): %.3f V; edge of 2 ns: %.3f V\n', bounce(8, Lg), bounce(8, Lg/2), Lg*8*dIo/(2*tr))
nmax5 = floor(margin/bounce(1, Lg));  nmax25 = floor(margin/bounce(1, Lg/2));
printf('outputs that can switch together under %.2f V: %d with one ground pin, %d with two\n', margin, nmax5, nmax25)
n = 1:16;
figure
plot(n, bounce(n, Lg), 'Color', blue, 'LineWidth', 2); hold on
plot(n, bounce(n, Lg/2), 'Color', orange, 'LineWidth', 2)
plot([1 16], [margin margin], 'Color', gray, 'LineStyle', '--')
xlabel('outputs switching together'); ylabel('ground bounce (V)'); title('Halving the ground inductance doubles the outputs'); legend('Lg = 5 nH', 'Lg = 2.5 nH', 'margin')
```

```text
8 outputs, Lg = 5 nH: 0.800 V; two ground pins (2.5 nH): 0.400 V; edge of 2 ns: 0.400 V
outputs that can switch together under 0.55 V: 5 with one ground pin, 11 with two
```

![Figure 4](lesson.m_images/cell-008-1.png)

Eight outputs of 20 mA in 1 ns through 5 nH lift the ground of the chip by 0.8 V: more than the margin. Two ground pins (half the inductance) or an edge twice as slow halve it. Each output allows 0.1 V, so five can switch together on one pin and eleven on two.

## Check

```matlab
assert(abs(f(imin)/(1/(2*pi*sqrt(1e-9*100e-9))) - 1) < 0.015 && abs(zmin/20e-3 - 1) < 0.01, '(1) self-resonance and ESR')
assert(N2 == 12 && N3 == 2, 'smallest N under the target')
assert(pk1 > 4*Zt && abs(f(ipk)/1e6 - 6.5) < 0.5, 'anti-resonance of one small capacitor')
assert(max(abs(dr./[0.2236 0.1118 0.0559] - 1)) < 0.03, '(3)')
assert(abs(dr(1)/dr(3)/4 - 1) < 0.03, 'the droop falls as 1/N')
assert(abs(bounce(8, Lg) - 0.8) < 1e-9 && nmax5 == 5 && nmax25 == 11, '(4)')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

A decoupling capacitor is a series $R$–$L$–$C$: capacitive up to $1/(2\pi\sqrt{L_{ESL}C})$ and inductive above. With a 5 nH feed, a burst of 1 A in 1 ns costs $\Delta I\sqrt{L_p/C}$: 0.23 V from one 100 nF capacitor, a quarter of that from four. The impedance seen by the chip has anti-resonances between capacitors of different size (1.4 Ω at 6.5 MHz for the bulk and one small one); with a target of 0.33 Ω, twelve small capacitors do it with two stages and two with three. At the pins, $n$ outputs switching together lift the ground by $L_g\,n\,\Delta I_o/t_r$: 0.8 V for eight with a 5 nH ground, halved by a second ground pin.

## Limits

- ESR and ESL are constants; a ceramic capacitor loses capacitance with the DC bias and with temperature, and the ESL depends on the footprint and on the vias, all of it ignored here.
- The planes of the board, which add a capacitance and a very low inductance between supply and ground, are not in the model. In a real board they are the first stage of the ladder at the highest frequencies.
- The target impedance (2) is a rule for a load that is broadband; a chip with its burst at a known frequency is better checked at that frequency.
- The ground lead is a single inductance; the real one has mutual inductance with the neighbouring leads, which is what limits the benefit of more ground pins.
- The simulation is a time stepping of the equations of chapter 2.7 with a small step; with 10 ps against a period of 140 ns it is accurate to better than the lesson needs.

## Exercises

1. What is the self-resonance of a 10 nF capacitor with $L_{ESL} = 2$ nH?
2. A chip draws 0.5 A and may tolerate 100 mV. What is the target impedance, and which $N$ of 100 nF capacitors with a feed of 5 nH gives $\sqrt{L/C}$ under it?
3. A bus of 16 outputs of 8 mA switches in 2 ns through a ground inductance of 6 nH. How large is the bounce?

### Solutions

1. $f_r = 1/(2\pi\sqrt{2\cdot10^{-9}\cdot10^{-8}}) = 1/(2\pi\cdot4.47\cdot10^{-9}) = 35.6$ MHz.
2. $Z_{target} = 0.1/0.5 = 0.2$ Ω. With $N$ capacitors, $\sqrt{L_p/(N^2 C)} = 0.2236/N$ Ω is under 0.2 Ω for $N \ge 2$.
3. $V = L\,n\,\Delta I_o/t_r = 6\text{ nH}\cdot16\cdot8\text{ mA}/2\text{ ns} = 0.384$ V.
