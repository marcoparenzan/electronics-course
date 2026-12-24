# Coverage of the reference book

Reference: *Practical Electronics for Inventors*, 4th edition (`D:\Books`). The course reinterprets it: the chapters are new, equation-led and run in three languages, and the lessons name no book. This table says, section by section, where the contents of the book are in the course. "Planned" parts are not written yet; numbers of planned chapters may change.

Status as of 2026-12-24 (parts 1-31 written; the parts 19-21, written without the book, go beyond it: transmission lines, RF, S-parameters, mixers, PLL).

| Book chapter | Contents | In the course | Gap |
|---|---|---|---|
| 2 Theory (2.1-2.10) | current, voltage, microscopic conduction, resistivity, insulators and semiconductors, heat and power, thermal resistance, wire gauges, grounds | 1.1-1.2, 5.1, 15.16 (heat), 22.1-22.4 | none (microscopic conduction 22.1, wire gauges 22.2, grounds 22.4) |
| 2 Theory (2.11-2.37) | circuits, laws, theorems, AC, capacitors, inductors, complex numbers, resonance, decibels, two-ports and filters, transients, Fourier, SPICE | parts 1-4, 11, 14 | none |
| 3 Components | wires, cables, connectors; batteries; switches; relays; resistors; capacitors; inductors; transformers; fuses and breakers | 1.2, 2.1-2.2, 3.8-3.9, 16.6, 22.2-22.3, 22.5-22.10 | none for the wires, cables, switches, relays, batteries, fuses, resistors and capacitors (connectors only as a contact and a cable; inductors and transformers: 2.2, 3.8-3.9, 20.1-20.3) |
| 4 Semiconductors | technology, diodes, transistors, thyristors, transient voltage suppressors, integrated circuits | parts 5-6 | SCS, UJT and four-layer diode as devices of their own; surgectors, gas tubes and avalanche-diode families beyond the TVS (SCR, triac, diac, phase control, TVS, varistor, PTC and ESD are in 23.1-23.5) |
| 5 Optoelectronics | photons, lamps, LEDs, photoresistors, photodiodes, solar cells, phototransistors, optoisolators, optical fibre | 5.5 (LEDs), part 16 (solar), 24.1-24.5, 24.7 (infrared remote control) | none for the photons, lamps, LEDs, photoresistors, photodiodes, phototransistors, optoisolators and fibre (24.1-24.5); displays: the LCD drive in 27.8, LED displays in 27.7 |
| 6 Sensors | general principles, temperature, proximity and touch, movement/force/pressure, chemical, light/radiation/magnetism/sound, GPS | 18.1-18.5 (NTC, bridge, noise, tolerance), 18.8 (calibration), 17.7 (a load-cell scale), 25.1-25.11 | none for the thermocouple, RTD, touch and proximity, strain, accelerometer, piezo, gas, Hall and reed, GPS, ultrasonic (25.8), IC temperature sensors (25.9), pressure (25.10), flow (25.11), microphones (part 14, 14.11); infrared (pyroelectric) detectors not as a chapter of their own |
| 7 Hands-on | safety, constructing circuits, multimeters, oscilloscopes, the laboratory | 26.1-26.8 (26.8: measuring a battery) | none for safety, multimeter, oscilloscope and probe, breadboard and printed-circuit parasitics, supply, generator and counter (as models); soldering technique, hand tools, logic and spectrum analysers not treated |
| 8 Op amps | theory, feedback, specifications, offsets, compensation, comparators, hysteresis, window comparator, level indicator, instrumentation amplifier | part 10 (10.11 single supply), 9.8-9.9 (capacitive load, output impedance), 18.2 | none for the window comparator and the level indicator (27.6) |
| 9 Filters | passive and active design, notch, integrated filters | parts 3, 11 (11.7 twin-T notch, 11.8 anti-aliasing), 19.8 (supply-rail LC filter) | none |
| 10 Oscillators and timers | RC, 555, VCO, Wien and twin-T, LC, crystal, microcontroller oscillators | 10.9, 12.8-12.14, 21.5 | LC and Wien oscillators if not in 10.9: check |
| 11 Power supplies | regulators, rectifiers, ripple, switchers, SMPS, packages | 5.4-5.7, part 15, 17.3, 23.7 (inrush), 31.5 (packages and their power), 31.6 (USB supply) | none |
| 12 Digital | basics, gates, combinational, logic families, powering and testing, sequential, counter ICs, shift registers, analogue/digital interfacing, displays, memory | 12.1-12.7, 12.16 (quadrature encoder), 27.1-27.9 | none for logic levels, speed and power, counters, shift registers and buses, memory, LED displays, LCD drive (27.8), analogue switches and multiplexers (27.9); other displays and converter ICs as parts not treated |
| 13 Microcontrollers | structure, example parts, development boards, Arduino, interfacing | 13.10-13.13 (sampling, digital control) | 28.1-28.6 (timers and PWM, ADC, interrupts, loads, power, fixed point); particular parts and boards not treated |
| 14 Programmable logic | FPGA, design entry, Verilog, modular design, simulation, VHDL | 29.1-29.5 (LUTs, adders and carry chains, registers and state machines, timing, testbenches); 29.6-29.7 (describing hardware, hierarchy and generate), 29.8 (synchronisers and metastability); the vendor tools not treated |
| 15 Motors | DC, speed and direction control, RC servos, steppers, kinds, driving, translators | 13.2, 15.11-15.12, 20.4-20.5, 20.7 (induction motor), 20.8 (electromagnet) | 30.1-30.3 (RC servos, kinds of stepper, drivers), 30.6 (DC motor and H-bridge), 30.8 (gear ratio); DC motor driver ICs not treated |
| 16 Audio | sound, microphones, amplifiers, preamplifiers, mixers, impedance matching, speakers, crossovers, driver ICs, audible devices, misc | part 14 (14.11 microphone preamplifier), 17.1-17.2 | 30.4-30.5 (mixers, matching and the constant-voltage line, speakers and audible devices), 30.7 (class-D amplifier); preamplifier and power-amplifier ICs not treated |
| 17 Modular electronics | ICs for everything, breakout boards, plug-and-play, open hardware | 31.1-31.6 (data sheets, choice of parts, modules and buses, modules or a custom board, packages, USB supply); particular boards and ecosystems not treated |

