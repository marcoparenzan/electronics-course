# 5.1 Semiconductors and the pn junction

**Question.** A diode lets current through one way only. What happens inside, where two kinds of silicon touch?

**You need:** [chapter 1.1](../../01-circuits-constant-in-time/01-charge-current-voltage-power/lesson.m.md). **You get:** doping, drift and diffusion, the depletion region, the built-in voltage and the capacitance of a junction.

## The junction

| Symbol | Meaning | Value |
|---|---|---|
| $n_i$ | intrinsic carrier density of silicon at 300 K | $10^{16}$ m⁻³ |
| $N_A, N_D$ | acceptors (p side), donors (n side) | $10^{23}$, $10^{22}$ m⁻³ |
| $\varepsilon$ | permittivity of silicon | $11.7\,\varepsilon_0$ |
| $V_t = kT/q$ | thermal voltage | 25.85 mV |
| $W = x_p + x_n$ | width of the depletion region | |

```matlab
schematic({
  'vsource 0,3 0,0 @left V'
  'resistor 0,3 3,3 R'
  'diode 3,3 3,0 D'
  'wire 3,0 0,0'
}, 'The part we are looking inside')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

### Carriers

Pure silicon has as many free electrons as holes, $n = p = n_i$. Doping adds donors or acceptors and changes the balance, but in equilibrium

$$n\,p = n_i^2 \tag{1}$$

### Two ways to move

Carriers **drift** in a field and **diffuse** from where they are many to where they are few. For electrons

$$J_n = q\,\mu_n\,n\,E + q\,D_n\,\frac{dn}{dx}, \qquad D_n = \mu_n V_t \tag{2}$$

### The junction in equilibrium

Electrons diffuse from the n side into the p side, holes the other way. What they leave behind are fixed charged atoms: a positive layer on the n side, a negative one on the p side. Their field pushes carriers back. Balance ($J_n = 0$) in (2) and integration across the junction give the **built-in voltage**

$$V_{bi} = V_t \ln\frac{N_A N_D}{n_i^2} \tag{3}$$

### The depletion approximation

Assume the region $-x_p < x < x_n$ has no free carriers at all. Charge neutrality and Poisson's equation:

$$N_A x_p = N_D x_n, \qquad \frac{dE}{dx} = \frac{\rho}{\varepsilon} \tag{4}$$

The field is a triangle and its area is the voltage across the region, $V_{bi} - V$, with $V$ the applied voltage. So

$$W = \sqrt{\frac{2\varepsilon\,(V_{bi}-V)}{q}\left(\frac1{N_A} + \frac1{N_D}\right)} \tag{5}$$

Reverse voltage ($V<0$) widens the region; forward voltage narrows it and lets carriers diffuse across: current.

### It is also a capacitor

Two layers of opposite charge at a distance $W$:

$$C_j = \frac{\varepsilon A}{W} \tag{6}$$

and it changes with the voltage: the varactor.

## Compute

```matlab
q = 1.602176634e-19;  Vt = 8.617333262e-5*300;  eps = 11.7*8.8541878128e-12;
ni = 1e16;  NA = 1e23;  ND = 1e22;  A = 1e-7;          % area 0.1 mm^2

Vbi = Vt*log(NA*ND/ni^2)
W = @(V) sqrt(2*eps*(Vbi - V)/q*(1/NA + 1/ND));
W0 = W(0);
xn = W0*NA/(NA + ND);  xp = W0*ND/(NA + ND);
printf('W = %.0f nm, of which %.0f nm on the lighter side\n', 1e9*W0, 1e9*xn)
printf('largest field %.1f MV/m\n', 1e-6*q*ND*xn/eps)
```

```text
Vbi = 0.7738
W = 332 nm, of which 302 nm on the lighter side
largest field 4.7 MV/m
```

### Charge, field, potential: two integrations

```matlab
x = linspace(-1.5*xp, 1.2*xn, 20001);  h = x(2) - x(1);
rho = -q*NA*(x > -xp & x < 0) + q*ND*(x >= 0 & x < xn);
E = cumsum(rho)*h/eps;                        % (4)
phi = -cumsum(E)*h;

blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];
figure('Position', [0 0 620 720])
subplot(3,1,1); plot(1e9*x, rho/1e3, 'Color', blue, 'LineWidth', 2); ylabel('charge (kC/m^3)'); title('Charge, field, potential')
subplot(3,1,2); plot(1e9*x, E/1e6, 'Color', orange, 'LineWidth', 2); ylabel('field (MV/m)')
subplot(3,1,3); plot(1e9*x, phi, 'Color', blue, 'LineWidth', 2); ylabel('potential (V)'); xlabel('position (nm)')
```

![Figure 2](lesson.m_images/cell-007-1.png)

```matlab
V = linspace(-10, 0.5, 200);
figure; plot(V, 1e12*eps*A./W(V), 'Color', blue, 'LineWidth', 2)
xlabel('applied voltage (V)'); ylabel('capacitance (pF)'); title('The junction capacitance')
```

![Figure 3](lesson.m_images/cell-008-1.png)

## Check

**First:** the numerical integration must give back $V_{bi}$ and a field that returns to zero. **Second:** the area of the field triangle. **Third:** the minority density from (1) and the neutral sides give back (3): $V_{bi} = V_t\ln(p_{p}/p_{n})$.

```matlab
assert(abs(phi(end) - Vbi) < 1e-3*Vbi, 'potential')
assert(abs(E(end)) < 1e-3*max(abs(E)), 'field returns to zero')
assert(abs(0.5*max(abs(E))*W0 - Vbi) < 1e-3*Vbi, 'triangle')
pn = ni^2/ND;                                 % holes on the n side
assert(abs(Vt*log(NA/pn) - Vbi) < 1e-12, 'mass action')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Diffusion leaves a layer about 330 nm thick with no carriers and a field of several megavolts per metre, holding 0.77 V. A forward voltage lowers this barrier and current flows; a reverse voltage raises it.

## Limits

- **The edges of the region are not sharp**: the depletion approximation is a simplification.
- **0.77 V cannot be measured at the terminals**: the metal contacts have their own voltages that cancel it.
- **$n_i$ doubles about every 8 K**, which is why junctions are so sensitive to temperature.

## Exercises

1. Minority electron density on the p side?
2. Capacitance at −5 V compared with 0 V?
3. $V_{bi}$ if both dopings are ten times higher?

### Solutions

```matlab
printf('1.  %.0e per cubic metre\n', ni^2/NA)
printf('2.  %.2f of the value at 0 V\n', W(0)/W(-5))
printf('3.  %.3f V\n', Vt*log(100*NA*ND/ni^2))
```

```text
1.  1e+09 per cubic metre
2.  0.37 of the value at 0 V
3.  0.893 V
```

## Summary

- $np = n_i^2$; carriers drift and diffuse.
- At the junction a depletion region holds the built-in voltage.
- Its width, and so its capacitance, follows the applied voltage.

**Next:** [chapter 5.2](../02-the-diode-equation-and-the-load-line/lesson.m.md) gives the current.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on semiconductors; any text on semiconductor devices.
