# Electronics, step by step: course plan

From Ohm's law to an operational amplifier built transistor by transistor, then to control loops, sound, power converters and a simulated photovoltaic plant.
149 lessons in 17 chapters. Every lesson is one notebook that can be published as a single lecture.
The notebooks are written in **MatSharp** (MATLAB language) and run in JupyterSharp. Equations lead; code follows them.

Status on 2026-12-20:

| Lesson | Written and run | Read in VS Code |
|---|---|---|
| [1](01-circuits-constant-in-time/01-charge-current-voltage-power/lesson.ipynb) | yes | yes |
| [2](01-circuits-constant-in-time/02-resistance-and-real-resistors/lesson.ipynb) | yes | not yet |

## The idea

Five threads run through the whole course. Each lesson advances at least one.

1. **The amplifier.** A controlled source (lesson 6) becomes a transistor stage (53), a differential pair (66), an op-amp (79) and an audio amplifier (145-146).
2. **Poles and zeros.** The same language describes a filter, an amplifier that oscillates and a motor under control. It is introduced once, in chapter 4, and used until the end.
3. **The simulator.** We write our own small circuit simulator in MatSharp, one capability at a time. Nothing is a black box: when a lesson simulates a circuit, an earlier lesson explained how.
4. **Energy.** From the power supply (42) to switching converters (120), inverters (130) and a photovoltaic plant, from sunlight to the grid (148-149). A solar cell is a diode, a converter is a loop to stabilise, an inverter is Fourier at work: this thread uses all the others.
5. **Sound.** The thread you can hear: Fourier (25), distortion (58), noise (59), filters (84-88), then the spectrum, the equaliser and the room (109-117), up to the audio amplifier (145-146).

| Simulator step | Lessons | What it adds |
|---|---|---|
| v1, DC | 7-8 | nodal analysis, then voltage and controlled sources |
| v2, transient | 14-15 | capacitors and inductors in time |
| v3, AC | 19 | complex impedances, frequency sweeps |
| v4, nonlinear | 38 | diodes, with Newton's method |
| v5, transistors | 51 | BJT, JFET and MOSFET models |
| v6, switching | 124 | ideal switches, with events located in time |

**Prerequisites for the audience:** school algebra and basic programming. Derivatives are used from lesson 9 and recalled there. Complex numbers are taught from zero in chapter 3.

## Shape of a lesson

The equations are the lesson. The code is their translation, close enough to be read side by side.

1. **Question**: one concrete problem, stated in a sentence.
2. **Circuit**: the schematic, with every symbol named and its unit.
3. **Equations**: the derivation, step by step, from the laws already known. No step is skipped; numbered equations, so that later lessons can cite them.
4. **Compute**: each key equation becomes one or two MatSharp lines with the same symbols, then a plot.
5. **Check**: the result against a second, independent route (closed form, conservation law, circuit matrix). The notebook fails if they disagree.
6. **Limits**: where the equations stop being true in a real component.
7. **Exercises**: two or three, with solutions.

Example, from the pilot:

$$H(s)=\frac{1}{1+sRC},\qquad s=j\omega$$

```matlab
H = 1 ./ (1 + 1i*w*R*C);
```

One main idea per lesson. Each lesson lists its prerequisites by number, so that it can be published on its own.

## Lessons

### Chapter 1. Circuits that do not change in time

| # | Lesson | Notebook |
|---|---|---|
| 1 | Charge, current, voltage, power | Energy balance of a battery and a lamp; sign conventions |
| 2 | Resistance and real resistors | Ohm's law; E-series values; spread from tolerance, by Monte Carlo |
| 3 | Kirchhoff's two laws | Solve a two-loop circuit by hand and as a linear system |
| 4 | Series, parallel and the voltage divider | Why a divider collapses when something is connected to it |
| 5 | Thévenin, Norton and maximum power | Reduce a network to two numbers; power against load |
| 6 | Linearity, superposition, controlled sources | The controlled source as the first model of an amplifier |
| 7 | Nodal analysis: the circuit becomes a matrix | Assemble the conductance matrix element by element |
| 8 | Modified nodal analysis | **Simulator v1**: voltage sources and controlled sources; check power balance |

