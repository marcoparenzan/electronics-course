using System.Numerics;
using static Courses.Web.Labs.Signals;

namespace Courses.Web.Labs;

/// <summary>The labs of the course. They are computed by the site itself, so that moving a slider redraws at once.</summary>
public static class LabCatalog
{
    public static IReadOnlyList<Lab> All { get; } =
    [
        RcCharge(), Rlc(), PolesAndZeros(), CommonEmitter(), Margins(), SallenKey(), Pid(), Monostable(), Astable(), Sampling(), Pwm(), SolarCell()
    ];

    public static Lab? For(string? lessonId) => All.FirstOrDefault(lab => lab.LessonId == lessonId);

    private static string F(double value, string format = "0.###") => Lab.Format(value, format);

    private static Lab RcCharge() => new("2.3", "Charge a capacitor",
        "An empty capacitor charges through a resistor. A timer trips when the voltage reaches its threshold.",
        "Double the resistance: the threshold is reached twice as late. Then raise the threshold above the supply.",
        [
            new("Resistance", "kΩ", 10, 200, 5, 100), new("Capacitance", "µF", 10, 220, 5, 100),
            new("Supply", "V", 1, 12, 0.1, 5), new("Threshold", "V", 0.1, 12, 0.1, 3.3)
        ],
        p =>
        {
            var (tau, supply, threshold) = (p[0] * p[1] / 1000, p[2], p[3]);
            double? crossing = threshold < supply ? -tau * Math.Log(1 - threshold / supply) : null;
            var end = Math.Max(5 * tau, (crossing ?? 0) * 1.1);
            var t = Linear(0, end, 201);
            List<LabSeries> series =
            [
                new("capacitor", t, t.Select(x => supply * (1 - Math.Exp(-x / tau))).ToArray()),
                new("threshold", [0, end], [threshold, threshold], LabStyle.Dashed)
            ];
            if (crossing is { } at)
                series.Add(new("trip", [at], [threshold], LabStyle.Dots));
            return new([new("Capacitor voltage", "time (s)", "V", series)],
                [new("Time constant", F(tau) + " s"), new("Threshold reached", crossing is { } c ? F(c, "0.##") + " s" : "never")]);
        });

    private static Lab Rlc() => new("2.5", "A wire that rings",
        "A step of 5 V reaches a capacitor through the resistance and inductance of a wire.",
        "Raise R until the overshoot disappears: that is where the damping ratio reaches 1.",
        [
            new("Resistance", "Ω", 0.02, 2, 0.01, 0.05), new("Inductance", "µH", 0.1, 10, 0.1, 1),
            new("Capacitance", "µF", 1, 100, 1, 10)
        ],
        p =>
        {
            var (r, l, c) = (p[0], p[1] * 1e-6, p[2] * 1e-6);
            var w0 = 1 / Math.Sqrt(l * c);
            var z = r / 2 * Math.Sqrt(c / l);
            var decay = z < 1 ? z * w0 : w0 * (z - Math.Sqrt(z * z - 1));
            var end = z < 1 ? Math.Min(6 / decay, 12 * 2 * Math.PI / w0) : 6 / decay;
            var t = Linear(0, end, 801);
            var v = t.Select(x => 5 * SecondOrderStep(x, w0, z)).ToArray();
            var micro = t.Select(x => x * 1e6).ToArray();
            return new(
                [new("Voltage on the board", "time (µs)", "V",
                    [new("v", micro, v), new("supply", [0, end * 1e6], [5, 5], LabStyle.Dashed)])],
                [
                    new("Natural frequency", F(w0 / (2 * Math.PI) / 1000, "0.#") + " kHz"), new("Damping ratio", F(z)),
                    new("Q", F(1 / (2 * z), "0.##")),
                    new("Peak", z < 1 ? F(5 * (1 + Math.Exp(-Math.PI * z / Math.Sqrt(1 - z * z))), "0.##") + " V" : "no overshoot")
                ]);
        });

