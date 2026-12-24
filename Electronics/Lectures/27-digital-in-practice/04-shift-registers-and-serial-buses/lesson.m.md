# 27.4 Shift registers and serial buses

**Question.** Eight wires become three when the bits go one after the other: how fast can a chain of shift registers be loaded, and what limits the clock? An open-drain bus such as I²C has a resistor to the supply: how large can it be for a speed and a capacitance, and how small for the current the output can sink? What does a serial line without a clock need from the clocks at its two ends?

**You need:** [chapter 12.4](../../12-digital-electronics/04-latches-and-flip-flops/lesson.m.md) (latches and flip-flops) and [chapter 2.3](../../02-circuits-with-memory/03-rc-time-constant/lesson.m.md) (the RC time constant). **You get:** the update time and the maximum clock of a chain of shift registers, the window of the pull-up of an open-drain bus (rise time and sink current), the time of a transaction at 100 and 400 kHz, and the baud-rate error of a UART with different crystals.

## The circuit

An open-drain line: a pull-up resistor to the supply and the capacitance of the wiring and the pins; any device may pull the line to ground.

| Symbol | Meaning | Value |
|---|---|---|
| $f_{clk}$ | clock of the shift registers | 10 MHz |
| $t_{cq}$, $t_{su}$, $t_{skew}$ | output delay, setup, skew | 15 ns, 8 ns, 2 ns |
| $C_b$ | capacitance of the bus | 50, 200 or 400 pF |
| $t_r$ | rise time allowed from 30 % to 70 % | 1000 ns (100 kHz), 300 ns (400 kHz) |
| $I_{OL}$, $V_{OL}$ | sink current at the low level | 3 mA, 0.4 V |
| $V_{CC}$ | supply | 5 V or 3.3 V |

The numbers are those of a 74HC595 and of the I²C specification, rounded and **chosen for the lesson**.

```matlab
schematic({
  'vsource 0,3 0,8 5 V'
  'wire 0,8 3,8'
  'resistor 3,8 7,8 Rp 4.7 kohm'
  'capacitor 7,8 7,3 Cb 200 pF'
  'wire 0,3 7,3'
  'ground 0,3'
}, 'An open-drain line: the pull-up charges the bus capacitance')
```

![Figure 1](lesson.m_images/cell-001-1.svg)

## Equations

**Chain.** $N$ registers of 8 bits are loaded in $8N$ clocks, $t = 8N/f_{clk}$; the clock is limited by the path between two registers, $f_{max} = 1/(t_{cq} + t_{su} + t_{skew})$.

**Pull-up window.** The line rises as $v = V_{CC}(1 - e^{-t/R_pC_b})$; the time from 30 % to 70 % is $t_r = 0.847\,R_pC_b$, so

$$R_{max} = \frac{t_r}{0.847\,C_b},\qquad R_{min} = \frac{V_{CC} - V_{OL}}{I_{OL}} \tag{1}$$

and the bus works only if $R_{min} < R_p < R_{max}$.

**Transaction.** A byte with its acknowledge is 9 clocks; a read of a register is the address (write), the register, the address (read) and the data bytes.

**UART.** With a clock divisor $D = \mathrm{round}(f/(16\,B))$ the real baud is $f/(16D)$; the receiver samples in the middle of each bit and a frame of 10 bits tolerates a total error of about $\pm5\,\%$ between the two ends.

## Compute

The chain, the window of the pull-up, the transactions and the baud errors.

