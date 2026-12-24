# 28.13 RS-485: a differential bus for long wires

**Question.** Why does a pair of wires with a differential signal reach a kilometre where the RS-232 reaches a few metres? What do the termination of 120 Ω, the bias resistors and the number of nodes do to the signal on the bus, and how long may the bus be at a given rate?

**You need:** [chapter 28.12](../12-uart-and-rs-232/lesson.m.md) (the serial frame and RS-232) and [chapter 19.1](../../19-lines-coupling-and-decoupling/01-when-a-wire-is-a-line/lesson.m.md) (a line has an impedance, and the end reflects). **You get:** the reflection from the end of the cable for each termination, the longest bus for each rate, the bias that keeps the idle bus valid, and the load of the nodes on the driver.

## The circuit

A twisted pair of characteristic impedance $Z_0 = 120\,\Omega$ with a transceiver at each node, a resistor of 120 Ω at each of the two ends, and one pair of bias resistors that pull the idle bus to a defined state.

| Symbol | Meaning | Value |
|---|---|---|
| $Z_0$ | cable impedance | 120 Ω |
| $v$ | propagation speed | 0.67 c, so 4.98 ns/m |
| $R_T$ | termination at each end | 120 Ω |
| $V_{cc}$ | supply of the bias | 5 V |
| $V_{th}$ | receiver threshold | ±200 mV |
| UL | one unit load (input resistance) | 12 kΩ |
| nodes | on the bus | 32 (or 256 at 1/8 UL) |
| driver | minimum differential output | 1.5 V into 54 Ω |

The values are **chosen for the lesson** in the range of the standard (TIA/EIA-485); the length of the bus for each rate uses the rule of thumb $L\,b \le 10^8$ m·bit/s, not a value of a datasheet.

## Equations

**Reflection** at the end of a line with the load $R$:

$$\Gamma = \frac{R - Z_0}{R + Z_0} \tag{1}$$

zero when $R = Z_0$, +1 open, −1 shorted.

**Electrically long.** A wire needs a termination when the round trip $2\,t_p$ is longer than the rise time $t_r \approx 0.1\,t_{bit}$:

$$L_{crit} = \frac{t_r}{2\,t_p'} \tag{2}$$

with $t_p'$ the delay per metre.

**Bias.** With the two terminations in parallel (60 Ω) and two bias resistors $R_b$ in series the idle voltage on the pair is

$$V_{idle} = V_{cc}\,\frac{60}{2R_b + 60} \tag{3}$$

and it must be above the threshold, with margin, so that a silent bus is read as *idle (1)* and not as noise.

**Load.** $N$ receivers of $12\,\mathrm{k}\Omega$ in parallel are $12\,\mathrm{k}\Omega/N$, in parallel with the two terminations.

## Compute

```ndsharp
double Z0 = 120;
Console.WriteLine("termination R (ohm)   reflection");
foreach (var R in new[] { 1e9, 240, 150, 120, 100, 60, 0 })
    Console.WriteLine($"{R,-12:0.##}         {(R - Z0)/(R + Z0):+0.000;-0.000}");
Console.WriteLine();
double tp = 4.98e-9;
Console.WriteLine("rate (bit/s)  bit (us)  rise (ns)  unterminated limit (m)   max bus (m)");
foreach (var b in new[] { 9600.0, 115200, 1e6, 10e6 })
{
    var tb = 1/b; var tr = 0.1*tb;
    Console.WriteLine($"{b,-12:0.##}  {tb*1e6,7:0.00}  {tr*1e9,8:0}  {tr/(2*tp),20:0.0}      {Math.Min(1200, 1e8/b),8:0}");
}
Console.WriteLine();
Console.WriteLine("bias Rb (ohm)   idle V (V)   margin over 200 mV");
foreach (var Rb in new[] { 330.0, 470, 560, 1000, 2200 })
{
    var v = 5*60/(2*Rb + 60);
    Console.WriteLine($"{Rb,-12:0}   {v:0.000}        {(v - 0.2)*1e3:+0;-0} mV");
}
Console.WriteLine();
Console.WriteLine("nodes   input R (ohm)   load seen by driver (ohm)   current for 2 V (mA)");
foreach (var n in new[] { 1.0, 8, 32, 128 })
{
    var rin = 12e3/n; var rl = 1/(1/rin + 1/60.0);
    Console.WriteLine($"{n,-6:0}  {rin,12:0}   {rl,22:0.0}   {2/rl*1e3,20:0.0}");
}
var bd = Logspace(3, 7, 40);
NewFigure();
Loglog(bd, bd.Map(b => Math.Min(1200, 1e8/b)), "#2a78d6", 2, label: "longest bus");
Loglog(bd, bd.Map(b => 0.1/b/(2*tp)), "#eb6834", 2, label: "termination needed beyond");
XLabel("rate (bit/s)"); YLabel("length (m)");
Title("RS-485: longest bus and the length beyond which a termination is needed");
ShowFigure();
```

```text
termination R (ohm)   reflection
1000000000           +1.000
240                  +0.333
150                  +0.111
120                  +0.000
100                  -0.091
60                   -0.333
0                    -1.000

rate (bit/s)  bit (us)  rise (ns)  unterminated limit (m)   max bus (m)
9600           104.17     10417                1045.9          1200
115200           8.68       868                  87.2           868
1000000          1.00       100                  10.0           100
10000000         0.10        10                   1.0            10

bias Rb (ohm)   idle V (V)   margin over 200 mV
330            0.417        +217 mV
470            0.300        +100 mV
560            0.254        +54 mV
1000           0.146        -54 mV
2200           0.067        -133 mV

nodes   input R (ohm)   load seen by driver (ohm)   current for 2 V (mA)
1              12000                     59.7                   33.5
8               1500                     57.7                   34.7
32               375                     51.7                   38.7
128               94                     36.6                   54.7
```

![Figure 1](lesson.cs_images/cell-002-1.png)

A termination equal to the cable ($120\,\Omega$) reflects **nothing**; open it and the full wave returns (+1), 240 Ω reflects 33 %, 100 Ω −9 %. A bus needs a termination when its length passes the **87 m** of 115 200 baud (10 m at 1 Mbit/s, 1 m at 10 Mbit/s); the rule of thumb gives 868 m at 115 200 baud, 100 m at 1 Mbit/s and the cap of 1 200 m up to 83 kbit/s. Idle with two bias resistors of 470 Ω the pair stays at **0.300 V** (+100 mV over the threshold), with 560 Ω at 0.254 V (+54 mV), and with 1 kΩ at 0.146 V it is *below* the threshold. 32 nodes load the driver with 51.7 Ω (38.7 mA for a swing of 2 V); 128 nodes at 12 kΩ each would need 54.7 mA.

## Check

```ndsharp
Check(Abs((240 - Z0)/(240 + Z0) - 0.333) < 0.001 && Abs((100 - Z0)/(100 + Z0) + 0.091) < 0.001, "reflection");
Check(Abs(0.1/115200/(2*tp) - 87.2) < 0.1 && Abs(0.1/1e6/(2*tp) - 10.0) < 0.1, "electrically long");
Check(Abs(5*60.0/(2*470 + 60) - 0.300) < 0.001 && 5*60.0/(2*1000 + 60) < 0.2, "bias");
Check(Abs(2*(1/(12e3/32) + 1/60.0)*1e3 - 38.7) < 0.1, "driver load");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Differential signalling puts the information in the *difference* of the two wires, so a noise that couples equally into both (common mode, up to −7…+12 V for the receiver) cancels, and the twisted pair makes the coupling equal: this is why the bus reaches a kilometre at a modest rate. The price of the length is the line behaviour: the bus must end on its characteristic impedance (a resistor of 120 Ω at **each** of the two ends, never in the middle), the nodes hang on short stubs, and the product length × rate is bounded by the loss of the cable. The termination loads the driver (60 Ω), and the bias resistors keep a silent bus above the threshold so that the receivers read *idle* rather than noise; they are a compromise between the margin and the current, and only one pair is fitted on the whole bus.

## Limits

- The reflection is that of one step on a lossless line; the bounce diagram with a stub and the loss of the cable are not computed.
- The rule $L\,b \le 10^8$ is empirical and depends on the cable, the driver and the accepted jitter; it is not a guarantee.
- The ground potential difference between the nodes (the common-mode range) is not modelled: a long bus may need a ground wire or an isolated transceiver.
- The direction control (driver enable, turnaround time) and the protocol (Modbus type, addressing, collisions) are not discussed.
- The failsafe receivers with the threshold built in and the supply of the bias at 3.3 V change the numbers of equation (3).

## Exercises

1. A termination of 150 Ω on a 120 Ω line: what part of the wave returns?
2. How much is the idle voltage with $R_b = 390\,\Omega$ and a supply of 3.3 V?
3. How long may an unterminated stub be at 1 Mbit/s?

### Solutions

1. $\Gamma = 30/270 = 0.111$, 11 %.
2. $3.3\cdot60/(780 + 60) = 0.236$ V, +36 mV over the threshold.
3. $L_{crit} = 100\,\mathrm{ns}/(2\cdot4.98\,\mathrm{ns/m}) = 10$ m (the stub itself must be much shorter, a few tens of centimetres).