    private static Lab PolesAndZeros() => new("4.5", "Poles, zeros and what they do",
        "A pair of poles at −σ ± jω, a real pole at −p and, if wanted, a zero. The gain at zero frequency is kept at 1.",
        "Move the real pole far to the left: the pair alone decides the response. Then put the zero in the right half plane and look at the start of the step.",
        [
            new("σ (distance of the pair from the axis)", "1/s", 0.1, 5, 0.1, 0.5), new("ω (height of the pair)", "rad/s", 0, 10, 0.1, 3),
            new("p (real pole)", "1/s", 0.2, 20, 0.1, 5), new("1/z (0 = no zero; negative = right half plane)", "s", -1, 1, 0.05, 0)
        ],
        p =>
        {
            var (sigma, omega, pole, k) = (p[0], p[1], p[2], p[3]);
            var w2 = sigma * sigma + omega * omega;
            Complex H(Complex s) => pole * w2 * (1 + k * s) / ((s + pole) * (s * s + 2 * sigma * s + w2));

            var end = Math.Min(8 / Math.Min(sigma, pole), 40);
            const int count = 4001;
            var step = end / (count - 1);
            var states = Integrate(x => [pole * (1 - x[0]), x[2], w2 * (x[0] - x[1]) - 2 * sigma * x[2]], [0, 0, 0], step, count);
            var t = Linear(0, end, count).Where((_, i) => i % 8 == 0).ToArray();
            var y = states.Select(x => x[1] + k * x[2]).Where((_, i) => i % 8 == 0).ToArray();

            var w = Logarithmic(0.05, 100, 400);
            List<LabSeries> map = [new("poles", [-sigma, -sigma, -pole], [omega, -omega, 0], LabStyle.Crosses)];
            if (k != 0)
                map.Add(new("zero", [-1 / k], [0], LabStyle.Dots));
            map.Add(new("imaginary axis", [0, 0], [-11, 11], LabStyle.Dashed));
            return new(
                [
                    new("Poles and zero", "real part", "imaginary part", map),
                    new("Gain", "angular frequency (rad/s)", "dB",
                        [new("|H|", w, w.Select(x => Decibel(H(new Complex(0, x)))).ToArray())]) { LogX = true },
                    new("Step response", "time (s)", "output", [new("y", t, y)])
                ],
                [
                    new("Natural frequency", F(Math.Sqrt(w2), "0.##") + " rad/s"), new("Damping ratio", F(sigma / Math.Sqrt(w2))),
                    new("Peak", F(y.Max(), "0.###")), new("Lowest value", F(y.Min(), "0.###"))
                ]);
        });

    private static Lab CommonEmitter() => new("7.2", "A common emitter stage",
        "A transistor with β = 150 on a 12 V supply, R1 = 47 kΩ, load 47 kΩ. The emitter resistor is bypassed and the sine goes straight to the base.",
        "Raise the input and watch the two half waves stop being equal. Then change R2 until the collector hits one of its limits.",
        [
            new("R2 (lower bias resistor)", "kΩ", 4.7, 22, 0.1, 10), new("RE", "kΩ", 0.47, 2.2, 0.01, 1),
            new("RC", "kΩ", 1, 10, 0.1, 4.7), new("Input amplitude", "mV", 1, 60, 1, 5)
        ],
        p =>
        {
            const double vcc = 12, r1 = 47e3, rl = 47e3, beta = 150, vt = 0.025852, saturationCurrent = 1e-14;
            var (r2, re, rc, a) = (p[0] * 1e3, p[1] * 1e3, p[2] * 1e3, p[3] / 1000);
            var vth = vcc * r2 / (r1 + r2);
            var rth = r1 * r2 / (r1 + r2);

            // Base loop: vth = rth ic/β + vbe + ic (1 + 1/β) re, solved for vbe by bisection.
            double low = 0, high = 1;
            for (var i = 0; i < 60; i++)
            {
                var vbe = (low + high) / 2;
                var current = saturationCurrent * Math.Exp(vbe / vt);
                if (vbe + current * (rth / beta + (1 + 1 / beta) * re) > vth) high = vbe; else low = vbe;
            }
            var ic = Math.Min(saturationCurrent * Math.Exp(low / vt), (vcc - 0.2) / (rc + (1 + 1 / beta) * re));
            var ve = ic * (1 + 1 / beta) * re;
            var vc = vcc - ic * rc;
            var rac = rc * rl / (rc + rl);

            var phase = Linear(0, 4 * Math.PI, 801)[..800];
            var exponential = phase.Select(x => Math.Exp(a * Math.Sin(x) / vt)).ToArray();
            var mean = exponential.Average();
            var bottom = ve + 0.2;
            var top = vc + ic * rac;
            var output = exponential.Select(e => Math.Clamp(vc - ic * (e / mean - 1) * rac, Math.Min(bottom, top), top)).ToArray();

            var period = output[..400];
            var first = Harmonic(period, 1);
            var distortion = first > 0 ? Math.Sqrt(Enumerable.Range(2, 9).Sum(h => Math.Pow(Harmonic(period, h), 2))) / first : 0;
            var ms = phase.Select(x => x / (2 * Math.PI)).ToArray();
            return new(
                [
                    new("Input at the base", "periods", "mV", [new("input", ms, phase.Select(x => 1000 * a * Math.Sin(x)).ToArray())]),
                    new("Collector voltage", "periods", "V",
                    [
                        new("collector", ms, output), new("bias point", [0, 2], [vc, vc], LabStyle.Dashed),
                        new("saturation", [0, 2], [bottom, bottom], LabStyle.Dashed)
                    ])
                ],
                [
                    new("IC", F(1000 * ic, "0.00") + " mA"), new("VCE", F(vc - ve, "0.00") + " V"),
                    new("Gain", F(first / a, "0")), new("Distortion", F(100 * distortion, "0.0") + " %")
                ]);
        });

