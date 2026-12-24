# 28.9 Powering from a lithium cell: LDO or switching regulator, and the radio bursts

**Question.** A single lithium-ion cell goes from 4.2 V full to 3.0 V empty and the part wants 3.3 V: what does a linear regulator (LDO) with a dropout do to the usable charge, and how much energy does it waste? What does a buck-boost converter give? What does the radio burst of 350 mA do to the cell voltage (its internal resistance) and to the supply at the part?

**You need:** [chapter 28.5](../05-power-sleep-and-battery-life/lesson.m.md) (power, sleep and battery life) and [chapter 22.7](../../22-components-and-wiring/07-batteries-as-components/lesson.m.md) (batteries as components). **You get:** the voltage of the cell against the charge, the point at which an LDO drops out, the run time of 1 000 mAh at 80 mA with an LDO and with a buck-boost, the droop of the radio burst, and the capacitor that holds the supply during the response of the regulator.

## The circuit

A cell with an open-circuit voltage that depends on the charge and a series resistance, a regulator to 3.3 V, and the load of the part: 80 mA average with bursts of 350 mA.

| Symbol | Meaning | Value |
|---|---|---|
| $Q$ | capacity | 1 000 mAh |
| $V_{oc}(s)$ | cell, charge fraction $s$ = 0 … 1 | 3.0, 3.3, 3.5, 3.6, 3.75, 4.0, 4.1, 4.2 V at $s$ = 0, 0.05, 0.1, 0.2, 0.5, 0.8, 0.9, 1 |
| $R_b$ | cell resistance | 0.15 Ω |
| LDO | dropout at 350 mA, quiescent | 0.25 V, 20 µA |
| buck-boost | efficiency, minimum input | 90 %, 3.0 V |
| $I_{avg}$, $I_{peak}$ | load | 80 mA, 350 mA for 2 ms |
| $C$, $t_r$ | capacitor, response time of the regulator | 100 µF, 10 µs |

The curve and the values are **chosen for the lesson**, typical of a small lithium cell; they are not those of a cell.

## Equations

**LDO.** It needs $V_{oc} - I R_b \ge 3.3 + V_{do}$; it draws from the cell the same current as the load, so the run time by charge is $t = Q_{usable}/I$, and its efficiency is $V_{out}/V_{in}$.

**Buck-boost.** It keeps 3.3 V down to the minimum input and draws a current $I_{bat} = V_{out}I_{load}/(\eta V_{bat})$, larger when the cell is low, so the run time comes from the energy, by integrating the charge drawn as the voltage falls.

**Burst.** The cell voltage at the terminals is $V_{oc} - IR_b$; the capacitor supplies the load while the regulator responds: $\Delta V = I_{peak}t_r/C$.

## Compute

```ndsharp
double[] sx = { 0, 0.05, 0.1, 0.2, 0.5, 0.8, 0.9, 1 }, vx = { 3.0, 3.3, 3.5, 3.6, 3.75, 4.0, 4.1, 4.2 };
Func<double, double> voc = s =>
{
    double y = vx[vx.Length - 1];
    for (int i = 0; i < sx.Length - 1; i++)
        if (s >= sx[i] && s <= sx[i + 1]) y = vx[i] + (vx[i + 1] - vx[i])*(s - sx[i])/(sx[i + 1] - sx[i]);
    return y;
};
double rb = 0.15, q = 1000, vdo = 0.25, ipk = 0.35, iavg = 0.08;
double sd = 0;
for (int k = 0; k <= 1000; k++)
{
    double s = k/1000.0;
    if (voc(s) - ipk*rb >= 3.3 + vdo) { sd = s; break; }
}
Console.WriteLine($"LDO drops out in a burst below {100*sd:0.0} % of the charge: usable {100*(1 - sd):0} % = {q*(1 - sd):0} mAh");
Console.WriteLine($"LDO run time at 80 mA: {q*(1 - sd)/80:0.0} h");
double sc = 1, tt = 0, dt = 60;
while (sc > 0.001)
{
    double v = voc(sc) - iavg*rb*3.3/(0.9*voc(sc));
    if (v < 3.0) break;
    double ib = 3.3*iavg/(0.9*voc(sc));
    sc -= ib*dt/3600/(q/1000);
    tt += dt;
}
Console.WriteLine($"buck-boost run time: {tt/3600:0.0} h (to {100*sc:0} % of the charge left)");
Console.WriteLine($"at 4.2 V the LDO is {100*3.3/4.2:0} % efficient, at 3.7 V {100*3.3/3.7:0} %");
Console.WriteLine($"burst of 350 mA: cell drops {ipk*rb*1e3:0} mV; supply droop on {100:0} uF in {10:0} us: {ipk*10e-6/100e-6*1e3:0} mV");
var sv = Arange(0, 1.001, 0.01);
NewFigure();
Plot(sv.Map(x => 100*x), sv.Map(x => voc(x)), "#2a78d6", 2, label: "at rest");
Plot(sv.Map(x => 100*x), sv.Map(x => voc(x) - ipk*rb), "#eb6834", 2, label: "350 mA");
Plot(sv.Map(x => 100*x), sv.Map(x => 3.3 + vdo), "#8c8c8c", 1, label: "LDO threshold");
XLabel("charge (%)"); YLabel("cell voltage (V)");
Title("Cell voltage at rest and in a burst, and the LDO threshold");
ShowFigure();
```

