# 28.12 The serial port: baud rate, framing and RS-232

**Question.** A UART sends a byte as start bit, data bits and stop bit with no clock: how far may the baud rates of the two ends differ before a byte is misread? How is a baud rate made from a clock by an integer divider, and what error does that give for the usual rates? What fraction of the bits is data (8N1, 8E1), and what do the RS-232 levels and the capacitance of a cable allow in speed and length?

**You need:** [chapter 28.8](../08-clocks-and-reset-of-a-modern-microcontroller/lesson.m.md) (clocks and reset) and [chapter 27.4](../../27-digital-in-practice/04-shift-registers-and-serial-buses/lesson.m.md) (serial buses). **You get:** the tolerance of the baud rate from the sampling of the last bit, the divider error of 80 MHz and 16 MHz clocks for the standard rates, the efficiency of the frame, and the highest baud rate of an RS-232 line against its length.

## The circuit

A transmitter and a receiver with a line at idle high; a byte is a low start bit, the data bits (least significant first), an optional parity bit and one or two stop bits (high).

| Symbol | Meaning | Value |
|---|---|---|
| frame | 8 data, no parity, 1 stop (8N1) | 10 bits |
| $f_{clk}$ | clock to divide | 80 MHz and 16 MHz |
| oversampling | receiver samples each bit | 16 times (at the middle) |
| RS-232 levels | driver, receiver threshold | ±5 to ±12 V, ±3 V |
| cable | capacitance, driver | 100 pF/m, slew limit 30 V/µs |
| load | RS-232 receiver resistance, driver | 5 kΩ, source 300 Ω |

The values are **chosen for the lesson**, in the range of the standard; the standard sets 2.5 nF at most for the cable and a slew of 30 V/µs.

## Equations

**Tolerance.** The receiver aligns on the falling edge of the start bit and then samples at the middle of each bit. At the 10th bit, the sampling instant has moved by $9.5\,T\epsilon$ of the 0.5 $T$ margin, so (for the two ends together, the error of the receiver and of the transmitter adding)

$$|\epsilon_{tx}| + |\epsilon_{rx}| < \frac{0.5}{9.5} = 5.3\,\% \tag{1}$$

(for 8N1, with the last data bit at the 9th period; in practice 2 to 3 % is kept for the edges).

**Divider.** The divider is an integer $D = \mathrm{round}(f_{clk}/b)$ and the real rate is $f_{clk}/D$, with the error $\epsilon = (f_{clk}/D)/b - 1$.

**Efficiency.** Data bits over frame bits: 8/10 for 8N1, 8/11 for 8E1, 8/12 for 8N2.

**RS-232 speed.** The slew rate limit gives the time to go through the 6 V of the dead zone ($\pm3$ V) and the cable capacitance $C$ and the driver resistance give $\tau = R_dC$; the transition time must be a small part of the bit.

## Compute

```ndsharp
Console.WriteLine($"tolerance of the baud rate: {100*0.5/9.5:0.0} % in all ({100*0.5/9.5/2:0.0} % for each end if split)");
Console.WriteLine();
Console.WriteLine("baud     D(80 MHz)  real      error (%)   D(16 MHz)  real      error (%)");
foreach (var b in new[] { 9600.0, 115200, 460800, 921600, 2e6 })
{
    var d1 = Math.Round(80e6/b); var r1 = 80e6/d1;
    var d2 = Math.Round(16e6/b); var r2 = 16e6/d2;
    Console.WriteLine($"{b,-8:0.##}  {d1,9:0}  {r1,8:0}  {100*(r1/b - 1),9:0.000}   {d2,9:0}  {r2,8:0}  {100*(r2/b - 1),9:0.000}");
}
Console.WriteLine();
var frames = new[] { "8N1", "8E1", "8N2" }; var bits = new[] { 10, 11, 12 };
for (int i = 0; i < 3; i++)
    Console.WriteLine($"{frames[i]}: {bits[i]} bits per byte, efficiency {100.0*8/bits[i]:0} %, {115200.0/bits[i]:0} bytes/s at 115200 baud");
Console.WriteLine();
Console.WriteLine("baud     bit (us)   max cable for 5 % transition   at 2.5 nF");
double rd = 300;
foreach (var b in new[] { 9600.0, 19200, 115200, 230400 })
{
    var tbit = 1/b; var c = 0.05*tbit/(2.2*rd);
    Console.WriteLine($"{b,-8:0}  {tbit*1e6,8:0.0}   {c/100e-12:0} m (C = {c*1e9:0.0} nF)   ok");
}
Console.WriteLine($"slew limit: a transition of 6 V takes {6/30e6*1e6:0.0} us ({100*6/30e6*115200:0} % of a bit at 115200)");
var bv = new[] { 9600.0, 19200, 38400, 115200, 230400 };
NewFigure();
Loglog(bv, bv.Map(b => 0.05/b/(2.2*rd)/100e-12), "#2a78d6", 2, label: "maximum cable");
Loglog(bv, bv.Map(b => 25.0), "#8c8c8c", 1, label: "25 m");
XLabel("baud rate"); YLabel("maximum cable (m) for a 5 % transition");
Title("RS-232: the cable capacitance against the baud rate");
ShowFigure();
```

