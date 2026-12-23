# 23.3 Triacs, dv/dt and snubbers

**Question.** A triac switches the inductive load of chapter 23.2. At the end of each half cycle its current falls to zero and the mains voltage, up to 260 V, appears across it at once. How fast does it rise with no protection, and does it trigger the triac again by itself? What does an RC snubber of 100 nF and 330 Ω do to the rate of rise and to the peak voltage? And what does the snubber cost in leakage and at turn-on?

**You need:** [chapter 23.1](../01-the-scr-and-the-latch/lesson.m.md), [chapter 23.2](../02-phase-control-of-an-ac-load/lesson.m.md) and [chapter 2.5](../../02-circuits-with-memory/05-rlc-oscillation-and-damping/lesson.m.md). **You get:** the displacement current $C_j\,dv/dt$ that can trigger a thyristor without a gate, the second-order circuit of load inductance and snubber that sets the rate of rise, the choice of the snubber resistor, and its leakage and discharge currents.

## The circuit

The mains (a step of $V_0$ after the current has stopped) in series with the load $R$, $L$, and across the triac a junction capacitance and the snubber.

| Symbol | Meaning | Value |
|---|---|---|
| $V_0$ | voltage across the triac when the current stops | 260 V |
| $R$, $L$ | load (the 60° motor of 23.2) | 23 Ω, 127 mH |
| $C_j$ | capacitance of the junction | 50 pF |
| $I_{th}$ | displacement current that triggers the device without a gate | 2 mA |
| $(dv/dt)_c$ | rated commutating $dv/dt$ | 20 V/µs |
| $C_s$, $R_s$ | snubber | 100 nF, 330 Ω |
| $V_{pk}$, $f$ | mains | 325 V, 50 Hz |

The junction capacitance, the trigger current and the rated $dv/dt$ are **chosen for the lesson** (a typical sensitive-gate triac; the datasheet gives them, with the dependence on the temperature).

```matlab
schematic({
  'vsource 0,3 0,8 V0'
  'resistor 0,8 3,8 R'
  'inductor 3,8 6,8 L'
  'resistor 6,8 9,8 Rs'
  'capacitor 9,8 9,3 Cs'
  'wire 0,3 9,3'
  'ground 0,3'
}, 'After the current stops: the load inductance and the snubber form a second-order circuit')
```

![Figure 1](lesson.m_images/cell-001-1.svg)

## Equations

**False triggering.** A rate of rise $dv/dt$ across the junction capacitance makes the current $i = C_j\,dv/dt$ flow in the gate region, as if it were gate current: above $I_{th}$ the device turns on with no gate:

$$\left(\frac{dv}{dt}\right)_{crit} = \frac{I_{th}}{C_j} \tag{1}$$

**The circuit after the current stops.** The source $V_0$ drives $R$, $L$ and the capacitor $C$ (the junction or the snubber) with $R_s$ in series:

$$L\frac{di}{dt} = V_0 - Ri - v_T,\qquad C\frac{dv_C}{dt} = i,\qquad v_T = v_C + R_s i \tag{2}$$

with the natural frequency $\omega_0 = 1/\sqrt{LC}$ and the damping $\zeta = \tfrac12(R + R_s)\sqrt{C/L}$. With little damping the voltage across the triac rises as $V_0(1 - \cos\omega_0t)$, with the peak slope $V_0\,\omega_0$ and the peak value $2V_0$:

$$\left(\frac{dv}{dt}\right)_{max} \approx V_0\,\omega_0 = \frac{V_0}{\sqrt{LC}} \tag{3}$$

**The snubber** thus lowers the rate by the square root of its capacitance; its resistor limits the discharge current when the triac fires ($V/R_s$) and damps the peak, but a large $R_s$ adds a step $R_s\,i$ to $v_T$.

**Cost.** In the off state the mains pushes $I = V\omega C_s$ through the snubber and the load.

## Compute