### Chapter 2. Circuits with memory

| # | Lesson | Notebook |
|---|---|---|
| 9 | The capacitor | Charge, stored energy, i = C dv/dt; derivatives recalled |
| 10 | The inductor | Flux, stored energy, v = L di/dt |
| 11 | RC: the time constant | Charge and discharge; what one, three and five time constants mean |
| 12 | RL and the voltage kick | Opening an inductive circuit; why a relay needs a diode |
| 13 | RLC: oscillation and damping | Under, critical and overdamped responses on one plot |
| 14 | Integrating in time | Forward Euler, backward Euler, trapezoidal; accuracy and stability |
| 15 | Capacitors and inductors as companion models | **Simulator v2**: transient analysis, checked against 11 and 13 |

### Chapter 3. Complex numbers and alternating current

| # | Lesson | Notebook |
|---|---|---|
| 16 | Complex numbers as rotations | Multiplication as rotation and scaling, drawn |
| 17 | Euler's formula and phasors | A sinusoid as the shadow of a rotating arrow |
| 18 | Impedance | R, L and C under one law; phase lead and lag |
| 19 | AC analysis | **Simulator v3**: complex linear systems, frequency sweep |
| 20 | Power in AC | RMS, real and reactive power, power factor correction |
| 21 | Resonance and Q | Series and parallel RLC; bandwidth and selectivity |
| 22 | Decibels and logarithmic scales | Why ratios and decades; common values to remember |
| 23 | Real components over frequency | A capacitor with its series resistance and inductance, an inductor with its winding capacitance; impedance curves and self-resonance |
| 24 | Coupled inductors and transformers | Turns ratio, reflected impedance, leakage |
| 25 | Fourier: every periodic signal is a sum of sines | Build a square wave, pass it through an RC, compare with lesson 15 |

### Chapter 4. Poles, zeros and frequency response

| # | Lesson | Notebook |
|---|---|---|
| 26 | Complex frequency s | Decay and oscillation as one exponential |
| 27 | The Laplace transform | Differential equations become algebra |
| 28 | The transfer function | From circuit to H(s); ratio of polynomials |
| 29 | Poles and zeros | The surface \|H(s)\| over the complex plane; frequency response as its slice |
| 30 | From poles to the time response | Partial fractions; reading behaviour from pole positions |
| 31 | Bode plots: one pole, one zero | Asymptotes by hand against the exact curve |
| 32 | Bode plots: putting the pieces together | Sum of contributions; sketch first, then compute |
| 33 | Second-order systems | Damping, resonance peak, overshoot: the same number three ways |
| 34 | Phase, delay and right-half-plane zeros | Same magnitude, different phase; minimum phase |
| 35 | Poles of a circuit from its matrix | Poles as eigenvalues, compared with the polynomial roots |

### Chapter 5. Diodes

| # | Lesson | Notebook |
|---|---|---|
| 36 | Semiconductors and the pn junction | Doping, drift, diffusion, the depletion region |
| 37 | The diode equation and the load line | Exponential law; graphical solution |
| 38 | Newton's method | **Simulator v4**: nonlinear circuits; why it can diverge and how to limit it |
| 39 | Rectifiers | Half wave, full wave, smoothing capacitor, ripple |
| 40 | Zener, clippers, clamps, LEDs | Simple references and protections |
| 41 | Small signals | Linearise around an operating point; when the approximation breaks |
| 42 | Workshop: a linear power supply | Transformer to regulated output, with ripple and dissipation budget |

### Chapter 6. Transistors

| # | Lesson | Notebook |
|---|---|---|
| 43 | The bipolar transistor | Two junctions and a thin base; Ebers-Moll model |
| 44 | Characteristic curves | Active, saturation, cutoff; Early effect |
| 45 | The transistor as a switch | Driving a relay; base current and saturation |
| 46 | Biasing | Operating point against gain spread and temperature, by Monte Carlo |
| 47 | The JFET | A channel narrowed by a reverse-biased junction; pinch-off, square law, self-bias, use as a low-noise input |
| 48 | The MOSFET | Channel, threshold, square law and its limits |
| 49 | MOSFET switch and the CMOS inverter | On resistance, gate charge, switching power |
| 50 | Small-signal models | gm, input resistance, output resistance for BJT, JFET and MOSFET |
| 51 | Transistors in the simulator | **Simulator v5**: BJT, JFET and MOSFET; reproduce the curves of 44, 47 and 48 |

