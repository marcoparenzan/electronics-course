# 25.5 Hall and reed sensors

**Question.** A current through a thin slab in a magnetic field makes a small voltage across it: how large, and how is it turned into a linear sensor, into a switch with a hysteresis, into a current sensor and a speed sensor? How does a pair of iron reeds in a glass tube do the same job without any electronics, and what distance of a magnet does each need?

**You need:** [chapter 1.1](../../01-circuits-constant-in-time/01-charge-current-voltage-power/lesson.m.md) (charge, current and voltage) and [chapter 18.3](../../18-sensors-measurement-and-tolerances/03-averaging-and-the-noise-floor/lesson.m.md) (noise). **You get:** the Hall voltage of a plate, a linear ratiometric sensor with its resolution, the operate and release distance of a switch with a hysteresis and of a reed, the field of a wire for a current sensor, and the two ways of measuring a speed from the pulses.

## The circuit

A Hall plate fed with a current, its two output contacts on the sides; in the integrated sensor an amplifier and a comparator follow.

| Symbol | Meaning | Value |
|---|---|---|
| $n$, $t$ | carrier density, thickness of the plate | 5·10²¹ m⁻³, 0.1 mm |
| $I$ | bias current | 5 mA |
| $S$ | linear sensor (ratiometric) | 25 mV/mT around $V_{cc}/2$ = 2.5 V |
| $B_{op}$, $B_{rp}$ | switch: operate, release | 20 mT, 10 mT |
| $B(z)$ | magnet on its axis | $B_0/(1 + z/z_0)^3$, $B_0$ = 300 mT, $z_0$ = 8 mm |
| AT | reed: pull-in, drop-out | 20 AT, 10 AT |
| $N$ | turns of the test coil | 500 |
| teeth | gear for the speed sensor | 20 |

The plate density, the magnet and the sensitivities are **chosen for the lesson**, of the order of the real parts.

```matlab
schematic({
  'vsource 0,3 0,8 5 V'
  'wire 0,8 4,8'
  'resistor 4,8 4,3 Rplate 1 kohm'
  'wire 0,3 4,3'
  'ground 0,3'
}, 'The plate of a Hall sensor: the bias current is set by a resistor')
```

![Figure 1](lesson.m_images/cell-001-1.svg)

## Equations

**Hall voltage.** Carriers drifting along the plate are pushed to a side by the field; the voltage between the sides is

$$V_H = \frac{I B}{n q t} \tag{1}$$

so a thin plate with few carriers is sensitive, and the voltage is proportional to the bias current: a *ratiometric* sensor follows its supply.

**Field of a magnet** on its axis: a rapid fall with the distance, approximately $B_0/(1 + z/z_0)^3$ (a dipole). A switch with $B_{op}$ and $B_{rp}$ operates and releases at

$$z = z_0\left[(B_0/B)^{1/3} - 1\right] \tag{2}$$

and the difference of the two distances is the hysteresis in position.

**Field of a wire:** $B = \mu_0 I/(2\pi r)$; a ferrite core around the wire concentrates it by a factor of ten or more.

**Reed.** Two magnetic reeds close when the field they sit in exceeds a pull-in value, given in ampere-turns of a test coil, and open at a lower drop-out value: the hysteresis is built into the contact.

**Speed.** With $p$ pulses per turn at $n$ rpm, $f = pn/60$. Counting during a gate $T_g$ has a resolution of one pulse, $60/(pT_g)$ rpm; measuring the period of one pulse with a clock $f_{clk}$ has a relative resolution $f/f_{clk}$.

## Compute

