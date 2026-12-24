# 28.10 The I²C bus in detail: addresses, transactions and throughput

**Question.** How many bit times does it take to read a register from an I²C sensor, and how many bytes per second does the bus really carry at 100 kHz, 400 kHz and 1 MHz? How many sensors can be polled at a given rate before the bus is full? What does a slave that stretches the clock do to the throughput, and how many devices fit when some of them have the same address?

**You need:** [chapter 27.4](../../27-digital-in-practice/04-shift-registers-and-serial-buses/lesson.m.md) (shift registers and serial buses) and [chapter 31.3](../../31-modular-electronics/03-stacking-modules-the-shared-bus-and-the-supply/lesson.m.md) (stacking modules). **You get:** the bits of a write and of a read with repeated start, the time and the payload efficiency at three clocks, the bus utilisation of a set of sensors, the effect of clock stretching, and the addresses available.

## The circuit

Two open-drain lines (SDA, SCL) with pull-ups, a master and slaves with 7-bit addresses (chapter 27.4 for the pull-ups and the rise time). Every byte is followed by an acknowledge bit, so it takes 9 clock periods.

| Item | Bits |
|---|---|
| start, repeated start, stop | 1 each |
| address byte (7 bits + R/W) + ACK | 9 |
| register pointer byte + ACK | 9 |
| each data byte + ACK | 9 |

| Symbol | Meaning | Value |
|---|---|---|
| $f_{SCL}$ | clock | 100 kHz, 400 kHz, 1 MHz |
| $N$ | data bytes read | 6 (a 3-axis sensor, 16 bits) |
| sensors | on the bus, each read at $r$ | 8 at 100 Hz |
| stretch | the slave holds SCL low once per read | 50 µs |

The sensor and its data are **chosen for the lesson**.

## Equations

**Bits of a transaction.** A register read is a write of the pointer, a repeated start and a read:

$$n_{bits} = \underbrace{1}_{S} + \underbrace{9}_{addr+W} + \underbrace{9}_{reg} + \underbrace{1}_{Sr} + \underbrace{9}_{addr+R} + 9N + \underbrace{1}_{P} = 30 + 9N \tag{1}$$

and the time is $n_{bits}/f_{SCL}$ plus the stretching.

**Efficiency.** The payload is $8N$ bits of $30 + 9N$: for $N = 6$, 48 of 84.

**Utilisation.** $M$ sensors read at the rate $r$ load the bus with $U = M\,r\,t_{trans}$.

**Addresses.** 7 bits give 128 codes, of which 16 are reserved: 112 usable; a part with $p$ address pins gives $2^p$ different addresses.

## Compute

```ndsharp
int N = 6, nb = 30 + 9*N;
Console.WriteLine($"bits of a read of {N} bytes: {nb} (payload {8*N}, efficiency {100.0*8*N/nb:0} %)");
int nw = 1 + 9 + 9 + 9 + 1;
Console.WriteLine($"write of one register: {nw} bits");
Console.WriteLine();
Console.WriteLine("f (kHz)   read (us)   reads/s   payload (kB/s)   with stretch 50 us (us)   reads/s");
foreach (var f in new[] { 100e3, 400e3, 1e6 })
{
    double t = nb/f, ts = t + 50e-6;
    Console.WriteLine($"{f/1e3,8:0}   {t*1e6,9:0}   {1/t,7:0}   {N/t/1e3,14:0.00}   {ts*1e6,23:0}   {1/ts,7:0}");
}
Console.WriteLine();
int M = 8; double r = 100;
foreach (var f in new[] { 100e3, 400e3, 1e6 })
    Console.WriteLine($"{M} sensors at {r:0} Hz on {f/1e3,4:0} kHz: utilisation {100*M*r*nb/f:0} %");
int mmax = (int)Math.Floor(1/(r*nb/400e3));
Console.WriteLine($"most sensors at {r:0} Hz on 400 kHz: {mmax}");
Console.WriteLine($"usable addresses: 128 - 16 = {128 - 16}; part with 2 address pins: {1 << 2} identical parts");
var fv = new[] { 100e3, 400e3, 1e6, 3.4e6 };
NewFigure();
Plot(fv.Map(x => x/1e3), fv.Map(x => N*x/nb/1e3), "#2a78d6", 2, label: "ideal");
Plot(fv.Map(x => x/1e3), fv.Map(x => N/(nb/x + 50e-6)/1e3), "#eb6834", 2, label: "stretch 50 us");
XLabel("SCL frequency (kHz)"); YLabel("payload (kB/s)");
Title("Payload of the bus: ideal and with a 50 us stretch");
ShowFigure();
```

