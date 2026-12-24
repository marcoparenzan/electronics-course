# 28.3 Interrupts: latency, load and jitter

**Question.** An interrupt service routine (ISR) is entered some cycles after the event, runs, and returns: how much of the processor does an event rate take, and where is the rate that saturates it? What decides the worst latency, and what is lost when the next event arrives before the first is served? How much does the timing jitter of a sample cost in bits?

**You need:** [chapter 28.2](../02-the-adc-on-a-microcontroller/lesson.m.md) (the ADC of a microcontroller) and [chapter 13.10](../../13-automatic-control/10-sampling/lesson.m.md) (sampling). **You get:** the load of an interrupt as a function of the event rate, the worst latency and jitter, the events lost by a one-flag controller, and the signal to noise that the jitter of the sampling instant leaves.

## The circuit

There is no analogue circuit here: a processor with a clock, a periodic event and a second, longer interrupt that the first one has to wait for.

| Symbol | Meaning | Value |
|---|---|---|
| $f_{clk}$ | clock | 16 MHz |
| entry, body, exit | cycles of the ISR | 16, 40, 8 |
| $n_B$ | cycles of the long ISR B (it cannot be interrupted) | 200 |
| $f_B$ | rate of B | 10 kHz |

The cycle counts are **chosen for the lesson**; a real microcontroller states them in its manual and the compiler adds its own.

## Equations

**Time and load.** With $c$ cycles for entry, body and exit, one event takes $t_s = c/f_{clk}$ and the event rate $f$ takes the fraction

$$\text{load} = f\,t_s \tag{1}$$

of the processor; at load 1 it saturates, at $f_{max} = 1/t_s$.

**Latency and jitter.** The delay of the entry is $t_{in} = \text{entry}/f_{clk}$; if the event arrives during a section that cannot be interrupted of duration $t_B$ (another ISR, a critical section), the latency is $t_{in}$ to $t_{in} + t_B$ and the **jitter** is $t_B$.

**Lost events.** If the controller has one flag, an event arriving while the flag is set is lost. With period $T = 1/f$ and worst latency $L$, up to $\lceil L/T\rceil - 1$ events are lost per blocking.

**Jitter in the sample.** A timing error of rms $\sigma_t$ on a sine of frequency $f_{in}$ gives a signal to noise

$$\mathrm{SNR} = -20\log_{10}(2\pi f_{in}\sigma_t) \tag{2}$$

and a uniform jitter of width $t_B$ has $\sigma_t = t_B/\sqrt{12}$.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

fclk = 16e6; ent = 16; bod = 40; ex = 8; nB = 200; fB = 10e3
ts = (ent+bod+ex)/fclk
tin = ent/fclk; tB = nB/fclk
print(f'ISR: {ent+bod+ex} cycles = {ts*1e6:.2f} us, saturation at {1/ts/1e3:.0f} kHz')
print(f'with a body of 8 cycles: {(ent+8+ex)/fclk*1e6:.2f} us, saturation at {fclk/(ent+8+ex)/1e3:.0f} kHz')

print()
print('rate (kHz)  load   T (us)  lost/blocking  worst lost (%)')
for f in (10e3, 50e3, 100e3, 200e3):
    T = 1/f
    lost = max(0, int(np.ceil((tin+tB)/T)) - 1)
    print(f'{f/1e3:9.0f}  {100*f*ts:3.0f}%  {T*1e6:6.1f}  {lost:13d}  {100*lost*fB/f:13.0f}')
print(f'worst latency {(tin+tB)*1e6:.1f} us, jitter {tB*1e6:.1f} us')

print()
sig = tB/np.sqrt(12)
print(f'rms jitter {sig*1e6:.2f} us')
for fi in (10, 100, 1e3, 10e3):
    s = -20*np.log10(2*np.pi*fi*sig)
    print(f'{fi:6.0f} Hz: SNR {s:.1f} dB = {(s-1.76)/6.02:.1f} bits')
fmax = 10**(-(6.02*10+1.76)/20)/(2*np.pi*sig)
print(f'highest input for a 10-bit sample: {fmax:.1f} Hz')
fi = np.logspace(0, 4, 60)
snr = -20*np.log10(2*np.pi*fi*sig)
plt.figure()
plt.semilogx(fi, snr, color=(0.165, 0.471, 0.839), lw=2)
plt.semilogx(fi, (6.02*10+1.76)*np.ones_like(fi), color=(0.55, 0.55, 0.55))
plt.xlabel('input frequency (Hz)'); plt.ylabel('SNR from jitter (dB)')
plt.title('Sampling-instant jitter against the 10-bit limit')
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
ISR: 64 cycles = 4.00 us, saturation at 250 kHz
with a body of 8 cycles: 2.00 us, saturation at 500 kHz

