# 27.7 Multiplexed LED displays

**Question.** A four-digit display of seven segments needs thirty-two LEDs: how many wires does it need if the digits are lit one at a time? What current must each segment get to look as bright as if it were always on, how fast must the scan be to avoid flicker, what current flows in the common of a digit, and how many LEDs can a handful of pins drive with a matrix or with charlieplexing?

**You need:** [chapter 24.2](../../24-light/02-driving-leds/lesson.m.md) (driving LEDs, the series resistor and the apparent brightness) and [chapter 27.4](../04-shift-registers-and-serial-buses/lesson.m.md) (shift registers to supply the segments). **You get:** the peak current and the series resistor of a multiplexed segment, the current in the common line, the average current of the display for different numbers, the scan time and the ghost of a slow driver, and the number of LEDs per pin of a matrix and of a charlieplexed array.

## The circuit

Four digits with the same segments wired in parallel (a to g and the point: 8 lines) and one common per digit (4 lines); a driver connects one common to ground at a time and the segment lines supply the segments of that digit.

| Symbol | Meaning | Value |
|---|---|---|
| $N_d$ | digits, segments per digit | 4, 8 |
| $I_{av}$ | average current wanted per lit segment | 5 mA |
| $V_{CC}$, $V_f$, $V_{CE}$ | supply, segment drop, driver saturation | 5 V, 2.0 V, 0.2 V |
| $f_{frame}$ | refresh of the whole display | 100 Hz |
| $t_{on}$, $t_{off}$ | turn-on and turn-off delay of the digit driver | 0.5 µs, 5 µs |
| $I_{pk,max}$ | pulsed current allowed to a segment | 100 mA at 10 % duty |

The values are of the order of a small display, **chosen for the lesson**.

```ndsharp
Schematic("One segment of a multiplexed display with its series resistor",
    "vsource 0,3 0,8 5 V",
    "wire 0,8 3,8",
    "resistor 3,8 7,8 Rseg 140",
    "diode 7,8 7,3 segment",
    "wire 0,3 7,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Multiplexing.** With $N_d$ digits scanned in turn each is lit for a fraction $1/N_d$ of the time, so for the same apparent brightness (the eye follows the average current) the peak current of a segment is

$$I_{pk} = N_d\,I_{av},\qquad R = \frac{V_{CC} - V_f - V_{CE}}{I_{pk}} \tag{1}$$

The common of a lit digit carries all its segments: $I_{common} = n_{seg}I_{pk}$.

**Scan.** A frame of $f_{frame}$ gives each digit $t_{digit} = 1/(N_df_{frame})$; the *ghost* is the light of the next digit's segments while the previous driver is still turning off, a fraction $(t_{off} - t_{on})/t_{digit}$ of the full brightness if there is no blank between the digits.

**Matrix and charlieplexing.** A matrix of $r$ rows and $c$ columns lights $rc$ LEDs with $r + c$ pins; $n$ pins in charlieplexing (each pin high, low or high-impedance) drive $n(n-1)$ LEDs, each at a duty of $1/(n-1)$.

## Compute

The peak current and the resistor, the commons, the average current of different numbers, the scan, the ghost, and the matrices.

```ndsharp
int Nd = 4; double Iav = 5e-3, Vcc = 5, Vf = 2.0, Vce = 0.2, Ipk = Nd*Iav, R = (Vcc - Vf - Vce)/Ipk;
Console.WriteLine($"direct drive: 8 segment lines x {Nd} digits = {8*Nd} wires; multiplexed: 8 + {Nd} = {8 + Nd} wires");
Console.WriteLine($"peak current of a segment {Ipk*1e3:F0} mA (duty 1/{Nd}), resistor {R:F0} ohm (use 140: {(Vcc - Vf - Vce)/140*1e3:F1} mA), limit for the segment {100:F0} mA at 10 %");
int[] codes = { 63, 6, 91, 79, 102, 109, 125, 7, 127, 111 };
int[] pc = codes.Select(c => System.Numerics.BitOperations.PopCount((uint)c)).ToArray();
Console.WriteLine($"segments lit for the digits 0..9: [{string.Join(", ", pc)}]");
Console.WriteLine($"common of a digit showing 8: {7*Ipk*1e3:F0} mA (7 segments + point: {8*Ipk*1e3:F0} mA)");
foreach (string s in new[] { "8888", "1234", "1111" })
{
    int tot = s.Sum(ch => pc[ch - '0']);
    Console.WriteLine($"display \"{s}\": {tot} segments lit, average supply {tot*Iav*1e3:F0} mA, peak {7*Ipk*1e3:F0} mA");
}
double fr = 100, tdig = 1/(Nd*fr);
Console.WriteLine($"frame {fr:F0} Hz: each digit lit {tdig*1e3:F2} ms every {1e3/fr:F0} ms; digit scan rate {Nd*fr:F0} Hz");
double ghost = (5e-6 - 0.5e-6)/tdig;
Console.WriteLine($"ghost without a blank: {100*ghost:F2} % of full brightness; with a blank of 20 us between digits: 0, and the lost duty {100*20e-6/tdig:F1} %");
double Lstar = 50, Y = Math.Pow((Lstar + 16)/116, 3);
Console.WriteLine($"the scan of {Nd} digits needs a peak of {Ipk*1e3:F0} mA for the same average as {Iav*1e3:F0} mA static; to dim to half the apparent lightness the duty must be {100*Y:F1} % of the full one, i.e. {1e3*Iav*Y:F1} mA average");
for (int n = 3; n <= 8; n++)
    Console.WriteLine($"{n} pins: direct {n} LEDs, matrix {(n/2)*((n + 1)/2)} ({n/2}x{(n + 1)/2}), charlieplex {n*(n - 1)} at duty 1/{n - 1}");
