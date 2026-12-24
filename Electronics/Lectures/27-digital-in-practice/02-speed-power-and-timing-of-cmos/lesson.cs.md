# 27.2 Speed, power and timing of CMOS

**Question.** A CMOS gate has a delay that grows with what it drives, and a power that grows with frequency and with the square of the supply. How many inputs can one output drive before an edge is too slow, how much power does a clock line cost at 5 V and at 3.3 V, how fast can a ring of inverters run, and when do the setup and hold times of the flip-flops fix the maximum clock?

**You need:** [chapter 12.2](../../12-digital-electronics/02-gates-from-transistors/lesson.m.md) (gates from transistors) and [chapter 12.4](../../12-digital-electronics/04-latches-and-flip-flops/lesson.m.md) (flip-flops). **You get:** the delay of a gate against its load, the dynamic power $CV^2f$, the frequency of a ring oscillator, the minimum clock of a synchronous path with skew, and the hold violation that no clock slowing cures.

## The circuit

An output (a resistance and an intrinsic delay) driving the input capacitances of the gates it feeds, plus the wire.

| Symbol | Meaning | Value |
|---|---|---|
| $t_{pd0}$ | intrinsic delay of a gate | 6 ns |
| $R_o$ | output resistance | 50 Ω |
| $C_{in}$ | input capacitance of a gate | 5 pF |
| $C_w$ | wire and pads | 10 pF |
| $C_{pd}$ | power-dissipation capacitance of a gate | 20 pF |
| $t_{cq}$, $t_{su}$, $t_h$ | flip-flop: clock to output, setup, hold | 12 ns, 10 ns, 3 ns |
| $t_{logic}$ | logic between two flip-flops: maximum and minimum | 15 ns, 1 ns |

The values are of the order of a 74HC family at 5 V, **chosen for the lesson**.

```ndsharp
Schematic("A gate output: a resistance charging the inputs it drives",
    "vsource 0,3 0,8 5 V",
    "wire 0,8 2,8",
    "resistor 2,8 5,8 Ro 50",
    "capacitor 5,8 5,3 CL N inputs",
    "wire 0,3 5,3",
    "ground 0,3");
```

![Figure 1](lesson.cs_images/cell-001-1.svg)

## Equations

**Delay.** $t_{pd} = t_{pd0} + 0.69\,R_oC_L$, with $C_L = NC_{in} + C_w$: the delay is linear in the fan-out $N$.

**Power.** Each transition charges and discharges the capacitance, so a gate that switches at $f$ dissipates

$$P = (C_{pd} + C_L)\,V_{DD}^2\,f \tag{1}$$

and nothing at rest (apart from the leakage).

**Ring oscillator.** $n$ inverters in a ring ($n$ odd) oscillate at $f = 1/(2\,n\,t_{pd})$.

**Synchronous path.** Between two flip-flops with a clock skew $t_s$ (the second clock later by $t_s$):

$$T \ge t_{cq} + t_{logic,max} + t_{su} + t_s, \qquad t_{cq} + t_{logic,min} \ge t_h + t_s \tag{2}$$

The first fixes the clock; the second (hold) does not depend on the clock at all.

## Compute

The delay against the fan-out, the power, the ring oscillator, the maximum clock and the hold.

