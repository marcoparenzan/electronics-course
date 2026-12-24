# 26.7 Reading the value of a part: colour bands and printed codes

**Question.** A resistor shows yellow, violet, red, gold; a tiny SMD resistor says "472", another "4701", a ceramic capacitor "104" and another "225". What are their values and tolerances, and how do you write a value back as bands or as a code without a table at hand?

**You need:** [lesson 1.9](../../01-circuits-constant-in-time/09-units-prefixes-and-orders-of-magnitude/lesson.m.md) (prefixes) and [lesson 22.11](../../22-components-and-wiring/11-preferred-values-and-the-e-series/lesson.m.md) (preferred values). **You get:** a decoder and an encoder for 4-band and 5-band colour codes, the decoding of 3-digit and 4-digit SMD codes and of the capacitor code in picofarads, and a check that each value read is a preferred value.

## The circuit

No circuit: a handful of parts on the bench, read with a magnifier.

| Part | Marking |
|---|---|
| through-hole resistor | yellow violet red gold |
| through-hole resistor | brown black black orange brown (5 bands) |
| through-hole resistor | red red orange gold |
| SMD resistors | 472, 4701, 1R0, 101 |
| ceramic capacitors | 104, 225, 471 |

The markings are **chosen for the lesson**.

## Equations

**Colour digits:** black 0, brown 1, red 2, orange 3, yellow 4, green 5, blue 6, violet 7, grey 8, white 9; as a multiplier gold is $10^{-1}$ and silver $10^{-2}$. Tolerance band: brown 1 %, red 2 %, gold 5 %, silver 10 %.

A 4-band code is two digits and a multiplier, a 5-band code three digits and a multiplier:

$$R = (10\,d_1 + d_2)\cdot10^{m} \quad\text{or}\quad R = (100\,d_1 + 10\,d_2 + d_3)\cdot10^{m} \tag{1}$$

**SMD codes** use the same rule with numbers: "472" is $47\cdot10^2$, "4701" is $470\cdot10^1$; an R marks the decimal point ("1R0" = 1.0 Ω).

**Capacitor code:** the same three digits give the value in **picofarads**: "104" = $10\cdot10^4$ pF = 100 nF.

## Compute

```ndsharp
var names = new[] { "black", "brown", "red", "orange", "yellow", "green", "blue", "violet", "grey", "white" };
double ColourValue(string[] bands)
{
    int nd = bands.Length == 4 ? 2 : 3;
    double v = 0;
    for (int i = 0; i < nd; i++) v = 10*v + Array.IndexOf(names, bands[i]);
    var m = bands[nd];
    int e = m == "gold" ? -1 : m == "silver" ? -2 : Array.IndexOf(names, m);
    return v*Math.Pow(10, e);
}
double SmdValue(string code)
{
    if (code.Contains('R')) return double.Parse(code.Replace('R', '.'), System.Globalization.CultureInfo.InvariantCulture);
    return double.Parse(code[..^1])*Math.Pow(10, code[^1] - '0');
}
string ColourBands(double v)
{
    int e = (int)Math.Floor(Math.Log10(v)) - 1;
    int dd = (int)Math.Round(v/Math.Pow(10, e));
    return $"{names[dd/10]} {names[dd % 10]} {names[e]}";
}
var r1 = ColourValue(new[] { "yellow", "violet", "red", "gold" });
var r2 = ColourValue(new[] { "brown", "black", "black", "orange", "brown" });
var r3 = ColourValue(new[] { "red", "red", "orange", "gold" });
Console.WriteLine($"yellow violet red gold        = {r1:0.##} ohm (5 %: {r1*0.95:0.##} to {r1*1.05:0.##})");
Console.WriteLine($"brown black black orange brown = {r2:0.##} ohm (1 %)");
Console.WriteLine($"red red orange gold           = {r3:0.##} ohm");
Console.WriteLine();
foreach (var c in new[] { "472", "4701", "1R0", "101" })
    Console.WriteLine($"SMD {c,-5} = {SmdValue(c):0.##} ohm");
Console.WriteLine();
foreach (var c in new[] { "104", "225", "471" })
{
    var pf = SmdValue(c);
    Console.WriteLine($"capacitor {c} = {pf:0.##} pF = {pf/1e3:0.###} nF = {pf/1e6:0.######} uF");
}
Console.WriteLine();
foreach (var v in new[] { 330, 1000, 4700, 56000, 2.2e6 })
    Console.WriteLine($"{v,-8:0.##} ohm -> {ColourBands(v)}");
var e12 = new[] { 1.0, 1.2, 1.5, 1.8, 2.2, 2.7, 3.3, 3.9, 4.7, 5.6, 6.8, 8.2 };
foreach (var v in new[] { r1, r3, SmdValue("472") })
{
    var m = v/Math.Pow(10, Math.Floor(Math.Log10(v)));
    Console.WriteLine($"{v:0.##} is in E12: {(e12.Any(x => Math.Abs(x - m) < 1e-9) ? 1 : 0)}");
}
var dg = Arange(0.0, 10.0, 1.0);
NewFigure();
Semilogy(dg, dg.Map(x => Math.Pow(10, x)), "#2a78d6", 2, label: "multiplier");
XLabel("colour digit of the multiplier band"); YLabel("multiplier");
Title("The third band (fourth in 5-band codes) is a power of ten");
ShowFigure();
```

