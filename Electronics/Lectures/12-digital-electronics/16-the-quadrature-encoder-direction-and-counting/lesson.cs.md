# 12.16 The quadrature encoder: direction and counting

**Question.** A knob, a motor shaft or a printer carriage reports its movement with two square waves, A and B, a quarter of a period apart. From their order the logic knows the direction; from their edges it counts the position. How is the count decoded from the four states, how fine is it, and how fast may the shaft turn before a microcontroller that samples the two lines misses steps?

**You need:** [lesson 12.5](../05-counters-and-state-machines/lesson.m.md) (state machines) and [lesson 12.15](../15-binary-hexadecimal-and-twos-complement/lesson.m.md) (Gray code). **You get:** the decoding table, a simulation of a shaft that turns forward and back decoded at two sample rates, the resolution in degrees, and the highest speed for polling and for a hardware decoder.

## The circuit

An encoder with 600 lines per revolution gives two signals, A and B, each with 600 periods per revolution and B shifted by 90°. Together they step through the 2-bit Gray sequence 00, 01, 11, 10: forward in one direction, backward in the other. Every edge is a count ("4× decoding"). The microcontroller samples A and B at a fixed rate and looks the pair (previous state, new state) up in a table that says +1, −1 or 0.

| Symbol | Meaning | Value |
|---|---|---|
| lines | per revolution | 600 |
| counts | per revolution (4×) | 2400 |
| motion | forward 1.5 turns then back 1 turn, smoothly, in 1 s | |
| sampling | polling rates | 20 kHz and 5 kHz |
| hardware decoder | input filter | 4 cycles of 40 MHz |

The values are **chosen for the lesson**.

## Equations

The state is $s = 2A + B$, in Gray order 0, 1, 3, 2. With states numbered by their place in that order, $k = 0, 1, 2, 3$, a step is

$$\Delta = \begin{cases} +1 & k_{new} = k_{old} + 1 \pmod 4\\ -1 & k_{new} = k_{old} - 1 \pmod 4\\ 0 & \text{same state}\\ \text{error} & \text{two steps at once}\end{cases} \tag{1}$$

The two-step case is the danger: both lines changed between samples, so the direction is unknown. To avoid it, every state must be sampled at least once:

$$f_s > f_{edge} = 4 \cdot \text{lines} \cdot n \tag{2}$$

with $n$ in revolutions per second. The resolution is $360°/(4\cdot\text{lines})$.

## Compute

```ndsharp
int lines = 600, cpr = 4*lines; var gray = new[] { 0, 1, 3, 2 };
double Pos(double t) => cpr*(1.5*(1 - Math.Cos(Math.PI*Math.Min(t, 0.5)/0.5))/2 - (t > 0.5 ? 1 : 0)*(1 - Math.Cos(Math.PI*(t - 0.5)/0.5))/2);
Console.WriteLine($"resolution {360.0/cpr:0.000} degrees; true final position {Math.Round(Pos(1))} counts");
var kk = new int[4]; for (int j = 0; j < 4; j++) kk[gray[j]] = j;
foreach (var fs in new[] { 20e3, 5e3 })
{
    int n = (int)fs + 1;
    var c = Enumerable.Range(0, n).Select(i => (int)Math.Floor(Pos(i/fs))).ToArray();
    var st = c.Select(x => gray[((x % 4) + 4) % 4]).ToArray();
    int cnt = 0, err = 0;
    for (int i = 1; i < n; i++)
    {
        var d = ((kk[st[i]] - kk[st[i-1]]) % 4 + 4) % 4;
        if (d == 1) cnt++; else if (d == 3) cnt--; else if (d == 2) err++;
    }
    Console.WriteLine($"sampling {fs,5:0} Hz: decoded {cnt} counts, {err} two-step errors, largest step between samples {Enumerable.Range(1, n - 1).Max(i => Math.Abs(c[i] - c[i-1]))} counts");
}
Console.WriteLine($"peak speed of the motion {1.5*Math.PI:0.00} rev/s, edge rate {1.5*Math.PI*cpr/1e3:0.0} kHz");
Console.WriteLine($"highest speed polled at 20 kHz: {20e3/cpr:0.00} rev/s ({20e3/cpr*60:0} rpm); at 5 kHz: {5e3/cpr:0.00} rev/s");
Console.WriteLine($"hardware decoder, filter 4 cycles at 40 MHz: {40e6/4/2/cpr:0} rev/s ({40e6/4/2/cpr*60:0} rpm)");
var tv = Linspace(0, 1, 500);
NewFigure();
Plot(tv, tv.Map(Pos), "#2a78d6", 2, label: "position");
XLabel("time (s)"); YLabel("position (counts)");
Title("Encoder test motion: 1.5 turns forward, 1 turn back (blue)");
ShowFigure();
```

