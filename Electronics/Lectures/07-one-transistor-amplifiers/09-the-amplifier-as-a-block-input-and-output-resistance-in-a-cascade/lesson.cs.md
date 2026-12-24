# 7.9 The amplifier as a block: input and output resistance in a cascade

**Question.** A microphone with 10 kΩ of source resistance feeds a gain stage of 50, which drives a loudspeaker of 8 Ω. On paper the gain is 50; on the bench it is almost nothing. How do the input resistance, the output resistance and the loads of a chain of amplifiers set the real gain, and where should a buffer go?

**You need:** [lesson 7.1](../01-what-an-amplifier-is/lesson.m.md) (what an amplifier is) and [lesson 7.4](../04-the-emitter-follower/lesson.m.md) (the emitter follower). **You get:** the model of an amplifier as $R_{in}$, $A_v$ and $R_{out}$, the gain of a chain with the divider at every interface, the effect of inserting a follower before the load and of a high-impedance input stage, and the power gain in decibels.

## The circuit

A source with $V_s$ and $R_s$; one or more stages, each a resistance $R_{in}$ at the input, an ideal voltage source $A_v v_{in}$ behind $R_{out}$ at the output; a load $R_L$.

| Block | $R_{in}$ | $A_v$ (open circuit) | $R_{out}$ |
|---|---|---|---|
| source (microphone) | | | 10 kΩ |
| common-emitter stage | 2 kΩ | 50 | 5 kΩ |
| emitter follower | 500 kΩ | 0.98 | 50 Ω |
| FET input stage | 10 MΩ | 1 | 100 Ω |
| load (loudspeaker) | 8 Ω | | |

The values are **chosen for the lesson**.

## Equations

At every interface the output resistance of one block and the input resistance of the next form a divider, so a chain has the gain

$$\frac{v_L}{v_s} = \frac{R_{in,1}}{R_s + R_{in,1}}\;A_1\;\frac{R_{in,2}}{R_{out,1} + R_{in,2}}\;A_2\cdots\frac{R_L}{R_{out,n} + R_L} \tag{1}$$

The rule for a good voltage interface: $R_{in}$ of the receiver much larger than $R_{out}$ of the driver (ten times keeps the loss below 1 dB).

**Power gain:** $G_p = \dfrac{v_L^2/R_L}{v_{in}^2/R_{in,1}}$, in dB $10\log_{10}G_p$.

## Compute

```ndsharp
double Div(double ro, double ri) => ri/(ro + ri);
double Rs = 10e3, RL = 8;
double g1 = Div(Rs, 2e3)*50*Div(5e3, RL);
Console.WriteLine($"source -> CE stage -> 8 ohm: gain {g1:0.0000} ({20*Math.Log10(g1):0.0} dB) instead of 50");
double g2 = Div(Rs, 2e3)*50*Div(5e3, 500e3)*0.98*Div(50, RL);
Console.WriteLine($"source -> CE -> follower -> 8 ohm: gain {g2:0.000} ({20*Math.Log10(g2):0.0} dB)");
double g3 = Div(Rs, 10e6)*1*Div(100, 2e3)*50*Div(5e3, 500e3)*0.98*Div(50, RL);
Console.WriteLine($"source -> FET buffer -> CE -> follower -> 8 ohm: gain {g3:0.000} ({20*Math.Log10(g3):0.0} dB)");
Console.WriteLine();
Console.WriteLine("interface losses of the last chain (dB):");
var names = new[] { "source/FET", "FET/CE", "CE/follower", "follower/load" };
var L = new[] { Div(Rs, 10e6), Div(100, 2e3), Div(5e3, 500e3), Div(50, RL) };
for (int i = 0; i < 4; i++) Console.WriteLine($"  {names[i],-14} {20*Math.Log10(L[i]):0.00} dB");
double vs = 10e-3;
double vin = vs*Div(Rs, 10e6), vl = vs*g3;
double Gp = (vl*vl/RL)/(vin*vin/10e6);
Console.WriteLine($"power gain of the chain: {10*Math.Log10(Gp):0.0} dB; load power for 10 mV at the source: {vl*vl/RL*1e6:0.0} uW");
var ratio = Logspace(-2, 2, 100);
NewFigure();
Semilogx(ratio, ratio.Map(r => 20*Math.Log10(r/(1 + r))), "#2a78d6", 2, label: "loss");
XLabel("R_in / R_out"); YLabel("loss at the interface (dB)");
Title("An interface loses little only when R_in is much larger than R_out");
ShowFigure();
```

