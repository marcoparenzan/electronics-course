# 28.11 SPI and the SD card: clock limit, throughput and the cost of a write

**Question.** SPI has four modes and no limit on the clock but the timing of the wires and of the slave: what is the highest clock for a given slave, cable and sampling edge? How much of a card's raw speed reaches the data when every block of 512 bytes has a token, a CRC and a busy time? What does logging a few kilobytes per second to an SD card cost in current, and how does a larger buffer change it?

**You need:** [chapter 27.4](../../27-digital-in-practice/04-shift-registers-and-serial-buses/lesson.m.md) (shift registers and serial buses) and [chapter 28.5](../05-power-sleep-and-battery-life/lesson.m.md) (power, sleep and battery life). **You get:** the four SPI modes, the maximum clock from the slave and the wire delays, the net write throughput of an SD card in SPI mode, and the average current of a logger for block sizes of 512 B to 64 kB.

## The circuit

A master, a slave and four wires: SCK, MOSI, MISO and chip select. The mode is set by the clock polarity (CPOL, idle level) and the phase (CPHA, which edge samples).

| CPOL | CPHA | Idle SCK | Data sampled on | Mode |
|---|---|---|---|---|
| 0 | 0 | low | rising edge | 0 |
| 0 | 1 | low | falling edge | 1 |
| 1 | 0 | high | falling edge | 2 |
| 1 | 1 | high | rising edge | 3 |

| Symbol | Meaning | Value |
|---|---|---|
| $t_{co}$, $t_{su}$ | slave clock-to-output, master setup | 12 ns, 5 ns |
| wire | length of the MISO path, delay | 10 cm, 6.7 ns/m (each way) |
| SD card | block, token and CRC, busy time per write | 512 B, 3 bytes, 3 ms |
| write current | card writing, idle | 60 mA, 0.2 mA |
| logger | data rate | 6 kB/s |
| $f_{SCK}$ | SPI clock | 20 MHz |

The values are **chosen for the lesson**, typical of a small card in SPI mode; real cards vary widely in busy time.

## Equations

**Clock limit.** The data of the slave comes out $t_{co}$ after the launching edge, travels the wire (out and back, since the clock goes to the slave first) and must be stable $t_{su}$ before the sampling edge, half a period later:

$$\frac{1}{2f_{max}} = t_{co} + 2t_{wire} + t_{su} \tag{1}$$

**Block write.** A block takes $(512 + 3)\cdot8$ clock periods on the wire plus the busy time $t_{busy}$ of the card:

$$t_{blk} = \frac{(512 + 3)\,8}{f_{SCK}} + t_{busy},\qquad \text{rate} = 512/t_{blk} \tag{2}$$

**Logger.** For a data rate $d$ and a buffer of $B$ bytes, writes happen $d/B$ times a second and the average current is

$$I_{avg} = \frac{d}{B}\,t_{blk}(B)\,I_{wr} + \left(1 - \frac{d}{B}t_{blk}\right)I_{idle}$$

where a write of $B/512$ blocks costs $(B/512)\,t_{wire} + t_{busy}$ (the busy time once per write, not per block, when the writes are multi-block).

## Compute

```ndsharp
double tco = 12e-9, tsu = 5e-9, tw = 0.1*6.7e-9;
double fmax = 1/(2*(tco + 2*tw + tsu));
Console.WriteLine($"maximum SPI clock for this slave and wire: {fmax/1e6:0.0} MHz");
Console.WriteLine($"at 40 MHz: half period {0.5/40e6*1e9:0.0} ns against {(tco + 2*tw + tsu)*1e9:0.0} ns needed");
foreach (var tw2 in new[] { 0.1, 0.5, 1.0 })
    Console.WriteLine($"wire of {tw2*100:0} cm: {1/(2*(tco + 2*tw2*6.7e-9 + tsu))/1e6:0.0} MHz");
double fs = 20e6, busy = 3e-3;
double twire = (512 + 3)*8/fs, tblk = twire + busy;
Console.WriteLine($"raw rate {fs/8/1e6:0.00} MB/s; block on the wire {twire*1e6:0} us, with busy {tblk*1e3:0.00} ms: {512/tblk/1e3:0} kB/s net ({100*512/tblk/(fs/8):0} % of raw)");
foreach (var nb in new[] { 1, 8, 32 })
{
    var tm = nb*twire + busy;
    Console.WriteLine($"{nb,2} blocks per write: {tm*1e3:0.00} ms, {nb*512/tm/1e3:0} kB/s");
}
double d = 6e3, iwr = 60e-3, iid = 0.2e-3;
Console.WriteLine();
Console.WriteLine("buffer (B)   writes/s   duty (%)   average current (mA)");
foreach (var b in new[] { 512.0, 4096, 16384, 65536 })
{
    var tw_ = b/512*twire + busy; var nws = d/b; var duty = nws*tw_;
    Console.WriteLine($"{b,10:0}   {nws,8:0.00}   {100*duty,8:0.00}   {(duty*iwr + (1 - duty)*iid)*1e3,20:0.000}");
}
var bv = Enumerable.Range(9, 8).Select(k => Math.Pow(2, k)).ToArray();
NewFigure();
Loglog(bv, bv.Map(b => { var duty = d/b*(b/512*twire + busy); return (duty*iwr + (1 - duty)*iid)*1e3; }), "#2a78d6", 2, label: "average current");
XLabel("write buffer (bytes)"); YLabel("average current (mA)");
Title("Logger at 6 kB/s: a larger buffer cuts the average current");
ShowFigure();
```