```ndsharp
double tpd0 = 6e-9, Ro = 50, Cin = 5e-12, Cw = 10e-12, Cpd = 20e-12;
double tpd(double N) => tpd0 + 0.69*Ro*(N*Cin + Cw);
foreach (int N in new[] { 1, 4, 10, 20, 50, 100 })
    Console.WriteLine($"fan-out {N,3}: load {(N*Cin + Cw)*1e12:F0} pF, delay {tpd(N)*1e9:F1} ns, rise time (10-90 %) {2.2*Ro*(N*Cin + Cw)*1e9:F1} ns");
double CL = 15e-12;
foreach (double V in new[] { 5, 3.3 })
    foreach (double f in new[] { 1e6, 10e6, 50e6 })
        Console.WriteLine($"{V:F1} V, {f*1e-6,3:F0} MHz: {(Cpd + CL)*V*V*f*1e3:F2} mW per gate with a load of 15 pF");
Console.WriteLine($"5 V to 3.3 V saves {100*(1 - Math.Pow(3.3/5, 2)):F0} % of the dynamic power");
foreach (int n in new[] { 3, 5, 11 })
    Console.WriteLine($"ring of {n,2} inverters, each driving one input: {1/(2*n*tpd(1))*1e-6:F1} MHz (delay {tpd(1)*1e9:F1} ns)");
double tcq = 12e-9, tsu = 10e-9, th = 3e-9, tmax = 15e-9, tmin = 1e-9;
foreach (double ts in new[] { 0, 5e-9, 12e-9 })
{
    double T = tcq + tmax + tsu + ts, holdm = tcq + tmin - th - ts;
    Console.WriteLine($"skew {ts*1e9,2:F0} ns: minimum period {T*1e9:F0} ns ({1e-6/T:F1} MHz); hold margin {holdm*1e9:+0;-0} ns {(holdm >= 0 ? "ok" : "VIOLATED")}");
}
Console.WriteLine($"clock to 100 inputs from one gate: load {(100*Cin + Cw)*1e12:F0} pF, rise time {2.2*Ro*(100*Cin + Cw)*1e9:F0} ns, peak current about {1e3*(100*Cin + Cw)*5/(2.2*Ro*(100*Cin + Cw)):F0} mA; with 10 buffers of 10 inputs: {2.2*Ro*(10*Cin + Cw)*1e9:F1} ns");
double[] Nn = Arange(1, 101);
NewFigure();
Plot(Nn, Nn.Map(n => tpd(n)*1e9), Blue, 2);
XLabel("fan-out (inputs driven)"); YLabel("delay (ns)"); Title("Delay of a gate against its fan-out");
ShowFigure();
```

```text
fan-out   1: load 15 pF, delay 6.5 ns, rise time (10-90 %) 1.7 ns
fan-out   4: load 30 pF, delay 7.0 ns, rise time (10-90 %) 3.3 ns
fan-out  10: load 60 pF, delay 8.1 ns, rise time (10-90 %) 6.6 ns
fan-out  20: load 110 pF, delay 9.8 ns, rise time (10-90 %) 12.1 ns
fan-out  50: load 260 pF, delay 15.0 ns, rise time (10-90 %) 28.6 ns
fan-out 100: load 510 pF, delay 23.6 ns, rise time (10-90 %) 56.1 ns
5.0 V,   1 MHz: 0.87 mW per gate with a load of 15 pF
5.0 V,  10 MHz: 8.75 mW per gate with a load of 15 pF
5.0 V,  50 MHz: 43.75 mW per gate with a load of 15 pF
3.3 V,   1 MHz: 0.38 mW per gate with a load of 15 pF
3.3 V,  10 MHz: 3.81 mW per gate with a load of 15 pF
3.3 V,  50 MHz: 19.06 mW per gate with a load of 15 pF
5 V to 3.3 V saves 56 % of the dynamic power
ring of  3 inverters, each driving one input: 25.6 MHz (delay 6.5 ns)
ring of  5 inverters, each driving one input: 15.3 MHz (delay 6.5 ns)
ring of 11 inverters, each driving one input: 7.0 MHz (delay 6.5 ns)
skew  0 ns: minimum period 37 ns (27.0 MHz); hold margin +10 ns ok
skew  5 ns: minimum period 42 ns (23.8 MHz); hold margin +5 ns ok
skew 12 ns: minimum period 49 ns (20.4 MHz); hold margin -2 ns VIOLATED
clock to 100 inputs from one gate: load 510 pF, rise time 56 ns, peak current about 45 mA; with 10 buffers of 10 inputs: 6.6 ns
```

![Figure 2](lesson.cs_images/cell-004-1.png)

