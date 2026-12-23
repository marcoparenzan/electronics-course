# 23.1 The SCR and the latch

**Question.** A silicon-controlled rectifier is a pnp and an npn transistor joined so that each feeds the base of the other. Why does a short pulse on the gate turn it on for good, how big must the pulse be, and why does it turn off when the current in the load falls below the *holding current*? Does it stay on with a 12 V supply and a load of 100 Ω? And with 5 kΩ?

**You need:** [chapter 5.1](../../05-diodes/01-semiconductors-and-the-pn-junction/lesson.m.md) and [chapter 6.1](../../06-transistors/01-the-bipolar-transistor/lesson.m.md). **You get:** the two-transistor model of the SCR, the condition $\alpha_n + \alpha_p \ge 1$ that makes the loop regenerate, the gate current that triggers it, the holding current that keeps it on, and the timeline of a gate pulse with a heavy and with a light load.

## The circuit

A supply, a load and the SCR in series; the gate is driven by a pulse. Inside the SCR, the npn transistor (gate side) and the pnp transistor (anode side) are connected collector to base.

| Symbol | Meaning | Value |
|---|---|---|
| $\alpha_n(I)$ | current gain (common base) of the npn at the current $I$ | $0.9\,I/(I + 2\ \mathrm{mA})$ |
| $\alpha_p(I)$ | the same for the pnp | $0.6\,I/(I + 1\ \mathrm{mA})$ |
| $I_{CBO}$ | leakage of the middle junction | 1 µA |
| $V_{on}$ | voltage across the SCR when on | 1 V |
| $V_s$ | supply | 12 V |
| load | heavy / light | 100 Ω / 5 kΩ |
| gate pulse | 1 ms long, at 1 ms | 5 mA, or 1 mA |

The gains grow with the current (a transistor has less gain at a small current); their values, the leakage and the voltage on the SCR are **chosen for the lesson**: they give the order of magnitude of a small SCR (milliamperes), not those of a datasheet.

```matlab
schematic({
  'vsource 0,3 0,8 Vs'
  'resistor 0,8 4,8 load'
  'diode 6,5 6,8 SCR'
  'wire 4,8 6,8'
  'resistor 6,5 6,3 R_g'
  'wire 0,3 6,3'
  'ground 0,3'
}, 'The SCR in series with its load; the gate is the third terminal')
```

![Figure 1](lesson.m_images/cell-001-1.svg)

## Equations

**The loop.** The collector current of the npn is the base current of the pnp, and the collector current of the pnp is the base current of the npn plus the gate current. With $I_A$ the anode current:

$$I_A = \alpha_p I_A + \alpha_n (I_A + I_G) + I_{CBO} \quad\Longrightarrow\quad I_A\,[1 - \alpha_n(I_A) - \alpha_p(I_A)] = \alpha_n(I_A)\,I_G + I_{CBO} \tag{1}$$

**Off state.** While $\alpha_n + \alpha_p < 1$ the left side $g(I_A) = I_A[1 - \alpha_n - \alpha_p]$ is positive, and (1) has a low solution: the anode current is the leakage amplified a little, microamperes.

**Trigger.** $g(I_A)$ rises, reaches a maximum and falls to zero where $\alpha_n + \alpha_p = 1$. The right side of (1) must stay below that maximum for the low solution to exist: if the gate current makes it larger, there is no solution, the loop regenerates and the current rises until the load limits it. The **gate trigger current** is therefore

$$I_{GT} \approx \frac{\max g - I_{CBO}}{\alpha_n} \tag{2}$$

**Latch and holding.** Once on, the current is set by the load, $I_L = (V_s - V_{on})/R_L$. The device stays on with the gate removed as long as $\alpha_n(I_L) + \alpha_p(I_L) \ge 1$, that is for $I_L \ge I_H$ (the **holding current**): the root of $\alpha_n(I) + \alpha_p(I) = 1$. Below it the loop gain falls under one and the SCR turns off.

## Compute