### Chapter 7. One-transistor amplifiers

| # | Lesson | Notebook |
|---|---|---|
| 52 | What an amplifier is | Gain, input and output resistance; four kinds of amplifier |
| 53 | Common emitter | Bias, gain, swing; hand formula against simulation |
| 54 | Emitter degeneration | Less gain, more predictability: feedback before its name |
| 55 | The emitter follower | Unity gain, and why it is useful |
| 56 | Common base and cascode | Low input resistance; stacking devices for gain |
| 57 | The field-effect stages | Common source, follower, common gate, with JFET and MOSFET, against the BJT |
| 58 | Distortion | Harmonics from curvature; THD with the FFT |
| 59 | Noise | Thermal and shot noise; signal-to-noise ratio of a stage |

### Chapter 8. Frequency limits and multi-transistor circuits

| # | Lesson | Notebook |
|---|---|---|
| 60 | Low-frequency response | Coupling and bypass capacitors as poles and zeros |
| 61 | High-frequency response | Internal capacitances and transition frequency |
| 62 | The Miller effect | A small capacitor that looks large; what the cascode solves |
| 63 | Open-circuit time constants | Bandwidth estimated by hand, compared with exact poles |
| 64 | Multistage amplifiers | Loading between stages; how bandwidth shrinks |
| 65 | Current mirrors and active loads | Copying a current; large gain without large resistors |
| 66 | The differential pair | Amplify the difference, reject what is common |
| 67 | Output stages | Classes A, B and AB; crossover distortion and efficiency |

### Chapter 9. Feedback and stability

| # | Lesson | Notebook |
|---|---|---|
| 68 | Negative feedback | Trading gain for precision; sensitivity |
| 69 | The four feedback topologies | Effect on input and output resistance |
| 70 | Feedback, bandwidth and distortion | Gain-bandwidth trade; distortion before and after |
| 71 | Loop gain: when feedback oscillates | Closed-loop poles moving as gain grows |
| 72 | The Nyquist criterion | Encirclements, drawn and counted |
| 73 | Gain margin and phase margin | Reading stability from Bode; margin against overshoot |
| 74 | Compensation | Dominant pole, Miller compensation, pole splitting |

### Chapter 10. Operational amplifiers

| # | Lesson | Notebook |
|---|---|---|
| 75 | The ideal op-amp | Virtual short; inverting and non-inverting amplifiers |
| 76 | Sum, difference, instrumentation amplifier | Common-mode rejection against resistor mismatch |
| 77 | Integrator and differentiator | Ideal, real, and why the differentiator needs taming |
| 78 | Inside the op-amp | Differential pair, gain stage, output stage: lessons 65-67 together |
| 79 | Build an op-amp from transistors | Full circuit in our simulator: gain, poles, compensation |
| 80 | DC errors | Offset, bias current, finite gain; an error budget |
| 81 | Speed limits | Gain-bandwidth product and slew rate, small against large signals |
| 82 | Comparators and the Schmitt trigger | Positive feedback and hysteresis |
| 83 | Oscillators | Wien bridge and relaxation; poles placed on the axis on purpose |

### Chapter 11. Active filters

| # | Lesson | Notebook |
|---|---|---|
| 84 | Filter specifications | From requirements to order; second-order sections |
| 85 | Butterworth, Chebyshev, Bessel | Where the poles sit, and what that costs in time |
| 86 | Sallen-Key | Design with real component values |
| 87 | Multiple feedback and state-variable filters | Three outputs from one circuit |
| 88 | Sensitivity | Tolerances and op-amp limits, by Monte Carlo |

### Chapter 12. Digital electronics