```text
resolution 0.150 degrees; true final position 1200 counts
sampling 20000 Hz: decoded 1200 counts, 0 two-step errors, largest step between samples 1 counts
sampling  5000 Hz: decoded -812 counts, 1638 two-step errors, largest step between samples 3 counts
peak speed of the motion 4.71 rev/s, edge rate 11.3 kHz
highest speed polled at 20 kHz: 8.33 rev/s (500 rpm); at 5 kHz: 2.08 rev/s
hardware decoder, filter 4 cycles at 40 MHz: 2083 rev/s (125000 rpm)
```

![Figure 1](lesson.cs_images/cell-002-1.png)

With 600 lines the 4× decoding gives 2400 counts per revolution, **0.150°** per count. The test motion goes 1.5 turns forward and 1 turn back, ending at **+1200 counts**, with a peak speed of 4.71 rev/s, an edge rate of 11.3 kHz. Sampled at **20 kHz** the decoder never sees more than one step between samples and ends exactly at 1200. Sampled at **5 kHz** it sees steps of up to 3 counts, which look like a step backwards or an impossible double step: 1638 errors, and the decoded position ends at −812, nonsense. Polling at 20 kHz is safe up to 8.33 rev/s (500 rpm); a hardware decoder with a filter of four 40 MHz cycles handles 2083 rev/s.

## Check

```ndsharp
{
    int D(int a, int b) => ((kk[b] - kk[a]) % 4 + 4) % 4;
    Check(D(0, 1) == 1 && D(1, 3) == 1 && D(3, 2) == 1 && D(2, 0) == 1 && D(1, 0) == 3 && D(0, 3) == 2, "decoding table");
    Check(Abs(360.0/2400 - 0.15) < 1e-12 && Abs(20e3/2400*60 - 500) < 1e-9, "resolution and speed");
    Check(Abs(1.5*Math.PI*2400 - 11310) < 1, "edge rate of the motion");
    Console.WriteLine("all checks passed");
}
```

```text
all checks passed
```

### Answer

Two signals a quarter of a period apart pass through four states in a Gray order, one bit changing at a time; the order tells the direction and each change is one count, so 600 lines give 2400 counts per turn. Decoding is a lookup on the previous and present state. It works only if no state is skipped: when the decoder samples too slowly, two bits change between samples, and a skipped state cannot be told apart from a step in the other direction. The count then goes wrong permanently, which is far worse than a noisy reading. So the sample rate must exceed the edge rate at the highest speed, with margin. Firmware polling is fine for a hand-turned knob; for a motor, the decoder belongs in hardware: most microcontroller timers have a quadrature mode that counts every edge and filters glitches.

## Limits

- The edges are ideal; a real encoder has jitter in the 90° phase and contact bounce (mechanical knobs), which a hardware filter removes.
- The polling limit assumes evenly spaced edges; phase errors bring two edges closer and lower the safe speed.
- The count can be lost at power-off; an absolute encoder or an index pulse once per turn restores the position.
- Speed measured by counting edges in a fixed window is coarse at low speed; measuring the time between edges is better there.
- Interrupt-driven decoding has its own latency limit (lesson 28.3).

## Exercises

1. What is the resolution of a 1024-line encoder with 4× decoding?
2. What polling rate does a 600-line encoder need at 3000 rpm?
3. Speed is measured by counting edges over 10 ms. What is its resolution?

### Solutions

1. $360/4096 = 0.088°$.
2. 50 rev/s × 2400 = 120 kHz, plus a margin: a hardware decoder is the answer.
3. One count in 10 ms is $1/(2400\cdot0.01) = 0.042$ rev/s, 2.5 rpm.