Console.WriteLine($"8x8 matrix at 100 Hz: row time {1e3/(100*8):F2} ms, peak {8*2:F0} mA for an average of 2 mA");
double[] nn = Arange(3, 21).Select(x => (double)x).ToArray();
NewFigure();
Plot(nn, nn, "#8c8c8c", 2, label: "direct");
Plot(nn, nn.Map(n => Math.Floor(n/2)*Math.Ceiling(n/2)), Blue, 2, label: "matrix");
Plot(nn, nn.Map(n => n*(n - 1)), Orange, 2, label: "charlieplexing");
XLabel("pins"); YLabel("LEDs driven"); Title("LEDs per pin: direct, matrix and charlieplexing"); Legend();
ShowFigure();
```

```text
direct drive: 8 segment lines x 4 digits = 32 wires; multiplexed: 8 + 4 = 12 wires
peak current of a segment 20 mA (duty 1/4), resistor 140 ohm (use 140: 20.0 mA), limit for the segment 100 mA at 10 %
segments lit for the digits 0..9: [6, 2, 5, 5, 4, 5, 6, 3, 7, 6]
common of a digit showing 8: 140 mA (7 segments + point: 160 mA)
display "8888": 28 segments lit, average supply 140 mA, peak 140 mA
display "1234": 16 segments lit, average supply 80 mA, peak 140 mA
display "1111": 8 segments lit, average supply 40 mA, peak 140 mA
frame 100 Hz: each digit lit 2.50 ms every 10 ms; digit scan rate 400 Hz
ghost without a blank: 0.18 % of full brightness; with a blank of 20 us between digits: 0, and the lost duty 0.8 %
the scan of 4 digits needs a peak of 20 mA for the same average as 5 mA static; to dim to half the apparent lightness the duty must be 18.4 % of the full one, i.e. 0.9 mA average
3 pins: direct 3 LEDs, matrix 2 (1x2), charlieplex 6 at duty 1/2
4 pins: direct 4 LEDs, matrix 4 (2x2), charlieplex 12 at duty 1/3
5 pins: direct 5 LEDs, matrix 6 (2x3), charlieplex 20 at duty 1/4
6 pins: direct 6 LEDs, matrix 9 (3x3), charlieplex 30 at duty 1/5
7 pins: direct 7 LEDs, matrix 12 (3x4), charlieplex 42 at duty 1/6
8 pins: direct 8 LEDs, matrix 16 (4x4), charlieplex 56 at duty 1/7
8x8 matrix at 100 Hz: row time 1.25 ms, peak 16 mA for an average of 2 mA
```

![Figure 2](lesson.cs_images/cell-004-1.png)

Lit one at a time, the four digits need **8 + 4 = 12 wires** instead of 32. To keep the average of 5 mA each segment gets a peak of **20 mA** (duty 1/4) through 140 Ω; the common of a digit showing 8 carries 140 mA (160 mA with the point). The digits 0 to 9 light 6, 2, 5, 5, 4, 5, 6, 3, 7 and 6 segments, so the average current of the display depends on the number: **140 mA for 8888, 80 mA for 1234, 40 mA for 1111**. At 100 Hz of frame each digit is lit for 2.50 ms (a scan of 400 Hz); a driver that turns off in 5 µs and on in 0.5 µs leaves a ghost of **0.18 %** if there is no blank between the digits, which a blank of 20 µs removes at a cost of 0.8 % of the duty. To dim to half of the apparent lightness the duty is 18.4 % of the full one. With 8 pins a matrix lights 16 LEDs and charlieplexing **56**, at 1/7 of the duty; an 8×8 matrix at 100 Hz has rows of 1.25 ms and a peak of 16 mA for an average of 2 mA.

## Check

```ndsharp
Check(Abs(Ipk - 0.02) < 1e-12 && Abs(R - 140) < 1e-9 && Abs(7*Ipk*1e3 - 140) < 1e-9, "peak and resistor");
Check(pc.SequenceEqual(new[] { 6, 2, 5, 5, 4, 5, 6, 3, 7, 6 }) && Abs(28*Iav*1e3 - 140) < 1e-9, "segments and average");
Check(Abs(tdig*1e3 - 2.5) < 1e-12 && Abs(100*ghost - 0.18) < 0.005 && Abs(100*20e-6/tdig - 0.8) < 1e-9, "scan and ghost");
Check(Abs(100*Y - 18.4) < 0.05 && 8*7 == 56 && (8/2)*((8 + 1)/2) == 16, "dimming and pins");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Lighting the digits one at a time cuts the wires from 32 to 12, and the price is current: for the same brightness each segment gets a pulse $N_d$ times higher than the average (20 mA instead of 5), through a resistor of 140 Ω, and the common of a digit and its driver carry the sum of all its segments (140 mA). The scan must be above the flicker (a frame of 100 Hz or more, 2.5 ms per digit) and the digit must be off before the segments change, or the previous number ghosts at a fraction of a percent. The average current depends on what is shown (140 mA for 8888, 40 mA for 1111), which matters for a battery. The same idea in two dimensions is the matrix (16 LEDs with 8 pins) and in the extreme the charlieplexing (56 with 8 pins), each time at the cost of the duty: a peak current of $N$ times the average, and a brightness that the limit of the pulsed current of the LED caps.