```matlab
blue = [0.165 0.471 0.839];  orange = [0.922 0.408 0.204];  gray = [0.55 0.55 0.55];
fclk = 10e6;  tcq = 15e-9;  tsu = 8e-9;  tsk = 2e-9;
for N = [1 4 8 16]
  printf('%2d registers (%3d outputs): update %.1f us at %.0f MHz, i.e. at most %.0f updates per second\n', N, 8*N, 8*N/fclk*1e6, fclk*1e-6, fclk/(8*N))
end
printf('maximum clock of the chain: %.1f MHz\n', 1/(tcq + tsu + tsk)*1e-6)
cases = [100e3 1000e-9 400e-12; 100e3 1000e-9 200e-12; 400e3 300e-9 100e-12; 400e3 300e-9 50e-12; 400e3 300e-9 400e-12];
for k = 1:5
  tr = cases(k, 2);  Cb = cases(k, 3);  Rmax = tr/(0.847*Cb);
  for Vcc = [5 3.3]
    Rmin = (Vcc - 0.4)/3e-3;
    if Rmax > Rmin
      ok = 'window exists';
    else
      ok = 'NO WINDOW';
    end
    printf('%3.0f kHz, Cb = %3.0f pF, Vcc %.1f V: Rmin %.2f kohm, Rmax %.2f kohm  %s\n', cases(k, 1)*1e-3, Cb*1e12, Vcc, Rmin*1e-3, Rmax*1e-3, ok)
  end
end
Rp = 4.7e3;  Cb = 200e-12;
printf('4.7 kohm with 200 pF: rise time %.0f ns (standard mode allows 1000 ns, fast mode 300 ns); dissipation when low %.2f mW at 5 V\n', 0.847*Rp*Cb*1e9, 5^2/Rp*1e3)
for f = [100e3 400e3]
  printf('read of a 3-byte register at %.0f kHz: %d clocks = %.0f us (write address, register, read address, 3 bytes)\n', f*1e-3, 9*6, 9*6/f*1e6)
end
fs = [16e6 11.0592e6];  bd = [9600 115200];
for q = 1:2
  for b = 1:2
    D = round(fs(q)/(16*bd(b)));  real = fs(q)/(16*D);
    printf('%.4f MHz, %6d baud: divisor %d, real %.0f baud, error %+.2f %%\n', fs(q)*1e-6, bd(b), D, real, 100*(real/bd(b) - 1))
  end
end
printf('character of 10 bits at 9600 baud: %.3f ms; at 115200: %.1f us\n', 10/9600*1e3, 10/115200*1e6)
R = logspace(3, 4.3, 50);
figure
loglog(R, 0.847*R*400e-12*1e9, 'Color', orange, 'LineWidth', 2); hold on
loglog(R, 0.847*R*200e-12*1e9, 'Color', blue, 'LineWidth', 2)
loglog(R, 0.847*R*50e-12*1e9, 'Color', gray, 'LineWidth', 2)
loglog([1e3 2e4], [300 300], 'Color', gray, 'LineWidth', 1)
xlabel('pull-up resistor (ohm)'); ylabel('rise time 30-70 % (ns)'); title('Open-drain bus: rise time against the pull-up'); legend('400 pF', '200 pF', '50 pF', '300 ns (fast mode)')
```

```text
 1 registers (  8 outputs): update 0.8 us at 10 MHz, i.e. at most 1250000 updates per second
 4 registers ( 32 outputs): update 3.2 us at 10 MHz, i.e. at most 312500 updates per second
 8 registers ( 64 outputs): update 6.4 us at 10 MHz, i.e. at most 156250 updates per second
16 registers (128 outputs): update 12.8 us at 10 MHz, i.e. at most 78125 updates per second
maximum clock of the chain: 40.0 MHz
100 kHz, Cb = 400 pF, Vcc 5.0 V: Rmin 1.53 kohm, Rmax 2.95 kohm  window exists
100 kHz, Cb = 400 pF, Vcc 3.3 V: Rmin 0.97 kohm, Rmax 2.95 kohm  window exists
100 kHz, Cb = 200 pF, Vcc 5.0 V: Rmin 1.53 kohm, Rmax 5.90 kohm  window exists
100 kHz, Cb = 200 pF, Vcc 3.3 V: Rmin 0.97 kohm, Rmax 5.90 kohm  window exists
400 kHz, Cb = 100 pF, Vcc 5.0 V: Rmin 1.53 kohm, Rmax 3.54 kohm  window exists
400 kHz, Cb = 100 pF, Vcc 3.3 V: Rmin 0.97 kohm, Rmax 3.54 kohm  window exists
400 kHz, Cb =  50 pF, Vcc 5.0 V: Rmin 1.53 kohm, Rmax 7.08 kohm  window exists
400 kHz, Cb =  50 pF, Vcc 3.3 V: Rmin 0.97 kohm, Rmax 7.08 kohm  window exists
400 kHz, Cb = 400 pF, Vcc 5.0 V: Rmin 1.53 kohm, Rmax 0.89 kohm  NO WINDOW
400 kHz, Cb = 400 pF, Vcc 3.3 V: Rmin 0.97 kohm, Rmax 0.89 kohm  NO WINDOW
4.7 kohm with 200 pF: rise time 796 ns (standard mode allows 1000 ns, fast mode 300 ns); dissipation when low 5.32 mW at 5 V
read of a 3-byte register at 100 kHz: 54 clocks = 540 us (write address, register, read address, 3 bytes)
read of a 3-byte register at 400 kHz: 54 clocks = 135 us (write address, register, read address, 3 bytes)
16.0000 MHz,   9600 baud: divisor 104, real 9615 baud, error +0.16 %
16.0000 MHz, 115200 baud: divisor 9, real 111111 baud, error -3.55 %
11.0592 MHz,   9600 baud: divisor 72, real 9600 baud, error +0.00 %
11.0592 MHz, 115200 baud: divisor 6, real 115200 baud, error +0.00 %
character of 10 bits at 9600 baud: 1.042 ms; at 115200: 86.8 us
```

