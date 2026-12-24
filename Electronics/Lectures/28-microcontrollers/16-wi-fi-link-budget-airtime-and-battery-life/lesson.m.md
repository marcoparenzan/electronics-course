# 28.16 Wi-Fi on a battery: link budget, rate and the energy of a message

**Question.** How far can a small Wi-Fi module on a chip antenna be from the access point, how does the data rate fall as the signal weakens, and how many messages per day can a battery pay for when the radio must be woken, connected and put back to sleep for each of them?

**You need:** [chapter 28.5](../05-power-sleep-and-battery-life/lesson.m.md) (sleep current and the battery life) and [chapter 21.6](../../21-radio-frequency-and-phase-locked-loops/06-noise-figure-and-the-friis-formula/lesson.m.md) (sensitivity and the link budget). **You get:** the received power for the distance in free space and indoors, the longest distance for each rate, the airtime of a message, and the average current and battery life of a sensor that connects every $T$ seconds.

## The circuit

A microcontroller of the ESP32-S3 class with the radio of 2.4 GHz and a chip antenna, powered by a lithium cell, a dozen metres from an access point. All the powers are in dBm.

| Symbol | Meaning | Value |
|---|---|---|
| $P_{tx}$ | transmit power | 18 dBm |
| $G$ | antenna gain (chip antenna, both ends) | −2 dBi and +2 dBi |
| $f$ | channel | 2.44 GHz |
| $n$ | path loss exponent indoors | 3 (free space: 2) |
| sensitivity | rate and level for the receiver | 6.5 Mbit/s at −91 dBm; 19.5 at −85; 39 at −78; 65 at −71 |
| TX current | during the packet | 240 mA |
| connect | fast reconnect (saved channel and keys) | 0.3 s at 100 mA |
| deep sleep | microcontroller and RTC | 10 µA |
| battery | usable | 800 mAh |
| keep-connected | modem sleep average | 20 mA |

The values are **chosen for the lesson**, in the order of magnitude of such modules; the sensitivities and currents of a real chip are in its datasheet and depend on the standard and the channel.

## Equations

**Path loss** at the distance $d$ with the exponent $n$:

$$PL(d) = PL_0 + 10\,n\log_{10}\frac{d}{1\,\mathrm{m}}, \qquad PL_0 = 20\log_{10}\frac{4\pi\,1\,\mathrm{m}}{\lambda} \tag{1}$$

**Received power:** $P_{rx} = P_{tx} + G_{tx} + G_{rx} - PL(d)$; the link works at a rate if $P_{rx}$ is above its sensitivity. The longest distance is

$$d_{max} = 10^{(P_{tx} + G - PL_0 - S)/(10\,n)} \tag{2}$$

**Airtime** of a packet of $B$ bytes at the rate $R$ with a preamble $t_0 \approx 40\,\mu$s: $t = t_0 + 8B/R$.

**Average current** of a sensor that wakes every $T$:

$$\bar I = \frac{Q_{wake}}{T} + I_{sleep}, \qquad Q_{wake} = I_c t_c + I_{tx} t_{tx} \tag{3}$$

and the life of the battery $C/\bar I$.

## Compute

```matlab
lam = 3e8/2.44e9;
PL0 = 20*log10(4*pi*1/lam);
printf('wavelength %.1f mm, loss at 1 m: %.1f dB\n', lam*1e3, PL0)
Ptx = 18;  G = -2 + 2;
disp(' ')
disp('distance (m)   free space (dBm)   indoors n = 3 (dBm)')
for d = [1 5 10 20 50 100]
  printf('%-12g   %-16.1f   %.1f\n', d, Ptx + G - PL0 - 20*log10(d), Ptx + G - PL0 - 30*log10(d))
end
disp(' ')
S = [-91 -85 -78 -71];  R = [6.5 19.5 39 65];
disp('rate (Mbit/s)   sensitivity (dBm)   max distance, indoors (m)   free space (m)')
for i = 1:4
  printf('%-12g   %-17d   %-24.1f   %.0f\n', R(i), S(i), 10^((Ptx + G - PL0 - S(i))/30), 10^((Ptx + G - PL0 - S(i))/20))
end
disp(' ')
disp('message of 100 B at 6.5 Mbit/s and at 65 Mbit/s')
for r = [6.5 65]
  printf('%-5g Mbit/s: %.0f us (frame of %d B including headers)\n', r, (40e-6 + 8*(100 + 62)/(r*1e6))*1e6, 162)
end
ttx = 40e-6 + 8*162/6.5e6;
tc = 0.3;  Ic = 100e-3;  Itx = 240e-3;  Is = 10e-6;
Qw = Ic*tc + Itx*ttx;
printf('charge per wake: %.2f mAs (connection %.1f, packet %.3f)\n', Qw*1e3, Ic*tc*1e3, Itx*ttx*1e3)
disp(' ')
disp('period T (s)   average current (mA)   life (days)   messages per day')
Tv = [10 60 600 3600];
for T = Tv
  Ib = Qw/T + Is;
  printf('%-12g   %-20.4f   %-10.0f   %.0f\n', T, Ib*1e3, 800e-3/Ib/24, 86400/T)
end
printf('keep connected (modem sleep, 20 mA): %.1f days\n', 800/20/24)
figure
dd = logspace(0, 2, 40);
semilogx(dd, Ptx + G - PL0 - 30*log10(dd), 'Color', [0.165 0.471 0.839], 'LineWidth', 2)
hold on
semilogx(dd, Ptx + G - PL0 - 20*log10(dd), 'Color', [0.55 0.55 0.55], 'LineWidth', 2)
for i = 1:4
  semilogx(dd, S(i)*ones(size(dd)), 'Color', [0.922 0.408 0.204])
end
xlabel('distance (m)'), ylabel('received power (dBm)')
title('Wi-Fi link: indoors (blue), free space (gray), sensitivities (orange)')
```

