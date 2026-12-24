# 31.6 Powering a stack of modules from USB

**Question.** A project of modules (a Wi-Fi microcontroller, a display, sensors, a short LED strip) is powered from a USB cable. How much current may it draw from a computer port or a USB-C charger, how does the board find out what the source offers, and how much voltage is left at the board after the cable when the radio transmits and the LEDs are on?

**You need:** [lesson 31.3](../03-stacking-modules-the-shared-bus-and-the-supply/lesson.m.md) (stacking modules), [lesson 22.2](../../22-components-and-wiring/02-wires-gauge-resistance-and-ampacity/lesson.m.md) (wire resistance) and [lesson 28.9](../../28-microcontrollers/09-powering-from-a-lithium-cell-ldo-or-switching/lesson.m.md) (the regulator's dropout). **You get:** the current budget of the stack, the voltage a USB-C sink reads on its CC pin for each current the source advertises, the voltage at the board through three cable gauges, and the margin left for a 3.3 V regulator.

## The circuit

The source is a USB port or a charger at 5 V. A USB-C source pulls the CC line up through a resistor $R_p$ whose value advertises its current; the board pulls it down through $R_d$ = 5.1 kΩ and reads the voltage. The current flows through the cable's VBUS and ground wires and through four contacts, then through a 3.3 V LDO (dropout 0.3 V at the peak current) to the modules; the LED strip runs on 5 V directly.

| Load | Typical (mA) | Peak (mA) |
|---|---|---|
| Wi-Fi microcontroller | 80 | 350 (transmitting) |
| display | 40 | 80 |
| sensors | 10 | 20 |
| LED strip, 8 LEDs | 0 (off) | 480 (white, full) |

| Symbol | Meaning | Value |
|---|---|---|
| port limits | USB 2.0, USB 3.x, USB-C 1.5 A, USB-C 3 A | 0.5, 0.9, 1.5, 3 A |
| $R_p$ to 5 V | default, 1.5 A, 3 A | 56 kΩ, 22 kΩ, 10 kΩ |
| CC thresholds | default below 0.66 V, 1.5 A up to 1.23 V, 3 A above | |
| cable | 1 m; 28, 24, 20 AWG power wires | 213, 84, 33 mΩ per metre each |
| contacts | four in the path | 30 mΩ each |
| LDO | output, dropout | 3.3 V, 0.3 V |

The values are **chosen for the lesson**, in the range of the USB specifications and of common modules.

## Equations

**CC detection.** The sink sees a divider: $V_{CC} = 5\cdot R_d/(R_p + R_d)$, compared with the two thresholds.

**Cable drop.** The current goes out on VBUS and back on ground: $R_{path} = 2\,r_{wire}\,\ell + 4R_{contact}$, and the board sees

$$V_{board} = 5 - I R_{path} \tag{1}$$

**Regulator margin.** The LDO needs $V_{board} \ge 3.3 + V_{dropout}$; the margin is $V_{board} - 3.6$ V.

## Compute

```ndsharp
var typ = new[] { 80, 40, 10, 0 }; var pk = new[] { 350, 80, 20, 480 };
Console.WriteLine($"typical {typ.Sum()} mA, peak with radio and LEDs {pk.Sum()} mA, peak without LEDs {pk.Take(3).Sum()} mA");
foreach (var (name, lim) in new[] { ("USB 2.0", 500), ("USB 3.x", 900), ("USB-C 1.5 A", 1500), ("USB-C 3 A", 3000) })
    Console.WriteLine($"{name,-12} {lim,4} mA: {(pk.Sum() <= lim ? "enough" : "not enough")} for the peak");
Console.WriteLine("Rp (kohm)  V on CC (V)  advertised");
foreach (var Rp in new[] { 56, 22, 10 })
{
    var v = 5*5.1/(Rp + 5.1);
    var a = v < 0.66 ? "default USB" : (v < 1.23 ? "1.5 A" : "3 A");
    Console.WriteLine($"{Rp,-9}  {v,-11:0.000}  {a}");
}
Console.WriteLine("wire     path (mohm)  board at 0.93 A (V)  LDO margin (V)  board at 0.45 A (V)");
foreach (var (name, rw) in new[] { ("28 AWG", 0.213), ("24 AWG", 0.084), ("20 AWG", 0.033) })
{
    var Rpath = 2*rw*1 + 4*0.03;
    Console.WriteLine($"{name,-7}  {Rpath*1e3,-11:0}  {5 - 0.93*Rpath,-19:0.000}  {5 - 0.93*Rpath - 3.6,-14:0.000}  {5 - 0.45*Rpath:0.000}");
}
var Iv = Linspace(0, 1.5, 100);
NewFigure();
Plot(Iv, Iv.Map(x => 5 - x*(2*0.213 + 0.12)), "#8c8c8c", 2, label: "28 AWG");
Plot(Iv, Iv.Map(x => 5 - x*(2*0.084 + 0.12)), "#eb6834", 2, label: "24 AWG");
Plot(Iv, Iv.Map(x => 5 - x*(2*0.033 + 0.12)), "#2a78d6", 2, label: "20 AWG");
Plot(new[] { 0.0, 1.5 }, new[] { 3.6, 3.6 }, "#8c8c8c", 1, label: "LDO limit");
XLabel("current (A)"); YLabel("voltage at the board (V)");
Title("1 m USB cable: 28 AWG (gray), 24 AWG (orange), 20 AWG (blue); LDO limit dashed");
ShowFigure();
```

```text
typical 130 mA, peak with radio and LEDs 930 mA, peak without LEDs 450 mA
USB 2.0       500 mA: not enough for the peak
USB 3.x       900 mA: not enough for the peak
USB-C 1.5 A  1500 mA: enough for the peak
USB-C 3 A    3000 mA: enough for the peak
Rp (kohm)  V on CC (V)  advertised
56         0.417        default USB
22         0.941        1.5 A
10         1.689        3 A
wire     path (mohm)  board at 0.93 A (V)  LDO margin (V)  board at 0.45 A (V)
28 AWG   546          4.492                0.892           4.754
24 AWG   288          4.732                1.132           4.870
20 AWG   186          4.827                1.227           4.916
```

![Figure 1](lesson.cs_images/cell-002-1.png)

The stack draws **130 mA** typically but **930 mA** at the peak, with the radio transmitting and the strip at full white; without the LEDs the peak is 450 mA. A USB 2.0 port (500 mA) and even a USB 3.x port (900 mA) are not enough for the full peak; a USB-C source advertising 1.5 A or 3 A is. The sink reads 0.417 V on CC from a default source, **0.941 V** from a 1.5 A source and 1.689 V from a 3 A source. Through a 1 m cable with 28 AWG power wires the path is 546 mΩ and the board sees **4.49 V** at the peak, still 0.89 V above what the LDO needs; with 20 AWG wires it sees 4.83 V.

## Check

```ndsharp
Check(pk.Sum() == 930, "peak budget");
Check(Abs(5*5.1/27.1 - 0.941) < 0.001 && 5*5.1/61.1 < 0.66 && 5*5.1/15.1 > 1.23, "CC levels");
Check(Abs(5 - 0.93*(2*0.213 + 0.12) - 4.492) < 0.001, "voltage at the board");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

USB gives 5 V, but how much current depends on the source, and the board must not assume more than it is offered: 500 mA from a USB 2.0 port, 900 mA from USB 3.x, and with USB-C whatever the source advertises with its pull-up on CC, which the board reads with a 5.1 kΩ resistor and a comparator or an ADC pin. A stack of modules is mostly light (130 mA) but has heavy peaks (radio bursts, LEDs), and the peaks set both the source needed and the voltage drop in the cable. Thin cables with 28 AWG power wires lose half a volt at 1 A; that is still enough for a 3.3 V LDO with a low dropout, but not for one with 1 V of dropout, nor for 5 V parts that expect a full 5 V. The usual fixes are to cap the LED brightness in firmware, put a large capacitor on the board for the radio bursts, and choose a thicker, shorter cable.

## Limits

- The port limits are the nominal ones; many ports supply more without complaint, and some cut off sharply at the limit.
- USB Power Delivery (higher voltages negotiated over CC) is not covered; only the plain 5 V advertisement is.
- The CC thresholds are those of a sink; a sink must also tolerate the tolerance of $R_p$ and $R_d$.
- The cable resistances are for typical 1 m cables; cheap cables can be worse, and connectors wear.
- The peaks are added as if simultaneous; in practice the radio's bursts are short and a capacitor supplies part of them.

## Exercises

1. If the LEDs are limited in firmware to 240 mA, which ports are enough?
2. What voltage reaches the board through a 2 m cable with 28 AWG wires at 0.93 A?
3. A board mistakenly uses 10 kΩ instead of 5.1 kΩ for $R_d$. What does it read from a 1.5 A source?

### Solutions

1. The peak becomes 690 mA: USB 3.x and USB-C are enough, a USB 2.0 port is not.
2. $R_{path} = 2\cdot0.213\cdot2 + 0.12 = 0.972$ Ω, so 4.10 V; still 0.50 V above the LDO limit.
3. $5\cdot10/32 = 1.56$ V, above 1.23 V: the board thinks it may take 3 A and can overload the source.
