# 27.5 Memory: addressing, timing and endurance

**Question.** How does a processor choose one chip among several with the top lines of its address, and which addresses answer? Can a memory of 70 ns be read in a cycle of 125 ns, and what does a wait state cost? How much of the time does a dynamic memory spend refreshing itself, how long does a flash last when a counter is written into it once a minute, and for how long does a battery hold an SRAM?

**You need:** [chapter 12.3](../../12-digital-electronics/03-combinational-circuits/lesson.m.md) (combinational circuits, the decoder) and [chapter 27.2](../02-speed-power-and-timing-of-cmos/lesson.m.md) (timing). **You get:** the memory map and the decoder of a small system, the time budget of a read, the refresh overhead of a DRAM, the life of a flash with and without wear levelling, the bandwidth of parallel and serial memories, and the time that a cell keeps its data on a battery.

## The circuit

A processor with 16 address lines and an 8-bit data bus, a decoder that uses the top lines of the address as chip selects, an SRAM, an EEPROM and some peripherals.

| Symbol | Meaning | Value |
|---|---|---|
| address | 16 lines, 8-bit data | 64 KB |
| map | 0000–7FFF RAM (32 KB); 8000–BFFF peripherals (16 KB); C000–FFFF ROM (16 KB) | |
| $T$ | processor read cycle | 125 ns (8 MHz) |
| $t_{AD}$, $t_{dec}$, $t_{AA}$, $t_{su}$ | address valid after the clock, decoder, memory access, data setup | 30 ns, 12 ns, 70 ns, 20 ns |
| DRAM | rows, retention, refresh cycle | 8192, 64 ms, 100 ns |
| flash | erase cycles per sector, sectors | 100 000, 1 / 8 / 64 |
| battery | cell capacity, standby current of the SRAM | 220 mAh, 1 µA |

The numbers are of the order of those of common parts, **chosen for the lesson**.

```python
from circuits import schematic

schematic([
    'vsource 0,3 0,8 3 V',
    'wire 0,8 3,8',
    'resistor 3,8 7,8 Rbat 100 ohm',
    'resistor 7,8 7,3 SRAM 1 uA',
    'wire 0,3 7,3',
    'ground 0,3',
], 'A battery holding an SRAM in standby')
```

![Figure 1](lesson.py_images/cell-001-1.svg)

## Equations

**Addressing.** $n$ lines give $2^n$ locations; a decoder with the top lines $A_{15}A_{14}$ selects a block of $2^{14}$ bytes (16 KB); the chip responds to the addresses that give its select.

**Read budget.** The data are valid at

$$t = t_{AD} + t_{dec} + t_{AA} \le T - t_{su} \tag{1}$$

If not, the cycle is stretched by $w$ wait states of one cycle each, and the speed falls to $T/(T(1+w))$.

**DRAM refresh.** All the rows are refreshed every $t_{ret}$: one row every $t_{ret}/N_{rows}$, each taking $t_{rc}$, so the fraction of time lost is $N_{rows}t_{rc}/t_{ret}$.

**Flash.** A sector survives $E$ erase cycles; with a write every $\Delta t$ in rotation over $S$ sectors, the life is $L = E\,S\,\Delta t$.

**Battery.** $t = Q/I$, limited in practice by the shelf life of the cell.

## Compute

The memory map, the timing, the refresh, the flash life and the battery.

