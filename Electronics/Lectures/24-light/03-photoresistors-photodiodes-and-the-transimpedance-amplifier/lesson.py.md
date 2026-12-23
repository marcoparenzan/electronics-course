# 24.3 Photoresistors, photodiodes and the transimpedance amplifier

**Question.** A photoresistor (10 kΩ at 10 lux) in a divider from 5 V: which fixed resistor centres the output on 100 lux, and what is the output at 1, 10, 100 and 1000 lux? A photodiode gives 0.5 A/W: with a transimpedance amplifier of 1 MΩ, what is the output for 1 µW, how much bandwidth does it have, how large must the feedback capacitor be to avoid peaking, and what is the smallest power it can see?

**You need:** [chapter 10.1](../../10-operational-amplifiers/01-the-ideal-op-amp/lesson.m.md), [chapter 9.6](../../09-feedback-and-stability/06-gain-margin-and-phase-margin/lesson.m.md) and [chapter 24.2](../02-driving-leds/lesson.m.md). **You get:** the power law of a photoresistor and its divider, the responsivity of a photodiode from the quantum efficiency, its two modes (photovoltaic and photoconductive) and the junction capacitance, the transfer function of a transimpedance amplifier with the input capacitance and the op-amp bandwidth, the compensation capacitor, and the noise floor of the photodiode and the feedback resistor.

## The circuit

A divider with a photoresistor; and a photodiode at the inverting input of an op-amp with a feedback resistor $R_f$ and a capacitor $C_f$.

| Symbol | Meaning | Value |
|---|---|---|
| photoresistor | $R_{10}$ at 10 lux, exponent $\gamma$, supply | 10 kΩ, 0.7, 5 V |
| photodiode | quantum efficiency $\eta$, wavelength | 0.8, 850 nm |
| $C_j$ | junction capacitance at 0 V, at −5 V | 45 pF, 16 pF (with 5 pF of amplifier input) |
| $R_f$ | feedback resistor | 1 MΩ |
| op-amp | gain-bandwidth product | 10 MHz |
| $I_d$ | dark current at −5 V | 1 nA |
| $T$ | temperature | 300 K |

The photoresistor's law and the capacitances are **chosen for the lesson**, of the order of a cadmium-sulphide cell and a small silicon photodiode; the datasheet gives them.

