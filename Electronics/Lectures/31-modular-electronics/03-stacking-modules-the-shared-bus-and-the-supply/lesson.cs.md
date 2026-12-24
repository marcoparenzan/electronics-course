# 31.3 Stacking modules: the shared bus and the supply budget

**Question.** Breakout modules are built so that they can be plugged together, and each carries its own pull-up resistors on the two-wire bus. What happens to the pull-up as modules are added: how many are enough to make the bus fast, how many are too many for the pins that pull it low? And what does the sum of the currents of the modules ask of the 5 V supply and of the regulator that makes 3.3 V from it?

**You need:** [chapter 27.4](../../27-digital-in-practice/04-shift-registers-and-serial-buses/lesson.m.md) (shift registers and serial buses) and [chapter 31.1](../01-reading-a-datasheet-limits-derating-and-spread/lesson.m.md) (reading a data sheet). **You get:** the pull-up in parallel of $N$ modules, the rise time of the bus at 400 kHz, the number of modules that the pins can sink, and the budget of current and dissipation of a stack of five modules.

## The circuit

A bus line with the pull-ups of $N$ modules in parallel, the capacitance of the wires and of the pins, and a pin that pulls it low.

| Symbol | Meaning | Value |
|---|---|---|
| $R_m$ | pull-up on each module | 10 kΩ |
| $C_0$, $C_m$ | wire and master, each module | 40 pF, 15 pF |
| $V_{CC}$ | bus supply | 3.3 V |
| $I_{OL}$ at $V_{OL}$ | pull-down of a pin | 3 mA at 0.4 V |
| $t_{r,max}$ | 400 kHz mode | 300 ns |
| supply | USB, regulator | 5 V 500 mA, linear to 3.3 V |

The values are **chosen for the lesson**; the data sheets of the modules and of the bus give the real ones.

## Equations

**Parallel pull-ups.** $N$ modules give $R_p = R_m/N$ and the line capacitance $C = C_0 + NC_m$.

**Rise time.** From 30 % to 70 % of $V_{CC}$ the line takes

$$t_r = 0.8473\,R_pC \tag{1}$$

**Low level.** The pin is a resistor $R_{on} = 0.4\,\mathrm{V}/3\,\mathrm{mA}$ and the low level is $V_{OL} = V_{CC}R_{on}/(R_p + R_{on})$, which must stay under 0.4 V:

$$R_p \ge \frac{V_{CC} - 0.4\,\mathrm{V}}{3\,\mathrm{mA}} \tag{2}$$

**Supply.** The modules add their currents; the linear regulator dissipates $(V_{in} - V_{out})I_{3V3}$.

## Compute

```ndsharp
double rm = 10e3, c0 = 40e-12, cm = 15e-12, vcc = 3.3, ron = 0.4/3e-3;
double rmin = (vcc - 0.4)/3e-3;
Console.WriteLine($"minimum pull-up {rmin:0} ohm");
Console.WriteLine(" N   Rp (ohm)   C (pF)   tr (ns)   400 kHz   Vol (V)   low level");
foreach (var n in new[] { 1, 2, 4, 6, 8, 10, 11, 12 })
{
    double rp = rm/n, c = c0 + n*cm;
    double tr = 0.8473*rp*c, vol = vcc*ron/(rp + ron);
    Console.WriteLine($"{n,2}   {rp,8:0}   {c*1e12,6:0}   {tr*1e9,7:0}   {(tr <= 300e-9 ? "yes" : "no"),7}   {vol,7:0.000}   {(vol <= 0.4 ? "yes" : "no"),9}");
}
int nhi = (int)Math.Floor(rm/rmin);
Console.WriteLine($"modules allowed by the pins: up to {nhi}");
var nn = Arange(1, 13.0);
var trv = nn.Map(n => 0.8473*(rm/n)*(c0 + n*cm));
int nlow = Array.FindIndex(trv, t => t <= 300e-9) + 1;
Console.WriteLine($"modules needed for 400 kHz: from {nlow}");

double[] im = { 30, 4, 20, 45, 100 };
double itot = im.Sum();
Console.WriteLine($"total {itot:0} mA at 3.3 V; USB margin {500 - itot:0} mA; regulator dissipation {(5 - 3.3)*itot*1e-3:0.00} W");
Console.WriteLine($"without the SD card: {itot - 100:0} mA, {(5 - 3.3)*(itot - 100)*1e-3:0.00} W; with a second radio: {itot + 45:0} mA");
NewFigure();
Plot(nn, trv.Map(t => t*1e9), "#2a78d6", 2, label: "rise time");
Plot(nn, nn.Map(n => 300.0), "#8c8c8c", 1, label: "limit");
XLabel("modules on the bus"); YLabel("rise time (ns)");
Title("Rise time of the bus: more pull-ups in parallel make it faster");
ShowFigure();
```

