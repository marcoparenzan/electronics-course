# 12.7 Analogue to digital

**Question.** How much information is lost when a voltage becomes a number?

**You need:** [chapter 12.6](../06-digital-to-analogue/lesson.m.md). **You get:** quantisation noise, the successive-approximation converter, the flash converter.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $N$ | bits | 4 to 12 |
| $V_{FS}$ | full scale | 2.56 V |

```matlab
schematic({
  'terminal 0,3 @left v_{in}'
  'wire 0,3 2.5,3'
  'opamp 4,2.5'
  'wire 5.5,2.5 6.5,2.5'
  'box 6.5,2.5 9.5,2.5 logic'
  'box 3,0 6,0 DAC'
  'wire 8,2.1 8,0'
  'wire 8,0 6,0'
  'wire 3,0 1.5,0'
  'wire 1.5,0 1.5,2'
  'wire 1.5,2 2.5,2'
  'terminal 10.5,2.5 @right code'
  'wire 9.5,2.5 10.5,2.5'
}, 'Successive approximation: comparator, logic, DAC')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

Rounding to the nearest step $\Delta = V_{FS}/2^N$ leaves an error between $\pm\Delta/2$, roughly uniform, with mean square $\Delta^2/12$. For a full-scale sine

$$SNR = 10\log_{10}\frac{(V_{FS}/2)^2/2}{\Delta^2/12} \approx 6.02\,N + 1.76\ \text{dB} \tag{1}$$

Each bit is worth **6 dB**.

A **successive-approximation** converter finds the code one bit at a time, from the most significant, asking the comparator $N$ times. A **flash** converter asks $2^N - 1$ comparators at once.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
VFS = 2.56;
function code = sar(v, N, VFS)
  code = 0;
  for k = N-1:-1:0
    trial = code + 2^k;
    if v >= trial*VFS/2^N
      code = trial;
    end
  end
end
v = 1.7;  code = sar(v, 8, VFS)
reconstructed = code*VFS/256
```

```text
code = 170
reconstructed = 1.7000
```

### The noise

```matlab
t = (0:19999)/20000;
x = (VFS/2)*(1 + 0.999*sin(2*pi*137.31*t));
bits = 4:12;
for m = 1:numel(bits)
  D = VFS/2^bits(m);
  e = min(floor(x/D), 2^bits(m) - 1)*D + D/2 - x;
  snr(m) = 10*log10(var(x, 1)/mean(e.^2));
end
table = [bits; snr; 6.02*bits + 1.76]
D = VFS/16;  e = floor(x/D)*D + D/2 - x;
figure('Position', [0 0 620 520])
subplot(2,1,1); plot(t(1:400), x(1:400), 'Color', gray); hold on; plot(t(1:400), x(1:400) + e(1:400), 'Color', blue, 'LineWidth', 2); ylabel('V'); title('4 bits: signal, steps and error')
subplot(2,1,2); plot(t(1:400), 1e3*e(1:400), 'Color', orange); ylabel('error (mV)'); xlabel('time (s)')
```

```text
table =

 Columns 1 through 8

    4.0000    5.0000    6.0000    7.0000    8.0000    9.0000   10.0000   11.0000
   25.3542   31.5451   37.7037   43.8391   49.9524   56.0234   62.0069   67.9527
   25.8400   31.8600   37.8800   43.9000   49.9200   55.9400   61.9600   67.9800

 Column 9

   12.0000
   73.9827
   74.0000
```

![Figure 2](lesson.m_images/cell-008-1.png)

### The flash converter

```matlab
levels = (1:7)*VFS/8;
therm = double(1.7 > levels)
flashCode = sum(therm)
```

```text
therm =

     1     1     1     1     1     0     0

flashCode = 5
```

## Check

The measured signal-to-noise ratio follows (1), and both converters give the truncated value of the input.

```matlab
assert(code == floor(v/VFS*256) && flashCode == floor(v/VFS*8), 'codes')
assert(max(abs(snr - (6.02*bits + 1.76))) < 0.5, '(1)')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

An error of at most half a step, which behaves as noise of power $\Delta^2/12$: 6 dB of signal-to-noise per bit.

## Limits

- **A real converter has less** than its nominal bits (effective number of bits).
- Sampling in time is the other half: chapter 13.10.

## Exercises

1. SNR of an ideal 16-bit converter?
2. Comparators in an 8-bit flash?
3. Effective bits if the measured SNR is 62 dB?

### Solutions

```matlab
printf('1.  %.0f dB\n', 6.02*16 + 1.76)
printf('2.  %d\n', 2^8 - 1)
printf('3.  %.1f\n', (62 - 1.76)/6.02)
```

```text
1.  98 dB
2.  255
3.  10.0
```

## Summary

- 6 dB per bit.
- SAR: $N$ steps; flash: $2^N-1$ comparators.

**Next:** part 13, automatic control.

**Further reading** (not consulted while writing this lesson). P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016, on digital electronics.
