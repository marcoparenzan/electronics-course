# 24.7 An infrared remote control: carrier, code and range

**Question.** A remote control is an infrared LED, a transistor and a microcontroller; the receiver in the television is a photodiode with an amplifier tuned to a carrier. Why is the light switched on and off at 38 kHz, how long does one key press take to send, how much current does the LED draw on average, and how far does it reach?

**You need:** [lesson 24.2](../02-driving-leds/lesson.m.md) (driving LEDs) and [lesson 24.3](../03-photoresistors-photodiodes-and-the-transimpedance-amplifier/lesson.m.md) (photodiodes). **You get:** the LED resistor, the timing of one frame of a common pulse-distance code, the LED's average current during a press, the charge drawn from the batteries per press, and the range against the LED current and the angle.

## The circuit

Two AAA cells (3 V) feed an infrared LED (940 nm) through a resistor and an NPN transistor driven by a microcontroller pin. The pin switches the LED at 38 kHz with a duty of 1/3 during each "mark" and leaves it off during each "space". The receiver is a module with a photodiode, an amplifier and a band-pass filter at 38 kHz followed by a demodulator: it outputs the envelope, ignoring sunlight and lamps, which are steady or flicker at 100 Hz.

The code is a common pulse-distance format: a 9 ms mark and a 4.5 ms space as a header, then 32 bits, each a 562.5 µs mark followed by a space of 562.5 µs (a 0) or 1687.5 µs (a 1), then a final 562.5 µs mark. The 32 bits are an address, its inverse, a command and its inverse, so every frame has exactly sixteen 1s and sixteen 0s. While the key is held, the frame is repeated every 108 ms.

| Symbol | Meaning | Value |
|---|---|---|
| supply | two AAA cells | 3 V |
| LED | forward voltage, peak current | 1.3 V, 100 mA |
| transistor | saturation voltage | 0.2 V |
| carrier | frequency, duty | 38 kHz, 1/3 |
| LED | radiant intensity on axis at 100 mA; at ±20° | 50 mW/sr; half of that |
| receiver | minimum irradiance | 0.25 mW/m² |
| use | key press, presses a day | 0.5 s, 50 |

The values are **chosen for the lesson**.

## Equations

**LED resistor.** $R = (3 - V_F - V_{CE,sat})/I_{pk}$.

**Frame.** The marks last $9 + 33\cdot0.5625$ ms, the frame $9 + 4.5 + 16\cdot1.125 + 16\cdot2.25 + 0.5625$ ms. During a mark the LED is on a third of the time.

**Average current** while a key is held: $\bar I = I_{pk}\cdot\tfrac13\cdot t_{marks}/108$ ms; charge per press $\bar I\,t_{press}$.

**Range.** A point source of radiant intensity $I_e$ (W/sr) gives an irradiance $E = I_e/d^2$ at distance $d$; the receiver works while $E \ge E_{min}$:

$$d_{max} = \sqrt{\frac{I_e}{E_{min}}} \tag{1}$$

The intensity is proportional to the LED current, so the range grows only as its square root.

## Compute

```ndsharp
var Ipk = 0.1; var R = (3 - 1.3 - 0.2)/Ipk;
Console.WriteLine($"LED resistor {R:0} ohm, power in it at the peak {Ipk*Ipk*R*1e3:0} mW");
var tm = 9 + 33*0.5625; var tf = 9 + 4.5 + 16*1.125 + 16*2.25 + 0.5625;
Console.WriteLine($"one frame: {tf:0.00} ms, of which {tm:0.00} ms of marks ({tm*1e-3*38e3:0} carrier cycles)");
var Iav = Ipk/3*tm/108;
Console.WriteLine($"average LED current while held: {Iav*1e3:0.00} mA; charge per 0.5 s press: {Iav*0.5/3600*1e6:0.00} uAh");
Console.WriteLine($"a day of 50 presses: {50*Iav*0.5/3600*1e6:0} uAh; an 800 mAh AAA pair lasts {800e-3/(50*Iav*0.5/3600)/365:0} years on the LED alone");
var Emin = 0.25e-3;
Console.WriteLine("LED current (mA)  range on axis (m)  range at 20 degrees (m)");
foreach (var I in new[] { 20.0, 50, 100, 200 })
{
    var Ie = 50e-3*I/100;
    Console.WriteLine($"{I,-16:0.##}  {Math.Sqrt(Ie/Emin),-17:0.0}  {Math.Sqrt(Ie/2/Emin):0.0}");
}
var Iv = Linspace(5, 300, 200);
NewFigure();
Plot(Iv, Iv.Map(x => Math.Sqrt(50e-3*x/100/Emin)), "#2a78d6", 2, label: "on axis");
Plot(Iv, Iv.Map(x => Math.Sqrt(50e-3*x/100/2/Emin)), "#eb6834", 2, label: "at 20 degrees");
XLabel("LED peak current (mA)"); YLabel("range (m)");
Title("Infrared remote: range on axis (blue) and at 20 degrees (orange)");
ShowFigure();
```

