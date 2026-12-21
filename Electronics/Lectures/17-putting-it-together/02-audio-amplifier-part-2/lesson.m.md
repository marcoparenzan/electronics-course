# 17.2 Audio amplifier, part 2

**Question.** Is it stable, how clean is it, and how hot does it get?

**You need:** [chapter 17.1](../01-audio-amplifier-part-1/lesson.m.md), [chapter 9.6](../../09-feedback-and-stability/06-gain-margin-and-phase-margin/lesson.m.md) and [chapter 7.8](../../07-one-transistor-amplifiers/08-noise/lesson.m.md). **You get:** stability margin, distortion, noise and dissipation.

## The circuit

| Symbol | Meaning | Value |
|---|---|---|
| $C_m$ | compensation capacitor | 10 pF, then 470 pF |
| parasitics | invented, in place of the transistor capacitances | 100 pF to 4 nF |
| $\hat v$ | output amplitude | 12 V |
| $R_s$ | source resistance | 1 kΩ |

## Equations

**Stability.** Break the loop at the inverting input: the **loop gain** $T(s)$ is what comes back. With the phase of $-T$ included, the **phase margin** at $|T| = 1$ is

$$PM = 180^\circ + \arg T(j\omega_c) \tag{1}$$

A capacitor $C_m$ across the voltage stage (Miller, chapter 8.3) makes one pole dominant: less bandwidth, more margin.

**Distortion** is divided by about $1+T$ by the feedback, which is why $T$ should be large in the audio band.

**Noise** at the input, from the resistances seen there:

$$e_n^2 = 4kT\,(R_s + R_1\parallel R_2) + e_{pair}^2 \tag{2}$$

**Dissipation** of the output stage with a sine of amplitude $\hat v$:

$$P_d = \frac{2V_{CC}\hat v}{\pi R_L} - \frac{\hat v^2}{2R_L} \tag{3}$$

largest at $\hat v = 2V_{CC}/\pi$.

## Compute

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
Vt = 8.617333262e-5*300;
at  = @(r, n) r.v(strcmp(n, r.nodes));
cur = @(r, n) r.current(strcmp(n, r.names));
```

```matlab
% the whole amplifier as a netlist: signal source src, spread of bias voltage vb, feedback resistor to ground r1
function n = amp(src, vb)
  n = {'V1 p 0 18', 'V2 m 0 -18', ['V3 in 0 ' src], ...
       'I1 p t 2m', 'Q1 c1 fb t pnp bf=200', 'Q2 c2 in t pnp bf=200', ...
       'Q3 c1 c1 m npn bf=200', 'Q4 c2 c1 m npn bf=200', ...
       'Q5 b c2 m npn bf=200', 'I2 p a 20m', sprintf('V4 a b %.9g', vb), ...
       'Q6 p a e1 npn bf=150', 'Q7 m b e2 pnp bf=150', 'R3 e1 out 0.33', 'R4 out e2 0.33', ...
       'R5 out 0 8', 'R2 out fb 22k', 'R1 fb 0 1k', 'C1 c2 b 470p'};
end
function v = node(r, name), v = r.v(strcmp(name, r.nodes), :); end
function v = dcv(r, name), v = r.v(strcmp(name, r.nodes)); end
```

```matlab
vb = 1.5926;
% parasitic capacitances, invented: they give the other poles a real transistor would have
par = {'C3 a e1 4n', 'C4 b e2 4n', 'C5 c2 m 100p', 'C6 b 0 100p', 'C7 fb 0 100p'};
% loop broken at the inverting input: the inductor keeps the DC bias, the source drives fb for AC
function n = loop(vb, cm, par)
  n = amp('0', vb);
  n{end-2} = 'R2 out x 22k';  n{end-1} = 'R1 x 0 1k';  n{end} = sprintf('C1 c2 b %.12g', cm);
  n = [n, par, {'L9 x fb 1000', 'C9 fb s 1', 'V9 s 0 ac(1,0)'}];
end
f = logspace(1, 10, 600);
cms = [10e-12 470e-12];
for k = 1:2
  r = circuit_ac(loop(vb, cms(k), par), f);
  T(k, :) = -r.v(strcmp('x', r.nodes), :)./r.v(strcmp('fb', r.nodes), :);
end
```

```matlab
figure('Position', [0 0 620 520])
subplot(2,1,1); semilogx(f, 20*log10(abs(T(1,:))), 'Color', orange, 'LineWidth', 2); hold on; semilogx(f, 20*log10(abs(T(2,:))), 'Color', blue, 'LineWidth', 2); semilogx(f, zeros(size(f)), '--', 'Color', gray); ylabel('dB'); title('Loop gain'); legend('10 pF', '470 pF')
for k = 1:2
  ph(k, :) = cumsum([angle(T(k,1)), angle(T(k,2:end)./T(k,1:end-1))])*180/pi;
  i = find(abs(T(k,:)) < 1, 1);
  fc(k) = f(i);  PM(k) = 180 + ph(k, i);
