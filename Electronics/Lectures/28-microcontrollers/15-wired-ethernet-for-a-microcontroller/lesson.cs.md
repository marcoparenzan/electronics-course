# 28.15 Wired Ethernet: frames, magnetics, SPI controllers and power over Ethernet

**Question.** What does a microcontroller need to speak Ethernet (MAC, PHY, transformer), how much of the 100 Mbit/s is left for the data after the preamble, the headers and the gap, what throughput does a controller on an SPI bus reach, and how much power reaches a device at the end of 100 m of cable when it is fed through the same cable?

**You need:** [chapter 28.11](../11-spi-and-the-sd-card/lesson.m.md) (the SPI clock and its throughput) and [chapter 19.1](../../19-lines-coupling-and-decoupling/01-when-a-wire-is-a-line/lesson.m.md) (a cable has loss and impedance). **You get:** the efficiency of a frame for each payload, the packet rate of the wire, the throughput of an SPI-Ethernet controller for several clocks, the loss of the cable at the signal frequency, and the power at the end of a cable of power over Ethernet.

## The circuit

A microcontroller with a MAC (the digital layer: frames, addresses, checksum), a PHY (the analogue layer: line coding, drivers, receivers), a transformer ("magnetics") with the centre taps, and an RJ45 connector. Smaller parts put the MAC and PHY in one chip on an SPI bus.

| Symbol | Meaning | Value |
|---|---|---|
| line rate | 100BASE-TX | 100 Mbit/s |
| framing | preamble + SFD, header, FCS, gap | 8 + 14 + 4 + 12 = 38 bytes |
| minimum payload | padded | 46 bytes |
| headers | IP + UDP; IP + TCP | 28 bytes; 40 bytes |
| code | 4B5B, MLT-3 | 125 Mbaud, 31.25 MHz fundamental |
| cable | loss at 100 MHz (category 5e, 100 m) | 22 dB |
| SPI controller | overhead per frame | 12 bytes |
| PoE | source voltage, loop resistance, power at the device | 48 V, 12.5 Ω, 12.95 W |

The values are **chosen for the lesson**; the loss of the cable scales as the square root of the frequency (skin effect only).

## Equations

**Efficiency of a frame** with the Ethernet payload $p \ge 46$ B:

$$\eta = \frac{u}{p + 38}, \qquad p = \max(46,\ u + h) \tag{1}$$

where $u$ is the user data and $h$ the headers of the protocols.

**Packets per second** at the line rate $R$: $R/(8(p + 38))$, at most $148\,810$ s⁻¹ for 100 Mbit/s with the smallest frames.

**Cable loss** at the frequency $f$: $A(f) = A_{100}\sqrt{f/100\,\mathrm{MHz}}$ (dB).

**SPI controller.** One frame of $p$ bytes costs $(p + n_{ovh})\,8/f_{SPI}$ on the bus, so the user rate is at most $u\,8/t_{SPI}$, and never more than the line.

**Power over Ethernet.** The device draws power $P$ through the loop resistance $R_c$ from the source $V$:

$$V I - R_c I^2 = P \;\Rightarrow\; I = \frac{V - \sqrt{V^2 - 4R_cP}}{2R_c} \tag{2}$$

and the cable dissipates $R_c I^2$.

## Compute

```ndsharp
Console.WriteLine("UDP data (B)   Ethernet payload (B)   wire bytes   efficiency (%)   data rate at 100 Mbit/s (Mbit/s)");
foreach (var u0 in new[] { 1, 18, 100, 512, 1024, 1472 })
{
    var p = Math.Max(46, u0 + 28); var w = p + 38;
    Console.WriteLine($"{u0,-12}  {p,-19}   {w,-10}   {100.0*u0/w,-14:0.0}   {100e6*u0/w/1e6:0.0}");
}
Console.WriteLine($"packet rate with the smallest frames: {100e6/8/(46 + 38):0} per second");
Console.WriteLine($"TCP, full frame 1460 B of data: {100.0*1460/(1500 + 38):0.0} % (headers 40 B)");
Console.WriteLine();
double f = 31.25e6;
Console.WriteLine($"loss of 100 m at {f/1e6:0.00} MHz: {22*Math.Sqrt(f/100e6):0.0} dB (voltage ratio {Math.Pow(10, -22*Math.Sqrt(f/100e6)/20):0.00})");
Console.WriteLine();
Console.WriteLine("SPI clock (MHz)   time per 1500 B frame (us)   user rate (Mbit/s)   limited by");
foreach (var fs in new[] { 10e6, 20e6, 33.3e6, 80e6 })
{
    var tspi = (1500 + 12)*8/fs;
    var rate = 1472*8/tspi;
    var lim = rate < 100e6*1472/1538 ? "the SPI bus" : "the wire";
    Console.WriteLine($"{fs/1e6,-14:0.##}   {tspi*1e6,-26:0}   {Math.Min(rate, 100e6*1472/1538)/1e6,-18:0.0}   {lim}");
}
Console.WriteLine();
double V = 48, Rc = 12.5, P = 12.95;
double I = (V - Math.Sqrt(V*V - 4*Rc*P))/(2*Rc);
Console.WriteLine($"PoE: current {I*1e3:0} mA, loss in the cable {Rc*I*I:0.00} W, voltage at the device {V - Rc*I:0.0} V, efficiency {100*P/(P + Rc*I*I):0.0} %");
var uu = new[] { 1.0, 2, 5, 10, 20, 50, 100, 200, 500, 1000, 1472 };
NewFigure();
Semilogx(uu, uu.Map(x => 100*x/(Math.Max(46, x + 28) + 38)), "#2a78d6", 2, label: "efficiency");
XLabel("UDP data per frame (bytes)"); YLabel("efficiency (%)");
Title("Ethernet: the part of the wire that carries data");
ShowFigure();
```

