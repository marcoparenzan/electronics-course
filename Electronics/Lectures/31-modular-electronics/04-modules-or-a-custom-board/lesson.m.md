# 31.4 Modules or a custom board: break-even volume and reliability

**Question.** A prototype made of ready modules costs little to start and more per unit; a custom board costs a design effort and then little per unit. At what volume do they cost the same? How do the failure rates of the parts and of the connectors between the modules enter the cost, through the failures of a fleet of units in five years?

**You need:** [chapter 31.3](../03-stacking-modules-the-shared-bus-and-the-supply/lesson.m.md) (stacking modules) and [chapter 26.6](../../26-hands-on/06-printed-circuit-boards/lesson.m.md) (printed circuit boards). **You get:** the unit cost and the one-time cost of the two approaches, the volume at which they break even, the failure rate in FIT and the probability of failure in five years, and the break-even once the cost of the failures is added.

## The circuit

There is no circuit: two ways of building the same device (a sensor node) are compared in cost and in reliability.

| Item | Modules | Custom board |
|---|---|---|
| parts (per unit) | 4 modules at 6.0 and 3.0 of carrier and connectors | 9.0 of parts and 1.5 of board |
| assembly (per unit) | 10 min at 30 per hour | 4.0 |
| one-time cost (NRE) | 0 | design 40 h at 40, two prototype spins at 300, tests 800 |
| failure rate | 4 modules at 150 FIT, 8 contacts at 30 FIT | 450 FIT |
| cost of a failure in the field | 80 | 80 |

The prices, times and failure rates are **chosen for the lesson** (the cost unit is any currency) and typical only in order of magnitude; FIT is the number of failures in $10^9$ hours.

## Equations

**Cost.** With a unit cost $u$ and a one-time cost $K$, the cost of $N$ units is $C = K + uN$, and the two approaches cost the same at

$$N_{be} = \frac{K_{custom} - K_{modules}}{u_{modules} - u_{custom}} \tag{1}$$

**Reliability.** The failure rates of the parts in series add, $\lambda = \sum\lambda_k$ (in FIT, $10^{-9}$ per hour), and in a time $t$ the probability of failure is

$$F(t) = 1 - e^{-\lambda t} \tag{2}$$

**Total.** If every failure costs $c_f$, the unit cost is $u + F\,c_f$ and (1) is used with it.

## Compute

```matlab
um = 4*6.0 + 3.0 + 10/60*30;
uc = 9.0 + 1.5 + 4.0;
km = 0;  kc = 40*40 + 2*300 + 800;
printf('unit cost: modules %.2f, custom %.2f; one-time cost of the custom board %d\n', um, uc, kc)
nbe = (kc - km)/(um - uc);
printf('break-even volume: %.0f units\n', nbe)
disp(' ')
disp('N        modules   custom   cheaper')
for n = [10 100 171 500 2000]
  cm = km + um*n;  cc = kc + uc*n;
  w = 'modules';
  if cc < cm, w = 'custom'; end
  printf('%5d   %8.0f   %6.0f   %s\n', n, cm, cc, w)
end

lm = 4*150 + 8*30;  lc = 450;  t = 5*8760;
fm = 1 - exp(-lm*1e-9*t);  fc = 1 - exp(-lc*1e-9*t);
printf('failure rate: modules %d FIT (MTBF %.0f years), custom %d FIT\n', lm, 1e9/lm/8760, lc)
printf('failure in 5 years: modules %.2f %%, custom %.2f %%; in 1000 units: %.0f and %.0f\n', 100*fm, 100*fc, 1000*fm, 1000*fc)
cf = 80;
nbe2 = (kc - km)/((um + fm*cf) - (uc + fc*cf));
printf('with the cost of failures: unit cost %.2f and %.2f, break-even %.0f units\n', um + fm*cf, uc + fc*cf, nbe2)
nv = 0:50:500;
figure
plot(nv, km + um*nv, 'Color', [0.165 0.471 0.839], 'LineWidth', 2)
hold on
plot(nv, kc + uc*nv, 'Color', [0.922 0.408 0.204], 'LineWidth', 2)
xlabel('units built'), ylabel('total cost')
title('Modules against a custom board: the lines cross at the break-even')
```