end
subplot(2,1,2); semilogx(f, ph(1,:), 'Color', orange, 'LineWidth', 2); hold on; semilogx(f, ph(2,:), 'Color', blue, 'LineWidth', 2); ylabel('degrees'); xlabel('Hz')
crossover_kHz = fc/1e3
PM
T1k_dB = 20*log10(abs(interp1(f, abs(T(2,:)), 1e3)))
```

```text
crossover_kHz =

   1.0e+04 *

    2.0442    0.0541

PM =

   69.2539   89.9286

T1k_dB = 50.1384
```

![Figure 1](lesson.m_images/cell-007-1.png)

### Distortion, with and without bias

```matlab
function d = thd(v)
  X = abs(fft(v));  h = X(6:5:51);  d = sqrt(sum(h(2:end).^2))/h(1);
end
in = sprintf('sin(0,%.6g,1k)', 12/23);
bias = [vb 1.0];
for k = 1:2
  r = circuit_tran(amp(in, bias(k)), 1e-6, 7e-3);
  o = r.v(strcmp('out', r.nodes), :);
  o = o(end-4999:end);                        % five whole periods
  out(k, :) = o;  THD(k) = thd(o);
end
THD_percent = 100*THD
figure; plot((1:5000)/1000, out(2,:) - out(1,:), 'Color', orange); xlabel('time (ms)'); ylabel('V'); title('What under-biasing adds to the output')
```

```text
THD_percent =

    0.0003    0.0118
```

![Figure 2](lesson.m_images/cell-009-1.png)

### Noise

```matlab
k_ = 1.380649e-23;  Tk = 298;  Rs = 1000;
Rfb = 1/(1/1000 + 1/22000);
gm = 1e-3/(k_*Tk/1.602176634e-19);                      % each input transistor at 1 mA
e2 = 4*k_*Tk*(Rs + Rfb) + 2*(2*k_*Tk/gm);               % two transistors, shot noise
noise_in_uV = 1e6*sqrt(e2*20e3)
noise_out_uV = 23*noise_in_uV
SNR_dB = 20*log10((12.65/sqrt(2))/(noise_out_uV*1e-6))
```

```text
noise_in_uV = 0.8077
noise_out_uV = 18.5779
SNR_dB = 113.6516
```

### Heat

```matlab
v = linspace(0, 17, 200);
Pd = 2*18*v/(pi*8) - v.^2/(2*8);
[Pdmax, i] = max(Pd);
figure; plot(v.^2/16, Pd, 'Color', orange, 'LineWidth', 2); xlabel('output power (W)'); ylabel('dissipation (W)'); title('The heat is largest well below full power')
Pdmax
at_volts = v(i)
Rsa = (125 - 40)/(Pdmax + 2*18*0.08) - 1.0          % K/W, chapter 15.16, quiescent power included
```

```text
Pdmax = 8.2070
at_volts = 11.4472
Rsa = 6.6666
```

![Figure 3](lesson.m_images/cell-013-1.png)

## Check

More compensation gives more margin and less bandwidth; correct bias gives much less distortion; (3) peaks at $2V_{CC}/\pi$.

```matlab
assert(PM(2) > 60 && PM(2) > PM(1) && fc(2) < fc(1), '(1)')
assert(THD(2) > 3*THD(1) && THD(1) < 0.001, 'distortion')
assert(abs(at_volts - 36/pi) < 0.1 && SNR_dB > 90, 'noise and heat')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

With 470 pF it has a comfortable margin, distortion is tiny with the right bias, and the heat sink is set by the worst case, not by full power.

## Limits

- The capacitances are stand-ins: the margin of a real circuit must be **measured**, with a square wave and a capacitive load.
- Simulated distortion with identical, ideal transistors is far lower than real.

## Exercises

1. Loop gain at 20 kHz, if it falls 20 dB per decade and is 40 dB at 200 kHz... at 20 kHz?
2. Output noise if $R_s = 0$?
3. Why not compensate with a very large capacitor?

### Solutions

```matlab
printf('1.  %d dB\n', 40 + 20)
printf('2.  %.1f uV\n', 23*1e6*sqrt((4*k_*Tk*Rfb + 4*k_*Tk/gm)*20e3))
printf('3.  less loop gain at high audio frequencies, and the VAS cannot charge it: slew rate %.1f V/us\n', 20e-3/470e-12/1e6)
```

```text
1.  60 dB
2.  13.1 uV
3.  less loop gain at high audio frequencies, and the VAS cannot charge it: slew rate 42.6 V/us
```

## Summary

- Margin, distortion, noise, heat: the four checks before building.

**Next:** [chapter 17.3](../03-a-linear-regulator-is-a-control-loop/lesson.m.md).

**Further reading** (not consulted while writing this lesson). B. Cordell, *Designing Audio Power Amplifiers*, McGraw-Hill, 2011.
