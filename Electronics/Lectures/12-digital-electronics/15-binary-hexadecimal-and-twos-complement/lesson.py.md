# 12.15 Counting in binary, hexadecimal and two's complement

**Question.** A converter returns 0x0FA3, a register holds 0xFB, a sensor says "−5 as 8 bits": how do you read a number in binary and hexadecimal, how does the same pattern of bits stand for 251 or for −5, and why does 100 + 100 become −56 in an 8-bit register?

**You need:** [lesson 12.1](../01-boolean-algebra-and-gates/lesson.m.md) (bits and gates). **You get:** the conversion of a number to bits and to hexadecimal by hand and by program, the range of an $n$-bit register as unsigned and as two's complement, the rule *invert and add one*, the overflow of 100 + 100 in 8 bits, and the sign extension of −5 from 8 to 16 bits.

## The circuit

A register of $n$ flip-flops (chapter 12.4) holds $n$ bits; what the bits *mean* is decided by the reader. The words below are the examples.

| Word | Bits | Why it is here |
|---|---|---|
| 5 and −5 | 8 bits | a signed value |
| 127 and −128 | 8 bits | the two ends of the range |
| 100 + 100 | 8 bits | overflow |
| −5 | 8 → 16 bits | sign extension |
| ADC code | 12 bits | the mid-scale |

The values are **chosen for the lesson**.

## Equations

A word of $n$ bits $b_{n-1}\dots b_0$ is, as an *unsigned* number,

$$N = \sum_{k=0}^{n-1} b_k\,2^k \tag{1}$$

with the range $0 \dots 2^n - 1$. A group of four bits is one hexadecimal digit (0–9, A–F), so a byte is two digits.

In **two's complement** the top bit has the weight $-2^{n-1}$:

$$N = -b_{n-1}2^{n-1} + \sum_{k=0}^{n-2} b_k\,2^k, \qquad -2^{n-1}\le N\le 2^{n-1}-1 \tag{2}$$

and the negative of a number is *invert all the bits and add one*, which is the same as $2^n - N$. With this coding the same adder works for signed and unsigned numbers; the sum overflows when the true result is outside the range.

**Sign extension:** to widen a signed word, copy the top bit into the new bits.

## Compute

```python
import numpy as np
import matplotlib.pyplot as plt

def bits_str(x, n):
    x = x % 2**n
    return ''.join(str((x >> k) & 1) for k in range(n - 1, -1, -1))

def signed_val(x, n):
    x = x % 2**n
    return x - 2**n if x >= 2**(n - 1) else x

print('value   8 bits       hex   as unsigned   back as signed')
for x in (5, -5, 127, -128, 100, 251):
    u = x % 256
    print(f'{x:<6d}  {bits_str(x, 8)}   {u:02X}    {u:<11d}   {signed_val(x, 8)}')
print()
print('bits   unsigned range         signed range')
for n in (4, 8, 12, 16):
    print(f'{n:<5d}  0 .. {2**n - 1:<15d}  {-2**(n - 1)} .. {2**(n - 1) - 1}')
print()
s = (100 + 100) % 256
print(f'100 + 100 = 200 = {bits_str(s, 8)} in 8 bits, read as signed: {signed_val(s, 8)} (overflow)')
s = (100 - 5) % 256
print(f'100 + (-5) = {bits_str(s, 8)} in 8 bits, read as signed: {signed_val(s, 8)} (no overflow)')
inv = 255 - 5
print(f'negation of 5: invert {bits_str(inv, 8)}, add one: {bits_str(inv + 1, 8)} = {signed_val(inv + 1, 8)}')
print(f'sign extension of -5: 8 bits {bits_str(-5, 8)} -> 16 bits {bits_str(-5, 16)} = 0x{(-5) % 65536:04X} = {signed_val(-5, 16)}')
print(f'12-bit ADC: code 2048 = {bits_str(2048, 12)} is mid-scale; as signed it reads {signed_val(2048, 12)}')
x = np.arange(-128, 128)
plt.figure()
plt.plot(x, x % 256, color=(0.165, 0.471, 0.839), lw=2)
plt.plot(x, x, color=(0.55, 0.55, 0.55))
plt.xlabel('signed value'); plt.ylabel('the same bits read as unsigned')
plt.title("Two's complement: negative numbers sit at the top of the unsigned range")
plt.show()
```

