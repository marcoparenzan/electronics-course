# 12.13 A clock at work

**Question.** The astable gives a square wave. What do I do with it? How does one clock become a slow chaser of lights, a ladder of octaves, and a tone I can hear?

**You need:** [chapter 12.5](../05-counters-and-state-machines/lesson.m.md), [chapter 12.8](../08-the-clock/lesson.m.md) and [chapter 12.11](../11-the-astable/lesson.m.md). **You get:** a binary counter clocked by the astable, with its divide-by-2, 4, 8 and 16 outputs; a one-hot decoder that runs a light along eight LEDs; the reason a divided clock is always at 50 % duty; and a 440 Hz tone, with its spectrum.

## The circuit

The astable of chapter 12.11 drives the clock input of a 4-bit binary counter (chapter 12.5). The counter state is the number of rising edges since the start, and the output $Q_i$ is bit $i$ of that number.

| Symbol | Meaning | Value |
|---|---|---|
| $R_1,\ R_2,\ C$ | astable timing parts | 1 kΩ, 10 kΩ, chosen below |
| $f_{clk},\ T,\ D$ | clock frequency, period, duty cycle | 3520 Hz |
| $n$ | number of rising edges so far | |
| $Q_0 \dots Q_3$ | outputs of the counter | |

```matlab
schematic({
  'terminal 0,6 @left V_{CC}'
  'wire 0,6 2,6'
  'wire 2,6 4.5,6'
  'wire 4.5,6 4.5,5.5'
  'resistor 2,6 2,3.6 R_1'
  'resistor 2,3.6 2,1.2 R_2'
  'capacitor 2,1.2 2,0 C'
  'ground 2,0'
  'dot 2,3.6'
  'dot 2,1.2'
  'wire 2,3.6 3.5,3.6'
  'wire 2,1.2 3.5,1.2'
  'wire 3.5,0.5 5.5,0.5'
  'wire 5.5,0.5 5.5,5.5'
  'wire 5.5,5.5 3.5,5.5'
  'wire 3.5,5.5 3.5,0.5'
  'text 4.5,3 555'
  'wire 4.5,0.5 4.5,0'
  'ground 4.5,0'
  'wire 5.5,3 7,3'
  'wire 7,0.5 9.5,0.5'
  'wire 9.5,0.5 9.5,5.5'
  'wire 9.5,5.5 7,5.5'
  'wire 7,5.5 7,0.5'
  'text 8.25,3 counter'
  'wire 9.5,4.5 11,4.5'
  'wire 9.5,3.5 11,3.5'
  'wire 9.5,2.5 11,2.5'
  'wire 9.5,1.5 11,1.5'
  'terminal 11,4.5 @right Q_3'
  'terminal 11,3.5 @right Q_2'
  'terminal 11,2.5 @right Q_1'
  'terminal 11,1.5 @right Q_0'
}, 'A 555 clock and a counter')
```

![Figure 1](lesson.m_images/cell-002-1.svg)

## Equations

The clock from (1)–(3) of chapter 12.11, with $t_H = \ln 2\,(R_1+R_2)\,C$ and $T = \ln 2\,(R_1+2R_2)\,C$:

$$\text{clk}(t) = \begin{cases}1 & (t \bmod T) < t_H\\ 0 & \text{otherwise}\end{cases}, \qquad n(t) = \lfloor t/T \rfloor \tag{1}$$

The counter output $Q_i$ is bit $i$ of $n$. It changes every $2^i$ clock periods, so it has the period $2^{i+1}T$:

$$Q_i(t) = \left\lfloor \frac{n(t)}{2^i} \right\rfloor \bmod 2, \qquad f_{Q_i} = \frac{f_{clk}}{2^{\,i+1}} \tag{2}$$

and, whatever the duty cycle $D$ of the clock, it is high for exactly half of its period. A one-hot decoder lights the LED $j$ when the three low bits of $n$ equal $j$:

$$\text{LED}_j = \big[\, n \bmod 8 = j \,\big] \tag{3}$$