```text
yellow violet red gold        = 4700 ohm (5 %: 4465 to 4935)
brown black black orange brown = 100000 ohm (1 %)
red red orange gold           = 22000 ohm

SMD 472   = 4700 ohm
SMD 4701  = 4700 ohm
SMD 1R0   = 1 ohm
SMD 101   = 100 ohm

capacitor 104 = 100000 pF = 100 nF = 0.1 uF
capacitor 225 = 2200000 pF = 2200 nF = 2.2 uF
capacitor 471 = 470 pF = 0.47 nF = 0.00047 uF

330      ohm -> orange orange brown
1000     ohm -> brown black red
4700     ohm -> yellow violet red
56000    ohm -> green blue orange
2200000  ohm -> red red green
4700 is in E12: 1
22000 is in E12: 1
4700 is in E12: 1
```

![Figure 1](lesson.cs_images/cell-002-1.png)

Yellow, violet, red, gold is $47\cdot10^2$ = **4 700 Ω** within 5 % (4 465 to 4 935 Ω); brown, black, black, orange, brown is $100\cdot10^3$ = 100 kΩ within 1 %; red, red, orange, gold is 22 kΩ. The SMD codes 472 and 4701 are both 4.7 kΩ (three digits for 5 % parts, four for 1 %), 1R0 is 1 Ω and 101 is 100 Ω — not 101 Ω. The capacitor 104 is 100 000 pF = **100 nF**, 225 is 2.2 µF and 471 is 470 pF. Backwards, 330 Ω is orange-orange-brown, 4.7 kΩ yellow-violet-red and 2.2 MΩ red-red-green; all the values read belong to E12.

## Check

```ndsharp
Check(r1 == 4700 && r2 == 100000 && r3 == 22000, "colour bands");
Check(SmdValue("472") == 4700 && SmdValue("4701") == 4700 && SmdValue("1R0") == 1 && SmdValue("101") == 100, "SMD codes");
Check(SmdValue("104") == 1e5 && Abs(SmdValue("225") - 2.2e6) < 1e-6, "capacitor codes");
Check(ColourBands(4700) == "yellow violet red" && ColourBands(330) == "orange orange brown", "encoder");
Console.WriteLine("all checks passed");
```

```text
all checks passed
```

### Answer

Every marking system is the same idea: significant digits followed by a power of ten. The colour code writes the digits as colours (black 0 to white 9, in the order of the rainbow between brown and violet) and then a multiplier band and a tolerance band; the printed codes write the same digits as numbers, the last digit being the exponent; capacitors use picofarads as the unit, so 104 is 100 nF, the commonest decoupling capacitor. Two habits avoid mistakes: read the bands from the end *away* from the tolerance band (gold or silver is always at the right), and check that the result is a preferred value — a resistor that reads as 4 300 Ω on a board full of E12 parts was probably read backwards or in bad light. When in doubt, measure it out of circuit (lesson 26.2).

## Limits

- Colours are hard to tell apart under yellow light or on a heated part (red, orange and brown; blue and violet), and some manufacturers use bodies of colours that confuse the bands.
- Six-band resistors add a temperature coefficient band; zero-ohm links have a single black band.
- 1 % SMD resistors in the smallest packages use the EIA-96 code (two digits for one of the 96 values and a letter for the multiplier), which needs a table.
- Capacitors carry also a voltage and a dielectric code (X7R, C0G), and electrolytics print the value in clear; the tolerance letters (J 5 %, K 10 %, M 20 %) follow the value.
- The decoder assumes valid input; a real program would check the colour names and the code lengths.

## Exercises

1. Which bands does 68 kΩ have (4 bands)?
2. What is the value of the SMD code 333, and of a capacitor 333?
3. A 5-band resistor reads red, violet, black, black, brown: what is it?

### Solutions

1. Blue, grey, orange (and the tolerance band).
2. 33 kΩ; 33 nF.
3. $270\cdot10^0 = 270\ \Omega$, 1 %.
