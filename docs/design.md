# Compact 3-axis stage for SBS plate imaging — design v4 (2026-12-09)

Interactive 3D model: `index.html` (claude.ai artifact "Compact Plate Imager"; live page on GitHub Pages).

## What changed in v4 (from the IMAGER V3 optics study)
- Tube lens: industrial 2/3" 50 mm lens, Commonlands CIL536-F2.8 class (Ø30 × 40.5 mm, 64 g, ≈$149). 100% corner light, whole 96-well in one 2X frame with ≈0.9 mm margin. Upgrade if 10X corners must be sharp: Fujinon CF50ZA-1S (1.1", +28 mm).
- Optical stack (z = 0 at well bottom): objective shoulder −45, lens front −51, flange −91.5, sensor −109, camera board back −114. Sample → board back 114 mm (was 118.5).
- Objective-to-lens gap 6 mm nominal, 5–7 mm across focus: 10X mid-field sharpness drops with gap (Strehl 0.71 → 0.48 from 4.5 to 10.5 mm). So Z focus stroke is ±1 mm, and Layout B (front fold, gap ≈25 mm) is dropped.
- Two-objective turret (PLN2X + RMS10X, 180° apart on a 58 mm disc) rides the Z flexure; centre 15 mm off-axis so it adds no width. Small stepper + spring ball detent (<10 µm switching repeatability, as in V3).
- Sensor tilt ≤ 0.3°, depth of focus at the sensor ±23 µm: screw-together C-mount, lens focus ring locked near infinity, focus with the objective.
- Host: Raspberry Pi 5 on edge against the −x wall (dead zone in Layout C); CSI flat-flex service loop to the moving camera.
- LED array kept (not a display): only lit LEDs draw power (a display backlight burns 8–15 W), no PWM banding. Added: wider disk near the well edge for the meniscus; flat-field per session through a blank plate with medium; 2X DPC in tiles.

## Layouts, envelope incl. LED array
- C, straight (default): 192 × 159 × 167 mm, ≈5.1 L. Camera board 3 mm above the base; X rails on side ledges at lens height; X beam rides them; head on a side-mounted Y rail; X motor folded at +x end; Y motor under the beam; Z motor on a +y shelf; turret toward −x over the beam.
- A, upright: 166 × 152 × 211 mm, ≈5.3 L. Column stacked on the XY stage, motors in a 22 mm bay; turret toward +y.
- B, folded: dropped in v4 (gap rule).
- For reference, the V3 concept: 263 × 235 × 202 mm, ≈12.5 L.

## Axes
- X: 114 mm stroke (112 imaging), HIWIN MGN7, Ø6×2 C5 ball screw, NEMA 8 folded 1:1 GT2 belt. 0.625 µm per 1/16 µstep.
- Y: 78 mm stroke (76 imaging), same drive. Layout C: head cantilevered (0.07 N·m static on the Y block) → MGN9 or two blocks.
- Z: ±1 mm, compound double-parallelogram flexure (0.2 × 10 × 18 mm 17-7PH blades, 179 MPa), NEMA 6 + M3 × 0.5 + 1:4 wedge, 0.039 µm per 1/16 µstep; holds with power off (no heat). ≥8× torque margin with turret + objectives (180 g assumed). Voice coil (V3 proposal) is the alternative for fast sweep stacks, at the cost of holding current.
- Per-well image autofocus (rails and plate are not flat to ±4 µm over 100 mm).

## Optics and camera
- 10X: 0.56 µm/px, field 2.26 × 1.70 mm. 2X: 2.79 µm/px, field 11.3 × 8.5 mm.
- Green light by default; white LED + ≈490 nm long-pass also usable with the industrial lens.

## LED array
- 59 × 45 RGB LEDs (APA102-2020 class), 2.5 mm pitch, 40 mm above the well bottom; lit LEDs fully on (no PWM in exposure).
- 10X: brightfield σ 0.5 (13 LEDs), DPC half-disks (≈24 each), darkfield NA 0.28–0.40 (76). 2X: brightfield disk r 9.5 mm (45); DPC in tiles.

## Open items
- Measure the PLN2X pupil position (not published; decides 2X quality with the 2/3" lens).
- Bench-test the CIL536: corner vs centre best focus ≤ ≈70 µm (2X), ≤ ≈4 µm (10X).
- Confirm NEMA 8 torque at 1200 rpm / 24 V; Layout C Y-rail stiffness and settle time.
- Confirm LED green wavelength/brightness; bench-check exposure and banding with the HQ.
- CAD in Onshape.