```text
LED resistor 15 ohm, power in it at the peak 150 mW
one frame: 68.06 ms, of which 27.56 ms of marks (1047 carrier cycles)
average LED current while held: 8.51 mA; charge per 0.5 s press: 1.18 uAh
a day of 50 presses: 59 uAh; an 800 mAh AAA pair lasts 37 years on the LED alone
LED current (mA)  range on axis (m)  range at 20 degrees (m)
20                6.3                4.5
50                10.0               7.1
100               14.1               10.0
200               20.0               14.1
```

![Figure 1](lesson.cs_images/cell-002-1.png)

A 100 mA peak from 3 V needs a **15 Ω** resistor. One frame lasts **68.06 ms**, of which 27.56 ms are marks, 1047 cycles of the carrier. While the key is held the LED draws **8.5 mA on average**, so a half-second press costs 1.18 µAh and fifty presses a day 59 µAh: on the LED alone a pair of AAA cells would last decades, so their shelf life and the microcontroller's sleep current decide. At 100 mA the remote reaches **14.1 m** on axis and 10 m at 20°; doubling the current to 200 mA only takes it to 20 m.

## Check

```ndsharp
Check(Abs(R - 15) < 1e-9, "resistor");
Check(Abs(tf - 68.0625) < 1e-9 && Abs(tm - 27.5625) < 1e-9, "frame timing");
Check(Abs(Iav - 8.507e-3) < 1e-5, "average current");
Check(Abs(Math.Sqrt(0.05/0.25e-3) - 14.14) < 0.01 && Abs(Math.Sqrt(0.1/0.25e-3)/Math.Sqrt(0.05/0.25e-3) - Math.Sqrt(2)) < 1e-12, "range");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A room is full of infrared: sunlight, lamps, the heat of people. The receiver ignores all of it because it only amplifies light that flickers at 38 kHz, and the remote only sends light that does. The data are then carried by the length of the pauses between bursts of carrier, a code robust enough to survive a weak, noisy link. The LED is driven hard (100 mA) but only in short bursts, so the battery hardly notices. The range follows the inverse-square law: it grows with the square root of the current, so the cheapest way to reach farther is a more sensitive receiver or a narrower LED beam, not more current. At the edges of the room the light arrives by reflection from walls and ceiling, which is why a remote often works even when not pointed at the television.

## Limits

- The LED is a point source with a fixed intensity at two angles; a real one has a radiation pattern, and its output falls as it warms during long presses.
- The receiver threshold is a single irradiance; sunlight on the receiver raises it, and fluorescent lamps with electronic ballasts that flicker near 38 kHz can blind it.
- Reflections are ignored; indoors they extend the range off axis.
- The LED forward voltage rises with current (1.5 V or more at 200 mA), and the cells' voltage falls as they discharge, lowering the current.
- Several codes and carriers (36 to 40 kHz) are in use; the receiver's band-pass filter is a few kilohertz wide, so a mismatch costs range.

## Exercises

1. What resistor gives a 200 mA peak, and what range on axis?
2. What range does a receiver with 0.15 mW/m² give at 100 mA?
3. How many carrier cycles are in one 562.5 µs mark?

### Solutions

1. $(3 - 1.3 - 0.2)/0.2 = 7.5$ Ω (in practice less, since $V_F$ rises), and 20 m.
2. $\sqrt{0.05/0.15\cdot10^{-3}} = 18.3$ m.
3. $562.5\,\mathrm{\mu s}\cdot38\,\mathrm{kHz} = 21.4$, about 21 cycles.
