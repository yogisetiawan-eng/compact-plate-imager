# Z flexure, 20 mm travel (2026-12-09)

Interactive model: `zflexure.html` (claude.ai artifact "Z Flexure 20 mm"). Sizing: `calc/z_flexure.py`.

## Concept
- The flexure lifts the whole optical column (camera, CIL536-class tube lens, 2-objective turret), so the objective-to-lens gap stays 6 mm at any Z.
- Each side (±x) has a folded compound parallelogram: outer stage frame → intermediate body, inner stage folded back intermediate body → carrier. Two blade levels 50 mm apart. Each stage takes ±5 mm; their arc errors cancel.
- Reinforced leaf springs (hinges λ = 1/6 of length, middle 5× thicker): plain blades keep only 2–8% of support stiffness at 5 mm deflection; reinforced keep 70–90% (JPE axial-stiffness formula).
- A 2:1 slaving lever on a cross-spring pivot forces each intermediate body to move exactly half (removes its free mode, keeps the cancellation).
- Soft flexure + gravity preload: spring force ≤ column weight, so the lead-screw nut is always loaded downward (no backlash).

## Values
| | Ti-6Al-4V monolithic EDM (recommended) | 17-7PH blades + stiffeners (prototype) |
|---|---|---|
| Blade | 40 × 15 mm, hinges 6.7 mm × 0.15 mm, middle 0.75 mm | hinges 0.10 mm, stiffener 0.5 mm |
| Hinge stress at ±10 mm | 192 MPa | 230 MPa |
| Support stiffness kept | 84% | 70% |
| Z stiffness | 0.25 N/mm (2.5 N at ±10 mm) | 0.13 N/mm |
| Lateral stiffness | 2,345 / 22,600 N/mm (424 / 1,318 Hz) | 2,797 / 22,500 N/mm |
| Arc error | 375 µm per stage, ≈4 µm residual with 1% mismatch | same |
| Drive | NEMA 8 + M4 × 0.5 lead screw, anti-backlash nut, 1.2 mNm | same |
| Step | 2.5 µm full, 0.16 µm at 1/16 | same |

Moving mass 0.33 kg and design stress 300 MPa are assumptions to confirm.

## Integration into Layout C
- Head at the flexure level ≈96 × 92 mm (was 44 × 58); unit height +10 mm (camera floor clearance at Z = −10).
- Hard stops at ±10.5 mm; home sensor at −10 mm; optional ATOM DX-class encoder.

## Open items
- FEA of the hinge (stress concentration at the hinge-to-middle transition; use generous fillets).
- Confirm Ti-6Al-4V fatigue data for wire-EDM surfaces (recast layer lowers fatigue; plan a skim cut or etch).
- Tilt over stroke target ≤ 6 arcmin (10X field within DOF); measure on the first part.
