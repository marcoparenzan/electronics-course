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

```matlab
function s = bits_str(x, n)
  x = mod(x, 2^n);
  s = '';
  for k = n-1:-1:0
    s = [s sprintf('%d', mod(floor(x/2^k), 2))];
  end
end
function v = signed_val(x, n)
  x = mod(x, 2^n);
  if x >= 2^(n-1), v = x - 2^n; else, v = x; end
end
disp('value   8 bits       hex   as unsigned   back as signed')
for x = [5 -5 127 -128 100 251]
  u = mod(x, 256);
  printf('%-6d  %s   %02X    %-11d   %d\n', x, bits_str(x, 8), u, u, signed_val(x, 8))
end
disp(' ')
disp('bits   unsigned range         signed range')
for n = [4 8 12 16]
  printf('%-5d  0 .. %-15d  %d .. %d\n', n, 2^n - 1, -2^(n-1), 2^(n-1) - 1)
end
disp(' ')
a = 100;  b = 100;
s = mod(a + b, 256);
printf('100 + 100 = 200 = %s in 8 bits, read as signed: %d (overflow)\n', bits_str(s, 8), signed_val(s, 8))
a = 100;  b = -5;
s = mod(a + b, 256);
printf('100 + (-5) = %s in 8 bits, read as signed: %d (no overflow)\n', bits_str(s, 8), signed_val(s, 8))
inv = 255 - 5;
printf('negation of 5: invert %s, add one: %s = %d\n', bits_str(inv, 8), bits_str(inv + 1, 8), signed_val(inv + 1, 8))
printf('sign extension of -5: 8 bits %s -> 16 bits %s = 0x%04X = %d\n', bits_str(-5, 8), bits_str(-5, 16), mod(-5, 65536), signed_val(-5, 16))
printf('12-bit ADC: code 2048 = %s is mid-scale; as signed it reads %d\n', bits_str(2048, 12), signed_val(2048, 12))
x = -128:127;
figure
plot(x, mod(x, 256), 'Color', [0.165 0.471 0.839], 'LineWidth', 2)
hold on
plot(x, x, 'Color', [0.55 0.55 0.55])
xlabel('signed value'), ylabel('the same bits read as unsigned')
title('Two''s complement: negative numbers sit at the top of the unsigned range')
```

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

![Figure 1](lesson.m_images/cell-002-1.png)

The pattern 11111011 is **FB** in hexadecimal; read as unsigned it is 251, read as two's complement it is **−5**: the bits do not know, the program does. An 8-bit word spans 0 to 255 unsigned and −128 to 127 signed; 12 bits give 0 to 4 095 or −2 048 to 2 047. The sum 100 + 100 = 200 does not fit in the signed range and the bits 11001000 are read as **−56** (overflow), while 100 + (−5) gives 01011111 = 95 with no problem. The negation of 5 is "invert 11111010, add one" = 11111011; widening −5 to 16 bits copies the top bit: 0xFFFB. The mid-scale code 2048 of a 12-bit converter reads −2 048 if the converter's output is wrongly taken as two's complement: that coding is *offset binary*.

## Check

```matlab
assert(strcmp(bits_str(-5, 8), '11111011') && mod(-5, 256) == 251, 'minus five')
assert(signed_val(200, 8) == -56 && signed_val(95, 8) == 95, 'overflow')
assert(strcmp(bits_str(inv + 1, 8), bits_str(-5, 8)), 'invert and add one')
assert(mod(-5, 65536) == 65531 && signed_val(65531, 16) == -5, 'sign extension')
assert(signed_val(2048, 12) == -2048 && 2^12 == 4096, 'twelve bits')
disp('all checks passed')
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