    private static Lab Margins() => new("9.6", "How far from oscillating",
        "A loop with gain K and three poles, at 1, a and b rad/s. The closed loop has negative feedback.",
        "With a = b = 1 raise K until the curve passes through −1: the phase margin reaches zero at K = 8.",
        [
            new("Gain K", "", 0.5, 20, 0.1, 4), new("Second pole a", "rad/s", 0.3, 20, 0.1, 1), new("Third pole b", "rad/s", 0.3, 20, 0.1, 1)
        ],
        p =>
        {
            var (k, a, b) = (p[0], p[1], p[2]);
            var w = Logarithmic(0.01, 200, 1500);
            var loop = w.Select(x => k / (new Complex(1, x) * new Complex(1, x / a) * new Complex(1, x / b))).ToArray();
            var phase = w.Select(x => -(Math.Atan(x) + Math.Atan(x / a) + Math.Atan(x / b)) * 180 / Math.PI).ToArray();
            var crossover = Array.FindIndex(loop, l => l.Magnitude < 1);
            var half = Array.FindIndex(phase, f => f < -180);
            // Both crossings fall between two points of the grid: interpolate to them.
            static double Between(double[] v, double[] at, int i, double level) =>
                at[i - 1] + (at[i] - at[i - 1]) * (level - v[i - 1]) / (v[i] - v[i - 1]);
            var decibels = loop.Select(Decibel).ToArray();
            double? pm = crossover > 0 ? 180 + Between(decibels, phase, crossover, 0) : null;
            double? gm = half > 0 ? Math.Pow(10, -Between(phase, decibels, half, -180) / 20) : null;
            var angle = Linear(0, 2 * Math.PI, 121);
            return new(
                [
                    new("Nyquist", "real part", "imaginary part",
                    [
                        new("L(jω)", loop.Select(l => l.Real).ToArray(), loop.Select(l => l.Imaginary).ToArray()),
                        new("unit circle", angle.Select(Math.Cos).ToArray(), angle.Select(Math.Sin).ToArray(), LabStyle.Dashed),
                        new("−1", [-1], [0], LabStyle.Crosses)
                    ]) { Equal = true },
                    new("Gain", "angular frequency (rad/s)", "dB",
                        [new("|L|", w, decibels), new("0 dB", [0.01, 200], [0, 0], LabStyle.Dashed)]) { LogX = true },
                    new("Phase", "angular frequency (rad/s)", "degrees",
                        [new("phase", w, phase), new("−180°", [0.01, 200], [-180, -180], LabStyle.Dashed)]) { LogX = true }
                ],
                [
                    new("Phase margin", pm is { } m ? F(m, "0.0") + "°" : "no crossover"),
                    new("Gain margin", gm is { } g ? F(g, "0.00") + " (" + F(20 * Math.Log10(g), "0.0") + " dB)" : "infinite"),
                    new("Closed loop", (pm ?? 180) > 0 && (gm ?? 2) > 1 ? "stable" : "unstable")
                ]);
        });