The Hall voltage, the linear sensor, the distances of the switch and of the reed, the current sensor and the two ways to read a speed.

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
q = 1.602177e-19;  mu0 = 4e-7*pi;
n = 5e21;  t = 1e-4;  I = 5e-3;  B = 0.05;
VH = I*B/(n*q*t);
printf('Hall plate: %.2f mV at 50 mT with 5 mA (%.3f mV/mT; %.3f mV/mT for 1 mA); ratiometric: x %.2f if the supply is 5.5 V instead of 5\n', VH*1e3, VH*1e3/50, VH*1e3/50/5, 5.5/5)
S = 25e-3;  Vcc = 5;  lsb = 5/4096;  sn = 2e-3;
printf('linear sensor: %.3f V at 0, %.3f V at +40 mT, %.3f V at -40 mT; range +-%.0f mT; one 12-bit step %.4f mT, noise %.4f mT rms\n', Vcc/2, Vcc/2 + S*40, Vcc/2 - S*40, (Vcc/2)/S, lsb/S, sn/S)
B0 = 0.3;  z0 = 8;
zf = @(Bt) z0*((B0/Bt)^(1/3) - 1);
zop = zf(0.020);  zrp = zf(0.010);
printf('switch: operates at %.1f mm (B = 20 mT), releases at %.1f mm (10 mT): hysteresis %.1f mm\n', zop, zrp, zrp - zop)
ATp = 20;  ATd = 10;  Nt = 500;
printf('reed: pull-in %.0f mA and drop-out %.0f mA in %d turns; with a field of 3 mT it closes at %.1f mm\n', ATp/Nt*1e3, ATd/Nt*1e3, Nt, zf(0.003))
r = 5e-3;
for Iw = [1 20 100]
  Bw = mu0*Iw/(2*pi*r);
  printf('wire %3d A at 5 mm: %.3f mT, output %.1f mV; with a ferrite core x10: %.1f mV\n', Iw, Bw*1e3, S*Bw*1e3*1e3, S*Bw*1e3*1e3*10)
end
printf('current resolution for 0.08 mT of noise: %.2f A without the core, %.2f A with it\n', (sn/S*1e-3)*2*pi*r/mu0, (sn/S*1e-3)*2*pi*r/mu0/10)
p = 20;  Tg = 0.1;  fclk = 16e6;
for rpm = [60 600 6000]
  f = p*rpm/60;
  printf('%4d rpm: %.0f Hz; gate of %.1f s counts %.0f pulses (resolution %.0f rpm = %.1f %%); period %.3f ms = %.0f counts (resolution %.4f %%)\n', rpm, f, Tg, f*Tg, 60/(p*Tg), 100*60/(p*Tg)/rpm, 1e3/f, fclk/f, 100*f/fclk)
end
z = 0:0.5:40;
figure
semilogy(z, 1e3*B0./(1 + z/z0).^3, 'Color', blue, 'LineWidth', 2); hold on
semilogy(z, 20 + 0*z, 'Color', orange, 'LineWidth', 2)
semilogy(z, 10 + 0*z, 'Color', gray, 'LineWidth', 2)
xlabel('distance (mm)'); ylabel('field (mT)'); title('Magnet on its axis against the operate and release fields'); legend('magnet', 'operate 20 mT', 'release 10 mT')
```

```text
Hall plate: 3.12 mV at 50 mT with 5 mA (0.062 mV/mT; 0.012 mV/mT for 1 mA); ratiometric: x 1.10 if the supply is 5.5 V instead of 5
linear sensor: 2.500 V at 0, 3.500 V at +40 mT, 1.500 V at -40 mT; range +-100 mT; one 12-bit step 0.0488 mT, noise 0.0800 mT rms
switch: operates at 11.7 mm (B = 20 mT), releases at 16.9 mm (10 mT): hysteresis 5.1 mm
reed: pull-in 40 mA and drop-out 20 mA in 500 turns; with a field of 3 mT it closes at 29.1 mm
wire   1 A at 5 mm: 0.040 mT, output 1.0 mV; with a ferrite core x10: 10.0 mV
wire  20 A at 5 mm: 0.800 mT, output 20.0 mV; with a ferrite core x10: 200.0 mV
wire 100 A at 5 mm: 4.000 mT, output 100.0 mV; with a ferrite core x10: 1000.0 mV
current resolution for 0.08 mT of noise: 2.00 A without the core, 0.20 A with it
  60 rpm: 20 Hz; gate of 0.1 s counts 2 pulses (resolution 30 rpm = 50.0 %); period 50.000 ms = 800000 counts (resolution 0.0001 %)
 600 rpm: 200 Hz; gate of 0.1 s counts 20 pulses (resolution 30 rpm = 5.0 %); period 5.000 ms = 80000 counts (resolution 0.0013 %)