```text
wavelength 123.0 mm, loss at 1 m: 40.2 dB
 
distance (m)   free space (dBm)   indoors n = 3 (dBm)
1              -22.2              -22.2
5              -36.2              -43.2
10             -42.2              -52.2
20             -48.2              -61.2
50             -56.2              -73.2
100            -62.2              -82.2
 
rate (Mbit/s)   sensitivity (dBm)   max distance, indoors (m)   free space (m)
6.5            -91                 196.6                      2758
19.5           -85                 124.1                      1382
39             -78                 72.5                       617
65             -71                 42.4                       276
 
message of 100 B at 6.5 Mbit/s and at 65 Mbit/s
6.5   Mbit/s: 239 us (frame of 162 B including headers)
65    Mbit/s: 60 us (frame of 162 B including headers)
charge per wake: 30.06 mAs (connection 30.0, packet 0.057)
 
period T (s)   average current (mA)   life (days)   messages per day
10             3.0157                 11           8640
60             0.5110                 65           1440
600            0.0601                 555          144
3600           0.0183                 1817         24
keep connected (modem sleep, 20 mA): 1.7 days
```

![Figure 1](lesson.m_images/cell-002-1.png)

The loss of 1 m at 2.44 GHz is **40.2 dB**; at 10 m the signal is at −42.2 dBm in free space and −52.2 dBm indoors with $n=3$, at 50 m −73.2 dBm indoors. The slowest rate (6.5 Mbit/s, −91 dBm) reaches 197 m indoors in the model, the fastest (65 Mbit/s, −71 dBm) only **42 m**: the rate falls as the distance grows, and the same packet takes 239 µs at 6.5 Mbit/s and 60 µs at 65. The packet is the cheap part: the charge per wake is 30.06 mAs of which 30.0 are the *connection* (0.3 s at 100 mA) and 0.057 the packet. A sensor that reports every 60 s draws **0.511 mA** (65 days on 800 mAh), every 10 min 0.060 mA (555 days), and one that stays connected in modem sleep at 20 mA lasts **1.7 days**.

## Check

```matlab
assert(abs(PL0 - 40.2) < 0.05, 'loss at 1 m')
assert(abs(Ptx + G - PL0 - 30*log10(10) + 52.2) < 0.05, 'indoors at 10 m')
assert(abs(10^((Ptx + G - PL0 + 71)/30) - 42.4) < 0.1, 'max distance 65 Mbit/s')
assert(abs(Qw*1e3 - 30.06) < 0.01 && abs((Qw/60 + Is)*1e3 - 0.511) < 0.001, 'charge per wake')
assert(abs(800/20/24 - 1.667) < 0.001, 'keep connected')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

A Wi-Fi sensor is limited by the range at the high rates and by the *connection time* at the low power: the radio is not the largest consumer, the 0.3 s of association, DHCP and the handshake are (equation 3: 99.8 % of the charge here). So the saving is in the handshake: keep the channel and the keys in the RTC memory (fast reconnect), use a static address, send a short UDP or MQTT packet and sleep; a message every ten minutes is worth 555 days in the model, while a connection kept open drains the cell in two days. A faster rate does not save energy for small packets; it helps only for the file that is downloaded or the firmware update. The range indoors is set by the exponent of the building (walls, floors), not by the transmit power: 3 dB more power gives 26 % more distance for $n=3$.

## Limits

- The path loss with one exponent ignores walls, floors, fading and the antenna pattern of a chip antenna, which varies by 10 dB with the position and the case.
- The sensitivities are examples; a real receiver has a different value for each rate, channel width and error rate, and the interference of other networks on the same channel is not counted.
- The connection of 0.3 s and 100 mA is a value of the lesson: with a slow access point, a hidden network or a busy channel it can reach seconds.
- The self-discharge of the cell and the real capacity at a low current limit the life to some years; the figures of 1 800 days are an upper bound.
- The security (WPA2/3), the protocol stacks (TLS needs hundreds of milliseconds more) and the 5 GHz channels are not discussed.

## Exercises

1. What distance does 6 dB more transmit power add at $n=3$?
2. How long is the life with a message every 30 s?
3. How much is the received power at 30 m indoors?

### Solutions

1. A factor $10^{6/30} = 1.58$: +58 % of the distance.
2. $\bar I = 30.06/30 + 0.010 = 1.012$ mA, so $800/1.012 = 790$ h = 33 days.
3. $18 - 40.2 - 30\log_{10}30 = -66.5$ dBm.
