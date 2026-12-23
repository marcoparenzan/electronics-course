# 12.13 A clock at work

**Question.** The astable gives a square wave. What do I do with it? How does one clock become a slow chaser of lights, a ladder of octaves, and a tone I can hear?

**You need:** [chapter 12.5](../05-counters-and-state-machines/lesson.m.md), [chapter 12.8](../08-the-clock/lesson.m.md) and [chapter 12.11](../11-the-astable/lesson.m.md). **You get:** a binary counter clocked by the astable, with its divide-by-2, 4, 8 and 16 outputs; a one-hot decoder that runs a light along eight LEDs; the reason a divided clock is always at 50 % duty; and a 440 Hz tone, with its spectrum.

## The circuit

The astable of chapter 12.11 drives the clock input of a 4-bit binary counter (chapter 12.5). The counter state is the number of rising edges since the start, and the output $Q_i$ is bit $i$ of that number.

| Symbol | Meaning | Value |
|---|---|---|
| $R_1,\ R_2,\ C$ | astable timing parts | 1 kΩ, 10 kΩ, chosen below |
| $f_{clk},\ T,\ D$ | clock frequency, period, duty cycle | 3520 Hz |
| $n$ | number of rising edges so far | |
| $Q_0 \dots Q_3$ | outputs of the counter | |

```ndsharp
Schematic("A 555 clock and a counter",
    "terminal 0,6 @left V_{CC}",
    "wire 0,6 2,6",
    "wire 2,6 4.5,6",
    "wire 4.5,6 4.5,5.5",
    "resistor 2,6 2,3.6 R_1",
    "resistor 2,3.6 2,1.2 R_2",
    "capacitor 2,1.2 2,0 C",
    "ground 2,0",
    "dot 2,3.6",
    "dot 2,1.2",
    "wire 2,3.6 3.5,3.6",
    "wire 2,1.2 3.5,1.2",
    "wire 3.5,0.5 5.5,0.5",
    "wire 5.5,0.5 5.5,5.5",
    "wire 5.5,5.5 3.5,5.5",
    "wire 3.5,5.5 3.5,0.5",
    "text 4.5,3 555",
    "wire 4.5,0.5 4.5,0",
    "ground 4.5,0",
    "wire 5.5,3 7,3",
    "wire 7,0.5 9.5,0.5",
    "wire 9.5,0.5 9.5,5.5",
    "wire 9.5,5.5 7,5.5",
    "wire 7,5.5 7,0.5",
    "text 8.25,3 counter",
    "wire 9.5,4.5 11,4.5",
    "wire 9.5,3.5 11,3.5",
    "wire 9.5,2.5 11,2.5",
    "wire 9.5,1.5 11,1.5",
    "terminal 11,4.5 @right Q_3",
    "terminal 11,3.5 @right Q_2",
    "terminal 11,2.5 @right Q_1",
    "terminal 11,1.5 @right Q_0");
```

![Figure 1](lesson.cs_images/cell-002-1.svg)

## Equations

The clock from (1)–(3) of chapter 12.11, with $t_H = \ln 2\,(R_1+R_2)\,C$ and $T = \ln 2\,(R_1+2R_2)\,C$:

$$\text{clk}(t) = \begin{cases}1 & (t \bmod T) < t_H\\ 0 & \text{otherwise}\end{cases}, \qquad n(t) = \lfloor t/T \rfloor \tag{1}$$

The counter output $Q_i$ is bit $i$ of $n$. It changes every $2^i$ clock periods, so it has the period $2^{i+1}T$:

$$Q_i(t) = \left\lfloor \frac{n(t)}{2^i} \right\rfloor \bmod 2, \qquad f_{Q_i} = \frac{f_{clk}}{2^{\,i+1}} \tag{2}$$

and, whatever the duty cycle $D$ of the clock, it is high for exactly half of its period. A one-hot decoder lights the LED $j$ when the three low bits of $n$ equal $j$:

$$\text{LED}_j = \big[\, n \bmod 8 = j \,\big] \tag{3}$$

A square wave of amplitude $A$ and duty cycle $D$ has the harmonics (chapter 12.8)

$$c_k = \frac{2A}{k\pi}\,\big|\sin(k\pi D)\big| \tag{4}$$

so at $D = \tfrac12$ the even harmonics vanish.

## Compute

$C$ is chosen so that the clock runs at 3520 Hz. Eight times slower, the counter's third bit is 440 Hz, the A above middle C.