```python
import numpy as np
import matplotlib.pyplot as plt
BLUE, ORANGE, GRAY = (0.165, 0.471, 0.839), (0.922, 0.408, 0.204), (0.55, 0.55, 0.55)
for a in (0x0000, 0x7FFF, 0x8000, 0xBFFF, 0xC000, 0xFFFF, 0x4000):
    who = 'RAM' if a < 32768 else ('peripherals' if a < 49152 else 'ROM')
    print(f'address {a:04X}: A15 A14 = {a >> 15}{(a >> 14) & 1}  ->  {who}')
print(f'sizes: RAM {32} KB, peripherals {16} KB, ROM {16} KB, total {64} KB with {16} address lines')
T, tAD, tdec, tAA, tsu = 125e-9, 30e-9, 12e-9, 70e-9, 20e-9
need = tAD + tdec + tAA; avail = T - tsu
print(f'read: data valid at {need*1e9:.0f} ns, needed by {avail*1e9:.0f} ns: margin {(avail - need)*1e9:+.0f} ns')
print(f'memory that fits without a wait state: {(avail - tAD - tdec)*1e9:.0f} ns at most; with one wait state (T = {2*T*1e9:.0f} ns): margin {(2*T - tsu - need)*1e9:+.0f} ns, speed x{0.5:.2f}')
print(f'bandwidth: 8 bits at {T*1e9:.0f} ns = {1/T*1e-6:.0f} MB/s; with a wait state {0.5/T*1e-6:.0f} MB/s; 16 bits {2/T*1e-6:.0f} MB/s; serial flash at 50 MHz on one line {50e6/8*1e-6:.2f} MB/s; 4 lines {50e6/2*1e-6:.1f} MB/s')
print(f'reading 1 MB: {1e6*T*1e3:.0f} ms (8 bit parallel), {1e6/(50e6/8)*1e3:.0f} ms (serial one line)')
rows, tret, trc = 8192, 64e-3, 100e-9
print(f'DRAM: one row every {tret/rows*1e6:.2f} us, overhead {100*rows*trc/tret:.2f} %; with 16384 rows: {100*16384*trc/tret:.2f} %')
E = 1e5
for dt in (1, 60, 3600):
    for S in (1, 8, 64):
        L = E*S*dt
        print(f'a write every {dt:4d} s over {S:2d} sector(s): {L:12.0f} s = {L/86400:8.2f} days = {L/86400/365:6.2f} years')
Q, Ib = 220e-3, 1e-6
print(f'battery: {Q/Ib:.0f} h = {Q/Ib/8760:.1f} years at {Ib*1e6:.0f} uA (the shelf life of the cell, about 10 years, is the limit); at 1 mA {Q/1e-3:.0f} h')
dts = np.logspace(0, 4, 40)
plt.figure()
plt.loglog(dts, E*1*dts/86400/365, color=ORANGE, linewidth=2)
plt.loglog(dts, E*8*dts/86400/365, color=GRAY, linewidth=2)
plt.loglog(dts, E*64*dts/86400/365, color=BLUE, linewidth=2)
plt.xlabel('interval between writes (s)'); plt.ylabel('life of the flash (years)'); plt.title('Flash life against the write interval and the number of sectors'); plt.legend(['1 sector', '8 sectors', '64 sectors'])
plt.show()
```

![Figure 2](lesson.py_images/cell-004-1.png)

```text
address 0000: A15 A14 = 00  ->  RAM
address 7FFF: A15 A14 = 01  ->  RAM
address 8000: A15 A14 = 10  ->  peripherals
address BFFF: A15 A14 = 10  ->  peripherals
address C000: A15 A14 = 11  ->  ROM
address FFFF: A15 A14 = 11  ->  ROM
address 4000: A15 A14 = 01  ->  RAM
sizes: RAM 32 KB, peripherals 16 KB, ROM 16 KB, total 64 KB with 16 address lines
read: data valid at 112 ns, needed by 105 ns: margin -7 ns
memory that fits without a wait state: 63 ns at most; with one wait state (T = 250 ns): margin +118 ns, speed x0.50
bandwidth: 8 bits at 125 ns = 8 MB/s; with a wait state 4 MB/s; 16 bits 16 MB/s; serial flash at 50 MHz on one line 6.25 MB/s; 4 lines 25.0 MB/s
reading 1 MB: 125 ms (8 bit parallel), 160 ms (serial one line)
DRAM: one row every 7.81 us, overhead 1.28 %; with 16384 rows: 2.56 %
a write every    1 s over  1 sector(s):       100000 s =     1.16 days =   0.00 years
a write every    1 s over  8 sector(s):       800000 s =     9.26 days =   0.03 years
a write every    1 s over 64 sector(s):      6400000 s =    74.07 days =   0.20 years
a write every   60 s over  1 sector(s):      6000000 s =    69.44 days =   0.19 years
a write every   60 s over  8 sector(s):     48000000 s =   555.56 days =   1.52 years
a write every   60 s over 64 sector(s):    384000000 s =  4444.44 days =  12.18 years
a write every 3600 s over  1 sector(s):    360000000 s =  4166.67 days =  11.42 years
a write every 3600 s over  8 sector(s):   2880000000 s = 33333.33 days =  91.32 years
a write every 3600 s over 64 sector(s):  23040000000 s = 266666.67 days = 730.59 years
battery: 220000 h = 25.1 years at 1 uA (the shelf life of the cell, about 10 years, is the limit); at 1 mA 220 h
```