| # | Lesson | Notebook |
|---|---|---|
| 89 | Boolean algebra and gates | Truth tables, identities checked by enumeration; everything from NAND |
| 90 | Gates from transistors | CMOS NAND and NOR in our simulator; noise margin, delay, power against frequency |
| 91 | Combinational circuits | Minimisation; an adder; two's complement and overflow |
| 92 | Latches and flip-flops | Feedback again (82): memory from two gates; setup and hold |
| 93 | Counters and state machines | State tables; a counter and a comparator make a digital PWM |
| 94 | Digital to analogue | The R-2R ladder solved with simulator v1; errors from mismatch |
| 95 | Analogue to digital | Quantisation and its noise; flash and successive approximation |

### Chapter 13. Automatic control

| # | Lesson | Notebook |
|---|---|---|
| 96 | Open loop and closed loop | A heater with and without feedback; disturbances |
| 97 | Modelling a plant: the DC motor | Electrical and mechanical analogies; H(s) of the motor |
| 98 | Step response and steady-state error | Rise time, overshoot, settling; system type |
| 99 | Root locus | Pole paths as gain changes |
| 100 | The PID controller | What each term does, alone and together |
| 101 | Tuning a PID | Ziegler-Nichols and its limits; saturation and anti-windup |
| 102 | Lead and lag design on Bode | Shaping the loop to a required phase margin |
| 103 | A controller made of op-amps | The PID as a circuit: components from gains |
| 104 | State space | Poles as eigenvalues again; state feedback |
| 105 | Sampling | From a signal to numbers: sampling theorem, aliasing, the anti-alias filter |
| 106 | Discretisation | Forward and backward Euler, Tustin, zero-order hold: where each one sends the poles of s in the z plane |
| 107 | Frequency response of discrete systems | Bode and Nyquist on the unit circle; phase lost to sampling and delay |
| 108 | Digital control | A discrete PID as a difference equation, against the analogue one of 103 |

### Chapter 14. Sound, spectrum and equalisation

| # | Lesson | Notebook |
|---|---|---|
| 109 | Sound as a signal | Pressure, level, pitch and timbre; a tone built from its harmonics, plotted and played |
| 110 | From Fourier to the FFT | The discrete transform as a matrix, then its fast factorisation; same result, operation count compared |
| 111 | Reading a spectrum | Leakage, windows, resolution; why zero-padding adds points and not information |
| 112 | The spectrogram | Spectrum over time; the trade between time and frequency |
| 113 | Microphones, loudspeakers, crossovers | The loudspeaker as an electrical, mechanical and acoustic circuit; its impedance curve |
| 114 | Tone controls | The Baxandall circuit: bass and treble as moving poles and zeros |
| 115 | Digital filters | FIR and IIR; the second-order section from the s plane to the z plane |
| 116 | The equaliser | Graphic and parametric: peak and shelf sections, total Bode plot, applied to a sound and played |
| 117 | The room | Impulse response from a sweep; convolution, reverberation, correction and its limits |

### Chapter 15. Power electronics

| # | Lesson | Notebook |
|---|---|---|
| 118 | Why switch | Efficiency of a linear regulator against an ideal switch |
| 119 | Real switches: MOSFET, IGBT, diode | Conduction and switching losses; choosing a frequency |
| 120 | The buck converter | Volt-second and charge balance; the conversion ratio derived |
| 121 | Boost and buck-boost | Same two balances, new ratios; what losses do at high gain |
| 122 | Discontinuous conduction | The boundary, and how the ratio changes beyond it |
| 123 | Ripple and component sizing | Choosing L and C; capacitor series resistance |
| 124 | Simulating switched circuits | **Simulator v6**: one linear circuit per switch state, joined at exact instants |
| 125 | The averaged model | Small-signal transfer functions; the right-half-plane zero of the boost |
| 126 | Controlling a converter | Voltage loop, then current loop inside it; load steps |
| 127 | Isolated converters | Flyback and forward; the transformer stores or transfers |
| 128 | Half bridge and H bridge | Driving a DC motor both ways; dead time |
| 129 | Pulse width modulation | Sinusoidal PWM and its spectrum, with the FFT |
| 130 | The single-phase inverter | Bridge, PWM and LC filter; distortion against filter size |
| 131 | Three-phase systems and the three-phase inverter | Balanced phases, constant power, line voltages |
| 132 | Clarke, Park and space vectors | Three sinusoids become two constants |
| 133 | Heat | Thermal resistance and capacitance as an RC circuit; junction temperature and heat sink |

