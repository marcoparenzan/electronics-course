# 28.7 Inside a microcontroller: clock cycles, memory and peripherals

**Question.** A microcontroller is a processor, a memory and a set of peripherals on one chip. How long does an instruction take, and how many times a second can a program toggle a pin? How much memory do the code, the tables and the stack take, and what does a peripheral do that the processor would do too slowly (a timer, a serial port, a converter)? How do a small 8-bit part at 16 MHz and a modern 32-bit part at 240 MHz (the class of the ESP32-S3) compare?

**You need:** [chapter 28.3](../03-interrupts-latency-and-jitter/lesson.m.md) (interrupts) and [chapter 12.5](../../12-digital-electronics/05-counters-and-state-machines/lesson.m.md) (counters and state machines). **You get:** the time of an instruction and of a loop, the highest frequency of a pin toggled by software and by a peripheral, the memory used by a program with tables, and the load that a serial stream puts on the processor with and without a peripheral.

## The circuit

There is no circuit: two processors are described by their clock and by the cycles of a few typical operations.

| | 8-bit part | 32-bit part |
|---|---|---|
| clock | 16 MHz | 240 MHz |
| set or clear a pin | 2 cycles | 4 cycles |
| jump | 2 cycles | 2 cycles |
| 16-bit add | 2 cycles | 1 cycle |
| 32-bit multiply | 100 cycles (library) | 2 cycles |
| SRAM, flash | 2 KB, 32 KB | 512 KB, 8 MB |
| serial stream | 115 200 baud, 8N1 | the same |

The cycle counts and sizes are **chosen for the lesson**, typical of the two classes; the manual of the real part gives the real ones.

## Equations

**Time.** An operation of $c$ cycles takes $c/f_{clk}$; a loop that sets a pin, clears it and jumps takes $c_{loop} = c_{set} + c_{clr} + c_{jmp}$ cycles and the pin toggles at

$$f_{pin} = \frac{f_{clk}}{c_{loop}} \tag{1}$$

**Memory.** A table of $n$ entries of $w$ bytes uses $nw$ bytes of flash (if it is constant) or of SRAM (if it is copied); the stack takes a few bytes for each call and for each nested interrupt.

**Serial port.** A byte of 10 bits (start, 8 data, stop) lasts $10/b$ at the baud rate $b$. If the processor serves every bit in $c_{bit}$ cycles the load is $c_{bit}\,b/f_{clk}$; with a peripheral that interrupts once per byte, with $c_B$ cycles of service, the load is $c_B(b/10)/f_{clk}$.

## Compute

```ndsharp
double f8 = 16e6, f32 = 240e6;
int loop8 = 2 + 2 + 2, loop32 = 4 + 4 + 2;
Console.WriteLine($"instruction time: 1 cycle = {1e9/f8:0.00} ns (8-bit) and {1e9/f32:0.00} ns (32-bit)");
Console.WriteLine($"pin toggled by a loop: {f8/loop8/1e6:0.00} MHz (8-bit, {loop8} cycles), {f32/loop32/1e6:0.0} MHz (32-bit, {loop32} cycles)");
Console.WriteLine($"a 32-bit multiply: {100/f8*1e6:0.00} us on the 8-bit part, {2/f32*1e9:0.0} ns on the 32-bit part ({(100/f8)/(2/f32):0} times)");
Console.WriteLine($"a timer toggling the pin on each period: up to {f8/2/1e6:0.0} MHz on the 8-bit part (half the clock)");
int n = 256, w = 2;
Console.WriteLine($"a table of {n} entries of {w} bytes: {n*w} bytes = {100.0*n*w/2048:0} % of the SRAM of the 8-bit part, {100.0*n*w/(512*1024):0.00} % of the 32-bit");
Console.WriteLine($"same table in flash: {100.0*n*w/(32*1024):0.0} % of 32 KB");
double b = 115200, tb = 10/b;
Console.WriteLine($"one byte at {b:0} baud: {tb*1e6:0.0} us; {b/10:0} bytes/s");
double cb = 150;
Console.WriteLine($"load with an interrupt per byte ({cb:0} cycles): {100*cb*(b/10)/f8:0.00} % (8-bit), {100*cb*(b/10)/f32:0.00} % (32-bit)");
double cbit = 40;
Console.WriteLine($"serving each bit in software ({cbit:0} cycles): {100*cbit*b/f8:0.0} % (8-bit), {100*cbit*b/f32:0.0} % (32-bit)");
var bv = new[] { 9600.0, 115200, 921600, 3e6 };
NewFigure();
Loglog(bv, bv.Map(x => 100*cb*(x/10)/f8), "#2a78d6", 2, label: "interrupt per byte");
Loglog(bv, bv.Map(x => 100*cbit*x/f8), "#eb6834", 2, label: "software per bit");
Loglog(bv, bv.Map(x => 100.0), "#8c8c8c", 1, label: "100 %");
XLabel("baud rate"); YLabel("processor load (%), 8-bit part");
Title("Serial port: interrupt per byte against software per bit");
ShowFigure();
```

