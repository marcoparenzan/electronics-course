# 20.3 Designing an inductor with an air gap

**Question.** A converter needs 100 µH that carries 4 A of direct current and a ripple of 2 A peak to peak (5 A at the peak) without saturating. The core of chapter 20.1 gives 1.4 mH at a tenth of an ampere and nothing at 5 A. How many turns, which air gap, how much copper, and what is stored where?

**You need:** [chapter 20.1](../01-a-core-and-its-saturation/lesson.m.md) and [chapter 20.2](../02-losses-in-a-magnetic-part/lesson.m.md). **You get:** the magnetic circuit with its reluctances, the turns from the flux density, the gap from the inductance, the window of the winding from the current density, and the check by the curve $L_{inc}(i)$ of the gapped core.

## The circuit

The inductor of a buck converter (chapter 15.3) with its specification, and a larger core than before.

| Symbol | Meaning | Value |
|---|---|---|
| $L$ | inductance wanted | 100 µH |
| $I_{dc}$, $\Delta I$, $I_{pk}$ | direct current, ripple, peak | 4 A, 2 A, 5 A |
| $A_e$, $l_e$ | section and path of the core | 100 mm², 70 mm |
| $\mu_r$, $B_{sat}$ | core of chapter 20.1 | 2000, 0.3 T |
| $B_{max}$ | flux density allowed at the peak | 0.25 T |
| $J$, $k_u$ | current density, fill factor of the window | 4 A/mm², 0.4 |
| mean length of a turn | | 60 mm |

The current density and the fill factor are **chosen for the lesson** (common rules of thumb for a part in free air); the core is that of chapter 20.1 and is not a catalogue part.

```python
from circuits import schematic

schematic([
    'terminal 0,5 @left i',
    'inductor 0,5 4,5 L = N^2 / (Rc + Rg)',
    'wire 4,5 6,5',
    'resistor 6,5 6,2 R_cu',
    'ground 6,2',
], 'The inductor and the resistance of its winding')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Magnetic circuit.** The flux $\Phi$ goes through the core and through the gap, in series. Each has a reluctance $\mathcal R = \text{length}/(\mu A_e)$ and the current drives it with the magnetomotive force $N i$:

$$N i = \Phi\,(\mathcal R_c + \mathcal R_g), \quad \mathcal R_c = \frac{l_e}{\mu_0\mu_r A_e}, \quad \mathcal R_g = \frac{l_g}{\mu_0 A_e} \quad\Rightarrow\quad L = \frac{N^2}{\mathcal R_c + \mathcal R_g} \tag{1}$$

**Turns.** At the peak current the flux density is $B = L I_{pk}/(N A_e)$. Asking it to be $B_{max}$:

$$N = \frac{L\,I_{pk}}{B_{max}A_e} \tag{2}$$

**Gap.** Solving (1) for the length of the gap, with $\mathcal R_c$ the reluctance of the core,

$$l_g = \frac{\mu_0 N^2 A_e}{L} - \frac{l_e}{\mu_r} \tag{3}$$

The gap is a fraction $\mathcal R_g/(\mathcal R_g + \mathcal R_c)$ of the total reluctance, and the same fraction of the energy $\tfrac12 L I^2$ is stored in it: **the energy of an inductor is stored in the gap, not in the iron.**

**Copper.** The wire carries $I_{rms} = \sqrt{I_{dc}^2 + \Delta I^2/12}$; its section is $A_{cu} = I_{rms}/J$ and the window must hold $N A_{cu}/k_u$. The product of the core section and of the window needed is the **area product**

$$A_p = A_e A_w = \frac{L\,I_{pk}\,I_{rms}}{B_{max}\,J\,k_u} \tag{4}$$

which is how a core is chosen from a catalogue: the first one whose $A_eA_w$ is larger.

## Compute

The design from (2), (3), (4); then the curve $L_{inc}(i)$ of the gapped core and of the same core without gap. The curve is made parametrically: for each $H$ in the core, the flux density of chapter 20.1 gives $B$, the current is $i = (H l_e + B\,l_g/\mu_0)/N$ and $L_{inc} = N A_e\,dB/di$.

```python
import numpy as np
import matplotlib.pyplot as plt

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
mu0, L, Idc, dI = 4*np.pi*1e-7, 100e-6, 4.0, 2.0
Ipk = Idc + dI/2
Ae, le, mur, Bsat, Bmax, J, ku, mlt = 100e-6, 0.07, 2000, 0.3, 0.25, 4e6, 0.4, 0.06
N = int(np.ceil(L*Ipk/(Bmax*Ae)))
lg = mu0*N**2*Ae/L - le/mur
Rc, Rg = le/(mu0*mur*Ae), lg/(mu0*Ae)
Irms = np.sqrt(Idc**2 + dI**2/12)
Acu = Irms/J
Aw = N*Acu/ku
Rcu = 1.72e-8*N*mlt/Acu
print(f'N = {N} turns, gap {lg*1e3:.4f} mm, L from (1) = {N**2/(Rc + Rg)*1e6:.2f} uH; gap holds {100*Rg/(Rc + Rg):.1f} % of the reluctance and of the energy ({Rg/(Rc + Rg)*0.5*L*Ipk**2*1e3:.3f} mJ of {0.5*L*Ipk**2*1e3:.3f} mJ)')
print(f'Irms = {Irms:.3f} A, copper {Acu*1e6:.3f} mm2, window {Aw*1e6:.1f} mm2, area product {Ae*Aw*1e8:.3f} cm4 (formula (4): {L*Ipk*Irms/(Bmax*J*ku)*1e8:.3f} cm4), Rcu = {Rcu:.4f} ohm, Pcu = {Irms**2*Rcu:.3f} W')
Hs = Bsat/(mu0*mur)
H = np.linspace(0, 3000, 30001)
B = Bsat*np.tanh(H/Hs) + mu0*H
def lcurve(H, B, lg):
    i = (H*le + B*lg/mu0)/N
    Lm = N*Ae*np.diff(B)/np.diff(i)
    return (i[:-1] + i[1:])/2, Lm
