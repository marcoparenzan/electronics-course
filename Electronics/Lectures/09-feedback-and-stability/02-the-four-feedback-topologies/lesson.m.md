# 9.2 The four feedback topologies

**Question.** Does feedback make the input resistance larger or smaller?

**You need:** [chapter 9.1](../01-negative-feedback/lesson.m.md) and [chapter 7.1](../../07-one-transistor-amplifiers/01-what-an-amplifier-is/lesson.m.md). **You get:** what is sensed, how it is returned, and the effect on $R_{in}$ and $R_{out}$.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $R_i, R_o$ | amplifier | 10 kΩ, 1 kΩ |
| $R_L$ | load | 1 kΩ |
| $T$ | loop gain | |

```matlab
schematic({
  'vsource 0,3 0,0 @left v_s'
  'resistor 0,3 3,3 R_i'
  'vcontrolled 3,3 3,0 @left beta v_o'
  'vcontrolled 6,3 6,0 @left A v_i'
  'resistor 6,3 9,3 R_o'
  'resistor 9,3 9,0 R_L'
  'wire 0,0 9,0'
}, 'Series input, voltage sensed at the output')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

Two choices: **sense** the output voltage (in parallel, "shunt") or current (in series), and **return** a voltage (in series with the input) or a current (in parallel).

| Input / output | Stabilises | $R_{in}$ | $R_{out}$ |
|---|---|---|---|
| series / shunt | voltage gain | $\times(1+T)$ | $\div(1+T)$ |
| series / series | transconductance | $\times(1+T)$ | $\times(1+T)$ |
| shunt / shunt | transresistance | $\div(1+T)$ | $\div(1+T)$ |
| shunt / series | current gain | $\div(1+T)$ | $\times(1+T)$ |

The rule: feedback makes the quantity it senses more constant, and returns in a way that disturbs the source less. Here $R_{out}$ is measured with the load removed for voltage sensing, so its $T$ is the unloaded one.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
Ri = 10e3;  Ro = 1e3;  RL = 1e3;
function v = solve(lines, name)
  d = circuit_dc(lines);  v = d.current(strcmp(name, d.names));
end
% series-shunt:  vo = A (vs - vf),  vf = 0.01 vo
A = 1000;  b = 0.01;
net = @(src) [{src, 'R1 s x 10k', 'E2 x 0 o 0 0.01', 'E1 a 0 s x 1000', 'R2 a o 1k', 'R3 o 0 1k'}];
Rin = 1/abs(solve(net('V1 s 0 1'), 'V1'));
Rout = 1/abs(solve({'V1 s 0 0', 'R1 s x 10k', 'E2 x 0 o 0 0.01', 'E1 a 0 s x 1000', 'R2 a o 1k', 'V9 o 0 1'}, 'V9'));
T = A*b*RL/(RL + Ro);  Tu = A*b;
printf('series-shunt:  Rin %.0f kohm (= %.0f),  Rout %.1f ohm (= %.1f)\n', Rin/1e3, Ri*(1+T)/1e3, Rout, Ro/(1+Tu))
```

```text
series-shunt:  Rin 60 kohm (= 60),  Rout 90.9 ohm (= 90.9)
```

### Sensing the current

A 0 V source measures the output current; `H` returns 100 Ω times it.

```matlab
rm = 100;
Rin2 = 1/abs(solve({'V1 s 0 1', 'R1 s x 10k', 'E1 a 0 s x 1000', 'R2 a o 1k', 'R3 o m 1k', 'V9 m 0 0', 'H1 x 0 V9 100'}, 'V1'));
Rout2 = 1/abs(solve({'V1 s 0 0', 'R1 s x 10k', 'E1 a 0 s x 1000', 'R2 a o 1k', 'V2 o m 1', 'V9 m 0 0', 'H1 x 0 V9 100'}, 'V2'));
T2 = A*rm/(Ro + RL);  T2s = A*rm/Ro;
printf('series-series: Rin %.0f kohm (= %.0f),  Rout %.0f kohm (= %.0f)\n', Rin2/1e3, Ri*(1+T2)/1e3, Rout2/1e3, Ro*(1+T2s)/1e3)
```

```text
series-series: Rin 510 kohm (= 510),  Rout 101 kohm (= 101)
```

### Returning a current

The source is now a current; `G` or `F` draws the fed-back current from the input node.

```matlab
% shunt-shunt: transresistance
g = 1e-3;
d = circuit_dc({'I1 0 x 1m', 'R1 x 0 10k', 'G1 x 0 o 0 1m', 'E1 a 0 x 0 1000', 'R2 a o 1k', 'R3 o 0 1k'});
Rin3 = at(d,'x')/1e-3;  T3 = g*Ri*1000*RL/(RL + Ro);
% shunt-series: current gain
d = circuit_dc({'I1 0 x 1m', 'R1 x 0 10k', 'F1 x 0 V9 0.1', 'E1 a 0 x 0 1000', 'R2 a o 1k', 'R3 o m 1k', 'V9 m 0 0'});
Rin4 = at(d,'x')/1e-3;  T4 = 0.1*Ri*1000/(Ro + RL);
printf('shunt-shunt:  Rin %.3f ohm (= %.3f)\nshunt-series: Rin %.3f ohm (= %.3f)\n', Rin3, Ri/(1+T3), Rin4, Ri/(1+T4))
```

```text
shunt-shunt:  Rin 2.000 ohm (= 2.000)
shunt-series: Rin 19.960 ohm (= 19.960)
```

## Check

Each measured resistance against the table.

```matlab
assert(abs(Rin/(Ri*(1+T)) - 1) < 1e-6, 'ss Rin')
assert(abs(Rout/(Ro/(1+Tu)) - 1) < 1e-6, 'ss Rout')
assert(abs(Rin2/(Ri*(1+T2)) - 1) < 1e-6, 'series Rin')
assert(abs(Rout2/(Ro*(1+T2s)) - 1) < 1e-6, 'series Rout')
assert(abs(Rin3/(Ri/(1+T3)) - 1) < 1e-6, 'shunt Rin')
assert(abs(Rin4/(Ri/(1+T4)) - 1) < 1e-6, 'shunt-series Rin')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Both: a fed-back voltage in series raises it, a fed-back current in parallel lowers it, each by the factor $1+T$.

## Limits

- **Ideal feedback networks** here: real ones load the amplifier.
- **$T$ falls with frequency**, and so do all these improvements.

## Exercises

1. Which topology is a non-inverting op-amp amplifier?
2. And the inverting one?
3. Which topology makes a good current source?

### Solutions

```matlab
printf('1.  series-shunt\n2.  shunt-shunt\n3.  series sensing: a high output resistance\n')
```

```text
1.  series-shunt
2.  shunt-shunt
3.  series sensing: a high output resistance
```

## Summary

- Sense and return decide what improves.
- Every change is by $1+T$.

**Next:** [chapter 9.3](../03-feedback-bandwidth-and-distortion/lesson.m.md).

**Further reading** (not consulted while writing this lesson). Any text on feedback control or on analogue electronics.
