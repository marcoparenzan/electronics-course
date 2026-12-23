# 23.4 Surge suppression: TVS diodes, varistors and resettable fuses

**Question.** A surge of 2 kV from a source of 2 Ω reaches the 230 V mains input of a device, and one of 100 V from 2 Ω reaches a 5 V data line. What does a varistor across the mains and a TVS diode across the data line clamp them to, what current do they take and what energy must they absorb? And a resettable fuse (a PTC) in series with a 12 V load, what current does it hold, how long does it take to trip at 10 A, and what does it do afterwards?

**You need:** [chapter 5.5](../../05-diodes/05-zener-clippers-clamps-leds/lesson.m.md), [chapter 22.5](../../22-components-and-wiring/05-switches-and-contact-bounce/lesson.m.md) and [chapter 22.8](../../22-components-and-wiring/08-fuses-and-breakers/lesson.m.md). **You get:** the clamping curves of a varistor (a power law) and of a TVS diode (a breakdown voltage and a dynamic resistance), the load line of a surge with the impedance of its source, the peak current, voltage and energy of a double-exponential pulse, and the thermal model of a PTC fuse.

## The circuit

A surge source (an open-circuit voltage $V_s(t)$ and a series impedance $Z_s$) feeds the protected input, with the suppressor in parallel. For the PTC: a supply, the PTC in series and a load.

| Symbol | Meaning | Value |
|---|---|---|
| surge | MOV case, TVS case | 2 kV / 2 Ω on 230 V mains; 100 V / 2 Ω on a 5 V line |
| pulse shape | $e^{-t/\tau_2} - e^{-t/\tau_1}$, $\tau_1$, $\tau_2$ | 2 µs, 20 µs (peak at 5.1 µs, half value at 21 µs: close to the 8/20 µs standard pulse, not identical) |
| MOV | $V_{1mA}$, exponent $\alpha$ | 430 V, 25 (for 275 V RMS) |
| TVS | breakdown, dynamic resistance, stand-off | 6.8 V, 0.15 Ω, 5.8 V |
| PTC | cold resistance, switching temperature, heat loss, heat capacity | 0.2 Ω, 125 °C, 0.01 W/K, 0.5 J/K |
| load | 12 V, 10 A in the fault | |

All the parameters are **chosen for the lesson** (they have the order of magnitude of a 14 mm varistor, a 400 W TVS and a 2 A resettable fuse, but not the values of a particular part); the pulse shape is a standard form, not a measured one.

```matlab
schematic({
  'vsource 0,3 0,8 Vs(t)'
  'resistor 0,8 4,8 Zs'
  'wire 4,8 8,8'
  'resistor 8,8 8,3 TVS / MOV'
  'wire 0,3 8,3'
  'ground 0,3'
}, 'A surge source with its impedance, and the suppressor across the input it protects')
```

![Figure 1](lesson.m_images/cell-001-1.svg)

## Equations

**Varistor (MOV).** A power law, symmetric in the sign: $V(I) = V_{1mA}\,(I/1\ \mathrm{mA})^{1/\alpha}$. At low voltage the current is leakage; at 100 times the current the voltage has risen only by $100^{1/\alpha}$ (20 % for $\alpha = 25$).

**TVS diode.** An avalanche diode: $V(I) = V_{BR} + R_d\,I$ above the breakdown voltage; the clamping voltage depends on the dynamic resistance.

**Load line.** With the source $V_s$ and the impedance $Z_s$, the device current is the solution of

$$V_s - Z_s I = V_{dev}(I) \tag{1}$$

(the surge current is *limited by the source*, not by the device) and at every instant of the pulse $V_s(t) = V_{pk}\,k\,(e^{-t/\tau_2} - e^{-t/\tau_1})$. The energy to be absorbed is $W = \int V\,I\,dt$ and the peak power $\max V\,I$: they are what the datasheet rates, in joules for a varistor and in watts for a pulse of given shape for a TVS.

**Clamp factor.** The ratio of the clamping voltage to the working voltage, here $V_{max}/V_{rms}$.

**PTC fuse.** Its resistance is small when cold and jumps by several orders of magnitude at the switching temperature. The heat balance is $C_{th}\,dT/dt = I^2R - U(T - T_a)$, so the hold current is $I_h = \sqrt{U(T_{sw} - T_a)/R_{cold}}$, and after tripping it dissipates just $U(T_{sw} - T_a)$ at the voltage across it, which fixes its hot resistance $R_{hot} = V^2/[U(T_{sw}-T_a)]$.

## Compute

