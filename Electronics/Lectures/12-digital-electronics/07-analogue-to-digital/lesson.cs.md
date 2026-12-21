# 12.7 Analogue to digital

**Question.** How much information is lost when a voltage becomes a number?

**You need:** [chapter 12.6](../06-digital-to-analogue/lesson.m.md). **You get:** quantisation noise, the successive-approximation converter, the flash converter.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $N$ | bits | 4 to 12 |
| $V_{FS}$ | full scale | 2.56 V |

```ndsharp
Schematic("Successive approximation: comparator, logic, DAC",
    "terminal 0,3 @left v_{in}",
    "wire 0,3 2.5,3",
    "opamp 4,2.5",
    "wire 5.5,2.5 6.5,2.5",
    "box 6.5,2.5 9.5,2.5 logic",
    "box 3,0 6,0 DAC",
    "wire 8,2.1 8,0",
    "wire 8,0 6,0",
    "wire 3,0 1.5,0",
    "wire 1.5,0 1.5,2",
    "wire 1.5,2 2.5,2",
    "terminal 10.5,2.5 @right code",
    "wire 9.5,2.5 10.5,2.5");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

Rounding to the nearest step $\Delta = V_{FS}/2^N$ leaves an error between $\pm\Delta/2$, roughly uniform, with mean square $\Delta^2/12$. For a full-scale sine

$$SNR = 10\log_{10}\frac{(V_{FS}/2)^2/2}{\Delta^2/12} \approx 6.02\,N + 1.76\ \text{dB} \tag{1}$$

Each bit is worth **6 dB**.

A **successive-approximation** converter finds the code one bit at a time, from the most significant, asking the comparator $N$ times. A **flash** converter asks $2^N - 1$ comparators at once.

## Compute

```ndsharp
var Vt = 8.617333262e-5 * 300;
```

```ndsharp
var VFS = 2.56;

int Sar(double v, int N, double VFS)
{
    var code = 0;
    for (int k = N - 1; k >= 0; k--)
    {
        var trial = code + (1 << k);
        if (v >= trial*VFS/(1 << N)) code = trial;
    }
    return code;
}

var v = 1.7;
var code = Sar(v, 8, VFS);
Console.WriteLine($"code = {code}");
var reconstructed = code*VFS/256;
Console.WriteLine($"reconstructed = {reconstructed:F4}");
```

```text
code = 170
reconstructed = 1.7000
```

### The noise

```ndsharp
var t = Arange(20000).Map(k => k/20000);
var x = t.Map(u => (VFS/2)*(1 + 0.999*Sin(2*PI*137.31*u)));
var bits = Enumerable.Range(4, 9).ToArray();
var snr = bits.Map(b =>
{
    var D = VFS/(1 << b);
    var e = x.Map(u => Min(Floor(u/D), (1 << b) - 1)*D + D/2 - u);
    return 10*Log10(Pow(Std(x), 2)/e.Map(u => u*u).Average());
});
for (int m = 0; m < bits.Length; m++)
    Console.WriteLine($"{bits[m],3} bits   {snr[m],7:F4} dB   (1) {6.02*bits[m] + 1.76,7:F4} dB");
var D4 = VFS/16;
var e4 = x.Map(u => Floor(u/D4)*D4 + D4/2 - u);
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Plot(t[..400], x[..400], "#8c8c8c"); Plot(t[..400], x.Map(e4, (p, q) => p + q)[..400], Blue, 2); YLabel("V"); Title("4 bits: signal, steps and error");
Subplot(2, 1, 2); Plot(t[..400], e4[..400].Map(u => 1e3*u), Orange); YLabel("error (mV)"); XLabel("time (s)");
ShowFigure();
```

```text
  4 bits   25.3542 dB   (1) 25.8400 dB
  5 bits   31.5451 dB   (1) 31.8600 dB
  6 bits   37.7037 dB   (1) 37.8800 dB
  7 bits   43.8391 dB   (1) 43.9000 dB
  8 bits   49.9524 dB   (1) 49.9200 dB
  9 bits   56.0234 dB   (1) 55.9400 dB
 10 bits   62.0069 dB   (1) 61.9600 dB
 11 bits   67.9527 dB   (1) 67.9800 dB
 12 bits   73.9827 dB   (1) 74.0000 dB
```

![Figure 2](lesson.cs_images/cell-008-1.png)

### The flash converter

```ndsharp
var therm = Enumerable.Range(1, 7).Select(k => 1.7 > k*VFS/8 ? 1 : 0).ToArray();
Console.WriteLine($"therm = {Show(therm)}");
var flashCode = therm.Sum();
Console.WriteLine($"flashCode = {flashCode}");
```

```text
therm = [1 1 1 1 1 0 0]
flashCode = 5
```

## Check

The measured signal-to-noise ratio follows (1), and both converters give the truncated value of the input.

```ndsharp
Check(code == (int)Floor(v/VFS*256) && flashCode == (int)Floor(v/VFS*8), "codes");
Check(snr.Map(bits, (s, b) => Abs(s - (6.02*b + 1.76))).Max() < 0.5, "(1)");
Console.WriteLine("all checks passed");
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

```ndsharp
Console.WriteLine($"1.  {6.02*16 + 1.76:F0} dB");
Console.WriteLine($"2.  {256 - 1}");
Console.WriteLine($"3.  {(62 - 1.76)/6.02:F1}");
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