```ndsharp
double R1 = 1e3, R2 = 10e3, fclk = 3520;
double C = 1/(Log(2)*(R1 + 2*R2)*fclk);
double tH = Log(2)*(R1 + R2)*C, T = 1/fclk, D = tH/T;
Console.WriteLine($"C = {C*1e9:F2} nF,  t_H = {tH*1e6:F1} us,  T = {T*1e6:F1} us,  D = {D:F3}");
```

```text
C = 19.52 nF,  t_H = 148.8 us,  T = 284.1 us,  D = 0.524
```

### The counter

Twenty clock periods at 50 samples each, and the four outputs stacked. The edges of each trace are counted over 32 periods.

```ndsharp
double dt = T/50;
var t = Arange(32*50).Map(i => (i + 0.5)*dt);
var clk = t.Map(x => x % T < tH ? 1.0 : 0.0);
var n = t.Map(x => Floor(x/T));
var Q = new double[4][];
var rises = new int[4];
for (int i = 0; i < 4; i++)
{
    Q[i] = n.Map(v => Floor(v/Pow(2, i)) % 2);
    rises[i] = Enumerable.Range(0, Q[i].Length - 1).Count(k => Q[i][k + 1] > Q[i][k]);
}
Console.WriteLine(string.Join(" ", rises));
int mm = t.Count(x => x < 20*T);
NewFigure(6.2, 5.2);
Plot(t[..mm].Map(x => x*1e3), clk[..mm], Orange, 1.5);
for (int i = 0; i < 4; i++) { int ii = i; Plot(t[..mm].Map(x => x*1e3), Q[ii][..mm].Map(v => v + 1.5*(ii + 1)), Blue, 1.5); }
XLabel("time (ms)"); YLabel("clk, Q_0 ... Q_3 (stacked)"); Title("Each output runs at half the rate of the one before");
ShowFigure();
```

```text
16 8 4 2
```

![Figure 2](lesson.cs_images/cell-007-1.png)

### A light that runs

Decode the three low bits (3). With a clock of about 8 Hz (a slower $C$) the light runs along the eight LEDs in one second. The table shows which one is on at each clock period.

```ndsharp
for (int k = 0; k < 12; k++)
{
    var s = new string('.', 8).ToCharArray();
    s[k % 8] = '#';
    Console.WriteLine($"{k,2}   {new string(s)}");
}
var kk = Arange(64);
var led = new double[8][];
for (int j = 0; j < 8; j++) { int jj = j; led[j] = kk.Map(v => v % 8 == jj ? 1.0 : 0.0); }
```

```text
 0   #.......
 1   .#......
 2   ..#.....
 3   ...#....
 4   ....#...
 5   .....#..
 6   ......#.
 7   .......#
 8   #.......
 9   .#......
10   ..#.....
11   ...#....
```

### Halving makes a square wave

The clock has $D = 52.4\,\%$. Sampled over 0.1 s at 100 samples per clock period, each trace is measured, for the clock and $Q_0 \dots Q_3$.

```ndsharp
double fs = 100*fclk; int N = (int)Round(0.1*fs);
t = Arange(N).Map(i => (i + 0.5)/fs);
clk = t.Map(x => x % T < tH ? 1.0 : 0.0);
n = t.Map(x => Floor(x/T));
var duty = new double[5];
duty[0] = clk.Average();
for (int i = 0; i < 4; i++) { int ii = i; duty[i + 1] = n.Map(v => Floor(v/Pow(2, ii)) % 2).Average(); }
Console.WriteLine("duty of clk, Q0..Q3: " + string.Join(" ", duty.Select(d => d.ToString("F4"))));
```

```text
duty of clk, Q0..Q3: 0.5200 0.5000 0.5000 0.5000 0.5000
```

### The spectrum, and the tone

The harmonics of the clock and of $Q_2$ (440 Hz) at the multiples of 440 Hz, by a direct projection on a sine and a cosine, against (4). The clock's harmonics differ from (4) by a few percent, because with 100 samples per period the edges are rounded to the sampling grid.