```text
UDP data (B)   Ethernet payload (B)   wire bytes   efficiency (%)   data rate at 100 Mbit/s (Mbit/s)
1             46                    84           1.2              1.2
18            46                    84           21.4             21.4
100           128                   166          60.2             60.2
512           540                   578          88.6             88.6
1024          1052                  1090         93.9             93.9
1472          1500                  1538         95.7             95.7
packet rate with the smallest frames: 148810 per second
TCP, full frame 1460 B of data: 94.9 % (headers 40 B)

loss of 100 m at 31.25 MHz: 12.3 dB (voltage ratio 0.24)

SPI clock (MHz)   time per 1500 B frame (us)   user rate (Mbit/s)   limited by
10               1210                         9.7                  the SPI bus
20               605                          19.5                 the SPI bus
33.3             363                          32.4                 the SPI bus
80               151                          77.9                 the SPI bus

PoE: current 292 mA, loss in the cable 1.07 W, voltage at the device 44.4 V, efficiency 92.4 %
```

![Figure 1](lesson.cs_images/cell-002-1.png)

A frame always costs 38 bytes of framing and gap: a datum of 1 byte uses 1.2 % of the wire, 100 bytes 60.2 %, 512 bytes 88.6 % and a full UDP frame of 1 472 bytes **95.7 %** (TCP with 1 460 bytes 94.9 %); the smallest frames reach 148 810 per second. The cable weakens the signal by **12.3 dB** (a factor 0.24 in voltage) at the 31.25 MHz of the code of 100BASE-TX, which the receiver equalises. A controller on SPI is limited by the bus before the wire: 9.7 Mbit/s of user data at 10 MHz, 19.5 at 20 MHz, 32.4 at 33.3 MHz and **77.9 Mbit/s at 80 MHz**. A device that takes 12.95 W through 100 m of cable draws **292 mA** from 48 V, the cable dissipates 1.07 W, the device sees 44.4 V and the efficiency of the cable is 92.4 %.

## Check

```ndsharp
Check(Abs(100.0*1472/(1500 + 38) - 95.7) < 0.1 && Abs(100.0*1/84 - 1.19) < 0.01, "efficiency");
Check(Abs(100e6/8/84 - 148810) < 1, "packet rate");
Check(Abs(22*Math.Sqrt(31.25e6/100e6) - 12.3) < 0.05, "cable loss");
Check(Abs(1472*8/((1500 + 12)*8/80e6)/1e6 - 77.9) < 0.1, "SPI at 80 MHz");
Check(Abs(I*1e3 - 292) < 1 && Abs(Rc*I*I - 1.07) < 0.01, "PoE");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Ethernet is a *packet* medium: every frame carries a fixed overhead, so the useful rate depends on the size of the message, from 1 % for a one-byte datum to 96 % for a full frame; a sensor that sends small values should group them. The microcontroller needs a MAC (inside the larger parts, with an RMII link to the PHY, or inside a controller on SPI) and a PHY, and the **transformer** is what makes the link work over 100 m: it isolates (1.5 kV) the two ends, so that their grounds may differ, and it blocks the common mode. The SPI controller is a good choice for few pins, but the bus, not the wire, limits the rate. The same cable can bring the power (PoE), at a cost of a few percent in the cable; the 48 V helps because the current is small.

## Limits

- The efficiency counts only the frame; TCP acknowledgements, the connection and the protocols above (TLS, HTTP) cost more, and a small processor cannot always fill the wire.
- The loss of the cable follows the square root of the frequency only; the real cable has a dielectric loss and the crosstalk and return loss of the connectors.
- The overhead of the SPI controller (12 bytes) is a rough figure; the real controller has register accesses, interrupts and a buffer of a few kilobytes, and the processor's own time is not counted.
- PoE needs the detection and classification handshake of the standard (this model gives only the steady-state power) and a converter at the device with its own efficiency (chapter 15).
- Auto-negotiation, the 10 Mbit/s mode, the Gigabit mode (four pairs) and Ethernet over a single pair are not discussed.

## Exercises

1. What is the efficiency of a UDP frame with 200 bytes of data?
2. How much is the user rate with a controller at 40 MHz SPI?
3. What is the current of PoE for a device of 25 W at 48 V (loop 12.5 Ω)?

### Solutions

1. The payload is 228 B, the wire 266 B, so $200/266 = 75.2$ %.
2. $1500 + 12 = 1512$ bytes in 302 µs, so $1472\cdot8/302\,\mu\mathrm{s} = 38.9$ Mbit/s.
3. $I = (48 - \sqrt{48^2 - 4\cdot12.5\cdot25})/25 = (48 - 32.5)/25 = 0.62$ A (a loss of 4.8 W: the case of the higher-power standards, which use all four pairs to halve the loop resistance).
