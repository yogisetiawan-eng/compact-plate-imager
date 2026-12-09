# Compact Plate Imager

A very compact, precision 3-axis XYZ stage for imaging SBS microplates from below, with a programmable LED array overhead. The plate stays fixed and the optics move underneath it. Built as a standalone module first, with a later install inside a CO2 incubator in mind.

**Interactive 3D model:** open `index.html` in a browser (it loads three.js from jsDelivr). Drive X, Y and Z, run a serpentine plate scan, click a well to go there, and switch brightfield, phase (DPC) and darkfield LED patterns. The same page also has the axis, LED and parts tables.

## At a glance (v4)

| | Layout C, straight (default) | Layout A, upright |
|---|---|---|
| Envelope incl. LED array (W × D × H) | 192 × 159 × 167 mm | 166 × 152 × 211 mm |
| Volume | ≈ 5.1 L | ≈ 5.3 L |
| Arrangement | Straight optical column beside the rails; head on an X beam | Straight column stacked on the XY stage |

- **Optics:** RMS objectives (PLN2X / RMS10X) on a 2-position turret → 6 mm gap → industrial 2/3" 50 mm tube lens (Commonlands CIL536-F2.8 class) → Raspberry Pi HQ camera. Sample to camera board 114 mm, no mirror (Layout B was dropped: the objective-to-lens gap must stay 5–7 mm).
- **X / Y:** 114 × 78 mm stroke (112 × 76 imaging), HIWIN MGN7 stainless guides, Ø6 × 2 mm C5 ball screws, NEMA 8 steppers on folded 1:1 GT2 belts. 0.625 µm per 1/16 microstep, 40 mm/s.
- **Z:** ±1 mm flexure focus (gap 5–7 mm), NEMA 6 + M3 screw + 1:4 wedge, 0.039 µm per 1/16 microstep, holds with power off.
- **LED array:** 59 × 45 RGB LEDs (APA102-2020 class), 2.5 mm pitch, 40 mm above the cells; brightfield, phase (DPC) and darkfield patterns follow the objective.
- **Host:** Raspberry Pi 5; motion via 3 × TMC5240.

v4 folds in the IMAGER V3 optics study (industrial tube lens, gap rule, turret, sensor tilt ≤ 0.3°). Details in `docs/design.md`.

## Files

| Path | What |
|---|---|
| `index.html` | Interactive 3D model and spec sheet |
| `docs/design.md` | Design decisions, results and open items |
| `zflexure.html` | Interactive 3D model of the 20 mm travel Z flexure |
| `docs/z-flexure.md` | Z flexure concept, values and open items |
| `calc/z_flexure.py` | Z flexure sizing |
| `calc/sizing.py` | Sizing calculations behind the numbers (plain Python, no dependencies) |

Run `python3 calc/sizing.py` to reproduce travel, envelope, motor torque, Z flexure, move-time, error-budget, optics and LED-array figures.

## Open items

- Measure the PLN2X pupil position; bench-test the CIL536 (corner vs centre best focus).
- Confirm NEMA 8 torque at 1200 rpm / 24 V; Layout C Y-rail stiffness and settle time.
- Confirm the LED part's green wavelength and brightness; bench-check exposure and banding.
- CAD in Onshape.