    private static Lab SallenKey() => new("11.3", "A Sallen-Key low-pass",
        "A second order low-pass with both resistors of 10 kΩ. The two capacitors set the corner frequency and Q.",
        "Raise Q and listen to the harmonic near the corner coming forward. Then lower the corner until only the fundamental is left.",
        [ new("Corner frequency", "Hz", 100, 5000, 10, 1000), new("Q", "", 0.5, 10, 0.01, 0.71) ],
        p =>
        {
            var (f0, q) = (p[0], p[1]);
            var w0 = 2 * Math.PI * f0;
            const double r = 1e4;
            var f = Logarithmic(20, 20000, 500);
            var gain = f.Select(x => { var s = new Complex(0, x / f0); return Decibel(1 / (s * s + s / q + 1)); }).ToArray();
            var end = Math.Max(5, 3 * q) / f0;
            var t = Linear(0, end, 600);

            // The same filter as a digital biquad (bilinear transform, corner kept in place), for the ears.
            const int rate = 22050;
            var raw = Enumerable.Range(0, rate * 3 / 2).Select(n => 0.3 * (2 * (220.0 * n / rate % 1) - 1)).ToArray();
            var k = Math.Tan(Math.PI * f0 / rate);
            var norm = 1 / (1 + k / q + k * k);
            var (b0, a1, a2) = (k * k * norm, 2 * (k * k - 1) * norm, (1 - k / q + k * k) * norm);
            var filtered = new double[raw.Length];
            double x1 = 0, x2 = 0, y1 = 0, y2 = 0;
            for (var n = 0; n < raw.Length; n++)
            {
                var y = b0 * (raw[n] + 2 * x1 + x2) - a1 * y1 - a2 * y2;
                (x2, x1, y2, y1, filtered[n]) = (x1, raw[n], y1, y, y);
            }
            var loudest = filtered.Max(Math.Abs);
            if (loudest > 0.9)
                filtered = filtered.Select(v => v * 0.9 / loudest).ToArray();

            return new(
                [
                    new("Gain", "frequency (Hz)", "dB", [new("|H|", f, gain)]) { LogX = true },
                    new("Step response", "time (ms)", "output",
                        [new("y", t.Select(x => 1000 * x).ToArray(), t.Select(x => SecondOrderStep(x, w0, 1 / (2 * q))).ToArray())])
                ],
                [
                    new("C1 (feedback)", F(2 * q / (w0 * r) * 1e9, "0.##") + " nF"), new("C2 (to ground)", F(1 / (2 * q * w0 * r) * 1e9, "0.##") + " nF"),
                    new("Gain at the corner", F(20 * Math.Log10(q), "0.0") + " dB")
                ])
            {
                Sounds = [new("Sawtooth, 220 Hz", raw, rate), new("After the filter", filtered, rate)]
            };
        });