The rate of rise and the peak voltage for the junction alone and for several snubbers.

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
V0 = 260;  R = 23;  L = 0.127;  Cj = 50e-12;  Ith = 2e-3;  Vpk = 325;  f = 50;
function r = commut(Cs, Rs, V0, R, L)
  w0 = 1/sqrt(L*Cs);  T = 6*pi/w0;  dt = min(1/w0/200, 1e-6);  n = round(T/dt);
  i = 0;  vc = 0;  dvmax = 0;  pk = 0;
  for k = 1:n
    vt = vc + Rs*i;
    i = i + dt*(V0 - R*i - vt)/L;  vc = vc + dt*i/Cs;
    vt2 = vc + Rs*i;
    dvmax = max(dvmax, (vt2 - vt)/dt);  pk = max(pk, vt2);
  end
  r = [dvmax*1e-6 pk];
end
printf('critical dv/dt = Ith/Cj = %.0f V/us\n', 1e-6*Ith/Cj)
cfg = [50e-12 0; 100e-9 0; 100e-9 100; 100e-9 330; 100e-9 1500; 47e-9 330];
for k = 1:6
  Cs = cfg(k, 1);  Rs = cfg(k, 2);  r = commut(Cs, Rs, V0, R, L);
  w0 = 1/sqrt(L*Cs);  zeta = 0.5*(R + Rs)*sqrt(Cs/L);  verdict = 'ok';
  if Cj*r(1)*1e6 > Ith, verdict = 'FALSE TRIGGER'; end
  printf('C = %7.2f nF, Rs = %5.0f ohm: zeta %.3f, dv/dt max %7.2f V/us (V0 w0 = %.2f), peak %.0f V, junction current %.3f mA -> %s\n', Cs*1e9, Rs, zeta, r(1), V0*w0*1e-6, r(2), 1e3*Cj*r(1)*1e6, verdict)
end
Cs = 100e-9;  Rs = 330;
Ileak = Vpk/sqrt(2)*2*pi*f*Cs;
printf('snubber 100 nF + 330 ohm: leakage in the off state %.2f mA RMS; discharge current at turn-on at the peak %.2f A; energy per turn-on %.2f mJ\n', 1e3*Ileak, Vpk/Rs, 0.5e3*Cs*Vpk^2)
Cg = logspace(-9, -6, 40);  dvs = zeros(1, 40);
for k = 1:40, r = commut(Cg(k), Rs, V0, R, L);  dvs(k) = r(1); end
Cmin = V0^2/(L*(20e6)^2);
printf('smallest snubber capacitance for 20 V/us (V0^2 / (L (dv/dt)^2)): %.2f nF\n', 1e9*Cmin)
figure
loglog(Cg*1e9, dvs, 'Color', blue, 'LineWidth', 2); hold on
loglog(Cg*1e9, V0./sqrt(L*Cg)*1e-6, '--', 'Color', gray, 'LineWidth', 1.5)
loglog([1 1000], [20 20], 'Color', orange, 'LineWidth', 2)
xlabel('snubber capacitance (nF)'); ylabel('peak dv/dt (V/us)'); title('The rate of rise falls as 1/sqrt(C)'); legend('simulation, Rs = 330 ohm', 'V0 / sqrt(LC)', 'rating 20 V/us')
```

```text
critical dv/dt = Ith/Cj = 40 V/us
C =    0.05 nF, Rs =     0 ohm: zeta 0.000, dv/dt max  103.14 V/us (V0 w0 = 103.18), peak 520 V, junction current 5.157 mA -> FALSE TRIGGER
C =  100.00 nF, Rs =     0 ohm: zeta 0.010, dv/dt max    2.27 V/us (V0 w0 = 2.31), peak 512 V, junction current 0.114 mA -> ok
C =  100.00 nF, Rs =   100 ohm: zeta 0.055, dv/dt max    2.13 V/us (V0 w0 = 2.31), peak 480 V, junction current 0.107 mA -> ok
C =  100.00 nF, Rs =   330 ohm: zeta 0.157, dv/dt max    1.93 V/us (V0 w0 = 2.31), peak 425 V, junction current 0.096 mA -> ok
C =  100.00 nF, Rs =  1500 ohm: zeta 0.676, dv/dt max    3.08 V/us (V0 w0 = 2.31), peak 315 V, junction current 0.154 mA -> ok
C =   47.00 nF, Rs =   330 ohm: zeta 0.107, dv/dt max    2.93 V/us (V0 w0 = 3.37), peak 449 V, junction current 0.147 mA -> ok
snubber 100 nF + 330 ohm: leakage in the off state 7.22 mA RMS; discharge current at turn-on at the peak 0.98 A; energy per turn-on 5.28 mJ
smallest snubber capacitance for 20 V/us (V0^2 / (L (dv/dt)^2)): 1.33 nF
```

![Figure 2](lesson.m_images/cell-004-1.png)

The critical rate of the junction is 40 V/µs. With the triac alone (50 pF) the load inductance rings with the junction at 400 krad/s: the voltage rises at 103 V/µs, more than twice the critical rate and five times the rating, the displacement current is 5.2 mA against 2 mA and the triac **triggers by itself** at every half cycle: the control is lost. With 100 nF across it the rate is 2.3 V/µs (the formula $V_0/\sqrt{LC}$ gives 2.31), 50 times smaller. Without a resistor the peak is 512 V, twice the step; the resistor damps it: 425 V with 330 Ω and 315 V with 1.5 kΩ, but a large resistor adds the step $R_s i$ and the rate rises again to 3.1 V/µs. The minimum capacitance for the 20 V/µs of the rating is 1.3 nF; 100 nF leaves a margin of 10. The cost: 7.2 mA RMS of leakage through the snubber at 230 V (a glow on a small load, or a buzz in a relay in series), an energy of 5.3 mJ dissipated at each turn-on and a peak discharge current of 0.98 A, which the gate region must stand.

## Check

```matlab
r0 = commut(Cj, 0, V0, R, L);  r1 = commut(100e-9, 330, V0, R, L);  r2 = commut(100e-9, 1500, V0, R, L);  r3 = commut(100e-9, 0, V0, R, L);
assert(abs(r0(1) - V0/sqrt(L*Cj)*1e-6) < 0.02*r0(1) && Cj*r0(1)*1e6 > Ith && r0(1) > 20, 'the unprotected triac triggers')
assert(r1(1) < 20 && Cj*r1(1)*1e6 < Ith/10 && abs(r3(1) - V0/sqrt(L*100e-9)*1e-6) < 0.05*r3(1), 'the snubber brings the rate under the rating')
assert(r1(2) < r3(2) && r2(2) < r1(2) && r2(1) > r1(1), 'the resistor damps the peak but raises the rate')
assert(abs(1e3*Ileak - 7.22) < 0.02 && abs(Cmin*1e9 - 1.33) < 0.02, 'cost and minimum')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