The static curves, the two surges, and the PTC.

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
V1 = 430;  al = 25;  Vbr = 6.8;  Rd = 0.15;
vmov = @(I) V1*(I/1e-3).^(1/al);
vtvs = @(I) Vbr + Rd*I;
printf('MOV: %.0f V at 1 mA, %.0f V at 1 A, %.0f V at 100 A, %.0f V at 1 kA   (the peak of the 230 V mains is %.0f V)\n', vmov(1e-3), vmov(1), vmov(100), vmov(1e3), 230*sqrt(2))
printf('TVS: %.1f V at 1 A, %.1f V at 10 A, %.1f V at 50 A\n', vtvs(1), vtvs(10), vtvs(50))
t1 = 2e-6;  t2 = 20e-6;  tpk = log(t2/t1)*t1*t2/(t2 - t1);
sh = @(t) (exp(-t/t2) - exp(-t/t1))/(exp(-tpk/t2) - exp(-tpk/t1));
tt = (0:0.25:200)*1e-6;  sv = sh(tt);  [pk, kk] = max(sv);  half = tt(find(sv(kk:end) < 0.5, 1) + kk - 1);
printf('pulse shape: peak at %.2f us, half value at %.1f us\n', tpk*1e6, half*1e6)
function I = loadline(Vs, Zs, dev)
  lo = 0;  hi = max(Vs, 0)/Zs;
  for j = 1:60
    mid = (lo + hi)/2;
    if dev(mid) < Vs - Zs*mid, lo = mid; else hi = mid; end
  end
  I = (lo + hi)/2;
end
function r = surge(Vpk, Zs, dev, sh, dt, n)
  W = 0;  Ip = 0;  Vc = 0;  Pp = 0;
  for k = 1:n
    t = (k - 0.5)*dt;  Vs = Vpk*sh(t);
    if Vs > 0
      I = loadline(Vs, Zs, dev);  V = dev(I);
      W = W + V*I*dt;  Ip = max(Ip, I);  Vc = max(Vc, V);  Pp = max(Pp, V*I);
    end
  end
  r = [Ip Vc W Pp];
end
a = surge(2000, 2, vmov, sh, 0.5e-6, 400);
b = surge(100, 2, vtvs, sh, 0.5e-6, 400);
printf('MOV  on 2 kV / 2 ohm: peak current %.0f A, clamp %.0f V (clamp factor %.2f vs the 325 V peak), energy %.1f J, peak power %.0f kW\n', a(1), a(2), a(2)/325, a(3), a(4)/1e3)
printf('TVS  on 100 V / 2 ohm: peak current %.1f A, clamp %.1f V (%.1f times the 5 V), energy %.1f mJ, peak power %.0f W\n', b(1), b(2), b(2)/5, 1e3*b(3), b(4))
Rc = 0.2;  U = 0.01;  Ts = 125;  Ta = 25;  Cth = 0.5;  Vsup = 12;
Ih = sqrt(U*(Ts - Ta)/Rc);  Rhot = Vsup^2/(U*(Ts - Ta));
function tt = ttrip(I, Rc, U, Ts, Ta, Cth)
  T = Ta;  tt = 0;  dt = 1e-3;
  while T < Ts && tt < 1e4
    T = T + dt*(I^2*Rc - U*(T - Ta))/Cth;  tt = tt + dt;
  end
