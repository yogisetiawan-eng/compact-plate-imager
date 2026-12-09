# CAD: Z flexure mechanism (Onshape FeatureScript)

`z_flexure_mechanism.fs` is the source of the **Z Flexure Mechanism** custom feature in the Onshape document
"Compact Plate Imager - Z Flexure" (Formulatrix > PERSONAL > Yogi > Yogi Setiawan).

Feature parameters:
- **Iteration**: `1 - PETG printed blades` (default) or `2 - 301 stainless 0.020 in blades`
- **Show optical column (reference)**: camera, CIL536 tube lens, turret and objectives as reference bodies

Parts: Frame, Carrier, Intermediate body, Slaving lever 2:1, 8 blades, 16 clamp bars, NEMA 11 and lead-screw placeholders
(+16 stiffener plates in iteration 2). Iteration 1: 30 parts; iteration 2: 46 parts.

| | Iteration 1, PETG | Iteration 2, 301 spring temper 0.020 in |
|---|---|---|
| Blade | 85 × 10 mm printed strip: ends 3 mm, hinges 19.5 mm × 1.2 mm, middle 26 mm × 4 mm | 85 × 10 × 0.508 mm strip + 26 × 10 × 3 mm stiffeners both sides |
| Hinge stress at ±10 mm | 8 MPa (0.41% strain) | 332 MPa (design limit 350 MPa) |
| Support stiffness kept | 99% | 93% |
| Spring force at ±10 mm | 2.9 N (< 3.2 N column weight) | 21 N (preloaded anti-backlash nut or constant-force spring) |
| Lateral resonance | 42 Hz | 267 Hz |

Print the PETG blades flat (blade plane on the bed, 100% infill, lines along the blade length) so bending strain runs along
the extrusion lines. Cut 301 blades with the blade length along the sheet's rolling direction and deburr the edges; round the
clamp edges (R ≥ 0.5 mm) where the hinges start.
