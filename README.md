# Compact Plate Imager

A very compact, precision 3-axis XYZ stage for imaging SBS microplates from below, with a programmable LED array overhead. The plate stays fixed and the optics move underneath it. Built as a standalone module first, with a later install inside a CO2 incubator in mind.

**Interactive 3D model:** open `index.html` in a browser (it loads three.js from jsDelivr). Drive X, Y and Z, run a serpentine plate scan, click a well to go there, and switch brightfield, phase (DPC) and darkfield LED patterns. The same page also has the axis, LED and parts tables.

## At a glance

| | Layout C, straight (default) | Layout B, folded | Layout A, upright |
|---|---|---|---|
| Envelope incl. LED array (W × D × H) | 192 × 156 × 171 mm | 228 × 130 × 164 mm | 166 × 144 × 215 mm |
| Volume | ≈ 5.1 L | ≈ 4.9 L | ≈ 5.1 L |
| Optical path | Straight column (reference C); rails beside it, head cantilevered on an X beam | One 45° mirror in infinity space; lens and camera ride flat | Reference stack upright on the stage |
| Pick it for | Easiest alignment, no mirror | Smallest box, lowest height | Smallest footprint |

- **Optics (reference C):** RMS objective (PLN2X / RMS10X), C-mount 50 mm f/2.8 tube lens, Raspberry Pi HQ camera (IMX477). 10X: 0.56 µm/pixel, 2.26 × 1.70 mm field. 2X: 2.79 µm/pixel, 11.3 × 8.5 mm field.
- **X / Y:** 114 × 78 mm stroke (112 × 76 imaging), HIWIN MGN7 stainless guides, Ø6 × 2 mm C5 ball screws, NEMA 8 steppers on folded 1:1 GT2 belts. 0.625 µm per 1/16 microstep, 40 mm/s.
- **Z:** ±1.5 mm, compound double-parallelogram flexure driven by a NEMA 6 stepper, M3 × 0.5 screw and 1:4 wedge. 0.039 µm per 1/16 microstep. Only the objective moves.
- **LED array:** 59 × 45 RGB LEDs (APA102-2020 class), 2.5 mm pitch, 40 mm above the cells, lit LEDs driven fully on so the rolling-shutter camera sees no PWM bands. Green 525 nm by default.
- **Controller:** MCU + 3 × TMC5240, 24 V; LED patterns change between frames on the HQ camera's XVS pulse.

## Files

| Path | What |
|---|---|
| `index.html` | Interactive 3D model and spec sheet |
| `docs/design.md` | Design decisions, results and open items |
| `calc/sizing.py` | Sizing calculations behind the numbers (plain Python, no dependencies) |

Run `python3 calc/sizing.py` to reproduce travel, envelope, motor torque, Z flexure, move-time, error-budget, optics and LED-array figures.

## Open items

- Confirm NEMA 8 torque at 1200 rpm / 24 V from the torque curve (2.6× margin assumes half of holding torque).
- Check vignetting of the Layout B fold (objective-to-lens gap about 25 mm instead of 5 mm).
- Layout C: the head is cantilevered on one Y rail (0.07 N·m static); consider MGN9 or two blocks on Y and check settle time.
- Confirm the LED part's green wavelength and brightness; bench-check exposure times.
- Z ±1.5 mm covers one plate family; 24 mm blades give about ±2.7 mm at the same stress.
- CAD in Onshape.