### Chapter 16. Photovoltaic systems

| # | Lesson | Notebook |
|---|---|---|
| 134 | The sun as a source | Solar position, irradiance, tilt and orientation |
| 135 | The solar cell | A diode (37) with a light-driven current source; single-diode equation |
| 136 | From cell to module | Model parameters from a datasheet; irradiance and temperature |
| 137 | Strings, shading, bypass diodes | Mismatch; power curves with several peaks |
| 138 | Maximum power point tracking | Perturb-and-observe and incremental conductance, on a boost converter |
| 139 | Batteries | Equivalent circuit, state of charge, bidirectional converter |
| 140 | Synchronising with the grid | The phase-locked loop as a control loop |
| 141 | The grid-connected inverter | Current control in the rotating frame; LCL filter and its resonance |
| 142 | Power quality and protection | Harmonics, reactive power, islanding detection |
| 143 | A year of energy | Hourly yield, losses, performance ratio |
| 144 | Storage and self-consumption | Energy balance of a house; what battery size changes |

### Chapter 17. Putting it together

| # | Lesson | Notebook |
|---|---|---|
| 145 | Audio amplifier, part 1 | Specifications, architecture, operating point |
| 146 | Audio amplifier, part 2 | Stability, distortion, noise, power |
| 147 | A linear regulator is a control loop | Reference, error amplifier, pass transistor, load steps |
| 148 | Photovoltaic plant, part 1 | Module strings, tracking, boost converter: a passing cloud, second by second |
| 149 | Photovoltaic plant, part 2 | Inverter, grid and storage; a full day; comparison with a known data set |

### The plant is simulated at three time scales

A converter switches tens of thousands of times per second, so a whole day cannot be simulated switch by switch. The plant uses three models, each checked against the finer one where they overlap:

| Model | Time step | Used for | Lessons |
|---|---|---|---|
| Switched | below a microsecond | ripple, losses, harmonics | 124, 130 |
| Averaged | tens of microseconds | control, clouds, grid events | 125, 138, 141, 148 |
| Energy | minutes to an hour | a day, a year, storage | 143, 144, 149 |

Lesson 149 compares the model with the data set of scenario D in MathemaSharp (`scenari/D-fotovoltaico`): a 1 MWp plant with a 600 kW inverter, hourly irradiance, temperature and power. Those data are synthetic, produced by a script whose true parameters are known: good for checking the calculation, not evidence about a real plant. Measurements from a real plant would be a stronger test.

## Where to find each topic

| Topic | Lessons |
|---|---|
| Euler's formula, phasors, complex numbers | 16-18 |
| Euler's method and numerical integration | 14-15, again in 106 |
| Poles and zeros | 26-34; of circuits 35, of amplifiers 60-63, in closed loop 71, 99 |
| Frequency response and Bode | 19, 22, 31-35, 60-63, 73, 102, 107 |
| Nyquist | 72-73, 107 |
| Behaviour of components | 2, 9, 10, 23 (passive); 36-42 (diodes); 43-51 (BJT, JFET, MOSFET); 119 (power devices) |
| Digital electronics | 49, 89-95 |
| Simulators | 7-8, 14-15, 19, 38, 51, 124, and the three time scales of the plant |
| Discretisation | 14, 105-108, 115 |
| FFT and spectrum | 25, 58, 109-112, 129 |
| Sound and equalisation | 109-117, 145-146 |

## Sources

Books in `D:\Books`, read on 2026-12-20 at the level of contents and searches, not in full.