```ndsharp
double Harm(double[] x, double[] tt, double f)
{
    double sc = 0, ss = 0;
    for (int i = 0; i < x.Length; i++) { double w = 2*PI*f*tt[i]; sc += x[i]*Cos(w); ss += x[i]*Sin(w); }
    return 2.0/x.Length*Sqrt(sc*sc + ss*ss);
}
var q2 = n.Map(v => Floor(v/4) % 2);
var hc = new double[24]; var hq = new double[24];
for (int k = 1; k <= 24; k++) { hc[k - 1] = Harm(clk, t, 440.0*k); hq[k - 1] = Harm(q2, t, 440.0*k); }
var kc = new[] { 8, 16, 24 };
var pc = new[] { 1, 2, 3 }.Map(k => 2*Abs(Sin(k*PI*D))/(k*PI));
Console.WriteLine("clock: " + string.Join(" ", kc.Select(k => hc[k - 1].ToString("F4"))) + "   formula " + string.Join(" ", pc.Select(v => v.ToString("F4"))));
Console.WriteLine("Q2:    k = 1, 2, 3, 5:  " + string.Join(" ", new[] { 1, 2, 3, 5 }.Select(k => hq[k - 1].ToString("F4"))));
var fk = Arange(1, 25, 1).Map(k => 440*k);
NewFigure(6.2, 5.2);
Subplot(2, 1, 1); Stem(fk, hc); YLabel("amplitude"); Title("The clock, 3520 Hz, D = 52.4 %");
Subplot(2, 1, 2); Stem(fk, hq); XLabel("frequency (Hz)"); YLabel("amplitude"); Title("Q_2, 440 Hz: odd harmonics only");
ShowFigure();
```

```text
clock: 0.6355 0.0399 0.2088   formula 0.6348 0.0474 0.2069
Q2:    k = 1, 2, 3, 5:  0.6366 0.0000 0.2122 0.1273
```

![Figure 3](lesson.cs_images/cell-013-1.png)

Listen to $Q_2$: one second at 44.1 kHz, at low level.

```ndsharp
int fa = 44100;
var ta = Arange(fa).Map(i => (i + 0.5)/fa);
var tone = ta.Map(x => 0.2*(Floor(Floor(x/T)/4) % 2 - 0.5)*2);
Sound(tone, fa, normalize: false);
```

[Listen (WAV)](lesson.cs_images/cell-015-1.wav)

## Check

```ndsharp
Check(rises.SequenceEqual(new[] { 16, 8, 4, 2 }), "divide by 2, 4, 8, 16");
Check(Enumerable.Range(0, 64).All(c => Enumerable.Range(0, 8).Sum(j => led[j][c]) == 1) && Enumerable.Range(0, 8).All(j => led[j].Sum() == 8), "one LED at a time, each one eighth");
Check(Abs(duty[0] - D) < 0.01, "clock duty");
Check(duty.Skip(1).All(d => Abs(d - 0.5) < 0.005), "a divided clock is at 50 %");
Check(Enumerable.Range(0, 3).Max(j => Abs(hc[kc[j] - 1] - pc[j])) < 0.01, "(4)");
Check(hq[1] < 0.01 && Abs(hq[2]/hq[0] - 1.0/3) < 0.01 && Abs(hq[0] - 2/PI) < 0.02, "(4) at 50 %");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The astable is the clock; a counter turns it into a family of slower square waves, each exactly at 50 % duty, and a decoder turns the count into a position. From 3520 Hz the third bit gives 440 Hz and has only odd harmonics, a clean square tone.

## Limits

- The counter is ideal: its outputs change at the clock edges with no delay and no glitch. Chapter 12.5 discusses the ripple of a real chain, and chapter 12.12 the limits of the clock itself.
- The decoder is shown as a mathematical rule, without its gates: a real decoder can glitch at the changes of state.
- The sound is what the numbers say; a loudspeaker and the room colour it.
- The tone is a square wave of amplitude 0.2; at full scale it would be very loud.

## Exercises

1. Which counter output gives 55 Hz, from the same 3520 Hz clock?
2. At what clock frequency does the chaser go round eight LEDs in one second?
3. What duty cycle does $Q_0$ have if the clock has $D = 0.9$?

### Solutions

```ndsharp
int bit = (int)Log2(3520.0/55) - 1;
Console.WriteLine($"1.  bit {bit}: 3520/{Pow(2, bit + 1)} = {3520/Pow(2, bit + 1):F0} Hz");
Console.WriteLine("2.  8 Hz");
Console.WriteLine("3.  50 %, whatever D is");
```

```text
1.  bit 5: 3520/64 = 55 Hz
2.  8 Hz
3.  50 %, whatever D is
```

## Summary

- A counter divides a clock by 2, 4, 8, 16, and each output is a square wave at 50 % duty, whatever the duty cycle of the clock.
- A decoder turns the count into one-hot outputs, a running light.
- The divided square wave has only odd harmonics; the third bit of a 3520 Hz clock is the note A at 440 Hz.

**Next:** [chapter 12.14](../14-pwm-and-crystals/lesson.m.md).