The trigger and the holding current from the model; then the timeline of the gate pulse in three cases.

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
an = @(I) 0.9*I./(I + 2e-3);  ap = @(I) 0.6*I./(I + 1e-3);  ICBO = 1e-6;
I = logspace(-7, -1, 4000);  s = an(I) + ap(I);  g = I.*(1 - s);
gm = g;  gm(s >= 1) = -1;  [gmax, k] = max(gm);
IGT = (gmax - ICBO)/an(I(k));
lo = 1e-4;  hi = 1e-1;
for j = 1:60
  mid = sqrt(lo*hi);
  if an(mid) + ap(mid) < 1, lo = mid; else hi = mid; end
end
IH = hi;
printf('max of g = %.1f uA at I_A = %.2f mA; gate trigger current %.2f mA; holding current %.2f mA (alpha sum there %.3f)\n', 1e6*gmax, 1e3*I(k), 1e3*IGT, 1e3*IH, an(IH) + ap(IH))
printf('off-state anode current with the gate open: about %.2f uA\n', 1e6*ICBO/(1 - an(1e-6) - ap(1e-6)))
Vs = 12;  Von = 1;
function r = timeline(RL, Ig, Vs, Von, IGT, IH, cut)
  dt = 10e-6;  n = 1000;  on = 0;  r = zeros(1, n);
  for k = 1:n
    t = k*dt;
    ig = 0;
    if t >= 1e-3 && t < 2e-3, ig = Ig; end
    iL = (Vs - Von)/RL;
    if cut && t >= 6e-3 && t < 6.1e-3, iL = 0; end
    if on == 0 && ig >= IGT, on = 1; end
    if on == 1 && iL < IH && ig < IGT, on = 0; end
    r(k) = on;
  end
end
cases = {[100 5e-3 0], [5000 5e-3 0], [100 1e-3 0], [100 5e-3 1]};
labels = {'100 ohm, 5 mA pulse', '5 kohm, 5 mA pulse', '100 ohm, 1 mA pulse', '100 ohm, 5 mA pulse, anode cut at 6 ms'};
for c = 1:4
  p = cases{c};  r = timeline(p(1), p(2), Vs, Von, IGT, IH, p(3));
  printf('%-40s: load current %7.3f mA; on at 1.5 ms: %d, at 5 ms: %d, at 9 ms: %d\n', labels{c}, 1e3*(Vs - Von)/p(1), r(150), r(500), r(900))
end
figure
semilogx(1e3*I, 1e6*g, 'Color', blue, 'LineWidth', 2); hold on
semilogx(1e3*I, 1e6*(an(I)*1.0e-3 + ICBO), 'Color', gray, 'LineWidth', 2)
semilogx(1e3*I, 1e6*(an(I)*1.5e-3 + ICBO), 'Color', orange, 'LineWidth', 2)
ylim([0 600]); xlabel('anode current (mA)'); ylabel('uA'); title('A low solution exists below the trigger current, none above'); legend('g(I) = I(1 - an - ap)', 'an Ig + Icbo, Ig = 1.0 mA', 'an Ig + Icbo, Ig = 1.5 mA')
```

```text
max of g = 403.2 uA at I_A = 1.13 mA; gate trigger current 1.24 mA; holding current 3.09 mA (alpha sum there 1.000)
off-state anode current with the gate open: about 1.00 uA
100 ohm, 5 mA pulse                     : load current 110.000 mA; on at 1.5 ms: 1, at 5 ms: 1, at 9 ms: 1
5 kohm, 5 mA pulse                      : load current   2.200 mA; on at 1.5 ms: 1, at 5 ms: 0, at 9 ms: 0
100 ohm, 1 mA pulse                     : load current 110.000 mA; on at 1.5 ms: 0, at 5 ms: 0, at 9 ms: 0
100 ohm, 5 mA pulse, anode cut at 6 ms  : load current 110.000 mA; on at 1.5 ms: 1, at 5 ms: 1, at 9 ms: 0
```

![Figure 2](lesson.m_images/cell-004-1.png)

The function $g(I_A)$ of the loop reaches 403 µA at $I_A$ = 1.13 mA. With the gate open the right side of (1) is the leakage alone (1 µA): the SCR sits in its low state, about 1 µA. A gate current of 1.0 mA moves the right side but its curve still crosses $g$: a low solution exists and the SCR stays off. At 1.5 mA the curve is above $g$ everywhere: no low solution, the loop regenerates. The trigger current is 1.24 mA. The holding current is where $\alpha_n + \alpha_p = 1$: 3.09 mA. With 12 V and 100 Ω the load takes 110 mA, far above it: a pulse of 5 mA for 1 ms turns the SCR on and it stays on after the pulse, until the anode current is interrupted for 0.1 ms; with 5 kΩ the load would take only 2.2 mA, less than the holding current, and the SCR switches off as soon as the pulse ends. A pulse of 1 mA, under the trigger current, does nothing.

## Check

```matlab
assert(abs(1e3*IGT - 1.24) < 0.03 && abs(1e3*IH - 3.09) < 0.03 && abs(an(IH) + ap(IH) - 1) < 1e-9, 'trigger and holding')
assert(IH > I(k) && IGT < IH, 'the trigger is reached below the holding current')
r1 = timeline(100, 5e-3, Vs, Von, IGT, IH, 0);  r2 = timeline(5000, 5e-3, Vs, Von, IGT, IH, 0);  r3 = timeline(100, 1e-3, Vs, Von, IGT, IH, 0);  r4 = timeline(100, 5e-3, Vs, Von, IGT, IH, 1);
assert(r1(150) == 1 && r1(500) == 1 && r1(900) == 1, 'heavy load: latched')
assert(r2(150) == 1 && r2(500) == 0, 'light load: drops out when the pulse ends')
assert(sum(r3) == 0, 'a pulse under the trigger does nothing')
assert(r4(500) == 1 && r4(900) == 0, 'an interruption of the anode resets the latch')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