i1, L1 = lcurve(H, B, lg)
i2, L2 = lcurve(H, B, 0.0)
k1 = np.argmax(L1 < 0.5*L1[0]); k2 = np.argmax(L2 < 0.5*L2[0]); k5 = np.argmax(i1 >= 5)
print(f'with gap: L = {L1[0]*1e6:.2f} uH at low current, {L1[k5]*1e6:.2f} uH at 5 A, half of it at {i1[k1]:.2f} A; without gap: {L2[0]*1e6:.1f} uH at low current, half of it at {i2[k2]:.3f} A')
plt.figure()
plt.semilogy(i1, L1*1e6, color=BLUE, linewidth=2)
plt.semilogy(i2, L2*1e6, color=ORANGE, linewidth=2)
plt.axis([0, 10, 1, 3000])
plt.xlabel('current (A)'); plt.ylabel('incremental inductance (uH)'); plt.title('The gap makes the inductance constant up to the peak current'); plt.legend(['with the gap', 'no gap'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

```text
N = 20 turns, gap 0.4677 mm, L from (1) = 100.00 uH; gap holds 93.0 % of the reluctance and of the energy (1.163 mJ of 1.250 mJ)
Irms = 4.041 A, copper 1.010 mm2, window 50.5 mm2, area product 0.505 cm4 (formula (4): 0.505 cm4), Rcu = 0.0204 ohm, Pcu = 0.334 W
with gap: L = 100.00 uH at low current, 88.23 uH at 5 A, half of it at 6.26 A; without gap: 1436.9 uH at low current, half of it at 0.368 A
```

Twenty turns and a gap of 0.47 mm make 100 µH; 93 % of the reluctance, and of the 1.25 mJ stored at the peak, is in the gap. The wire needs 1.0 mm² and a window of 50 mm²; the loss is 0.33 W at DC. The gapped core stays near 100 µH over the whole working range and loses 12 % at the peak (the iron is already bending at 0.24 T); half of it is gone at 6.3 A. The same core without a gap has 1.4 mH, but at 0.37 A it has already lost half of it: it cannot carry the 4 A of the converter.

## Check

```python
assert N == 20 and abs(lg - 0.4677e-3) < 1e-6, '(2) and (3)'
assert abs(N**2/(Rc + Rg) - L)/L < 1e-9, '(1)'
assert abs(100*Rg/(Rc + Rg) - 93.0) < 0.2, 'the energy is in the gap'
assert abs(Ae*Aw/(L*Ipk*Irms/(Bmax*J*ku)) - 1) < 1e-9, '(4)'
assert abs(L1[0]/L - 1) < 0.01 and L1[k5] > 0.85*L and 6 < i1[k1] < 6.6, 'gapped core'
assert i2[k2] < 0.45 and L2[0] > 1.3e-3, 'ungapped core'
print('all checks passed')
```

```text
all checks passed
```

### Answer

For 100 µH and 5 A at the peak on a core of 100 mm²: 20 turns (2), a gap of 0.47 mm (3) and a wire of 1 mm² in a window of 50 mm² (4). The gap sets the inductance and stores 93 % of the energy; the core only guides the flux. Without the gap the same 20 turns saturate at 0.4 A.

## Limits

- The gap is taken with a **uniform field**. In a real gap the flux bulges (*fringing*) and the inductance is a few per cent higher; the fringing field also induces eddy currents in the winding close to the gap.
- $B_{max}$ and $J$ are choices, not laws; they depend on the cooling and on the loss of chapter 20.2, which the design does not check.
- The turns are rounded up to an integer, so $B$ at the peak is a little under $B_{max}$, and the gap follows from the integer.
- The mean length of a turn and the fill factor are declared, and the core is not a catalogue part.

## Exercises

1. Redo the design for 200 µH with the same current and core.
2. The core is replaced by one with twice the section (200 mm²), same $L$ and $I_{pk}$. What are $N$ and $l_g$?
3. How much energy is stored in the gap at 5 A?

### Solutions

1. $N = L I_{pk}/(B_{max}A_e) = 40$ turns, and $l_g = \mu_0 N^2 A_e/L - l_e/\mu_r = 4\pi10^{-7}\cdot1600\cdot10^{-4}/(200\cdot10^{-6}) - 0.035\text{ mm} = 1.005 - 0.035 = 0.970$ mm. Twice the inductance needs twice the turns and about twice the gap, and the window grows as $N$.
2. $N = 10$ turns and $l_g = 4\pi10^{-7}\cdot100\cdot2\cdot10^{-4}/(100\cdot10^{-6}) - 0.035\text{ mm} = 0.251 - 0.035 = 0.216$ mm: half the turns, half the gap (and the winding resistance is lower).
3. $\tfrac12 L I_{pk}^2 = 1.25$ mJ in total, of which 93 % is in the gap: 1.16 mJ.