rate (kHz)  load   T (us)  lost/blocking  worst lost (%)
       10    4%   100.0              0              0
       50   20%    20.0              0              0
      100   40%    10.0              1             10
      200   80%     5.0              2             10
worst latency 13.5 us, jitter 12.5 us

rms jitter 3.61 us
    10 Hz: SNR 72.9 dB = 11.8 bits
   100 Hz: SNR 52.9 dB = 8.5 bits
  1000 Hz: SNR 32.9 dB = 5.2 bits
 10000 Hz: SNR 12.9 dB = 1.8 bits
highest input for a 10-bit sample: 35.2 Hz
```

An ISR of 64 cycles takes **4.00 µs** and saturates the processor at **250 kHz**; reduced to a flag of 8 cycles in the body it takes 2 µs and saturates at 500 kHz. The loads are 4 %, 20 %, 40 % and 80 % at 10, 50, 100 and 200 kHz. The worst latency is 13.5 µs, set by the long ISR B (the jitter is its 12.5 µs): nothing is lost at 10 and 50 kHz, and at 100 and 200 kHz one and two events are lost at each blocking, **10 %** of the events in the worst case. A rms jitter of 3.61 µs leaves 72.9 dB at 10 Hz (11.8 bits), 52.9 dB at 100 Hz (8.5 bits), 32.9 dB at 1 kHz (**5.2 bits**) and 12.9 dB at 10 kHz; a 10-bit sample is only possible up to **35.2 Hz**.

## Check

```python
assert abs(ts*1e6 - 4) < 1e-9 and abs(1/ts - 250e3) < 1e-6 and abs(fclk/(ent+8+ex) - 500e3) < 1e-6, 'time and saturation'
assert abs((tin+tB)*1e6 - 13.5) < 1e-9 and abs(tB*1e6 - 12.5) < 1e-9, 'latency and jitter'
assert np.ceil((tin+tB)*100e3) - 1 == 1 and np.ceil((tin+tB)*200e3) - 1 == 2 and np.ceil((tin+tB)*50e3) - 1 == 0, 'lost events'
assert abs(sig*1e6 - 3.608) < 0.001 and abs(-20*np.log10(2*np.pi*1e3*sig) - 32.9) < 0.05 and abs(fmax - 35.2) < 0.1, 'jitter'
print('all checks passed')
```

```text
all checks passed
```

### Answer

An interrupt costs its cycles every time: the load is the rate times the time, and the ceiling of the rate is $1/t_s$, so the body of the ISR must do the least (set a flag, copy a byte) and the rest is left to the main loop. The latency is not the entry only: it is the entry plus the longest section that cannot be interrupted, and that is the jitter; a controller that holds only one pending event loses the others if that time is longer than the period. When the interrupt takes the sample, the jitter is added to the noise as in equation (2) and sets a maximum frequency of the signal (35 Hz here for 10 bits): a hardware trigger (timer to ADC) has no jitter of this kind and is the cure.

## Limits

- The cycle counts are invented; a real ISR also saves and restores registers that the compiler chooses, and the length of an instruction may vary.
- The model has two levels only; with nested priorities the worst latency is the sum over the sources of higher priority, and the analysis is a response-time analysis of the whole system.
- The loss of events is the worst case at one phase; the real fraction depends on how B and the events line up.
- The jitter is taken as uniform and white; in a real system it is a pattern (the beat of two periods) and the spectrum of its error is not flat.
- Flash wait states, caches and a clock that is being changed add to the latency and are not modelled.

## Exercises

1. At what event rate is the processor at 50 % load with the 64-cycle ISR?
2. What rms jitter allows a 10-bit sample of a 1 kHz sine, and how many cycles of 16 MHz is a uniform jitter of that rms?
3. If B is shortened to 50 cycles, how many events are lost at 200 kHz?

### Solutions

1. $0.5/4\,\mu\mathrm{s} = 125$ kHz.
2. $\sigma_t = 10^{-61.96/20}/(2\pi\cdot1000) = 127$ ns; the uniform width is $127\sqrt{12} = 440$ ns, about 7 cycles.
3. $t_B = 3.125\,\mu$s, the worst latency is 4.125 µs, $\lceil4.125/5\rceil - 1 = 0$: none are lost.