```text
LDO drops out in a burst below 20.5 % of the charge: usable 80 % = 795 mAh
LDO run time at 80 mA: 9.9 h
buck-boost run time: 12.8 h (to 0 % of the charge left)
at 4.2 V the LDO is 79 % efficient, at 3.7 V 89 %
burst of 350 mA: cell drops 53 mV; supply droop on 100 uF in 10 us: 35 mV
```

![Figure 1](lesson.cs_images/cell-002-1.png)

With a cell resistance of 0.15 Ω the burst of 350 mA lowers the terminal voltage by **52 mV**, and the LDO (3.3 V plus 0.25 V of dropout) fails in a burst below **20.5 %** of the charge: it uses 795 mAh of 1 000 and runs **9.9 h** at 80 mA. The buck-boost keeps 3.3 V down to the 3.0 V of the cell and runs **12.8 h**, 29 % more, at the price of its own losses (10 %). The LDO is 79 % efficient with a full cell and 89 % at 3.7 V (its efficiency is the voltage ratio, not a loss of charge). During the 10 µs that the regulator takes to respond, a capacitor of 100 µF holds the supply within **35 mV**.

## Check

```ndsharp
Check(Abs(sd - 0.205) < 0.002 && Abs(q*(1 - sd) - 795) < 2 && Abs(q*(1 - sd)/80 - 9.9) < 0.05, "LDO");
Check(Abs(tt/3600 - 12.8) < 0.1 && tt/3600 > q*(1 - sd)/80, "buck-boost");
Check(Abs(ipk*rb*1e3 - 52.5) < 0.01 && Abs(ipk*10e-6/100e-6*1e3 - 35) < 1e-9 && Abs(100*3.3/4.2 - 78.57) < 0.01, "burst and efficiency");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A lithium cell spends most of its charge between 3.5 and 4.1 V, and a 3.3 V part with a regulator that needs 0.25 V of headroom and a burst that pulls the cell down by 50 mV cannot use the last fifth of the charge: the LDO is simple, quiet and cheap, but it wastes the top of the cell as heat and cuts the bottom. A buck-boost reaches the whole charge and draws less current from a full cell; it is better in battery life (here 29 %) and worse in noise (its ripple is a source for the radio) and cost, and it needs its own quiescent current in sleep (chapter 28.5), which can cancel the advantage for a system that sleeps most of the time. The radio burst is a problem of the cell resistance and of the capacitor, not of the average current: the capacitor holds the supply only for the response of the regulator, and the cell must give the rest.

## Limits

- The discharge curve is a few points of a typical lithium cell, at room temperature and a small current; the curve moves with the current, the temperature and the age, and the resistance of a cold or old cell is several times larger.
- The run times are for the constant load of 80 mA; the real load is a sequence of bursts and sleep, and the average depends on the duty cycle (chapter 28.5).
- The buck-boost has a fixed efficiency of 90 %; the real value depends on the load, falls at light load and has a minimum input voltage in start-up.
- The protection circuit of the cell (a cut-off at 2.5 to 3.0 V and a limit of current) and the charger are not described.
- The droop is that of the capacitor alone; the inductance of the traces and the equivalent series resistance of the capacitor add to it.

## Exercises

1. How many mAh does the LDO leave unused with a cell resistance of 0.4 Ω (an old cell)?
2. What capacitor holds 20 mV in 20 µs at 350 mA?
3. What is the efficiency of the LDO at 3.6 V?

### Solutions

1. The cell must give $V_{oc} - 0.14 \ge 3.55$, so $V_{oc} \ge 3.69$, i.e. $s \approx 0.38$: the LDO leaves 380 mAh unused.
2. $C = I\,t/\Delta V = 0.35\cdot20\,\mu\mathrm{s}/0.02 = 350\,\mu$F.
3. $3.3/3.6 = 92$ %.
