# 8.4 Open-circuit time constants

**Question.** Can we estimate the bandwidth of a circuit with several capacitors without computing its poles?

**You need:** [chapter 8.3](../03-the-miller-effect/lesson.m.md) and [chapter 4.10](../../04-poles-zeros-and-frequency-response/10-poles-of-a-circuit-from-its-matrix/lesson.m.md). **You get:** a method that also tells which capacitor to attack.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $C_\pi, C_\mu, C_L$ | capacitors | 60, 4, 20 pF |
| $R_{k}^{0}$ | resistance seen by $C_k$, others open | |

```matlab
schematic({
  'resistor 0,3 0,0 @left R_s'
  'capacitor 2,3 2,0 C_{pi}'
  'capacitor 2,3 5,3 C_{mu}'
  'icontrolled 5,3 5,0 g_m v'
  'capacitor 7,3 7,0 C_L'
  'resistor 9,3 9,0 R_L'
  'wire 0,3 2,3'
  'wire 5,3 9,3'
  'wire 0,0 9,0'
}, 'Input off: what resistance does each capacitor see?')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

Turn the input off. For each capacitor, open all the others and find the resistance $R_k^0$ across it. Then

$$f_H \approx \frac{1}{2\pi \sum_k R_k^0 C_k} \tag{1}$$

The sum is **exactly** the coefficient of $s$ in the denominator, $a_1 = \sum 1/(-p_k)$. So (1) is pessimistic but never far when one pole dominates, and the largest term points to the culprit. For $C_\mu$:

$$R_\mu^0 = R_s' + R_L + g_m R_s' R_L \tag{2}$$

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
gm = 40e-3;  rpi = 3750;  Rs = 600;  RL = 4.7e3;
C = [60e-12, 4e-12, 20e-12];
Rp = 1/(1/Rs + 1/rpi);
names = {'C_pi', 'C_mu', 'C_L'};
base = {sprintf('R1 b 0 %.9g', Rp), 'G1 c 0 b 0 40m', 'R3 c 0 4.7k'};
ports = {'b 0', 'b c', 'c 0'};
R0 = zeros(1,3);
for k = 1:3
  d = circuit_dc([base, {['I1 ' ports{k}(3) ' ' ports{k}(1) ' 1']}]);
  v = @(n) sum(d.v(strcmp(n, d.nodes)));             % ground is 0
  R0(k) = v(ports{k}(1)) - v(ports{k}(3));
  printf('%-5s sees %8.0f ohm;  time constant %6.1f ns\n', names{k}, abs(R0(k)), 1e9*abs(R0(k))*C(k))
end
R0 = abs(R0);
fH = 1/(2*pi*sum(R0.*C))
```

```text
C_pi  sees      517 ohm;  time constant   31.0 ns
C_mu  sees   102459 ohm;  time constant  409.8 ns
C_L   sees     4700 ohm;  time constant   94.0 ns
fH = 2.9756e+05
```

### Against the exact poles

The method of chapter 4.10 with the matrices of this circuit.

```matlab
G = [1/Rp 0; gm 1/RL];
Cm = [C(1)+C(2), -C(2); -C(2), C(2)+C(3)];
p = sort(real(eig(Cm\G)))';                     % minus the poles, rad/s
printf('poles at -%.0f kHz and -%.0f MHz\n', p(1)/(2*pi*1e3), p(2)/(2*pi*1e6))
a1 = sum(1./p);
f = logspace(3, 8, 3000);
ac = circuit_ac({'V1 s 0 ac(1,0)', 'R1 s b 600', 'R2 b 0 3750', 'C1 b 0 60p', 'C2 b c 4p', 'G1 c 0 b 0 40m', 'R3 c 0 4.7k', 'C3 c 0 20p'}, f);
M = abs(ac.v(strcmp('c', ac.nodes), :));
true_fH = f(find(M < M(1)/sqrt(2), 1))
```

```text
poles at -302 kHz and -23 MHz
true_fH = 3.0257e+05
```

```matlab
figure; bar(1e9*R0.*C); ylabel('time constant (ns)'); title('1: C_pi, 2: C_mu, 3: C_L')
```

![Figure 2](lesson.m_images/cell-009-1.png)

## Check

The sum of time constants equals $a_1$ from the poles; (2); and the estimate is close to the true corner.

```matlab
assert(abs(a1/sum(R0.*C) - 1) < 1e-9, 'a1')
assert(abs(R0(2) - (Rp + RL + gm*Rp*RL)) < 1e-6*R0(2), '(2)')
assert(fH <= true_fH && fH > 0.85*true_fH, '(1)')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Yes, within a few per cent here, and the bars show that $C_\mu$ is responsible for most of the limit.

## Limits

- **It fails with complex poles** or when zeros are near.
- **Coupling capacitors** are treated as shorts here (they belong to the low end).

## Exercises

1. $f_H$ if $C_L = 0$?
2. Effect of halving $R_L$ on the $C_\mu$ term?
3. Gain times bandwidth here?

### Solutions

```matlab
printf('1.  %.0f kHz\n', 1/(2*pi*sum(R0(1:2).*C(1:2)))/1e3)
printf('2.  from %.0f to %.0f ns\n', 1e9*R0(2)*C(2), 1e9*C(2)*(Rp + RL/2 + gm*Rp*RL/2))
printf('3.  %.0f MHz\n', M(1)*true_fH/1e6)
```

```text
1.  361 kHz
2.  from 410 to 206 ns
3.  49 MHz
```

## Summary

- $1/2\pi\sum R^0C$ estimates the bandwidth.
- The biggest term is the one to reduce.

**Next:** [chapter 8.5](../05-multistage-amplifiers/lesson.m.md) puts stages in series.

**Further reading** (not consulted while writing this lesson). Any text on analogue electronics; P. Scherz, S. Monk, *Practical Electronics for Inventors*, 4th ed., McGraw-Hill, 2016.