```text
minimum pull-up 967 ohm
 N   Rp (ohm)   C (pF)   tr (ns)   400 kHz   Vol (V)   low level
 1      10000       55       466        no     0.043         yes
 2       5000       70       297       yes     0.086         yes
 4       2500      100       212       yes     0.167         yes
 6       1667      130       184       yes     0.244         yes
 8       1250      160       169       yes     0.318         yes
10       1000      190       161       yes     0.388         yes
11        909      205       158       yes     0.422          no
12        833      220       155       yes     0.455          no
modules allowed by the pins: up to 10
modules needed for 400 kHz: from 2
total 199 mA at 3.3 V; USB margin 301 mA; regulator dissipation 0.34 W
without the SD card: 99 mA, 0.17 W; with a second radio: 244 mA
```

![Figure 1](lesson.cs_images/cell-002-1.png)

The smallest pull-up that the pins can sink is **967 Ω**. One module has a pull-up of 10 kΩ, a line of 55 pF and a rise time of **466 ns**, too slow for 400 kHz; with two modules the rise time is 297 ns (1 % under the limit), with four 212 ns, with ten 161 ns. The low level is 0.043 V with one module, 0.388 V with **10** and 0.422 V with 11, over the 0.4 V limit: the bus supports 2 to 10 modules with their own pull-ups. The five modules of the stack (30, 4, 20, 45 and 100 mA, with the radio transmitting and the card writing) take **199 mA** at 3.3 V, leave 301 mA of the USB supply and dissipate **0.34 W** in the linear regulator.

## Check

```ndsharp
Check(Abs(rmin - 966.67) < 0.01 && nhi == 10 && Abs(0.8473*rm*(c0 + cm) - 466e-9) < 1e-9, "pull-up and rise time");
Check(Abs(0.8473*(rm/2)*(c0 + 2*cm)*1e9 - 297) < 0.5 && Abs(0.8473*(rm/10)*(c0 + 10*cm)*1e9 - 161) < 0.5, "two and ten modules");
Check(Abs(vcc*ron/(rm/10 + ron) - 0.388) < 0.001 && vcc*ron/(rm/11 + ron) > 0.4 && vcc*ron/(rm/10 + ron) < 0.4, "low level");
Check(itot == 199 && Abs((5 - 3.3)*itot*1e-3 - 0.3383) < 0.001 && nlow == 2, "supply and range");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Pull-ups in parallel make a stronger pull-up, so adding modules makes the bus *faster* (a single module of 10 kΩ is too slow at 400 kHz) until the pull-up is stronger than the pins can sink (967 Ω, 10 modules here): the bus works in a window of numbers of modules, and the cure outside it is to remove or cut the pull-ups of the extra modules (a solder jumper) or to add the right one at the master. The same stacking adds the currents: the sum of the worst cases is 199 mA, and a linear regulator turns the difference of voltage into heat (0.34 W), so the real limits of a stack are the USB current, the regulator and the order in which the modules work together, not the count of connectors.

## Limits

- The pull-ups are modelled as ideal resistors and the capacitance as a sum; real traces, connectors and cables make the line a distributed one, with the reflections and the limit of 400 pF of the standard.
- The modules are of the same voltage; a module with its own pull-up to 5 V on a 3.3 V bus brings the line up to 5 V, over the limit of the 3.3 V pins (chapter 27.1), and needs a level shifter.
- Two modules with the same address cannot share the bus, whatever the electrical limits: the address is the first thing to check.
- The currents are the maxima at the same time, a pessimistic assumption; the average of a duty-cycled system (chapter 28.5) is much smaller, and the start-up (inrush into the capacitors of the modules) has its own peak.
- The rise time is the 30 % to 70 % one of an RC line; a driver with a current source and the edge rate control of the pins change it.

## Exercises

1. How many modules of 4.7 kΩ pull-up (at 3.3 V) can the pins support?
2. What is the rise time with 6 modules of 4.7 kΩ and 15 pF each, with 40 pF of wire?
3. What is the dissipation of the regulator if the stack runs from a 9 V supply?

### Solutions

1. $\lfloor4700/967\rfloor = 4$ modules.
2. $R_p = 783$ Ω, $C = 130$ pF and $t_r = 0.8473\cdot783\cdot130\,\mathrm{pF} = 86$ ns (but 783 Ω is under the minimum: the bus fails the low level).
3. $(9 - 3.3)\cdot0.199 = 1.13$ W.