    private static Lab Pid() => new("13.5", "Tune a PID",
        "The plant is 1/(s+1)³. The controller has proportional, integral and derivative terms; the derivative is filtered at 20 rad/s.",
        "Set Ki and Kd to zero and see the error that stays. Add Ki until it goes, then Kd to calm the oscillation.",
        [ new("Kp", "", 0, 10, 0.1, 3), new("Ki", "1/s", 0, 5, 0.1, 1.5), new("Kd", "s", 0, 6, 0.1, 2) ],
        p =>
        {
            const double n = 20, step = 0.005;
            const int count = 4001;
            var (kp, ki, kd) = (p[0], p[1], p[2]);
            double Control(double[] x) => kp * (1 - x[2]) + ki * x[3] + kd * n * (1 - x[2] - x[4]);
            var states = Integrate(x => [Control(x) - x[0], x[0] - x[1], x[1] - x[2], 1 - x[2], n * (1 - x[2] - x[4])],
                [0, 0, 0, 0, 0], step, count);
            var t = Linear(0, step * (count - 1), count).Where((_, i) => i % 8 == 0).ToArray();
            var y = states.Select(x => x[2]).ToArray();
            var u = states.Select(Control).ToArray();
            static double Bounded(double v) => double.IsFinite(v) ? Math.Clamp(v, -5, 5) : 5;
            var tail = y[(count * 3 / 4)..];
            var diverges = y.Any(v => !double.IsFinite(v) || Math.Abs(v) > 5);
            var last = Array.FindLastIndex(y, v => Math.Abs(v - 1) > 0.02);
            return new(
                [
                    new("Output", "time (s)", "y",
                        [new("output", t, y.Where((_, i) => i % 8 == 0).Select(Bounded).ToArray()), new("reference", [0, 20], [1, 1], LabStyle.Dashed)]),
                    new("Command", "time (s)", "u (clipped at ±10)",
                        [new("u", t, u.Where((_, i) => i % 8 == 0).Select(v => double.IsFinite(v) ? Math.Clamp(v, -10, 10) : 10).ToArray())])
                ],
                [
                    new("Overshoot", diverges ? "diverges" : F(100 * Math.Max(0, y.Max() - 1), "0.#") + " %"),
                    new("Settled within 2%", !diverges && last < count - 1 ? F(step * (last + 1), "0.0") + " s" : "not within 20 s"),
                    new("Error at 20 s", diverges ? "diverges" : F(1 - tail[^1], "0.###"))
                ]);
        });

    private static Lab Monostable() => new("12.10", "A pulse of chosen length",
        "A 555 monostable: a falling trigger sets the latch and the capacitor charges through R to two thirds of the supply, where the latch is reset.",
        "Double R: the pulse doubles. Then change the supply and watch that the width does not move.",
        [
            new("Resistance", "kΩ", 1, 220, 1, 100), new("Capacitance", "µF", 1, 220, 1, 10),
            new("Supply", "V", 3, 15, 0.5, 9)
        ],
        p =>
        {
            var (tau, supply) = (p[0] * p[1] / 1000, p[2]);
            var width = tau * Math.Log(3);
            var (start, end) = (0.3 * width, 3 * width);
            var t = Linear(0, end, 601);
            double Cap(double x) => x < start || x >= start + width ? 0 : supply * (1 - Math.Exp(-(x - start) / tau));
            double Out(double x) => x >= start && x < start + width ? supply : 0;
            var ms = t.Select(x => x * 1000).ToArray();
            return new(
                [
                    new("Capacitor and output", "time (ms)", "V",
                    [
                        new("capacitor", ms, t.Select(Cap).ToArray()), new("output", ms, t.Select(Out).ToArray(), LabStyle.Dashed),
                        new("upper threshold", [0, end * 1000], [2 * supply / 3, 2 * supply / 3], LabStyle.Dots)
                    ])
                ],
                [new("Time constant", F(tau * 1000, "0.#") + " ms"), new("Pulse width, RC ln 3", F(width * 1000, "0.##") + " ms")]);
        });