A square wave of amplitude $A$ and duty cycle $D$ has the harmonics (chapter 12.8)

$$c_k = \frac{2A}{k\pi}\,\big|\sin(k\pi D)\big| \tag{4}$$

so at $D = \tfrac12$ the even harmonics vanish.

## Compute

$C$ is chosen so that the clock runs at 3520 Hz. Eight times slower, the counter's third bit is 440 Hz, the A above middle C.

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
R1 = 1e3;  R2 = 10e3;  fclk = 3520;
C = 1/(log(2)*(R1 + 2*R2)*fclk);
tH = log(2)*(R1 + R2)*C;  T = 1/fclk;  D = tH/T;
printf('C = %.2f nF,  t_H = %.1f us,  T = %.1f us,  D = %.3f\n', C*1e9, tH*1e6, T*1e6, D)
```

```text
C = 19.52 nF,  t_H = 148.8 us,  T = 284.1 us,  D = 0.524
```

### The counter

Twenty clock periods at 50 samples each, and the four outputs stacked. The edges of each trace are counted over 32 periods.

```matlab
dt = T/50;  t = ((0:32*50 - 1) + 0.5)*dt;
clk = double(mod(t, T) < tH);  n = floor(t/T);
for i = 0:3
  Q(i+1, :) = mod(floor(n/2^i), 2);
  rises(i+1) = sum(diff(Q(i+1, :)) > 0);
end
disp(rises)
m = t < 20*T;
figure('Position', [0 0 620 520])
plot(t(m)*1e3, clk(m), 'Color', orange, 'LineWidth', 1.5); hold on
for i = 0:3
  plot(t(m)*1e3, Q(i+1, m) + 1.5*(i + 1), 'Color', blue, 'LineWidth', 1.5)
end
xlabel('time (ms)'); ylabel('clk, Q_0 ... Q_3 (stacked)'); title('Each output runs at half the rate of the one before')
```

```text
    16     8     4     2
```

![Figure 2](lesson.m_images/cell-007-1.png)

### A light that runs

Decode the three low bits (3). With a clock of about 8 Hz (a slower $C$) the light runs along the eight LEDs in one second. The table shows which one is on at each clock period.

```matlab
for k = 0:11
  s = repmat('.', 1, 8);  s(mod(k, 8) + 1) = '#';
  printf('%2d   %s\n', k, s)
end
k = 0:63;  led = zeros(8, 64);
for j = 0:7
  led(j+1, :) = double(mod(k, 8) == j);
end
```

```text
 0   #.......
 1   .#......
 2   ..#.....
 3   ...#....
 4   ....#...
 5   .....#..
 6   ......#.
 7   .......#
 8   #.......
 9   .#......
10   ..#.....
11   ...#....
```

### Halving makes a square wave

The clock has $D = 52.4\,\%$. Sampled over 0.1 s at 100 samples per clock period, each trace is measured, for the clock and $Q_0 \dots Q_3$.

```matlab
fs = 100*fclk;  N = round(0.1*fs);  t = ((0:N-1) + 0.5)/fs;
clk = double(mod(t, T) < tH);  n = floor(t/T);
duty = mean(clk);
for i = 0:3
  duty(i+2) = mean(mod(floor(n/2^i), 2));
end
printf('duty of clk, Q0..Q3: %.4f %.4f %.4f %.4f %.4f\n', duty)
```

```text
duty of clk, Q0..Q3: 0.5200 0.5000 0.5000 0.5000 0.5000
```

### The spectrum, and the tone

The harmonics of the clock and of $Q_2$ (440 Hz) at the multiples of 440 Hz, by a direct projection on a sine and a cosine, against (4). The clock's harmonics differ from (4) by a few percent, because with 100 samples per period the edges are rounded to the sampling grid.

```matlab
function a = harm(x, t, f)
  w = 2*pi*f*t;
  a = 2/numel(x)*sqrt(sum(x.*cos(w))^2 + sum(x.*sin(w))^2);