```text
bits of a read of 6 bytes: 84 (payload 48, efficiency 57 %)
write of one register: 29 bits

f (kHz)   read (us)   reads/s   payload (kB/s)   with stretch 50 us (us)   reads/s
     100         840      1190             7.14                       890      1124
     400         210      4762            28.57                       260      3846
    1000          84     11905            71.43                       134      7463

8 sensors at 100 Hz on  100 kHz: utilisation 67 %
8 sensors at 100 Hz on  400 kHz: utilisation 17 %
8 sensors at 100 Hz on 1000 kHz: utilisation 7 %
most sensors at 100 Hz on 400 kHz: 47
usable addresses: 128 - 16 = 112; part with 2 address pins: 4 identical parts
```

![Figure 1](lesson.cs_images/cell-002-1.png)

A read of 6 bytes is **84** bit times (30 of overhead and 54 for the bytes with their acknowledge), of which 48 are payload: **57 %**; the write of one register is 29 bits. It takes 840 µs at 100 kHz (1 190 reads/s, 7.1 kB/s), 210 µs at 400 kHz (4 762 reads/s, **28.6 kB/s**) and 84 µs at 1 MHz; a stretch of 50 µs makes it 890, 260 and 134 µs, and at 1 MHz it costs 37 % of the reads (7 463 instead of 11 905 per second). Eight sensors read at 100 Hz load the bus at **67 %** at 100 kHz, 17 % at 400 kHz and 7 % at 1 MHz; at 400 kHz and 100 Hz up to **47** sensors fit (before any stretch). There are 112 usable addresses, and a part with two address pins gives 4 of them.

## Check

```ndsharp
Check(nb == 84 && nw == 29 && Abs(100.0*8*N/nb - 57.14) < 0.01, "bits");
Check(Abs(nb/400e3*1e6 - 210) < 1e-9 && Abs(N/(nb/400e3)/1e3 - 28.57) < 0.01 && Abs(1/(nb/1e6 + 50e-6) - 7463) < 1, "times");
Check(Abs(M*r*nb/100e3 - 0.672) < 1e-9 && mmax == 47, "utilisation");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The I²C bus is slow and sociable: every byte costs 9 clock periods and a transaction adds 30 bits of addressing, so 6 bytes of data take 84 bit times and the payload is a little over half; at 400 kHz that is 28.6 kB/s and about 4 800 reads a second. The count of sensors is a count of bit times: 8 sensors at 100 Hz fill two thirds of a 100 kHz bus and a sixth of a 400 kHz one. Clock stretching is a cost of the slave that the master cannot avoid: 50 µs per read is a small loss at 100 kHz and 37 % of the reads at 1 MHz, so a fast clock only helps if the slaves keep up. Identical parts are limited by the address pins (4 here), and beyond that a multiplexer on the bus, a second bus or another protocol is needed.

## Limits

- Only the bit count is modelled: the pull-up and the capacitance (chapter 31.3) fix the maximum clock that works, and 1 MHz needs a stronger pull-up and a shorter bus.
- The 30 bits of overhead are those of a register read with repeated start; a part with a different protocol (a command followed by a read) or a longer address (10 bits) has more.
- Arbitration (two masters) and bus errors (a stuck line, a slave that holds SDA low) need recovery clocks that are not counted.
- The utilisation does not include the time of the processor between transactions, nor the interrupts (chapter 28.3).
- Speeds above 400 kHz (fast-mode plus, high speed) change the timing and the pull-ups; the numbers here are only the bit counts.

## Exercises

1. How many bits and how many microseconds does a read of 2 bytes take at 400 kHz?
2. How many sensors of 2 bytes fit at 200 Hz on a 400 kHz bus?
3. What is the efficiency of reading 32 bytes in one transaction?

### Solutions

1. $30 + 18 = 48$ bits, 120 µs.
2. $400\,000/(200\cdot48) = 41$ sensors.
3. $256/(30 + 288) = 80.5$ %.