```python
from circuits import schematic

schematic([
    'diode 1.8,0 1.8,2.5 photodiode',
    'wire 1.8,2.5 2.5,2.5',
    'wire 1.8,2.5 1.8,4',
    'resistor 1.8,4 5.5,4 Rf',
    'wire 5.5,4 5.5,2',
    'wire 1.8,4 1.8,5.5',
    'capacitor 1.8,5.5 5.5,5.5 Cf',
    'wire 5.5,5.5 5.5,4',
    'opamp 4,2',
    'wire 2.5,1.5 2.5,0',
    'wire 5.5,2 6.5,2',
    'wire 0,0 2.5,0',
    'ground 0,0',
], 'The transimpedance amplifier: the photodiode current flows through Rf, the output is I x Rf')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Photoresistor.** $R(E) = R_{10}\,(E/10\ \mathrm{lux})^{-\gamma}$. In a divider with a fixed resistor $R_1$ to the supply, $V_{out} = V_s\,R_1/(R_1 + R(E))$ (the output rises with the light); the fixed resistor equal to $R$ at the centre of the range gives the middle of the supply there, and the best slope.

**Photodiode.** Each absorbed photon of energy $hc/\lambda$ gives an electron with probability $\eta$:

$$S = \frac{I_{ph}}{P} = \frac{\eta\,q\,\lambda}{hc} \tag{1}$$

(0.55 A/W at 850 nm for $\eta$ = 0.8). In the **photovoltaic** mode (no bias) the open-circuit voltage is logarithmic, $V_{oc} = nV_T\ln(I_{ph}/I_s + 1)$; in the **photoconductive** mode (reverse bias) the current is linear and the capacitance, $C_j(V) = C_0/\sqrt{1 + V/0.7}$, is lower.

**Transimpedance amplifier.** The current $I$ from the photodiode (capacitance $C_{in}$ at the node) flows through $Z_f = R_f/(1 + sR_fC_f)$ and the op-amp has the gain $A = \omega_t/s$:

$$\frac{V_{out}}{I} = -\frac{Z_f}{1 + (1 + sC_{in}Z_f)/A} \tag{2}$$

The input capacitance and $R_f$ form a pole in the loop that peaks the response. A capacitor

$$C_f = \sqrt{\frac{C_{in}}{2\pi R_f f_t}} \tag{3}$$

gives a flat (Butterworth) response with $f_{-3dB} = \sqrt{f_t/(2\pi R_fC_{in})}$.

**Noise.** The feedback resistor makes the current noise $\sqrt{4kT/R_f}$ and the dark current the shot noise $\sqrt{2qI_d}$, per root hertz. The **noise equivalent power** is their sum in power divided by $S$.

## Compute

The photoresistor in its divider; the photodiode and the transimpedance amplifier with three feedback capacitors.

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
R10, gam, Vs = 1e4, 0.7, 5.0
Rl = lambda E: R10*(E/10.0)**(-gam)
R1 = Rl(100)
print(f'photoresistor: R = {Rl(1):.0f} ohm at 1 lux, {Rl(10):.0f} at 10, {Rl(100):.0f} at 100, {Rl(1000):.0f} at 1000; fixed resistor for the centre at 100 lux: {R1:.0f} ohm')
for E in (1, 10, 100, 1000):
    print(f'  {E:5d} lux: Vout = {Vs*R1/(R1 + Rl(E)):.3f} V')
h, c, q, kB = 6.62607e-34, 2.99792458e8, 1.602177e-19, 1.380649e-23
eta, lam = 0.8, 850e-9; S = eta*q*lam/(h*c)
print(f'photodiode: responsivity {S:.3f} A/W at 850 nm; 1 uW gives {1e9*S*1e-6:.0f} nA')
Is, Vt = 1e-9, 0.02585
print(f'photovoltaic mode (Is = 1 nA, n = 1): Voc = {1e3*Vt*np.log(1e-9/Is + 1):.0f} mV at 1 nA, {1e3*Vt*np.log(1e-6/Is + 1):.0f} mV at 1 uA, {1e3*Vt*np.log(1e-3/Is + 1):.0f} mV at 1 mA: {1e3*Vt*np.log(10):.0f} mV per decade')
Cj = lambda V: 45e-12/np.sqrt(1 + V/0.7)
print(f'junction capacitance: {1e12*Cj(0):.1f} pF at 0 V, {1e12*Cj(5):.1f} pF at -5 V')
Rf, ft = 1e6, 10e6; wt = 2*np.pi*ft
Cin0 = 45e-12 + 5e-12; Cin5 = Cj(5) + 5e-12
def tia(f, Rf, Cf, Cin):
    s = 1j*2*np.pi*f; Zf = Rf/(1 + s*Rf*Cf)
    return np.abs(-Zf/(1 + (1 + s*Cin*Zf)/(wt/s)))
f = np.logspace(3, 7, 2000)
Cfopt = np.sqrt(Cin0/(2*np.pi*Rf*ft))
print(f'Cin = {1e12*Cin0:.0f} pF at 0 V: Cf optimum {1e12*Cfopt:.2f} pF, ideal bandwidth {1e-3*np.sqrt(ft/(2*np.pi*Rf*Cin0)):.0f} kHz; Cin = {1e12*Cin5:.0f} pF at -5 V: Cf {1e12*np.sqrt(Cin5/(2*np.pi*Rf*ft)):.2f} pF, bandwidth {1e-3*np.sqrt(ft/(2*np.pi*Rf*Cin5)):.0f} kHz')
cfs = [0.0, Cfopt, 2*Cfopt]; names = ['Cf = 0', 'Cf optimum', 'Cf = 2 x optimum']
for nm, cf in zip(names, cfs):
    m = tia(f, Rf, cf, Cin0); pk = m.max()/Rf; i3 = int(np.argmax((m < Rf/np.sqrt(2)) & (f > 1e4)))
    print(f'{nm:<17}: peak {20*np.log10(pk):.2f} dB above the DC gain, -3 dB at {1e-3*f[i3]:.0f} kHz')
print(f'output for 1 uW: {S*1e-6*Rf:.2f} V')
bw = np.sqrt(ft/(2*np.pi*Rf*Cin0))
inj = np.sqrt(4*kB*300/Rf); ish = np.sqrt(2*q*1e-9)
print(f'noise: Rf {1e12*inj:.3f} pA/rtHz, dark current {1e12*ish:.3f} pA/rtHz; in {1e-3*bw:.0f} kHz: {1e12*inj*np.sqrt(bw):.1f} pA and {1e12*ish*np.sqrt(bw):.1f} pA; NEP = {1e9*np.sqrt(inj**2 + ish**2)*np.sqrt(bw)/S:.3f} nW ({1e12*np.sqrt(inj**2 + ish**2)/S:.3f} pW/rtHz)')
plt.figure()
for cf, clr in zip(cfs, (ORANGE, BLUE, GRAY)):
    plt.semilogx(f, 20*np.log10(tia(f, Rf, cf, Cin0)/Rf), color=clr, linewidth=2)
plt.ylim(-30, 15); plt.xlabel('frequency (Hz)'); plt.ylabel('gain relative to Rf (dB)'); plt.title('The input capacitance peaks the transimpedance amplifier; Cf flattens it'); plt.legend(['Cf = 0', 'Cf optimum', '2 x optimum'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

```text
photoresistor: R = 50119 ohm at 1 lux, 10000 at 10, 1995 at 100, 398 at 1000; fixed resistor for the centre at 100 lux: 1995 ohm
      1 lux: Vout = 0.191 V
     10 lux: Vout = 0.832 V
    100 lux: Vout = 2.500 V
   1000 lux: Vout = 4.168 V