end
q2 = mod(floor(n/4), 2);
for k = 1:24
  hc(k) = harm(clk, t, 440*k);
  hq(k) = harm(q2, t, 440*k);
end
kc = 3520*(1:3)/440;
pc = 2*abs(sin((1:3)*pi*D))./((1:3)*pi);
printf('clock: %.4f %.4f %.4f   formula %.4f %.4f %.4f\n', hc(kc), pc)
printf('Q2:    k = 1, 2, 3, 5:  %.4f %.4f %.4f %.4f\n', hq([1 2 3 5]))
figure('Position', [0 0 620 520])
subplot(2,1,1); stem(440*(1:24), hc, 'Color', orange); ylabel('amplitude'); title('The clock, 3520 Hz, D = 52.4 %')
subplot(2,1,2); stem(440*(1:24), hq, 'Color', blue); xlabel('frequency (Hz)'); ylabel('amplitude'); title('Q_2, 440 Hz: odd harmonics only')
```

```text
clock: 0.6355 0.0399 0.2088   formula 0.6348 0.0474 0.2069
Q2:    k = 1, 2, 3, 5:  0.6366 0.0000 0.2122 0.1273
```

![Figure 3](lesson.m_images/cell-013-1.png)

Listen to $Q_2$: one second at 44.1 kHz, at low level.

```matlab
fa = 44100;  ta = ((0:fa - 1) + 0.5)/fa;
tone = 0.2*(mod(floor(floor(ta/T)/4), 2) - 0.5)*2;
sound(tone, fa)
```

[Listen (WAV)](lesson.m_images/cell-015-1.wav)

## Check

```matlab
assert(isequal(rises, [16 8 4 2]), 'divide by 2, 4, 8, 16')
assert(all(sum(led) == 1) && all(sum(led, 2)' == 8), 'one LED at a time, each one eighth')
assert(abs(duty(1) - D) < 0.01, 'clock duty')
assert(max(abs(duty(2:5) - 0.5)) < 0.005, 'a divided clock is at 50 %')
assert(max(abs(hc(kc) - pc)) < 0.01, '(4)')
assert(hq(2) < 0.01 && abs(hq(3)/hq(1) - 1/3) < 0.01 && abs(hq(1) - 2/pi) < 0.02, '(4) at 50 %')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

The astable is the clock; a counter turns it into a family of slower square waves, each exactly at 50 % duty, and a decoder turns the count into a position. From 3520 Hz the third bit gives 440 Hz and has only odd harmonics, a clean square tone.

## Limits

- The counter is ideal: its outputs change at the clock edges with no delay and no glitch. Chapter 12.5 discusses the ripple of a real chain, and chapter 12.12 the limits of the clock itself.
- The decoder is shown as a mathematical rule, without its gates: a real decoder can glitch at the changes of state.
- The sound is what the numbers say; a loudspeaker and the room colour it.
- The tone is a square wave of amplitude 0.2; at full scale it would be very loud.

## Exercises

1. Which counter output gives 55 Hz, from the same 3520 Hz clock?
2. At what clock frequency does the chaser go round eight LEDs in one second?
3. What duty cycle does $Q_0$ have if the clock has $D = 0.9$?

### Solutions

```matlab
printf('1.  bit %d: 3520/%d = %.0f Hz\n', log2(3520/55) - 1, 2^(log2(3520/55)), 3520/2^log2(3520/55))
printf('2.  %.0f Hz\n', 8)
printf('3.  %.0f %%, whatever D is\n', 50)
```

```text
1.  bit 5: 3520/64 = 55 Hz
2.  8 Hz
3.  50 %, whatever D is
```

## Summary

- A counter divides a clock by 2, 4, 8, 16, and each output is a square wave at 50 % duty, whatever the duty cycle of the clock.
- A decoder turns the count into one-hot outputs, a running light.
- The divided square wave has only odd harmonics; the third bit of a 3520 Hz clock is the note A at 440 Hz.

**Next:** [chapter 12.14](../14-pwm-and-crystals/lesson.m.md).