    private static Lab Astable() => new("12.11", "A clock from two resistors and a capacitor",
        "A 555 astable at 9 V: the capacitor swings between a third and two thirds of the supply.",
        "Make R1 small against R2: the duty cycle approaches 50 % but never goes below. Then add the diode across R2.",
        [
            new("R1", "kΩ", 1, 100, 1, 10), new("R2", "kΩ", 1, 100, 1, 47), new("Capacitance", "nF", 10, 1000, 10, 100),
            new("Diode across R2", "", 0, 1, 1, 0, [(0, "no"), (1, "yes")])
        ],
        p =>
        {
            const double supply = 9;
            var (r1, r2, c, diode) = (p[0] * 1e3, p[1] * 1e3, p[2] * 1e-9, p[3] > 0.5);
            var tauH = (diode ? r1 : r1 + r2) * c;
            var tauL = r2 * c;
            var tHigh = Math.Log(2) * tauH;
            var tLow = Math.Log(2) * tauL;
            var period = tHigh + tLow;
            const int steps = 1600;
            var dt = 4 * period / steps;
            var t = new double[steps];
            var cap = new double[steps];
            var output = new double[steps];
            double v = 0;
            var high = false;
            for (var n = 0; n < steps; n++)
            {
                if (!high && v < supply / 3) high = true;
                else if (high && v > 2 * supply / 3) high = false;
                v = high ? v + (supply - v) * (1 - Math.Exp(-dt / tauH)) : v * Math.Exp(-dt / tauL);
                t[n] = (n + 1) * dt * 1000;
                cap[n] = v;
                output[n] = high ? supply : 0;
            }
            return new(
                [
                    new("Capacitor and output", "time (ms)", "V",
                    [
                        new("capacitor", t, cap), new("output", t, output, LabStyle.Dashed),
                        new("upper threshold", [0, t[^1]], [2 * supply / 3, 2 * supply / 3], LabStyle.Dots),
                        new("lower threshold", [0, t[^1]], [supply / 3, supply / 3], LabStyle.Dots)
                    ])
                ],
                [
                    new("Frequency", 1 / period >= 1000 ? F(1 / period / 1000, "0.##") + " kHz" : F(1 / period, "0.#") + " Hz"),
                    new("High time", F(tHigh * 1000, "0.##") + " ms"), new("Low time", F(tLow * 1000, "0.##") + " ms"),
                    new("Duty cycle", F(100 * tHigh / period, "0.#") + " %")
                ]);
        });

    private static Lab Sampling() => new("13.10", "Sampling and aliasing",
        "A tone is sampled. The samples cannot tell it from a lower tone: its alias.",
        "Start at 900 Hz sampled at 1000 Hz and listen to both. Then raise the sampling frequency past twice the tone.",
        [ new("Tone", "Hz", 50, 1900, 10, 900), new("Sampling frequency", "Hz", 500, 4000, 50, 1000) ],
        p =>
        {
            var (f, fs) = (p[0], p[1]);
            var alias = Math.Abs(f - fs * Math.Round(f / fs));
            var t = Linear(0, 0.02, 801);
            var n = Enumerable.Range(0, (int)Math.Floor(0.02 * fs + 1e-9) + 1).Select(k => k / fs).ToArray();
            const int rate = 22050;
            double[] Tone(double frequency) =>
                Enumerable.Range(0, rate).Select(k => 0.4 * Math.Cos(2 * Math.PI * frequency * k / rate)).ToArray();
            var ms = t.Select(x => 1000 * x).ToArray();
            return new(
                [new("Two signals, the same samples", "time (ms)", "V",
                [
                    new("tone", ms, t.Select(x => Math.Cos(2 * Math.PI * f * x)).ToArray()),
                    new("alias", ms, t.Select(x => Math.Cos(2 * Math.PI * alias * x)).ToArray()),
                    new("samples", n.Select(x => 1000 * x).ToArray(), n.Select(x => Math.Cos(2 * Math.PI * f * x)).ToArray(), LabStyle.Dots)
                ])],
                [
                    new("Half the sampling frequency", F(fs / 2, "0") + " Hz"), new("Frequency seen", F(alias, "0") + " Hz"),
                    new("Aliased", f > fs / 2 ? "yes" : "no")
                ])
            {
                Sounds = [new("The tone", Tone(f), rate), new("What the samples say", Tone(alias), rate)]
            };
        });