![Figure 1](lesson.py_images/cell-002-1.png)

```text
value   8 bits       hex   as unsigned   back as signed
5       00000101   05    5             5
-5      11111011   FB    251           -5
127     01111111   7F    127           127
-128    10000000   80    128           -128
100     01100100   64    100           100
251     11111011   FB    251           -5

bits   unsigned range         signed range
4      0 .. 15               -8 .. 7
8      0 .. 255              -128 .. 127
12     0 .. 4095             -2048 .. 2047
16     0 .. 65535            -32768 .. 32767

100 + 100 = 200 = 11001000 in 8 bits, read as signed: -56 (overflow)
100 + (-5) = 01011111 in 8 bits, read as signed: 95 (no overflow)
negation of 5: invert 11111010, add one: 11111011 = -5
sign extension of -5: 8 bits 11111011 -> 16 bits 1111111111111011 = 0xFFFB = -5
12-bit ADC: code 2048 = 100000000000 is mid-scale; as signed it reads -2048
```

The pattern 11111011 is **FB** in hexadecimal; read as unsigned it is 251, read as two's complement it is **−5**: the bits do not know, the program does. An 8-bit word spans 0 to 255 unsigned and −128 to 127 signed; 12 bits give 0 to 4 095 or −2 048 to 2 047. The sum 100 + 100 = 200 does not fit in the signed range and the bits 11001000 are read as **−56** (overflow), while 100 + (−5) gives 01011111 = 95 with no problem. The negation of 5 is "invert 11111010, add one" = 11111011; widening −5 to 16 bits copies the top bit: 0xFFFB. The mid-scale code 2048 of a 12-bit converter reads −2 048 if the converter's output is wrongly taken as two's complement: that coding is *offset binary*.

## Check

```python
assert bits_str(-5, 8) == '11111011' and (-5) % 256 == 251, 'minus five'
assert signed_val(200, 8) == -56 and signed_val(95, 8) == 95, 'overflow'
assert bits_str(inv + 1, 8) == bits_str(-5, 8), 'invert and add one'
assert (-5) % 65536 == 65531 and signed_val(65531, 16) == -5, 'sign extension'
assert signed_val(2048, 12) == -2048 and 2**12 == 4096, 'twelve bits'
print('all checks passed')
```

```text
all checks passed
```

### Answer

A word is a row of switches and a *convention* that says what the row means. Unsigned binary gives $0\dots2^n-1$. Two's complement gives the top bit a negative weight, so the range is nearly symmetric ($-2^{n-1}\dots2^{n-1}-1$, one more negative number than positive) and the **same adder** adds signed and unsigned numbers: this is why every processor and every converter library uses it. Overflow is the answer outside the range, and it is detected by looking at the signs: two positive operands with a negative result (100 + 100) or two negative with a positive. Hexadecimal is a shorthand: four bits per digit, so a 16-bit address is four digits. When you read a converter, check whether its code is straight binary, offset binary or two's complement before converting it to volts (chapter 12.7).

## Limits

- Other codings exist: sign-and-magnitude (a sign bit and a magnitude, two zeros), one's complement, offset (excess) binary, Gray code and BCD, each with its use.
- The word is shown with a fixed number of bits; in a language with arbitrary-length integers (Python) the overflow does not happen unless you mask the result.
- The fixed-point numbers of chapter 28.6 give a *scale* to the same bits (the point is imagined); the floating-point formats use a sign, an exponent and a mantissa.
- Byte order (little or big endian) decides which byte of a 16-bit word comes first on a bus; it is not treated here.
- The overflow flag and the carry flag of a processor are different things (the carry says an *unsigned* result did not fit).

## Exercises

1. Write −1 and −128 as 8-bit two's complement and in hexadecimal.
2. What does 0x9C mean as unsigned and as signed 8-bit?
3. How many volts is the code 0x0FA3 of a 12-bit converter with a 3.3 V reference (straight binary)?

### Solutions

1. −1 = 11111111 = 0xFF; −128 = 10000000 = 0x80.
2. Unsigned $9\cdot16 + 12 = 156$; signed $156 - 256 = -100$.
3. $0\mathrm{x}0\mathrm{FA3} = 4003$, so $4003/4096\cdot3.3 = 3.225$ V.