When the current of an inductive load stops, the full line voltage appears across the triac at once, and the inductance of the load with the capacitance of the device rings: the rate of rise is $V_0/\sqrt{LC}$, 103 V/µs for the bare junction. A rate above $I_{th}/C_j$ (40 V/µs) turns the device on through its own capacitance, so the triac does not turn off. A snubber (100 nF with 330 Ω) takes the rate to 2 V/µs and the peak to 425 V; the resistor limits the turn-on discharge and damps the ring, and its value is a compromise (too small: a high peak, too large: a step in the voltage). The price is a leakage current in the off state and a discharge pulse at each turn-on.

## Limits

- The commutating $dv/dt$ in a datasheet is lower than the static one and falls with the temperature and with the current just before the turn-off ($di/dt$): a motor at full load is the hard case.
- The load was taken as a constant $R$-$L$; a motor has also a back-EMF that changes $V_0$, and a transformer may saturate (chapter 20.1).
- A zero-crossing switching (solid-state relay) avoids most of the problem for resistive loads; the optocoupler triac drivers have their own $dv/dt$ ratings.
- The leakage through the snubber is dangerous for a load that needs very little current (an LED lamp, a relay): a bleeder resistor or a smaller snubber is needed.
- Four-quadrant operation: a triac triggers with a gate current of either polarity in either direction of the main current; the sensitivities differ by quadrant and the datasheet lists them.

## Exercises

1. What snubber capacitance holds the rate to 5 V/µs for $V_0$ = 260 V and $L$ = 127 mH?
2. What is the natural frequency of $L$ = 127 mH with 100 nF?
3. How much current passes through a snubber of 47 nF at 230 V, 50 Hz?

### Solutions

1. $C > V_0^2/(L\,(dv/dt)^2) = 67\,600/(0.127\cdot2.5\cdot10^{13}) = 21$ nF.
2. $\omega_0 = 1/\sqrt{0.127\cdot10^{-7}} = 8.9\cdot10^3$ rad/s, 1.4 kHz.
3. $I = 230\cdot314\cdot47\cdot10^{-9} = 3.4$ mA.