```text
maximum SPI clock for this slave and wire: 27.3 MHz
at 40 MHz: half period 12.5 ns against 18.3 ns needed
wire of 10 cm: 27.3 MHz
wire of 50 cm: 21.1 MHz
wire of 100 cm: 16.4 MHz
raw rate 2.50 MB/s; block on the wire 206 us, with busy 3.21 ms: 160 kB/s net (6 % of raw)
 1 blocks per write: 3.21 ms, 160 kB/s
 8 blocks per write: 4.65 ms, 881 kB/s
32 blocks per write: 9.59 ms, 1708 kB/s

buffer (B)   writes/s   duty (%)   average current (mA)
       512      11.72       3.76                  2.447
      4096       1.46       0.68                  0.607
     16384       0.37       0.35                  0.410
     65536       0.09       0.27                  0.361
```

![Figure 1](lesson.cs_images/cell-002-1.png)

With a slave that needs 12 ns to answer, 5 ns of setup and a wire of 10 cm the highest clock is **27.3 MHz**: at 40 MHz the half period of 12.5 ns is shorter than the 18.3 ns needed. A wire of 50 cm lowers the limit to 21.1 MHz and one of 1 m to 16.4 MHz. A card at 20 MHz moves 2.50 MB/s on the wire, but a single block of 512 bytes takes 206 µs on the wire and **3 ms** of busy time: **160 kB/s** net, 6 % of the raw rate; 8 blocks in one write give 881 kB/s and 32 blocks 1 708 kB/s. A logger at 6 kB/s writing every block (512 B) keeps the card in write 3.76 % of the time and draws **2.45 mA** on average; with a buffer of 4 kB the average is 0.61 mA, with 16 kB 0.41 mA and with 64 kB 0.36 mA.

## Check

```ndsharp
Check(Abs(fmax/1e6 - 27.3) < 0.05 && 0.5/40e6 < tco + 2*tw + tsu, "clock limit");
Check(Abs(twire*1e6 - 206.0) < 0.5 && Abs(512/tblk/1e3 - 160) < 1 && Abs(100*512/tblk/(fs/8) - 6.4) < 0.1, "block write");
Check(Abs((d/512*(twire + busy)*iwr + (1 - d/512*(twire + busy))*iid)*1e3 - 2.447) < 0.005, "logger 512 B");
Check(Abs((d/65536*(128*twire + busy)*iwr + (1 - d/65536*(128*twire + busy))*iid)*1e3 - 0.361) < 0.005, "logger 64 kB");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

The SPI clock is limited not by the protocol but by the slave's output delay, the round trip on the wire and the setup of the master (equation 1): 27 MHz here, and less with a longer cable or a slow slave; some parts delay the sampling edge to recover a margin. An SD card is slow for small writes whatever the clock: the 3 ms of busy time per write dominates (6 % of the raw rate for one block), so the throughput is bought with *larger writes*, which also cut the current of a logger by a factor of 7 (2.45 to 0.36 mA) because the card, which draws 60 mA while it writes, is on for a smaller part of the time. A buffer costs RAM and risks losing the last seconds on a power failure, which is the trade of a logger.

## Limits

- The busy time of a card varies with the card, the write pattern and the wear (from 1 ms to hundreds of ms for an occasional garbage collection); 3 ms is a typical value, not a guarantee.
- The file system adds writes (the table of the allocation of files, the directory entry) that this model does not count; a log with a flush at every record is slower and wears the card.
- Only mode 0/3 timing with the slave output on the falling edge is modelled; the mode depends on the slave, and the master may also delay the sample.
- The current of the card depends on the card and the write phase; the 60 mA is a peak, the real profile has bursts.
- Hot plug, the card detect and the supply of the card (3.3 V, peaks of 100 mA) are not discussed (chapter 28.9).

## Exercises

1. What is the maximum clock if the slave answers in 25 ns?
2. How long does a write of 16 blocks take at 20 MHz with 3 ms of busy?
3. What is the average current with a buffer of 8 kB (6 kB/s, the values of the lesson)?

### Solutions

1. $1/(2(25 + 1.34 + 5)\,\mathrm{ns}) = 16.0$ MHz.
2. $16\cdot206\,\mu\mathrm{s} + 3\,\mathrm{ms} = 6.3$ ms.
3. Duty $= (6000/8192)(16\cdot206\,\mu\mathrm{s} + 3\,\mathrm{ms}) = 0.73\cdot6.3\,\mathrm{ms} = 0.46$ %, so $I \approx 0.0046\cdot60 + 0.2 = 0.47$ mA.
