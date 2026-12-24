# 28.6 Fixed-point arithmetic: Q formats, overflow and integer filters

**Question.** A small microcontroller has no floating-point unit: a number is an integer with an implied binary point (a Q format). How fine is a gain that is stored in 8, 12 or 15 bits, and what happens to the product of two numbers and to a sum that does not fit? How does a first-order filter made with a shift behave when every step is truncated, and how many extra bits does it need to reach its input?

**You need:** [chapter 28.2](../02-the-adc-on-a-microcontroller/lesson.m.md) (the ADC of a microcontroller) and [chapter 13.11](../../13-automatic-control/11-discretisation/lesson.m.md) (discretisation). **You get:** the representation error of a gain in a Q format, the product and the sum in Q15 with wrap and with saturation, the number of samples a 16-bit accumulator can hold, and the steady error of an integer low-pass filter with truncation, with rounding and with extra bits.

## The circuit

There is no circuit: it is a filter in discrete time that runs on integers,

$$y_{n+1} = y_n + \big((x_n - y_n) \gg k\big)$$

which is the first-order low-pass of chapter 13.11 with the coefficient $\alpha = 2^{-k}$ and no multiplication.

| Symbol | Meaning | Value |
|---|---|---|
| Q$m$ | fractional bits of a number | 8, 12, 15 |
| $K_p$, $K_i$ | gains of a controller | 0.3 and 0.01 |
| $k$ | shift of the filter | 4 ($\tau = 16$ samples) |
| $x$ | input of the filter | a step to 100 counts |
| word | accumulator | 16 bits, signed |

The values are **chosen for the lesson**.

## Equations

**Q format.** A number $v$ in Qm is the integer $\mathrm{round}(v\,2^m)$: the step is $2^{-m}$, the relative error of a small gain is large. In a signed 16-bit word with m = 15 the range is $[-1, 1 - 2^{-15}]$.

**Product.** Two Q15 numbers multiplied give a Q30 number: the result is shifted back by 15, $(a\,b) \gg 15$, and only $(-1)(-1) = +1$ does not fit.

**Sum.** A sum that exceeds the word **wraps** (a positive number becomes negative) unless it is **saturated**. $N$ samples of $n$ bits need $n + \lceil\log_2N\rceil$ bits.

**Filter.** With the truncation of the shift the filter stops when $x - y < 2^k$: a steady error of up to $2^k - 1$ counts; with rounding it is up to $2^{k-1} - 1$; if the state is kept with $k$ more bits the error is under one count of the output.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

print('Q   Kp rep.  err (%)   Ki rep.  err (%)')
for m in (8, 12, 15):
    a = round(0.3*2**m); b = round(0.01*2**m)
    print(f'{m:2d}  {a/2**m:7.5f}  {100*(a/2**m/0.3-1):6.2f}  {b/2**m:8.5f}  {100*(b/2**m/0.01-1):6.1f}')

wrap = lambda v: (v + 32768) % 65536 - 32768
sat = lambda v: min(max(v, -32768), 32767)
a = 16384; b = 16384
print(f'0.5*0.5 in Q15: {a*b >> 15} = {(a*b >> 15)/2**15:.4f}')
c = 22938; d = 19661
print(f'0.7 + 0.6: wrap {wrap(c+d)} = {wrap(c+d)/2**15:.4f}, saturate {sat(c+d)} = {sat(c+d)/2**15:.5f}')
print(f'-1 * -1: {(-32768*-32768) >> 15}, saturated {sat((-32768*-32768) >> 15)}')
nmax = 32767 // 1023
print(f'10-bit samples that fit in a 16-bit signed sum: {nmax}; 100 samples of 1023: {100*1023} wraps to {wrap(100*1023)}')

k = 4; x = 100; n = 120
yf = [0]; yr = [0]; ye = [0]
for i in range(n):
    yf.append(yf[-1] + ((x - yf[-1]) >> k))
    yr.append(yr[-1] + ((x - yr[-1] + 2**(k-1)) >> k))
    ye.append(ye[-1] + ((x*2**k - ye[-1]) >> k))