```text
instruction time: 1 cycle = 62.50 ns (8-bit) and 4.17 ns (32-bit)
pin toggled by a loop: 2.67 MHz (8-bit, 6 cycles), 24.0 MHz (32-bit, 10 cycles)
a 32-bit multiply: 6.25 us on the 8-bit part, 8.3 ns on the 32-bit part (750 times)
a timer toggling the pin on each period: up to 8.0 MHz on the 8-bit part (half the clock)
a table of 256 entries of 2 bytes: 512 bytes = 25 % of the SRAM of the 8-bit part, 0.10 % of the 32-bit
same table in flash: 1.6 % of 32 KB
one byte at 115200 baud: 86.8 us; 11520 bytes/s
load with an interrupt per byte (150 cycles): 10.80 % (8-bit), 0.72 % (32-bit)
serving each bit in software (40 cycles): 28.8 % (8-bit), 1.9 % (32-bit)
```

![Figure 1](lesson.cs_images/cell-002-1.png)

One cycle lasts 62.50 ns at 16 MHz and 4.17 ns at 240 MHz. A loop that sets, clears and jumps toggles a pin at **2.67 MHz** (6 cycles) on the 8-bit part and at **24.0 MHz** (10 cycles) on the 32-bit one; a timer that toggles the pin by itself reaches 8.0 MHz at 16 MHz. A 32-bit multiply takes 6.25 µs on the 8-bit part and 8.3 ns on the 32-bit part (750 times less). A table of 256 entries of 2 bytes is 512 bytes: **25 %** of the SRAM of the small part and 0.10 % of the other. A byte at 115 200 baud lasts **86.8 µs**; served by an interrupt of 150 cycles it takes 10.80 % of the 8-bit part and 0.72 % of the 32-bit one, and served bit by bit in software (40 cycles per bit) 28.8 % and 1.9 %.

## Check

```ndsharp
Check(Abs(f8/loop8 - 2.6667e6) < 100 && Abs(f32/loop32 - 24e6) < 1 && Abs((100/f8)/(2/f32) - 750) < 1e-9, "time and pin");
Check(n*w == 512 && Abs(100.0*n*w/2048 - 25) < 1e-12 && Abs(tb*1e6 - 86.8) < 0.05, "memory and byte time");
Check(Abs(100*cb*(b/10)/f8 - 10.8) < 0.01 && Abs(100*cb*(b/10)/f32 - 0.72) < 0.005 && Abs(100*cbit*b/f8 - 28.8) < 0.01, "load");
Check(bv.All(x => 100*cb*(x/10)/f8 < 100*cbit*x/f8), "interrupt per byte is lighter than software per bit");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

A microcontroller is slow compared to the signals it handles when the work is done instruction by instruction: a pin toggled by a loop reaches 2.7 MHz at 16 MHz of clock, and a serial port served bit by bit at 115 200 baud takes a third of the small processor. The peripherals exist for this reason: a timer toggles the pin at half the clock with no instruction at all, and a serial port interrupts once per byte (a tenth of the load) or, with DMA, once per block. A 32-bit part at 240 MHz is not just faster in the clock: it has single-cycle operations (a multiply is 750 times shorter) and a memory that makes the tables a negligible part, but the physical limits of the pins (chapter 28.4) and of the supply (chapter 28.5) are the same.

## Limits

- The cycle counts are invented and ignore wait states of the flash, caches and the operating system of a real 32-bit part, which make the time of an instruction variable.
- The pin frequency of a software loop depends on the compiler and on the interrupts that interrupt it (chapter 28.3).
- The memory sizes are of the order of two classes of part; real parts have also a cache, an external memory and areas that the system uses.
- The load of a serial port ignores the buffer and the framing errors; with a FIFO the interrupt can serve many bytes at a time.
- A dual-core part can give one core to the radio and one to the application, which is not a load of the formulas here.

## Exercises

1. How many cycles does a delay loop of 1 ms need at 16 MHz, and how many at 240 MHz?
2. What is the load of the 8-bit part with an interrupt per byte at 921 600 baud?
3. How many 16-bit samples fit in the SRAM of the 8-bit part if half is for the stack and variables?

### Solutions

1. $16\,000$ cycles and $240\,000$ cycles.
2. $150\cdot92\,160/16\cdot10^6 = 86$ % (the byte-by-byte service is nearly at the limit; a FIFO or DMA is needed).
3. $1\,024$ bytes = 512 samples.