6000 rpm: 2000 Hz; gate of 0.1 s counts 200 pulses (resolution 30 rpm = 0.5 %); period 0.500 ms = 8000 counts (resolution 0.0125 %)
```

![Figure 2](lesson.m_images/cell-004-1.png)

The bare plate gives **3.12 mV at 50 mT** with 5 mA (0.062 mV/mT): an amplifier of gain 400 is needed to reach the 25 mV/mT of the linear sensor, which reads 2.500 V at zero field, 3.500 V at +40 mT and 1.500 V at −40 mT over a range of ±100 mT, with a step of the 12-bit converter of 0.049 mT and a noise of 0.08 mT. The magnet is 20 mT at **11.7 mm** (operate) and 10 mT at **16.9 mm** (release): the switch has a hysteresis of **5.1 mm**; a reed that needs 3 mT closes at 29.1 mm, with 40 mA in 500 turns to pull in and 20 mA to drop out. A wire of 20 A at 5 mm makes 0.8 mT and 20 mV; with a core of gain ten 200 mV; the noise of 0.08 mT is 2.0 A without the core and **0.20 A** with it. On the gear of 20 teeth a gate of 0.1 s resolves 30 rpm: **50 % at 60 rpm** and 0.5 % at 6000 rpm; the period of a single pulse measured at 16 MHz resolves 0.0001 % at 60 rpm and 0.013 % at 6000 rpm.

## Check

```matlab
assert(abs(VH*1e3 - 3.12) < 0.01 && abs(5.5/5 - 1.1) < 1e-12, 'Hall voltage')
assert(abs(Vcc/2 + S*40 - 3.5) < 1e-12 && abs(lsb/S - 0.0488) < 1e-4 && abs(sn/S - 0.08) < 1e-9, 'linear sensor')
assert(abs(zop - 11.7) < 0.05 && abs(zrp - 16.9) < 0.05 && abs(zrp - zop - 5.1) < 0.1 && abs(zf(0.003) - 29.1) < 0.1, 'distances')
assert(abs(mu0*20/(2*pi*r)*1e3 - 0.8) < 1e-6 && abs((sn/S*1e-3)*2*pi*r/mu0 - 2) < 1e-9, 'current sensor')
assert(abs(60/(p*Tg) - 30) < 1e-9 && abs(100*60/(p*Tg)/60 - 50) < 1e-9 && abs(fclk/(p*60/60) - 800000) < 1e-6, 'speed')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

The Hall voltage is $IB/(nqt)$: a few millivolts for tens of millitesla, which an amplifier brings to a linear output of 25 mV/mT around half the supply, ratiometric to the supply. With a comparator and a hysteresis the same plate is a switch: the magnet operates it at 11.7 mm and releases it at 16.9 mm, so a vibration at the threshold does not make it chatter. A reed does the same with iron and a gas, at 3 mT, without any supply, but with a contact that wears. A Hall plate near a wire reads a current (2 A of resolution bare, 0.2 A with a core) and, facing a gear, a speed: counting pulses in a gate is poor at low speed, where measuring the period of one pulse is much better.

## Limits

- The Hall voltage has an offset (the contacts are never exactly opposite) and a drift with the temperature; integrated sensors chop it (spinning current) and compensate it; the numbers here have neither.
- A magnet on its axis is a dipole only far from it; a real magnet has a field that depends on its shape and on the iron nearby, and the sensor reads *one component* of it.
- Reed contacts bounce (chapter 22.5), have a rating of a few watts and a life that depends on the load, and can be broken by a shock; a current sensor with a core has a hysteresis of the core.
- The speed measurement with the period assumes a constant speed in the period and a clean waveform; the jitter of a gear (tooth errors) is not in the numbers.
- A current sensor does not give isolation unless it is made for it: the clearance and the creepage of the package decide the working voltage (chapter 15.10 for the same problem in a transformer).

## Exercises

1. What is the Hall voltage for a plate with $n$ = 10²² m⁻³, $t$ = 0.1 mm, 2 mA in a field of 0.1 T?
2. At which distance does the switch operate if the magnet is twice as strong ($B_0$ = 600 mT)?
3. What current gives 5 mT at 10 mm from a wire (no core)?

### Solutions

1. $V_H = 2\cdot10^{-3}\cdot0.1/(10^{22}\cdot1.602\cdot10^{-19}\cdot10^{-4}) = 1.25$ mV.
2. $z = 8\,[(600/20)^{1/3} - 1] = 8\,(3.107 - 1) = 16.9$ mm.
3. $I = 2\pi r B/\mu_0 = 2\pi\cdot0.01\cdot0.005/(4\pi\cdot10^{-7}) = 250$ A.