```text
unit cost: modules 32.00, custom 14.50; one-time cost of the custom board 3000
break-even volume: 171 units
 
N        modules   custom   cheaper
   10        320     3145   modules
  100       3200     4450   modules
  171       5472     5480   modules
  500      16000    10250   custom
 2000      64000    32000   custom
failure rate: modules 840 FIT (MTBF 136 years), custom 450 FIT
failure in 5 years: modules 3.61 %, custom 1.95 %; in 1000 units: 36 and 20
with the cost of failures: unit cost 34.89 and 16.06, break-even 159 units
```

![Figure 1](lesson.m_images/cell-002-1.png)

The modules cost **32.00** a unit and the custom board **14.50**, with a one-time cost of 3 000 for the board: the two cost the same at **171 units** (at 171 the modules are still cheaper by 8). The failure rate is 840 FIT for the modules (an MTBF of 136 years of one unit) and 450 FIT for the board; in five years the probability of failure is **3.61 %** against **1.95 %**, 36 and 20 units in a fleet of 1 000. With 80 per failure the unit costs become 34.89 and 16.06 and the break-even moves to **159 units**.

## Check

```matlab
assert(abs(um - 32) < 1e-12 && abs(uc - 14.5) < 1e-12 && kc == 3000 && abs(nbe - 171.43) < 0.01, 'cost and break-even')
assert(lm == 840 && abs(100*fm - 3.61) < 0.01 && abs(100*fc - 1.95) < 0.01 && round(1000*fm) == 36 && round(1000*fc) == 20, 'reliability')
assert(abs(nbe2 - 159.4) < 0.2 && nbe2 < nbe, 'break-even with failures')
assert(km + um*171 < kc + uc*171 && km + um*172 > kc + uc*172, 'crossing between 171 and 172')
disp('all checks passed')
```

```text
all checks passed
```

### Answer

Modules have no entry price and a high unit cost; the custom board has the opposite, and the lines of equation (1) cross at 171 units: below it the modules are cheaper, above it the board is, by a factor of 2.2 at large volumes (32.00 against 14.50). The second axis is reliability: the contacts and the extra boards make the modular unit about twice as likely to fail (840 against 450 FIT), and a cost per failure moves the crossing down to 159 units. The result is a decision rule and not a verdict: for tens of units, or when the design is still changing, use modules; for hundreds, design the board, and keep the module for the part that is risky (a radio with its certification, for example).

## Limits

- Every number is invented; a real comparison uses quotes, the real hours of a design, the cost of the stock and of the time to market, which often decides more than the unit cost.
- The cost of a failure is a single figure; a failure in a medical or an industrial device is worth much more than 80, and one in a toy much less.
- The failure rates are constant (the flat part of the bathtub curve): infant mortality of the first weeks and the wear-out are not in $e^{-\lambda t}$.
- FIT values of the data sheets are computed at a reference temperature; the real value follows the temperature and the stress, and the connectors depend on the vibration.
- Modules have a cost of integration (the code, the cabling, the box) that is not here, and a custom board has a risk of a second redesign that is only partly in the two spins.

## Exercises

1. What is the break-even volume if the design takes 80 hours instead of 40?
2. What is the probability of failure in 10 years of the modular unit?
3. What failure rate of the board makes the break-even equal at the 171 units with a cost per failure of 80?

### Solutions

1. The one-time cost is 1 600 + 1 600 + 600 + 800 = 4 600 and $N = 4\,600/17.5 = 263$ units.
2. $1 - e^{-840\cdot10^{-9}\cdot87\,600} = 7.1$ %.
3. Without failure costs the break-even is 171; with them the board's rate would have to be equal to the module's (840 FIT) for the crossing to stay at 171: the extra term $F_m - F_c$ times 80 must be zero.