## Planned parts

- **22 Components and wiring** (written 2026-12-24, 22.1-22.10): conduction, wires and ampacity, cables and connectors, grounds and returns, switches and contact bounce, relays, batteries as components, fuses and breakers, real resistors, real capacitors. Not yet treated from chapter 3: inductors and transformers as parts (covered by 2.2, 3.8-3.9, 20.1-20.3), connector families beyond the contact.
- **23 Thyristors and protection** (written 2026-12-24, 23.1-23.5): SCR and latch, phase control, triac dv/dt and snubbers, TVS, varistor and PTC, ESD.
- **24 Light** (written 2026-12-24, 24.1-24.5): photons and lamps, LED drive, photoresistor/photodiode/transimpedance, phototransistor and optoisolator, fibre and laser diode. Displays are not treated.
- **25 Sensors in practice** (written 2026-12-24, 25.1-25.7): thermocouple, RTD, capacitive touch, strain/accelerometer/piezo, Hall and reed, gas, GPS. Ultrasonic distance added as 25.8. IC temperature sensor, pressure and flow added as 25.9-25.11. Not treated: pyroelectric.
- **26 Hands-on** (written 2026-12-24, 26.1-26.6): electrical safety, multimeter, oscilloscope and probe, prototyping parasitics, bench supply/generator/counter, printed circuit boards.
- **27 Digital in practice** (written 2026-12-24, 27.1-27.7): logic levels and margins, speed and power of CMOS, counters and dividers, shift registers and serial buses, memory, window comparator and level indicator, multiplexed LED displays.
- **28 Microcontrollers** (written 2026-12-24, 28.1-28.6): timers and PWM, ADC, interrupts and jitter, driving loads from a pin, power and sleep, fixed-point arithmetic. Not treated: particular parts and development boards, programming.
- **29 Programmable logic** (written 2026-12-24, 29.1-29.5): LUTs, adders and carry chains, registers and state machines, timing and pipelining, testbenches.
- **30 Motors and audio, completed** (written 2026-12-24, 30.1-30.5): RC servos, kinds of stepper, stepper drive, mixers, matching and audible devices.
- **31 Modular electronics** (written 2026-12-24, 31.1-31.4): data sheets, choice of parts, modules and buses, modules or a custom board.

The receiver chapters (noise figure, intermodulation, EMC) were written on 2026-12-24 as 21.6-21.9 and 18.6-18.7 (noise); the hardware-description chapters as 29.6-29.7; the extension of part 28 (clocks, supply, I2C, SPI, UART, RS-232, RS-485, debouncing, Ethernet, Wi-Fi) as 28.7-28.16.

A third extension (2026-12-24) added detail chapters inside parts 11, 17-20, 23, 24, 30 and 31: notch and anti-aliasing filters, a thermostat and a weighing scale from end to end, calibration, microstrip, supply-rail filtering, the induction motor, the electromagnet, inrush current, the infrared remote, class D, gear ratios, packages and USB supply.

A fourth extension (2026-12-24) added 9.8-9.9, 10.11, 12.16, 14.11, 21.10-21.11 (AM and FM, antennas and range), 25.9-25.11, 26.8, 27.8-27.9 and 29.8.