```text
tolerance of the baud rate: 5.3 % in all (2.6 % for each end if split)

baud     D(80 MHz)  real      error (%)   D(16 MHz)  real      error (%)
9600           8333      9600      0.004        1667      9598     -0.020
115200          694    115274      0.064         139    115108     -0.080
460800          174    459770     -0.223          35    457143     -0.794
921600           87    919540     -0.223          17    941176      2.124
2000000          40   2000000      0.000           8   2000000      0.000

8N1: 10 bits per byte, efficiency 80 %, 11520 bytes/s at 115200 baud
8E1: 11 bits per byte, efficiency 73 %, 10473 bytes/s at 115200 baud
8N2: 12 bits per byte, efficiency 67 %, 9600 bytes/s at 115200 baud

baud     bit (us)   max cable for 5 % transition   at 2.5 nF
9600         104.2   79 m (C = 7.9 nF)   ok
19200         52.1   39 m (C = 3.9 nF)   ok
115200         8.7   7 m (C = 0.7 nF)   ok
230400         4.3   3 m (C = 0.3 nF)   ok
slew limit: a transition of 6 V takes 0.2 us (2 % of a bit at 115200)
```

![Figure 1](lesson.cs_images/cell-002-1.png)

The receiver may be wrong by **5.3 %** in all (2.6 % for each end if split) before the last bit is sampled at the edge. The divider of 80 MHz gives 0.064 % at 115 200 baud and 0.223 % at 921 600; the divider of 16 MHz gives −0.080 % at 115 200 but **2.12 %** at 921 600 (a divider of 17 instead of 17.4), close to the limit once the other end has its own error. The frame 8N1 carries 80 % data (11 520 bytes/s at 115 200 baud), 8E1 73 % and 8N2 67 %. With a driver of 300 Ω the cable of RS-232 that keeps the transition within 5 % of the bit is 79 m at 9 600 baud, 39 m at 19 200 and only **7 m at 115 200** (0.7 nF).

## Check

```ndsharp
Check(Abs(100*0.5/9.5 - 5.26) < 0.01, "tolerance");
Check(Abs(100*(80e6/Math.Round(80e6/115200)/115200 - 1) - 0.064) < 0.001, "divider 80 MHz");
Check(Abs(100*(16e6/Math.Round(16e6/921600)/921600 - 1) - 2.124) < 0.001, "divider 16 MHz");
Check(Abs(115200.0/10 - 11520) < 0.5 && Abs(100.0*8/11 - 72.7) < 0.1, "efficiency");
Check(Abs(0.05/115200/(2.2*300)/100e-12 - 6.6) < 0.1, "cable");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The two ends of an asynchronous line need only agree on the baud rate within about 5 % in all, because the receiver re-aligns on every start bit; the error is the sum of the two dividers, so a clock that divides badly (16 MHz at 921 600) leaves little margin, and the fix is a fractional divider, a better clock or a lower rate. The frame costs 20 % of the rate for 8N1. RS-232 adds the voltage swing, which makes the line immune to the noise of a cable but slow: the cable capacitance times the driver resistance makes the transition, and at 115 200 baud a few metres is the limit with a simple driver (the standard limits the capacitance to 2.5 nF, which is why 15 m is quoted at 19 200 baud).

## Limits

- The 5.3 % ignores the jitter and the shape of the edges, and the receiver that samples at 16 times has a quantisation of 1/16 of a bit; 2 to 3 % in all is the working limit.
- The model of the cable is a single capacitance and the driver resistance; the real cable has inductance, the cross-talk between the lines and the slew limit of the driver.
- Only the data frame is modelled: break, framing error, parity error and the buffers (FIFO and overrun) are not.
- The levels of RS-232 (±5 to ±12 V) are generated by a charge pump chip (MAX232 type); the 3.3 V logic must never be connected straight to a ±12 V line.
- The hardware flow control (RTS/CTS) and the cables (null modem) are not discussed.

## Exercises

1. A 48 MHz clock makes 115 200 baud: which divider and which error?
2. How many bytes per second does 8E1 give at 9 600 baud?
3. What is the longest cable of the model at 57 600 baud?

### Solutions

1. $48\times10^6/115200 = 416.7$, so $D = 417$, the real rate is 115 108 baud and the error is −0.08 %.
2. $9600/11 = 873$ bytes/s.
3. $C = 0.05\cdot17.36\,\mu\mathrm{s}/(2.2\cdot300) = 1.3$ nF, so 13 m at 100 pF/m.