| Book | Use in the course |
|---|---|
| Scherz, Monk, *Practical Electronics for Inventors*, 4th ed., 2016 | Main reference for components and practice; see the map below |
| *Digital Electronics*, Made Easy Publications | Chapter 12: number systems (ch. 1 of the book), Boolean algebra (2), gates (3), combinational (4), sequential (5-7), logic families (8), converters (9). Scanned pages, no searchable text |
| Nelson, *Essential Math for AI*, O'Reilly, 2023 | Mathematical background: convolution and impulse response (ch. 5), singular values and condition number (6), discretisation, Fourier and Laplace transforms (13) |
| Baudin, Netland, *Introduction to Manufacturing*, 2023 | Not used. The file is a 71-page extract; the chapters nearest to the course, automation (6) and IT/OT (8), appear only in its contents |

Map of *Practical Electronics for Inventors*:

| Chapters | Lessons |
|---|---|
| 2.1-2.22 currents, circuits, theorems, AC | 1-6, 20 |
| 2.23-2.24, 2.34 capacitors, inductors, transients | 9-13 |
| 2.25-2.33 complex numbers, resonance, decibels, filters | 16-22 |
| 2.35, 2.37 Fourier series, SPICE | 25; 7-8 |
| 2.8 heat | 133 |
| 3.2, 3.5-3.8 batteries, real passive parts, transformers | 139; 2, 23, 24 |
| 4.1-4.3 semiconductors, diodes, BJT, JFET, MOSFET, IGBT | 36-49, 119 |
| 5.6 solar cells | 135 |
| 8, 9, 10 op-amps, filters, oscillators | 75-83, 84-87 |
| 11 power supplies and switching regulators | 42, 118-120 |
| 12 digital electronics | 89-95 |
| 15, 16 motors, audio | 97, 113, 145-146 |

**Still without a source.** A text search of that book finds no root locus, phase margin or Laplace transform, names Nyquist only as a simulator feature, and has no maximum power point tracking. Chapters 4, 9, 13, 15 and 16 need a text on signals and control and one on power electronics.

**Rule for published lessons.** Derivations, text, figures and exercises are our own. Books are cited, not copied, and their files stay out of the repository.

## Technical basis

### What works today

Checked on 2026-12-20 with a pilot notebook in JupyterSharp, all code cells in MatSharp (since repeated with the installed tool and kernel): an RC low-pass from its formula and from its circuit matrix, then a two-panel Bode plot.
Largest difference between the two: 2.2e-16. The complex system had to be rewritten as a real one of twice the size.
The notebook was run from the command line; the rendering of equations in VS Code has not been checked.

### What is missing, and where it goes

There is no course library. Everything missing is added to the suite, so the course and the suite grow together:

- **MathemaSharp** holds the mathematics, as typed .NET code.
- **PlotSharp** holds the drawing.
- **MatSharp** exposes both under the usual MATLAB names. This is what lessons call.
- **JupyterSharp** runs and publishes the notebooks.

| Needed from lesson | MathemaSharp | MatSharp | PlotSharp | JupyterSharp |
|---|---|---|---|---|
| 1 | | `schematic`: **done** (2026-12-20) | Circuit schematics in SVG: **done** (2026-12-20) | MatSharp kernel installed for the command line (done 2026-12-20); MatSharp notebooks working in VS Code, equations checked |
| 8 | Circuits: netlist, DC | Netlist functions | | |
| 14 | ODE solvers | `ode45`, `odeset` | | |
| 15 | Circuits: transient | | | |
| 16 | Complex LU, solve, inverse, determinant, rank | **done** (2026-12-20) | | |
| 19 | Circuits: AC | | | |
| 20 | Quadrature | `integral` | | |
| 22 | | | Logarithmic axes | |
| 25 | | `stem` | | |
| 28 | Control: transfer functions | `tf`, `zpk`, `pole`, `zero` | | |
| 29 | | `pzmap`, `surf` | Pole-zero map, surface | |
| 30 | Partial fractions | `residue`, `step`, `impulse`, `lsim` | | |
| 31 | Frequency response | `bode`, `unwrap`, `xline`, `yline` | Bode panel | |
| 35 | Generalized eigenvalues | `eig(A,B)` | | |
| 37 | Scalar root finding | `fzero` | | |
| 38 | Circuits: nonlinear | | | |
| 51 | Circuits: BJT, JFET, MOSFET | | | |
| 68 | Interconnection | `feedback`, `series` | | |
| 72 | Stability margins | `nyquist`, `margin` | Nyquist plot | |
| 85 | Filter prototypes | `butter`, `cheby1`, `besself`, `freqs` | | |
| 89 | | | Logic gate symbols; timing diagrams (from 92) | |
| 99 | Root locus | `rlocus` | Root locus plot | |
| 104 | State space | `ss`, `place`, `lqr` | | |
| 106 | Discretisation | `c2d` (`filter` done) | | |
| 107 | Discrete frequency response | `freqz`; `bode`, `nyquist` for discrete systems | | |
| 109 | WAV reading and writing | `audioread`, `audiowrite`, `sound` | | Audio player as a cell output, and as a file in the Markdown page |
| 111 | Window functions | `hann`, `hamming`, `blackman` | | |
| 112 | Short-time transform | `spectrogram` | Spectrogram with logarithmic frequency | |
| 115 | FIR design, second-order sections | `fir1`, `tf2sos`, `sosfilt` | | |
| 118 | | | Schematics: IGBT, bridges, three-phase | |
| 124 | Circuits: ideal switches, events | | | |
| 129 | PWM generation | `stairs` | | |
| 132 | Clarke and Park transforms | transform functions | | |
| 134 | Photovoltaics: solar position, cell and module | photovoltaic functions | | |
| 1 | | | | Executed notebook to Markdown with figures: done on 2026-12-20 |