## Limits

- The eye does not integrate current but light: the efficacy of an LED falls at high current and rises a little with short pulses, so a pulse of four times the current is a bit less than four times the light.
- The pulsed current limit of a segment (100 mA at 10 % in the table) shrinks as the duty grows; at the duty of 25 % of this lesson the margin is large, at 1/8 or 1/16 it is not.
- A scan that is not synchronous with a camera or with the movement of the eye (a saccade) is visible as a pattern; a faster frame or a PWM that does not beat with the frame cure it.
- Charlieplexing has no way to light all the LEDs at once at full duty and all the other LEDs must be off (high impedance) with a leakage and a drive impedance that depends on the pins; it needs a careful software and a limit on the current that each pin can source and sink.
- A display driver chip (a multiplexed driver with a constant-current output and its own scan) takes the job and the peak current off the processor; the lesson shows what such a chip does.

## Exercises

1. What resistor and peak current are needed for 8 digits at 3 mA of average per segment from 5 V (the same drops)?
2. What is the average current of the display "2025" at 5 mA per segment?
3. How many LEDs can 10 pins drive in charlieplexing and in a matrix?

### Solutions

1. $I_{pk} = 8\cdot3 = 24$ mA and $R = 2.8/0.024 = 117$ Ω (120 Ω).
2. 2, 0, 2, 5 light 5 + 6 + 5 + 5 = 21 segments, so 105 mA.
3. Charlieplexing $10\cdot9 = 90$ LEDs; a matrix of 5×5, 25 LEDs.