photodiode: responsivity 0.548 A/W at 850 nm; 1 uW gives 548 nA
photovoltaic mode (Is = 1 nA, n = 1): Voc = 18 mV at 1 nA, 179 mV at 1 uA, 357 mV at 1 mA: 60 mV per decade
junction capacitance: 45.0 pF at 0 V, 15.8 pF at -5 V
Cin = 50 pF at 0 V: Cf optimum 0.89 pF, ideal bandwidth 178 kHz; Cin = 21 pF at -5 V: Cf 0.57 pF, bandwidth 277 kHz
Cf = 0           : peak 34.95 dB above the DC gain, -3 dB at 277 kHz
Cf optimum       : peak 1.20 dB above the DC gain, -3 dB at 224 kHz
Cf = 2 x optimum : peak -0.00 dB above the DC gain, -3 dB at 115 kHz
output for 1 uW: 0.55 V
noise: Rf 0.129 pA/rtHz, dark current 0.018 pA/rtHz; in 178 kHz: 54.4 pA and 7.6 pA; NEP = 0.100 nW (0.237 pW/rtHz)
```

The photoresistor goes from 50 kΩ at 1 lux to 0.4 kΩ at 1000 lux, a power law of exponent −0.7; with a fixed resistor of 2.0 kΩ (its value at 100 lux) the output is 0.19 V at 1 lux, 0.83 V at 10, 2.50 V at 100 and 4.17 V at 1000 lux: it covers three decades of light in a 4 V swing, with a slope that is steepest at the centre. The photodiode gives 0.548 A/W at 850 nm, 548 nA for 1 µW; in the photovoltaic mode its voltage rises by 60 mV per decade of current (a logarithmic sensor of large range, but slow), in the photoconductive mode its capacitance falls from 45 pF to 16 pF with 5 V of reverse bias. The transimpedance amplifier with 1 MΩ gives 0.55 V for 1 µW. With the 50 pF of input capacitance (0 V bias) and no $C_f$ the response **peaks by 35 dB**: the amplifier is on the verge of oscillating. With $C_f$ = 0.89 pF the peak is 1.2 dB and the bandwidth about 200 kHz (the ideal 178 kHz); with twice that value the response is flat and the bandwidth 115 kHz. Biasing the diode at −5 V lowers $C_{in}$ to 21 pF and raises the ideal bandwidth to 277 kHz with a $C_f$ of 0.57 pF. The noise of the 1 MΩ is 0.129 pA/√Hz, the shot noise of 1 nA of dark current 0.018 pA/√Hz: in 178 kHz, 54 pA and 8 pA, a noise-equivalent power of 0.10 nW.

## Check

```python
assert abs(R1 - 1995) < 1 and abs(Vs*R1/(R1 + Rl(100)) - 2.5) < 1e-9 and abs(Rl(1)/Rl(1000) - 10**(3*gam)) < 1e-6, 'photoresistor'
assert abs(S - 0.548) < 0.002 and abs(1e3*Vt*np.log(10) - 59.5) < 0.1, 'photodiode'
m0, m1, m2 = tia(f, Rf, 0, Cin0), tia(f, Rf, Cfopt, Cin0), tia(f, Rf, 2*Cfopt, Cin0)
assert 20*np.log10(m0.max()/Rf) > 20 and 20*np.log10(m1.max()/Rf) < 2 and m2.max()/Rf < 1.001, 'peaking'
assert abs(1e12*Cfopt - 0.89) < 0.02 and abs(1e-3*np.sqrt(ft/(2*np.pi*Rf*Cin0)) - 178) < 1, 'optimum Cf and bandwidth'
assert abs(m1[0]/Rf - 1) < 1e-3, 'DC gain is Rf'
assert abs(1e12*inj - 0.129) < 0.002 and abs(1e9*np.sqrt(inj**2 + ish**2)*np.sqrt(bw)/S - 0.100) < 0.005, 'noise'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A photoresistor follows a power law of the light and, in a divider whose fixed resistor equals its value at the centre of the range (2.0 kΩ at 100 lux), turns three decades of light into a swing of 4 V; it is cheap and slow. A photodiode is a current source proportional to the optical power ($S = \eta q\lambda/hc$ = 0.55 A/W): in the photoconductive mode, with reverse bias, it is linear and fast and read by a transimpedance amplifier, whose gain is $R_f$ and whose bandwidth is limited by $\sqrt{f_t/2\pi R_fC_{in}}$. The input capacitance makes the response peak (35 dB without $C_f$): a feedback capacitor of $\sqrt{C_{in}/2\pi R_ff_t}$ (0.9 pF) flattens it. The floor is the noise of $R_f$, about 0.1 nW in the band.

