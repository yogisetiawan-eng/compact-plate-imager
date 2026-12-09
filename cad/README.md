# CAD: Z flexure mechanism (Onshape FeatureScript)

`z_flexure_mechanism.fs` is the source of the **Z Flexure Mechanism** custom feature in the Onshape document
"Compact Plate Imager - Z Flexure" (Formulatrix > PERSONAL > Yogi > Yogi Setiawan).

Feature parameters:
- **Iteration**: `1 - PETG printed blades` (default) or `2 - 301 stainless 0.020 in blades`
- **Threaded holes**: `M3 heat-set inserts` (Ø4.0 holes, printed parts) or `M3 tapped` (Ø2.5 tap drill, machined aluminium)
- **Show optical column (reference)**: camera, CIL536 tube lens, turret and objectives as reference bodies

Iteration 1 has 40 parts, iteration 2 has 56 (adds 16 stiffeners). Blade levels at z 30 and 70 (40 mm apart), so the
upper blades stay clear of the objective turret over the full ±10 mm travel.

## Parts and how to make them

| Part | Qty | Make | Print orientation (PETG) |
|---|---|---|---|
| Base plate | 1 | print / 6 mm Al plate | flat |
| Side wall L, R (with outer-blade clamp blocks) | 2 | print / mill | on the outer face, blocks up |
| Back wall + pivot tongue | 1 | print / mill | on the outer face, tongue up |
| Motor mount (NEMA 11, pilot Ø22, M2.5 on 23 mm) | 1 | print | top plate down |
| Carrier body (lower plate, spines, corner posts, lever fin) | 1 | print | lower plate down |
| Carrier top plate (upper clamp blocks, lead-screw nut arm) | 1 | print / mill | upside down (blade face down) |
| Intermediate side L, R | 2 | print / mill | on the outer face |
| Intermediate tie (with lever tongue) | 1 | print | on the z = 68 face |
| Slaving lever 2:1 (two cheeks, slots on the carrier and intermediate pins) | 1 | print / laser-cut | on a cheek |
| Blade (PETG iteration) | 8 | print | flat, 100% infill, lines along the blade |
| Blade (301 iteration), 85 × 10 × 0.508 mm, 4 × Ø3.4 + 2 × Ø2.9 | 8 | laser / photo-etch | cut along the rolling direction, deburr |
| Stiffener a / b (301 iteration), 26 × 10 × 3 mm 6061, b tapped M2.5 | 16 | mill | — |
| Clamp bar, 15 × 10 × 3 mm, 2 × Ø3.4 | 16 | Al or steel bar (prefer metal) | — |

## Fasteners (M3 socket head unless noted)

| Joint | Fastener | Qty |
|---|---|---|
| Blade ends: clamp bar + blade into the block | M3 × 10 (PETG) / M3 × 8 (301) | 32 |
| Base to side walls, back wall, motor mount (from below, counterbored) | M3 × 10 | 13 |
| Back wall to side-wall ends (counterbored) | M3 × 12 | 4 |
| Carrier top plate to corner posts (counterbored) | M3 × 10 | 4 |
| Tie to intermediate sides (counterbored) | M3 × 8 | 4 |
| Flange nut to the carrier nut arm (Ø8 bore, 17 mm pitch; change to suit your nut) | M3 × 10 | 2 |
| Motor to motor mount | M2.5 × 6 | 4 |
| Stiffener sandwich (301 iteration) | M2.5 × 6 | 16 |
| Lever pins: press in the tongues (Ø2.9), run in the lever (Ø3.1 hole / slots) | Ø3 × 10 dowel | 3 |
| Module to the XY stage (Ø3.4 through, heads on top) | M3 | 4 |
| Heat-set inserts M3 (insert option): 32 clamp blocks + 27 frame/carrier/intermediate | M3 × 5.7 insert | 59 |

The slots let the carrier and intermediate pins slide along the lever as it rotates (±17.4°), so the 2:1 ratio holds
(z_carrier = 32·tanθ, z_intermediate = 16·tanθ) and the lever never fights the flexures.

## Iteration numbers

| | Iteration 1, PETG | Iteration 2, 301 spring temper 0.020 in |
|---|---|---|
| Blade | 95 × 10 mm printed strip: 15 mm clamp ends 3 mm, hinges 19.5 mm × 1.2 mm, middle 26 mm × 4 mm | 95 × 10 × 0.508 mm strip + 26 × 10 × 3 mm stiffeners both sides |
| Hinge stress at ±10 mm | 8 MPa (0.41% strain) | 332 MPa (design limit 350 MPa) |
| Support stiffness kept | 99% | 93% |
| Spring force at ±10 mm | 2.9 N (< 3.2 N column weight) | 21 N (preloaded anti-backlash nut or constant-force spring) |
| Lateral resonance | 42 Hz | 267 Hz |

Free blade length (65 mm) and therefore stress and stiffness are unchanged; the clamp ends grew from 10 to 15 mm for
two screws each. Tilt stiffness drops to (40/50)² = 0.64 of the 50 mm level spacing.