Each simulator step is first written in full, in MatSharp, inside its own lesson. The suite version follows and is checked against the lesson. Later lessons call the suite version.

**Wrong results found in MatSharp, fixed on 2026-12-20.** `det`, `lu`, `rank` and about forty other functions ignored the imaginary part without an error. Each one now gives the result of Octave or stops with an error.

**Two design points to settle in the suite:**

- `tf` needs a value type with its own operators (`G1*G2`, `1/(1+G)`). MatSharp has no `classdef`, so it must be a built-in type of the interpreter.
- New chart work in MatSharp (not schematics) is on hold until the split between NDSharp.Plot and PlotSharp is decided (PL-2, M-5).

### Order of work

A feature is added just before the first lesson that needs it, with tests, and compared with Octave where Octave has it. The first block is:

1. MatSharp and MathemaSharp: complex linear algebra, starting from the wrong results. Done on 2026-12-20.
2. PlotSharp: schematics, needed by lesson 1. Done on 2026-12-20.
3. JupyterSharp: one MatSharp notebook with equations opened and run in VS Code. Done on 2026-12-20 with extension 0.2.5 and lesson 1.

### Layout

```text
Courses/Electronics/
  PLAN.md                     this file
  01-circuits-constant-in-time/               one folder per chapter
    README.md                                 the lessons of the chapter
    01-charge-current-voltage-power/          one folder per lesson
      lesson.ipynb                            the lesson: the only file edited by hand
      lesson.md                               generated from the executed notebook
      lesson_images/                          its figures, generated
    02-resistance-and-real-resistors/
```

Lessons keep the numbers 1 to 149 across chapters. One lesson is one notebook. The Markdown page is for publication and is never edited by hand:

```powershell
jupytersharp run lesson.ipynb --in-place --markdown lesson.md
```

The page is written only if every cell ran without error.

### Definition of done for a lesson

- It runs from top to bottom in `jupytersharp` with no errors, and the run is logged.
- Its numerical checks pass.
- Its Markdown page has been generated from that run.
- It has been opened and read in VS Code, plots and equations included.
- Prerequisites, sources and exercises are filled in, and its status is updated here.

## Decisions

Taken on 2026-12-20:

- Lessons are in MatSharp and led by equations.
- Missing features go into MathemaSharp, PlotSharp, JupyterSharp and MatSharp. No separate course library.

Open:

1. **Language of the text.** Assumed: English, as for all new documents. Italian lectures would change text and plots, not code.
2. **Symbolic computation.** Assumed: equations are derived in the text and checked numerically. A symbolic engine (`syms`) would be a project of its own.
3. **Physical circuits.** Assumed: simulation only. Measurements on a breadboard could be added to chapters 5, 7 and 10. Chapters 15 and 16 stay in simulation in any case: mains and module strings carry lethal voltages.