## Limits

- A photoresistor has a memory of the light it saw before (minutes), a response of tens of milliseconds, a temperature coefficient and a spectral response peaked in the green; its exponent changes with the level.
- The responsivity depends on the wavelength (zero beyond 1.1 µm for silicon) and the quantum efficiency on the coating; it is taken as constant here.
- The transfer function (2) assumes a single-pole op-amp; a real one has more poles and an output resistance, which change the optimum $C_f$ by a factor of order one, and the stray capacitance across $R_f$ (0.1 to 0.2 pF) is part of $C_f$.
- A high $R_f$ makes the output sensitive to the leakage on the board and to the offset current of the op-amp; guard rings and a FET input are used.
- The noise has also the voltage noise of the op-amp acting on $C_{in}$, which dominates at high frequency ("noise gain peaking").
- In the photovoltaic mode the diode is nonlinear but has no dark current and less low-frequency noise; solar cells (chapter 16.2) work in that mode.

## Exercises

1. What fixed resistor centres the photoresistor divider on 1000 lux?
2. What is the output of the transimpedance amplifier (1 MΩ) for 5 µW at 850 nm?
3. What $C_f$ and what bandwidth for $R_f$ = 100 kΩ, $C_{in}$ = 20 pF, $f_t$ = 10 MHz?

### Solutions

1. $R(1000) = 10\,\mathrm{k}\Omega\cdot100^{-0.7} = 398$ Ω.
2. $0.548\cdot5\cdot10^{-6}\cdot10^6 = 2.74$ V.
3. $C_f = \sqrt{20\cdot10^{-12}/(2\pi\cdot10^5\cdot10^7)} = 1.8$ pF; the bandwidth is $\sqrt{10^7/(2\pi\cdot10^5\cdot20\cdot10^{-12})} = 892$ kHz.