end
printf('PTC: hold current %.2f A; trip time %.2f s at 10 A, %.1f s at 4 A, %.0f s at 2.5 A; hot resistance at 12 V %.0f ohm -> stays tripped at %.0f mA and %.0f mW\n', Ih, ttrip(10, Rc, U, Ts, Ta, Cth), ttrip(4, Rc, U, Ts, Ta, Cth), ttrip(2.5, Rc, U, Ts, Ta, Cth), Rhot, 1e3*Vsup/Rhot, 1e3*Vsup^2/Rhot)
Ig = logspace(-3, 3, 80);
figure
loglog(Ig, vmov(Ig), 'Color', blue, 'LineWidth', 2); hold on
loglog(Ig, vtvs(Ig), 'Color', orange, 'LineWidth', 2)
loglog([1e-3 1e3], [325 325], '--', 'Color', gray)
xlabel('current (A)'); ylabel('voltage (V)'); title('A varistor is a power law, a TVS diode a voltage plus a resistance'); legend('varistor 275 V', 'TVS 6.8 V', 'peak of the mains')
```

```text
MOV: 430 V at 1 mA, 567 V at 1 A, 682 V at 100 A, 747 V at 1 kA   (the peak of the 230 V mains is 325 V)
TVS: 7.0 V at 1 A, 8.3 V at 10 A, 14.3 V at 50 A
pulse shape: peak at 5.12 us, half value at 21.2 us
MOV  on 2 kV / 2 ohm: peak current 633 A, clamp 734 V (clamp factor 2.26 vs the 325 V peak), energy 6.5 J, peak power 464 kW
TVS  on 100 V / 2 ohm: peak current 43.3 A, clamp 13.3 V (2.7 times the 5 V), energy 10.3 mJ, peak power 576 W
PTC: hold current 2.24 A; trip time 2.56 s at 10 A, 18.7 s at 4 A, 80 s at 2.5 A; hot resistance at 12 V 144 ohm -> stays tripped at 83 mA and 1000 mW
```

![Figure 2](lesson.m_images/cell-004-1.png)

The varistor leaves the 230 V line alone (it is a leakage under 430 V at 1 mA) and above that its voltage rises slowly with the current: 567 V at 1 A, 682 V at 100 A, 747 V at 1 kA. The 2 kV surge from 2 Ω could push 1000 A; the varistor takes 633 A (the source impedance limits the current, not the device), clamps at **734 V**, 2.3 times the peak of the mains, and absorbs 6.5 J with a peak power of 464 kW for a few microseconds: the energy, not the power, is what the part must be rated for. The TVS diode on the data line is at 7.0 V with 1 A, 14.3 V with 50 A; the 100 V surge from 2 Ω gives 43 A and a clamp of **13.3 V**, 2.7 times the 5 V of the line, with 10 mJ and a peak of 576 W. A clamp at 13 V is no protection for an input that tolerates 7 V: the surge has to be limited upstream by a series resistance or inductance. The resettable fuse holds 2.24 A; at 10 A it trips in 2.6 s (the simple estimate $C_{th}\Delta T/I^2R = 2.5$ s), at 4 A in 19 s, at 2.5 A, only 12 % over its hold current, in 80 s. Once tripped it takes 1 W at 12 V, keeps the circuit at 83 mA (hot resistance 144 Ω), and stays tripped until the power is removed.

## Check

```matlab
assert(abs(vmov(1e-3) - 430) < 1e-9 && abs(vmov(100)/vmov(1) - 100^(1/al)) < 1e-9 && abs(vtvs(10) - 8.3) < 1e-9, 'clamping curves')
assert(abs(tpk*1e6 - 5.12) < 0.01 && abs(half*1e6 - 21.2) < 0.3, 'pulse shape')
assert(a(1) < 2000/2 && abs(2000*sh(tpk) - 2*a(1) - vmov(a(1))) < 5 && a(2) < 800 && a(2) > 700, 'MOV load line at the peak')
assert(a(3) > 5 && a(3) < 8 && b(3) > 8e-3 && b(3) < 13e-3, 'energies')
assert(b(2) > Vbr && abs(b(2) - (Vbr + Rd*b(1))) < 1e-9 && b(2)/5 > 2, 'TVS clamp is more than twice the line voltage')
assert(abs(Ih - 2.236) < 0.001 && abs(Rhot - 144) < 1e-9 && abs(ttrip(10, Rc, U, Ts, Ta, Cth)/(Cth*(Ts - Ta)/(100*Rc)) - 1) < 0.1, 'PTC')
assert(ttrip(4, Rc, U, Ts, Ta, Cth) > 5*ttrip(10, Rc, U, Ts, Ta, Cth) && ttrip(2.5, Rc, U, Ts, Ta, Cth) > ttrip(4, Rc, U, Ts, Ta, Cth), 'trip time falls with the current')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

A surge suppressor is a voltage clamp whose current is set by the source: a varistor follows a power law ($V \propto I^{1/25}$), a TVS diode a breakdown voltage plus a small resistance, and both are rated by the *energy* (joules) or the peak power they absorb in a standard pulse. The varistor takes 633 A and keeps the mains below 734 V with 6.5 J; the TVS takes 43 A and clamps at 13 V with 10 mJ. The clamp factor (2.3 and 2.7 here) is what the protected circuit must withstand, and it decides between the two. The resettable fuse is not a clamp but a thermal switch: it holds below 2.2 A, trips at higher currents in a time that falls as $1/I^2$ and keeps the fault current at a trickle until the supply is removed.

## Limits

- The varistor wears out: every surge lowers its clamping voltage a little, and the leakage rises, so its life is a number of pulses of a given energy. A varistor on the mains needs a thermal fuse for the end of life.
- The TVS diode has a capacitance of tens to hundreds of picofarads: on a fast data line a low-capacitance part, or a diode bridge to the supply, is used.
- The surge is not a source with a constant impedance (a lightning surge has a different shape from the one of a switching transient), and the standard waves (8/20 µs current, 1.2/50 µs voltage) are applied in a combination.
- Layout matters as much as the part: 10 nH of lead inductance with a $dI/dt$ of 100 A/µs adds 1 V; the suppressor goes at the entry point of the line, with short leads, before the filter.
- A PTC has a hold and a trip current that depend on the ambient temperature (it holds less at 60 °C) and its resistance in the cold state is not zero: it drops a voltage in normal operation.
- Gas discharge tubes and spark gaps take much more energy than a varistor, but ignite slower and keep a follow-on current.

## Exercises

1. What voltage does the varistor give at 10 A?
2. A TVS has $V_{BR}$ = 6.8 V and $R_d$ = 0.15 Ω: what current makes the clamp reach 12 V?
3. A PTC has a cold resistance of 0.5 Ω and a heat loss of 0.02 W/K; it switches at 100 °C in a 25 °C ambient. What is its hold current?

### Solutions

1. $430\cdot(10/10^{-3})^{1/25} = 430\cdot10^{4/25} = 430\cdot1.445 = 621$ V.
2. $I = (12 - 6.8)/0.15 = 34.7$ A.
3. $I_h = \sqrt{0.02\cdot75/0.5} = \sqrt{3} = 1.73$ A.
