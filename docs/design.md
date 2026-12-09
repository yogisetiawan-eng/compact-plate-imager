# Compact 3-axis stage for SBS plate imaging — design v3 (2026-12-09)

Interactive 3D model: `index.html` in this repo (also on claude.ai as "Compact Plate Imager").

## Architecture
- Plate fixed on a deck; inverted optics move underneath on stacked X/Y; Z moves only the objective (infinity space to tube lens).
- Optics = reference C: RMS objective (PLN2X / RMS10X, 45 mm parfocal) + C-mount 50 mm f/2.8 tube lens + HQ camera (IMX477), ~117 mm sample-to-sensor. Layout A matches C (gap 6.5 mm at mid-Z, 5 mm at Z −1.5). Layout B adds a 45° mirror, stretching the objective-to-lens gap to ~25 mm: vignetting not yet checked.
- Illumination: programmable LED array above the plate (v2; replaced the edge-lit light guide).
- Standalone module first; incubator install later (stainless MGN guides chosen with that in mind).

## Layouts, envelope incl. LED array
- C, straight (team proposal, default in the model): 192 × 156 × 171 mm, ~5.1 L. Camera near the floor, lens and objective in one straight column (reference C, no mirror). X rails on side ledges at lens height; an X beam rides them; head cantilevered on a side-mounted Y rail on the beam; X motor folded at the +x end, Y motor hanging under the beam, Z motor on the -x side. 44 mm shorter than A at about the same volume; X rails ~78 mm below the sample (Abbe 7.5 µm per 20 arcsec); head moment on the Y block 0.07 N·m static.
- B, folded: 228 × 130 × 164 mm, ~4.9 L. Smallest volume; mirror alignment and fold vignetting to check.
- A, upright: 166 × 144 × 215 mm, ~5.1 L. Smallest footprint.
- (Before the LED array: B 141 mm tall, A 192 mm.)

## Axes
- X: 114 mm stroke (112 imaging), 2× HIWIN MGN7H, Ø6×2 C5 ball screw, NEMA 8 folded 1:1 GT2 belt. 10 µm/full step, 0.625 µm at 1/16.
- Y: 78 mm stroke (76 imaging), 2× MGN7C, same drive, motor rides on X carriage.
- Z: ±1.5 mm, compound double-parallelogram flexure (0.2×10×18 mm 17-7PH blades, 268 MPa at full stroke), NEMA 6 + M3×0.5 screw + 1:4 wedge: 0.039 µm per 1/16 µstep.
- Controller: MCU + 3× TMC5240, 24 V.

## LED array
- 59 × 45 = 2,655 RGB LEDs, 2.5 mm pitch, 145 × 110 mm, centred on travel; LED faces 40 mm above well bottom (0.0625 NA per LED step).
- APA102-2020 class, lit LEDs fully on (colour 255, global 31) → no PWM in exposure (rolling shutter). SK9822 class if current-based dimming is needed. Avoid WS2812 (≈430 Hz PWM).
- Green ~525 nm default (sharpest, half of Bayer pixels); red ~630 nm for gentle time-lapse.
- 10X patterns: brightfield σ 0.5 disk (13 LEDs, r 5.2 mm); DPC 4 half-disks σ 1 (~24 LEDs each, r 10.3 mm); darkfield NA 0.28–0.40 (76 LEDs). 2X: brightfield disk r 9.5 mm (45 LEDs) for the full field; darkfield NA 0.08–0.15; no DPC at 2X.
- Pattern changes between frames on the HQ camera XVS pulse; 4 SPI chains (~5 ms full update).
- 10X green: Rayleigh 1.28 µm vs 0.79 µm green-pixel sampling (slightly under Nyquist); a monochrome IMX477 would fix that.

## Sizing results (see `calc/sizing.py`)
- Torque need X 5.7 / Y 4.9 mNm vs ~15 mNm assumed usable at 1200 rpm (margin 2.6× / 3.1×).
- 9 mm well step 0.245 s; 96-well, 1 image/well: ~31 s (55 s with 0.25 s AF per well).
- 10X: 0.56 µm/px, FOV 2.26 × 1.70 mm. 2X: 2.79 µm/px, FOV 11.3 × 8.5 mm.
- XY accuracy ~19 µm raw, ~7 µm after grid-slide map; repeatability ~1.9 µm RSS (assumed component values).

## Open items
- Confirm NEMA 8 torque at 1200 rpm / 24 V from the torque curve.
- Check vignetting of the Layout B fold (objective-to-lens gap ~25 mm).
- Layout C: Y rail stiffness under the cantilevered head (MGN9 or two blocks); settle time.
- Confirm LED green wavelength and brightness on the chosen part; bench-check exposure times.
- Z ±1.5 mm covers one plate family; 24 mm blades give ~±2.7 mm if mixing plate types.
- CAD in Onshape next.