![Figure 2](lesson.m_images/cell-004-1.png)

A chain of 8 registers (64 outputs) is loaded in **6.4 µs** at 10 MHz, 156 250 updates a second; the clock limit of the path between two registers is 40 MHz. For the pull-up of an open-drain bus the window is: at 100 kHz with 400 pF, **1.53 kΩ to 2.95 kΩ** (5 V; 0.97 kΩ at 3.3 V); with 200 pF up to 5.90 kΩ; at 400 kHz with 100 pF up to 3.54 kΩ; but at 400 kHz with the 400 pF allowed to the standard mode **there is no window** (Rmax 0.89 kΩ against Rmin 1.53 kΩ). A pull-up of 4.7 kΩ with 200 pF has a rise time of **796 ns**: good for 100 kHz, not for 400 kHz, and dissipates 5.3 mW while the line is low. The read of a register of three bytes is 54 clocks, **540 µs at 100 kHz and 135 µs at 400 kHz**. A UART at 16 MHz is wrong by +0.16 % at 9600 baud and **−3.55 %** at 115 200 (divisor 9), while a crystal of 11.0592 MHz gives both exactly.

## Check

```matlab
assert(abs(8*8/fclk*1e6 - 6.4) < 1e-9 && abs(1/(tcq + tsu + tsk)*1e-6 - 40) < 1e-9, 'chain')
assert(abs(1000e-9/(0.847*400e-12)*1e-3 - 2.95) < 0.01 && abs((5 - 0.4)/3e-3*1e-3 - 1.533) < 0.001 && 300e-9/(0.847*400e-12) < (5 - 0.4)/3e-3, 'window and no window')
assert(abs(0.847*4.7e3*200e-12*1e9 - 796) < 1 && abs(9*6/100e3*1e6 - 540) < 1e-9 && abs(9*6/400e3*1e6 - 135) < 1e-9, 'rise time and transaction')
assert(abs(100*(16e6/(16*9)/115200 - 1) + 3.55) < 0.01 && abs(11.0592e6/(16*6) - 115200) < 1e-6 && abs(100*(16e6/(16*104)/9600 - 1) - 0.16) < 0.01, 'baud errors')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Shifting the bits out in series trades wires for time: eight registers (64 outputs) take 6.4 µs per update at 10 MHz, far below the 40 MHz that the register-to-register path allows. An open-drain bus replaces a driver that pulls up with a resistor, and the resistor has a window: large enough not to exceed the current that an output may sink (1.5 kΩ at 5 V), small enough for the rise time with the capacitance of the bus ($0.847R_pC_b \le t_r$): 3 kΩ for 400 pF at 100 kHz, and with 400 pF at 400 kHz no resistor works, so the bus must be shorter or have a buffer. A line without a clock needs the two ends to agree on the bit time within a few percent, and the cheap choice of crystal (11.0592 MHz) is the one that divides to the standard baud rates with no error, while 16 MHz at 115 200 baud is −3.55 % and is at the limit.

## Limits

- The shift-register delay is for a single chain on one clock and a short wire; a long clock wire adds a delay and a skew between the registers, and a ringing clock (chapter 26.4) shifts two bits at once.
- The 0.847 is for an exponential rise from 30 % to 70 %; a real bus has the capacitance of the wires and the devices distributed along it, and a current source pull-up (in the standard for the fast modes) rises linearly.
- The specified minimum current (3 mA) is that of the standard; a device with a weaker output or a lower supply changes $R_{min}$.
- The UART tolerance depends on the number of bits of the frame and on both clocks: ±5 % in total is a rule of thumb with 8N1, and an internal RC oscillator is not stable enough over the temperature for 115 200 baud without calibration.
- A synchronous bus (SPI) does not have the baud problem but needs a clock wire and one select per device; an asynchronous one needs a start and a stop bit for every character, a loss of 20 % of the capacity.

## Exercises

1. How long does it take to load 24 registers at 20 MHz?
2. What is the maximum pull-up for 150 pF at 100 kHz (1000 ns)?
3. What is the baud error of a 8 MHz clock at 57 600 baud?

### Solutions

1. $192/20\cdot10^6 = 9.6$ µs.
2. $R_{max} = 1000\,\mathrm{ns}/(0.847\cdot150\,\mathrm{pF}) = 7.87$ kΩ.
3. $D = \mathrm{round}(8\cdot10^6/(16\cdot57\,600)) = \mathrm{round}(8.68) = 9$, real 55 556 baud, **−3.55 %**.