The two top lines decide: 00 and 01 select the RAM (0000–7FFF), 10 the peripherals (8000–BFFF), 11 the ROM (C000–FFFF); 64 KB with 16 lines. A memory of 70 ns makes the data valid at 112 ns while the processor needs them by 105 ns: **a margin of −7 ns**; the fastest memory that fits without a wait state is 63 ns, and one wait state (cycle of 250 ns) gives +118 ns but halves the speed: 8 MB/s become 4. A serial flash at 50 MHz on one line gives 6.25 MB/s (160 ms for 1 MB against 125 ms for the parallel one), on four lines 25 MB/s. The dynamic memory loses **1.28 %** of the time to refresh (a row every 7.81 µs), 2.56 % with twice the rows. A flash of 100 000 cycles written once a second in one sector lasts **1.16 days**; once a minute 69 days; once an hour 11.4 years; with the writes spread over 64 sectors once a minute **12.2 years**. A cell of 220 mAh holds an SRAM at 1 µA for 25 years on paper, 10 in practice.

## Check

```python
assert abs(need*1e9 - 112) < 1e-9 and abs(avail*1e9 - 105) < 1e-9 and need > avail and (2*T - tsu) > need, 'read budget and wait state'
assert abs(100*rows*trc/tret - 1.28) < 0.01 and abs(tret/rows*1e6 - 7.81) < 0.01, 'refresh'
assert abs(E*1*1/86400 - 1.157) < 0.001 and abs(E*1*60/86400 - 69.44) < 0.01 and abs(E*64*60/86400/365 - 12.18) < 0.01, 'flash life'
assert abs(Q/Ib/8760 - 25.1) < 0.05 and abs(50e6/8*1e-6 - 6.25) < 1e-9, 'battery and bandwidth'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A memory map is the decoder of the top address lines: each chip answers to a block that its select defines, and the sizes are powers of two. The timing is a budget: the data must arrive before the processor samples them, and a memory that is 7 ns too slow needs a wait state that halves the bandwidth, so the time of the decoder counts (here 12 ns of the 105 available). A dynamic memory pays a few percent of its time to keep itself alive; a flash has a number of erase cycles, and a counter written once a minute in the same sector wears out in months, which is why the writes are spread (wear levelling) or kept in RAM and saved on power failure; an SRAM on a battery lasts for the shelf life of the cell, not for its capacity.

## Limits

- The access time is a datasheet maximum at a given supply, temperature and load; the delay of the address buffers, of the data buffers and of the wire add to the budget (chapter 26.4).
- A real DRAM controller refreshes in bursts or distributed, hides it with a bank structure and has a row and column timing that is not a single access time; the overhead of 1.3 % is the simple form.
- The endurance of flash is a datasheet figure that depends on the temperature, on the data retention that is wanted afterwards (the more cycles, the shorter the retention) and on the error correction used; the figure of 100 000 is optimistic for dense NAND (a few thousand).
- Writing to flash takes milliseconds and erasing hundreds of milliseconds for a sector, and the supply must stay up for it: a power failure during a write is the classic corruption.
- The standby current of a real SRAM at the lowest voltage includes the leakage of the board and of the switch that moves it from the supply to the battery, and rises with the temperature.

## Exercises

1. Which chip answers at address 0xA123, and how many address lines does the 16 KB block need inside?
2. What is the fastest memory (access time) for a cycle of 100 ns with the same other delays?
3. How long does a sector of 10 000 cycles last, written once a day?

### Solutions

1. $A_{15}A_{14} = 10$ = the peripherals; inside the block of 16 KB there are 14 lines ($2^{14} = 16\,384$).
2. $100 - 20 - 30 - 12 = 38$ ns.
3. $10\,000$ days = 27.4 years.