The SCR is a regenerative loop: the two transistors feed each other, and when the sum of their gains reaches one a small gate current is enough to tip it into conduction (here 1.24 mA); the loop then sustains itself and the gate has no more say. It stays on while the load current keeps the gains' sum at one or above, that is above the holding current (3.1 mA here); to turn it off, the anode current must be interrupted or reversed for long enough. So the 12 V and 100 Ω load keeps it on, and the 5 kΩ one does not. This is why the SCR is used as a latch (an alarm, a crowbar) and in AC circuits, where the current goes through zero every half cycle (chapter 23.2).

## Limits

- The gains of a real thyristor depend on the temperature, on the voltage and on the rate of rise of the anode voltage; a fast rise of $V_{AK}$ can turn the device on without a gate (chapter 23.3).
- The model treats the SCR in the quasi-static condition: the turn-on takes microseconds (the delay and the rise) and the turn-off needs a time $t_q$ of tens of microseconds with the anode current at zero and a reverse voltage.
- The gate has a resistor to the cathode (a few hundred ohms to a few kilo-ohms) that diverts the leakage and raises the trigger current: the datasheet gives $I_{GT}$ at the working temperature.
- The latching current (the one needed at the end of the gate pulse for the SCR to stay on) is larger than the holding current, the one that keeps an already conducting device on; the lesson uses one value for both.
- The on-state voltage $V_{on}$ is not constant: it rises with the current, and the dissipation $V_{on}I$ must be sunk (chapter 15.16).

## Exercises

1. If the gains of the npn rise so that $\alpha_n$ is $0.9\,I/(I + 1\ \mathrm{mA})$, does the holding current rise or fall?
2. A load of 1 kΩ on a 12 V supply with the SCR of the lesson: does it stay on? And on 5 V?
3. A gate resistor takes 0.6 mA from the gate drive at the trigger. What gate drive current is needed?

### Solutions

1. It falls: with a gain that grows faster, $\alpha_n + \alpha_p = 1$ is reached at a smaller current. (Solving: exactly 2.0 mA.)
2. $(12 - 1)/1000 = 11$ mA > 3.1 mA: stays on. On 5 V: $4/1000 = 4$ mA > 3.1 mA: stays on, with little margin; with 4.0 V (3 mA) it would not.
3. $1.24 + 0.6 = 1.84$ mA at the gate drive: the resistor adds its share to the trigger current.