    private static Lab Pwm() => new("15.12", "Pulse width modulation",
        "A 400 V bridge compares a 50 Hz reference with a triangular carrier.",
        "Switch between bipolar and unipolar and look where the first large harmonics are. Then push m above 1.",
        [
            new("Modulation index m", "", 0.1, 1.5, 0.01, 0.8), new("Carrier", "Hz", 500, 5000, 50, 2000),
            new("Switching", "", 0, 1, 1, 0, [(0, "bipolar"), (1, "unipolar")])
        ],
        p =>
        {
            const double vdc = 400, f1 = 50;
            const int samples = 4096;
            var (m, fc, unipolar) = (p[0], p[1], p[2] > 0.5);
            var t = Enumerable.Range(0, samples).Select(k => k / (double)samples / f1).ToArray();
            var reference = t.Select(x => m * Math.Sin(2 * Math.PI * f1 * x)).ToArray();
            var v = t.Select((x, i) =>
            {
                var carrier = 4 * Math.Abs(x * fc % 1 - 0.5) - 1;
                var r = reference[i];
                return unipolar
                    ? vdc * ((r > carrier ? 1 : 0) - (-r > carrier ? 1 : 0))
                    : vdc * (r > carrier ? 1 : -1);
            }).ToArray();
            var spectrum = Enumerable.Range(1, 240).Select(h => Harmonic(v, h)).ToArray();
            var rms = Math.Sqrt(v.Average(x => x * x));
            var first = spectrum[0] / Math.Sqrt(2);
            var ms = t.Select(x => 1000 * x).ToArray();
            return new(
                [
                    new("Output voltage", "time (ms)", "V",
                        [new("output", ms, v), new("reference × 400", ms, reference.Select(r => r * vdc).ToArray())]),
                    new("Spectrum", "frequency (kHz)", "amplitude (V)",
                        [new("harmonics", Enumerable.Range(1, 240).Select(h => h * f1 / 1000).ToArray(), spectrum, LabStyle.Stems)])
                ],
                [
                    new("Fundamental", F(spectrum[0], "0") + " V"), new("m × 400 V", F(m * vdc, "0") + " V"),
                    new("Distortion before the filter", F(100 * Math.Sqrt(Math.Max(0, rms * rms - first * first)) / first, "0") + " %")
                ]);
        });

    private static Lab SolarCell() => new("16.2", "A solar cell and a module",
        "The single-diode model: short-circuit current 9.5 A and open-circuit voltage 0.645 V per cell at 1000 W/m² and 25 °C.",
        "Halve the irradiance: the current halves, the voltage hardly moves. Then heat the cell, and add series resistance.",
        [
            new("Irradiance", "W/m²", 100, 1200, 10, 1000), new("Cell temperature", "°C", -10, 80, 1, 25),
            new("Series resistance per cell", "mΩ", 0, 20, 0.5, 4),
            new("Cells in series", "", 1, 72, 1, 60, [(1, "1"), (36, "36"), (60, "60"), (72, "72")])
        ],
        p =>
        {
            var (g, tc, rsCell, cells) = (p[0], p[1], p[2] / 1000, p[3]);
            var isc = 9.5 + 0.0047 * (tc - 25);
            var voc = cells * (0.645 - 0.0021 * (tc - 25));
            var rs = cells * rsCell;
            var rsh = cells * 5;
            var a = 1.2 * cells * 1.380649e-23 * (tc + 273.15) / 1.602176634e-19;
            var i0 = (isc - voc / rsh) / (Math.Exp(voc / a) - 1);
            var light = isc * g / 1000;

            // Written in the diode voltage, so that nothing has to be solved.
            var points = Linear(-cells * 0.2, voc * 1.1, 3000)
                .Select(vd => { var i = light - i0 * (Math.Exp(vd / a) - 1) - vd / rsh; return (V: vd - i * rs, I: i); })
                .Where(point => point.V >= 0 && point.I >= 0)
                .ToArray();
            var v = points.Select(point => point.V).ToArray();
            var current = points.Select(point => point.I).ToArray();
            var power = points.Select(point => point.V * point.I).ToArray();
            var best = Array.IndexOf(power, power.Max());
            return new(
                [
                    new("Current", "V", "A", [new("I", v, current), new("maximum power", [v[best]], [current[best]], LabStyle.Dots)]),
                    new("Power", "V", "W", [new("P", v, power), new("maximum", [v[best]], [power[best]], LabStyle.Dots)])
                ],
                [
                    new("Maximum power", F(power[best], "0.##") + " W"), new("at", F(v[best], "0.###") + " V, " + F(current[best], "0.##") + " A"),
                    new("Fill factor", F(power[best] / (v[^1] * current[0]), "0.000"))
                ]);
        });
}