print(f'final: truncated {yf[-1]} (error {x-yf[-1]}), rounded {yr[-1]} (error {x-yr[-1]}), extra bits {ye[-1] >> k} (error {x-(ye[-1] >> k)})')
plt.figure()
plt.plot(range(n+1), yf, color=(0.165, 0.471, 0.839), lw=2)
plt.plot(range(n+1), np.array(ye)/2**k, color=(0.922, 0.408, 0.204), lw=2)
plt.plot(range(n+1), x*np.ones(n+1), color=(0.55, 0.55, 0.55))
plt.xlabel('sample'); plt.ylabel('output (counts)')
plt.title('Integer low-pass: truncated and with 4 extra bits')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
Q   Kp rep.  err (%)   Ki rep.  err (%)
 8  0.30078    0.26   0.01172    17.2
12  0.30005    0.02   0.01001     0.1
15  0.29999   -0.00   0.01001     0.1
0.5*0.5 in Q15: 8192 = 0.2500
0.7 + 0.6: wrap -22937 = -0.7000, saturate 32767 = 0.99997
-1 * -1: 32768, saturated 32767
10-bit samples that fit in a 16-bit signed sum: 32; 100 samples of 1023: 102300 wraps to -28772
final: truncated 85 (error 15), rounded 93 (error 7), extra bits 99 (error 1)
```

The gain $K_p$ = 0.3 is represented with an error of 0.26 % in Q8 and of 0.02 % in Q12, but $K_i$ = 0.01 is stored as 0.01172 in Q8, **17.2 %** too large, and as 0.01001 in Q12 and Q15. In Q15, 0.5·0.5 gives 8192 (0.25); 0.7 + 0.6 **wraps** to −0.7000 and saturated gives 0.99997; $(-1)(-1)$ gives 32768, one more than the largest number, and saturates at 32767. A signed 16-bit sum holds **32** samples of 10 bits; 100 samples of 1023 (102 300) wrap to −28 772. The filter with $k$ = 4 and an input step to 100 ends at **85** with truncation (error 15), at **93** with rounding (error 7) and at **99** with four extra bits (error 1).

## Check

```python
assert abs(round(0.3*2**8)/2**8 - 0.30078) < 1e-5 and abs(round(0.01*2**8)/2**8/0.01 - 1.172) < 0.001 and abs(round(0.01*2**15)/2**15 - 0.01001) < 1e-5, 'gains'
assert (a*b >> 15) == 8192 and wrap(c+d) == -22937 and sat(c+d) == 32767 and ((-32768*-32768) >> 15) == 32768, 'Q15'
assert nmax == 32 and wrap(100*1023) == -28772, 'overflow'
assert yf[-1] == 85 and yr[-1] == 93 and (ye[-1] >> k) == 99, 'filter'
assert yf[-1] == x - (2**k - 1) and yr[-1] == x - (2**(k-1) - 1), 'steady error 2^k - 1 and 2^(k-1) - 1'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A Q format trades range for resolution: the step is $2^{-m}$ and a small gain suffers most (a $K_i$ of 0.01 needs at least 12 bits to be within 0.1 %), so the scale of every variable is chosen with the largest and the smallest value it will take. The product needs a double-width intermediate and a shift; the sum needs a bit for each doubling of the number of terms, or saturation, because a wrap turns a large positive into a large negative, the worst error a control loop can make. An integer filter made of a shift stops short of its input by up to $2^k - 1$ counts; the cure is to keep the state with $k$ more bits than the output (as in the 28.2 oversampling) and to round, if that cannot be done.

## Limits

- The integer filter is the $\alpha = 2^{-k}$ filter only: other coefficients need a multiplication, and the effect of the truncation then depends on the sign and on the size of the error.
- The shift of a negative number rounds towards $-\infty$ in these languages (arithmetic shift), which is a different bias from the division in C for some compilers; the behaviour is that of the compiler and of the instruction set.
- The 16-bit word is a choice; the same effects appear at any width, with the numbers scaled.
- A PID in fixed point also has the **windup** of the integral and the limit cycles of the quantised loop (chapter 13.13), not simulated here.
- A multiplication of two 16-bit numbers needs 32 bits in the intermediate, and its time (cycles of the instruction or of a library) is not in the model.

## Exercises

1. How many bits does a sum of 256 samples of 10 bits need?
2. What is the steady error of the filter with $k$ = 6 and truncation?
3. How many extra bits are needed for a steady error under one count with $k$ = 6?

### Solutions

1. $10 + \log_2256 = 18$ bits.
2. $2^6 - 1 = 63$ counts.
3. Keeping the state with $k$ = 6 extra bits makes the error $(2^6 - 1)$ of the finer count, i.e. below one count of the output.