The delay of a gate is 6.5 ns for one input, 8.1 ns for ten, **15.0 ns for fifty and 23.6 ns for a hundred**, with a rise time of 56 ns at the last: the fan-out limit is set by the edge, not by the current. A gate with a load of 15 pF dissipates **0.88 mW at 1 MHz and 8.75 mW at 10 MHz** at 5 V; at 3.3 V 0.38 and 3.81 mW: **56 %** less. A ring of 5 inverters oscillates at 15.3 MHz, one of 11 at 7.0 MHz. With the flip-flops of the lesson the minimum period is 37 ns (27.0 MHz) without skew and 42 ns (23.8 MHz) with 5 ns of skew; with a skew of 12 ns the hold margin is **−2 ns**: the data change before the second flip-flop has captured the old value, and it fails at *every* frequency. A clock sent by one gate to 100 inputs (510 pF) has a rise time of 56 ns and a peak current of 45 mA; ten buffers of ten inputs have 6.6 ns.

## Check

```ndsharp
Check(Abs(tpd(1)*1e9 - 6.52) < 0.01 && Abs(tpd(50)*1e9 - 15.0) < 0.1 && Abs(tpd(100)*1e9 - 23.6) < 0.1, "delay");
Check(Abs((Cpd + CL)*25*10e6*1e3 - 8.75) < 1e-9 && Abs(100*(1 - Math.Pow(3.3/5, 2)) - 56.4) < 0.05, "power");
Check(Abs(1/(2*5*tpd(1))*1e-6 - 15.3) < 0.1 && Abs(1/(2*11*tpd(1))*1e-6 - 7.0) < 0.1, "ring oscillator");
Check(Abs((tcq + tmax + tsu)*1e9 - 37) < 1e-9 && Abs((tcq + tmin - th - 12e-9)*1e9 + 2) < 1e-9 && (tcq + tmin - th - 5e-9) > 0, "path and hold");
Check(Abs(2.2*Ro*(100*Cin + Cw)*1e9 - 56.1) < 0.1 && Abs(2.2*Ro*(10*Cin + Cw)*1e9 - 6.6) < 0.1, "clock fan-out");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A CMOS output is a resistance charging the capacitance of what it drives, so the delay and the rise time grow *linearly* with the fan-out (6.5 ns for one input, 24 ns for a hundred); the practical limit is the edge, and a clock for many inputs goes through a tree of buffers. The power is the energy $CV^2$ of every charge, paid at each transition: it is proportional to the frequency and to the square of the supply, hence 8.75 mW per gate at 10 MHz and 56 % less at 3.3 V. A synchronous circuit works when the data arrive before the setup (a minimum period, 37 ns here) *and* do not leave before the hold; the hold depends on the skew and not on the frequency, and the cure for a violation is more delay in the data path or less skew, not a slower clock.

## Limits

- The first-order RC delay is for a gate driving lumped capacitances; a long wire is a line (chapter 19.1), the delay depends on the edge of the input as well as on the load, and the rise and fall are not equal.
- The power does not count the crowbar current of a slow edge (chapter 27.1), the leakage (which grows with temperature and is dominant in the small modern processes) or the internal capacitance beyond $C_{pd}$ given by the datasheet.
- A ring oscillator measures the delay of the gate in the conditions of the ring; it is used to test the speed of a process, not as a clock.
- Real timing includes the variation of the delay with the supply and the temperature (a factor of two across the range), the setup and the hold of every flip-flop and the clock uncertainty (jitter); the tools do it automatically for large designs.
- A hold violation is cured by a delay in the data (a gate or two); in a chip it is a typical post-layout fix.

## Exercises

1. What is the delay of an output with $R_o$ = 40 Ω driving 30 gates of 4 pF, with 8 pF of wire?
2. What clock frequency has the minimum period for $t_{cq}$ = 10 ns, $t_{logic}$ = 20 ns, $t_{su}$ = 5 ns and 4 ns of skew?
3. What is the dynamic power of 20 gates at 2 MHz, 3.3 V, $C_{pd}$ = 20 pF, no load?
 
### Solutions

1. $C = 128$ pF and $t = 6 + 0.69\cdot40\cdot128\cdot10^{-3} = 9.5$ ns.
2. $T = 10 + 20 + 5 + 4 = 39$ ns, so 25.6 MHz.
3. $20\cdot20\cdot10^{-12}\cdot3.3^2\cdot2\cdot10^6 = 8.7$ mW.
