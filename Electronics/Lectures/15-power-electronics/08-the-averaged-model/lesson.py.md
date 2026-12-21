# 15.8 The averaged model

**Question.** Why does the output of a boost first go down when we ask for more?

**You need:** [chapter 4.9](../../04-poles-zeros-and-frequency-response/09-phase-delay-and-right-half-plane-zeros/lesson.m.md) and [chapter 15.4](../04-boost-and-buck-boost/lesson.m.md). **You get:** the averaged model, its small-signal transfer function and the right-half-plane zero.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $V_{in}$ | | 12 V |
| $L, C, R$ | | 1 mH, 100 µF, 10 Ω |
| $D$ | | 0.5, then 0.55 |
| $f$ | | 100 kHz |

## Equations

If the circuit moves slowly compared with the switching period, average the two configurations:

$$\dot{\bar x} = \big(dA_{on} + (1-d)A_{off}\big)\bar x + b \tag{1}$$

For the boost, with $d' = 1-d$: $L\dot i = V_{in} - d'v$, $C\dot v = d'i - v/R$. Linearising around an operating point,

$$\frac{\hat v(s)}{\hat d(s)} = \frac{V_o}{d'}\;\frac{1 - \dfrac{sL}{d'^2R}}{1 + \dfrac{sL}{d'^2R} + \dfrac{s^2LC}{d'^2}} \tag{2}$$

The numerator has a zero in the **right half plane**, at $\omega_z = d'^2R/L$: more duty means less time feeding the output, so it dips before it rises.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt
from scipy.linalg import expm
from scipy.integrate import solve_ivp

BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
Vt = 8.617333262e-5 * 300
```

```python
# exact solution of a circuit that alternates between x' = A1 x + b1 (fraction D of the period) and x' = A2 x + b2
def switched(A1, b1, A2, b2, D, T, periods, steps, x0):
    n = len(x0)
    n1 = max(1, int(round(D*steps)))
    n2 = max(1, steps - n1)

    def step(A, b, h):
        Z = np.zeros((n + 1, n + 1))
        Z[:n, :n] = A
        Z[:n, n] = b
        M = expm(Z*h)
        return M[:n, :n], M[:n, n], h

    one, two = step(A1, b1, D*T/n1), step(A2, b2, (1 - D)*T/n2)
    x = np.zeros((n, periods*(n1 + n2) + 1))
    t = np.zeros(periods*(n1 + n2) + 1)
    x[:, 0] = x0
    now = np.array(x0, dtype=float)
    k = 0
    for p in range(periods):
        for j in range(n1 + n2):
            Md, v, h = one if j < n1 else two
            now = Md @ now + v
            x[:, k + 1] = now
            t[k + 1] = t[k] + h
            k += 1
    return t, x
```

```python
Vin, L, C, R, T, D1, D2 = 12, 1e-3, 100e-6, 10, 10e-6, 0.5, 0.55
Aon = np.array([[0, 0], [0, -1/(R*C)]])
Aoff = np.array([[0, -1/L], [1/C, -1/(R*C)]])
b = np.array([Vin/L, 0])
x0 = [Vin/((1 - D1)**2*R), Vin/(1 - D1)]
t1, x1 = switched(Aon, b, Aoff, b, D1, T, 300, 20, x0)
t2, x2 = switched(Aon, b, Aoff, b, D2, T, 900, 20, x1[:, -1])
t = np.concatenate([t1, t1[-1] + t2[1:]])
x = np.array([np.concatenate([x1[k], x2[k][1:]]) for k in range(2)])
```

```python
def rhs(tt, z):
    off = 1 - D1 - 0.05*(tt > 3e-3)
    return [(Vin - off*z[1])/L, (off*z[0] - z[1]/R)/C]

sol = solve_ivp(rhs, (0, 12e-3), x0, rtol=1e-7, max_step=2e-5)
ta, za = sol.t, sol.y
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.plot(1e3*t, x[1], color=GRAY, label='switched'); plt.plot(1e3*ta, za[1], color=BLUE, linewidth=2, label='averaged'); plt.ylabel('output (V)'); plt.title('A step of duty cycle at 3 ms'); plt.legend(loc='lower right')
plt.subplot(2, 1, 2); plt.plot(1e3*t, x[0], color=GRAY); plt.plot(1e3*ta, za[0], color=ORANGE, linewidth=2); plt.ylabel('inductor current (A)'); plt.xlabel('time (ms)')
plt.show()
before = za[1][ta > 2.9e-3][0]
print(f'before = {before:.4f}')
dip = np.min(za[1][(ta > 3e-3) & (ta < 3.5e-3)]) - before
print(f'dip = {dip:.4f}')
after = za[1][-1]
print(f'after = {after:.4f}')
```

![Figure 1](lesson.py_images/cell-007-1.png)

```text
before = 24.0000
dip = -0.3909
after = 26.6588
```

### The transfer function

```python
d = 1 - D1
Vo = Vin/d
num = Vo/d*np.array([-L/(d**2*R), 1])
den = [L*C/d**2, L/(d**2*R), 1]
zero = np.real(np.roots(num))[0]
print(f'zero = {zero:.4f}')
w = np.logspace(1, 5, 500)
H = np.polyval(num, 1j*w)/np.polyval(den, 1j*w)
ph = np.cumsum(np.append(np.angle(H[0]), np.angle(H[1:]/H[:-1])))*180/np.pi
plt.figure(figsize=(6.2, 5.2))
plt.subplot(2, 1, 1); plt.semilogx(w, 20*np.log10(np.abs(H)), color=BLUE, linewidth=2); plt.ylabel('dB'); plt.title('Duty cycle to output')
plt.subplot(2, 1, 2); plt.semilogx(w, ph, color=ORANGE, linewidth=2); plt.ylabel('phase (deg)'); plt.xlabel('rad/s')
plt.show()
```

![Figure 2](lesson.py_images/cell-009-1.png)

```text
zero = 2500.0000
```

## Check

The averaged model follows the switched one, dips first, and settles at the new ratio.

```python
assert np.max(np.abs(np.interp(ta, t, x[1]) - za[1])) < 0.8, '(1)'
assert dip < -0.1 and after > before + 1.5, 'initial inverse response'
assert abs(zero - (1 - D1)**2*R/L) < 1e-6 and zero > 0, 'RHP zero'
assert ph[-1] < -240, 'phase'
print('all checks passed')
```

```text
all checks passed
```

### Answer

To raise the output the switch must stay closed longer, and during that time the capacitor gets nothing. The zero adds phase lag while the gain rises: the loop must be slow compared with it.

## Limits

- **Averaging loses the ripple** and is valid well below the switching frequency.
- The zero moves with load and duty cycle: design for the worst case.

## Exercises

1. Zero frequency in hertz?
2. At what load does it get lowest?
3. Why has the buck no such zero?

### Solutions

```python
print(f'1.  {zero/(2*np.pi):.0f} Hz')
print('2.  at the heaviest load (smallest R)')
print('3.  its switch connects the source to the output filter directly')
```

```text
1.  398 Hz
2.  at the heaviest load (smallest R)
3.  its switch connects the source to the output filter directly
```

## Summary

- Average the states; linearise; watch for the RHP zero.

**Next:** [chapter 15.9](../09-controlling-a-converter/lesson.m.md).

**Further reading** (not consulted while writing this lesson). R. W. Erickson, D. Maksimović, *Fundamentals of Power Electronics*, 3rd ed., Springer, 2020.