```text
source -> CE stage -> 8 ohm: gain 0.0133 (-37.5 dB) instead of 50
source -> CE -> follower -> 8 ohm: gain 1.115 (0.9 dB)
source -> FET buffer -> CE -> follower -> 8 ohm: gain 6.367 (16.1 dB)

interface losses of the last chain (dB):
  source/FET     -0.01 dB
  FET/CE         -0.42 dB
  CE/follower    -0.09 dB
  follower/load  -17.21 dB
power gain of the chain: 77.1 dB; load power for 10 mV at the source: 506.7 uW
```

![Figure 1](lesson.cs_images/cell-002-1.png)

Connected directly, the microphone (10 kΩ) loses 15.6 dB into the 2 kΩ input of the stage, and the stage's 5 kΩ output loses another 55.9 dB into the 8 Ω loudspeaker: the gain of 50 becomes **0.0133** (−37.5 dB). A follower between the stage and the loudspeaker raises it to 1.115; a FET buffer at the input as well gives **6.367** (16.1 dB). In that chain the source, FET and CE interfaces lose only 0.01, 0.42 and 0.09 dB, but the follower's 50 Ω into 8 Ω still loses **17.21 dB**. The power gain of the chain is 77.1 dB, yet 10 mV at the microphone gives only 506.7 µW in the loudspeaker.

## Check

```ndsharp
Check(Abs(g1 - 50*(2/12.0)*(8/5008.0)) < 1e-12 && Abs(g1 - 0.0133) < 1e-4, "direct chain");
Check(Abs(g3 - 6.367) < 0.001, "buffered chain");
Check(Abs(20*Math.Log10(Div(50, RL)) + 17.21) < 0.01, "last interface");
Check(Abs(10*Math.Log10(Gp) - 77.1) < 0.05, "power gain");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

An amplifier is not a number but a block with three properties: the resistance it presents to its source, the gain it would have with no load, and the resistance behind which it delivers its output. At every connection the two resistances make a divider, and the gain of a chain is the product of the stage gains *and* of these dividers. A voltage interface works when the receiver's input resistance is many times the driver's output resistance; when it is not, insert a stage whose job is impedance, not gain: a high-input-resistance buffer (FET or follower) after a weak source, a low-output-resistance follower before a heavy load. The 8 Ω loudspeaker is the extreme case: even a follower with 50 Ω is too weak, and the chain needs a power output stage with an output resistance of a fraction of an ohm (lesson 8.8) — or negative feedback, which lowers the output resistance (part 9).

## Limits

- Each block is linear and its gain does not depend on the load except through the divider; in a real transistor stage $R_{in}$ depends on the load of the next stage (the follower's $R_{in} \approx \beta R_L$).
- The resistances are real; at high frequency they become impedances with capacitances, and the dividers depend on the frequency.
- The signal levels are small; the follower driving 8 Ω would need a large quiescent current to deliver the current without clipping.
- The noise of each stage is not included; the first stage decides the noise (lesson 21.6 for the same idea at radio frequency).
- For power transfer, not voltage, the condition is different: maximum power at $R_L = R_{out}$ (lesson 1.5).

## Exercises

1. What is the gain from the microphone to the CE output with no load?
2. What output resistance must the last stage have to lose less than 1 dB into 8 Ω?
3. What is the loss when a 600 Ω source drives a 10 kΩ input?

### Solutions

1. $(2/12)\cdot50 = 8.33$.
2. $R_{out} < 8\cdot(10^{1/20} - 1) = 0.98\ \Omega$.
3. $20\log_{10}(10/10.6) = -0.51$ dB.
