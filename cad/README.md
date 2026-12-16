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

---

# Prototype: monolithic Z flexure (`z_flexure_prototype.fs`)

Part Studio **"Z Prototype (monolithic)"** in the same Onshape document, feature **Z Flexure Prototype**
(parameters: print material PETG-CF / PETG, blade thickness, show optical column). Same ±10 mm travel.

**Material: PETG-CF (default).** Blades 0.6 mm thick (set in the feature; 0.8 mm for plain PETG). With a Bambu-class
PETG-CF (E ≈ 2.46 GPa X-Y): 9.6 MPa / 0.39% strain at ±10 mm, ±1.5 N spring → nut load 2.1–5.1 N, always down.
With a high-modulus grade (E ≈ 4.9 GPa): 19 MPa, ±3.1 N, still always down. Print the monolith on its back face so
the blades bend along the extrusion lines (CF Z-modulus is about half the X-Y value); hardened 0.4 mm nozzle; check
the slicer shows each blade as a continuous wall. Flex one test blade ±5 mm a few hundred times before the full print.
Material is assigned to the printed parts (PETG-CF 1.30 g/cm³): monolith 0.139 kg solid.

Concept: one planar, symmetric, folded compound parallelogram printed as a single PETG part, standing 30 mm behind
the column (profile in XZ, 16 mm deep in Y). Frame, 8 blades (48 × 16 × 0.8 mm), 2 floating trusses and the carrier
(column clamp + nut arm) are one body; no blade clamps, no slaving lever. Motor sits face-down on an L bracket at the
front-right, beside the column.

| | v2 multi-part (Part Studio 1, PETG) | Prototype (monolithic) |
|---|---|---|
| Made parts | 35 (11 printed structure + 8 blades + 16 clamp bars) | **4** (flexure monolith, lens mount, motor bracket, Z stopper) |
| Fasteners | ~67 screws, 59 inserts, 3 dowels | **13 screws, 13 inserts** |
| Envelope (x × y × z) | 116 × 150 × 80 mm (1.39 L) | 150 × 74 × 100 mm, motor to z 106 (1.18 L); footprint −36% |
| Blades | reinforced (1.2 mm hinges, 4 mm middle), 65 mm free | plain, 48 mm free: 0.6 mm PETG-CF / 0.8 mm PETG |
| Stress at ±10 mm | 8 MPa (0.41%) | 9.6 MPa (0.39%) PETG-CF 0.6 mm / 10.9 MPa (0.52%) PETG 0.8 mm |
| Z stiffness | 0.285 N/mm | 0.15 N/mm PETG-CF 0.6 mm / 0.31 N/mm PETG 0.8 mm |
| Nut load (3.6 N column + carrier) | always down | 2.1–5.1 N (PETG-CF) / 0.5–6.7 N (PETG), always down → plain nut |
| Support stiffness kept at full travel | 99% | ≈60% (plain blades) |
| Intermediate body | slaved 2:1 by lever | floating trusses (sit at half travel by symmetry) |
| End stops | none | retrofit Z stopper under the motor bracket: ±10.5 mm on the carrier arm; built-in ear stops at ±11.5 mm as last backup |
| Column | passes through the stage centre | clamped in a split nose 36 mm in front of the flexure: static pitch sag ≈0.12° (constant, shim out) |

Print: lying on the back face (y = 46), PETG, 0.4 mm nozzle, blades = 2 perimeters, thin-wall detection on,
footprint 150 × 100 mm, 74 mm tall, no supports. The Ø36 bore prints as a horizontal hole; the clamp slit sits at its top.

Lens mount (separate, swappable): split clamp (Ø36.2 C-mount body below z 39.5, Ø30.2 tube lens above, 2 × M3 × 35
across the slit). **Carrier interface, keep it for any future mount:** a 16 mm wide key standing 3 mm proud of the
flexure (front face y = 27, z 23.5–71) fits a 16.3 mm groove in the mount's back face; 3 × M3 × 20 from the back of the
carrier (x = 0; z = 30, 48, 64; counterbored) into heat-set inserts in the mount. Print the mount standing on its bottom
face (bore vertical).

Z stopper (separate, red, **retrofit**: fits the already printed flexure and motor bracket, no new holes or tabs):
it hangs under the motor-bracket plate, clamped by the same 4 motor screws (now M2.5 × 10, heads counterbored into
the stopper). Upper stop: the arm top meets the stopper plate at +10.5 mm (a Ø24 hole clears the lead nut and its
screws). Lower stop: a jaw in front of the nut reaches 5 mm under the arm's front edge and meets it at −10.5 mm.
At ±10.5 mm the 0.6 mm PETG-CF blades see ≈0.41% strain; the built-in ear stops at ±11.5 mm stay as a last backup.
Both stops act on the printed arm, not on the nut, so they don't depend on which nut you buy. Sized for a
stalled-motor push (~90 N: jaw ≈13 MPa, post ≈10 MPa), but set the motor current low and use soft limits.
Print it lying on its x = 23 side face (plate, post and jaw all start on the bed). Assembly "Z Prototype assembly"
holds the 13 parts of the prototype Part Studio, fixed in their modelled positions.

Bought: NEMA 11 external lead-screw stepper (~34 mm body, 1 mm lead or finer, Ø6 screw ≥ 60 mm) with flange nut
(nut bore Ø10.5 and 2 × M3 at 15 mm in the arm: match your nut); 2 × M3 × 35 column clamp, 2 × M3 nut, 2 × M3 × 12
bracket (from below), 4 × M2.5 × 10 motor (through the Z stopper and bracket); 3 × M3 × 20 lens mount; 13 × M3 heat-set inserts (2 clamp, 3 lens mount, 2 nut, 2 bracket, 4 mounting from below).

---

# Z stage v3: compact single-part flexure with built-in stops (`z_stage_v3.fs`)

Part Studios **"Z Stage v3 - PETG"** and **"Z Stage v3 - PETG-CF"** (feature **Z Stage v3**, parameter *Version
(material)*). Same ±10 mm travel. Two printed parts: the flexure (frame, 8 blades, truss, carrier, stops and motor
pocket in one print) and the lens mount.

What changed against the prototype:
- **Load on the flexure, not in front of it.** The column passes through the carrier (a U open to the front), so
  the lens/camera weight no longer twists the flexure out of its plane. That is what made the prototype sag when
  the lens mount went on. One-sided folded compound parallelogram, 54 mm deep blades, paired (2 per level).
- **Stops built into the print.** The carrier ears hit the frame stubs at ±10.7 mm in both directions: no extra
  part, no adjustment, the blades can never be overbent.
- **More compact.** Motor sits face-down in a pocket on the top bar; its lead screw runs through Ø12.5 holes at
  the blade mid-length (zero bending moment) to the nut on a carrier wing between the blade levels.

| | Prototype (monolithic) | v3 PETG | v3 PETG-CF |
|---|---|---|---|
| Printed parts | 3 + stopper | **2** | **2** |
| Envelope x × y × z | 150 × 74 × 106 mm (1.18 L) | 114 × 54 × 119 mm (0.73 L) | 120 × 54 × 119 mm (0.77 L) |
| Footprint | 11 100 mm² | 6 160 mm² (−45 %) | 6 450 mm² (−42 %) |
| Blades | 8 × 48 × 16 × 0.6 | 8 × 42 × 54 × 0.6 (paired) | 8 × 48 × 54 × 0.6 (paired) |
| Blade stress ±10 / at stop ±10.7 | 9.6 / – MPa | 9.2 / 9.9 MPa | 9.6 / 10.3 MPa |
| Z stiffness | 0.15 N/mm | 0.57 N/mm | 0.52 N/mm |
| Sag of a 3.6 N column with the nut off | ≈24 mm | 6.3 mm | 6.9 mm |
| Out-of-plane load moment | column 36 mm in front of the blades | none (column centred) | none |
| Travel stops | separate stopper part | built in, ±10.7 mm | built in, ±10.7 mm |

Envelope without the turret, which overhangs the free side to x = −40 in every version.

Printed-part material properties used (Bambu TDS, ISO 527 specimens printed at 100 % infill; blades bend in X-Y):

| | PETG (PETG HF) | PETG-CF |
|---|---|---|
| Density | 1280 kg/m³ | 1250 kg/m³ |
| Young's modulus X-Y / Z | 1810 / 1540 MPa | 2460 / 1340 MPa |
| Tensile strength X-Y / Z | 34 / 23 MPa | 35–59 / 29–38 MPa (TDS V3 / V2) |
| Poisson's ratio | 0.38 (typical PETG, not in TDS) | 0.38 (assumed) |
| Blade design limit (reversed bending) | ≤ 10 MPa (≈30 % of X-Y tensile) | ≤ 10 MPa |

These are assigned in Onshape as a **Custom material** on the flexure and lens mount in each Part Studio (density,
Poisson's ratio, Young's modulus X-Y, tensile yield = ultimate = X-Y tensile strength), so mass properties and Onshape
Simulation use printed values. FeatureScript can only set a name and density, and a feature-set material blocks the
custom one, so the feature itself sets none. Values are for Bambu filaments; other brands differ (PETG 1.5–2.1 GPa).

Print: flexure on its back face (y = +27), 100 % infill (stiffness and the material values above assume it),
0.4 mm nozzle, blades as 2 × 0.3 mm lines (Arachne), PETG-CF needs a hardened nozzle; lens mount standing on its
bottom face. Bed footprint: PETG 114 × 101 mm (x × z, incl. the motor pocket walls), 54 mm tall; PETG-CF 120 × 101 mm.

Bought: NEMA 11 external lead-screw stepper (≈32 mm body, Ø6 screw ≥ 80 mm), **anti-backlash** flange nut (the
paired blades make the spring force, ±5–6 N, larger than the column weight at the bottom of travel, so the nut load
reverses); 2 × M3 thread-forming for the nut flange, 2 × M3 set screws for the motor pocket, 4 × M3 × 12 lens mount
(from the back), 2 × M3 × 35 lens clamp (through the access holes in the −x carrier wall), 4 × M3 mounting from below;
heat-set inserts: 2 motor pocket, 4 lens-mount back, 2 clamp, 4 mounting.

## Z stage v4 (`z_stage_v4.fs`, Part Studios "Z Stage v4 - PETG" / "Z Stage v4 - PETG-CF")

Same flexure as v3 (0.6 mm blades, 42 mm PETG / 48 mm PETG-CF, fixed stops at ±10.7 mm), with three changes:

1. **Separate motor mount plate.** The 4 mm plate drops into a 1 mm pocket on the frame top bar and is held by 4 × M3 × 8 screws, with washers, into M3 × 4 short heat-set inserts. The plate's holes are Ø5, and the pocket is 1 mm wider on each side. Together they let the plate shift about ±0.8 mm in any direction, so the lead screw can be lined up with the nut. The NEMA 11 bolts to the plate on the bench (4 × M2.5 × 8 from below; the heads sit in Ø5.5 clearance pockets in the top bar). There are no pocket walls or set screws any more, and the printed flexure is 85 mm tall instead of 101 mm.
2. **Side-mounted nut block.** The lead nut bolts to a small block on the bench (2 × M3 thread-forming, Ø2.6, ±7.5 mm on the y axis, flange flush in a Ø18.4 × 3.6 recess; adapt the block to your nut). The block slides into the carrier wing from the open front, guided by two rails with 0.05 mm clearance. Its 4 mm front flange then bolts to the wing's front face with 2 × M3 × 12 screws put in horizontally from the front, into Ø2.6 thread-forming holes. The bolted joint leaves no play, and every nut fastener can be reached from the front.
3. The inner blade pairs are 2 mm further apart (wing 7.6 mm thick). The wing clears the blades by at least 1.4 mm at the stops. The motor top is at z ≈ 120.

Onshape interference check (flexure, nut block, motor plate, lens mount, motor) in both versions: no interferences.

**Assembly:** push the nut block (with nut) in from the front and fit its 2 side screws → drop the motor, with its plate and screw, in from the top → turn the screw by hand until it threads through the nut → with the plate screws just snug, run the carrier through its full travel so the screw centres itself → tighten the plate → slide in the lens mount.

**Blade thickness and sag:** the carrier alone (~55–60 g) on 0.57 N/mm (PETG) hangs about 1 mm with nothing holding it. That is the flexure's stiffness in the travel direction, and the lead screw takes it out. Making the blades thicker at the same stress needs longer blades, and the stiffness only grows as t^1.5:

| t (PETG) | L | k_z | free sag, carrier only | stress at stop |
|---|---|---|---|---|
| 0.6 | 42 | 0.57 N/mm | 1.0 mm | 9.9 MPa |
| 0.7 | 45.4 | 0.72 N/mm | 0.8 mm | 9.9 MPa |
| 0.8 | 48.5 | 0.88 N/mm | 0.65 mm | 9.9 MPa |
| 0.8, L 42 | 42 | 1.35 N/mm | 0.4 mm | 13.2 MPa (too high) |

**Materials:** Custom materials are set on all 4 printed parts, using the same values as v3.

**Print:** lay the flexure on its back face (y = +27) with no supports. Print the nut block flat and the motor plate with its top face down.

### v4 drive: Dings non-captive actuator (default), flexure unchanged

The feature has a **Drive** parameter. **Non-captive** is the default; **External** gives the earlier motor-on-top version. **The drive choice never changes the flexure.** Yose has printed it, with the ±17 mm plate pocket, 4 top-bar inserts, motor-screw head pockets and no hole in the base. Only the block in the wing and the bought parts change.

- **Motor:** Dings 11N2110R4-137SMSEC-FMX-002. From the Dings catalog: size 11 non-captive, 1.8°, 1.0 A, 33.35 mm body, 117 g, 4 × M2.5 tapped 2.5 mm deep minimum on a 23 mm square, Ø22 × 1.5 pilot. Screw: Ø4.77, lead 5.08 mm, so 0.0254 mm per full step (1.6 µm at 1/16 microstepping). Length 137 mm, with an M3×0.5 × 6 mm end. The rear encoder housing is assumed to be 16 mm long.
- **Layout:** the motor sits face-down on the same 4 mm top-bar plate (the plate is unchanged), held by 4 × M2.5 × **6**. The motor and nut stay still and the screw moves with the carrier, M3 end down. The nut block is replaced by a **screw clamp block**: the same slot, rails and 2 side screws, plus one M3 × 40 clamp screw from the front that grips the lead screw through a split. That also stops the screw turning, which a non-captive drive needs.
- **Heights with the full 137 mm screw:**
  - Screw bottom 17 mm at mid travel (6.3 at the lower stop, just above the base; there's no hole in the base, so it can't go lower).
  - Motor face 88.25, motor top 121.6, encoder top about 137.6.
  - Screw tip 154 at mid travel, up to 165 at the upper stop.
  - If the screw tip or encoder is in the plate's path (plate underside about 131), cut the screw to about 85 mm from the plain end. The tip then stays inside the encoder (109–131).
- **Assembly:**
  1. Bolt the motor to the plate on the bench.
  2. Slide the clamp block in from the front and fit its 2 side screws. Leave the clamp screw loose.
  3. Put the plate on the top bar with its screws snug.
  4. Turn the screw down through the motor, M3 end first, through the top bar, blades and clamp block, until its end is about 12 mm above the base top with the blades straight.
  5. Tighten the clamp screw from the front.
  6. Run the full travel, then tighten the plate.

## Objective turret (`objective_turret.fs`, feature "Objective Turret" in both v4 Part Studios)

This is a passive two-position turret for the Thorlabs RMS10X (10X, NA 0.25, WD 10.6) and the Olympus PLN2X (2X, NA 0.06, WD 5.8). Both have a 45 mm parfocal length, so the shoulders sit at z 86 and both focus at about 131. There is no motor.

- **Pivot:** at (−21, 0), clear of the Ø30 tube lens. Two MR105ZZ bearings sit back-to-back in the turret hub on an ISO 7379 Ø5 × 10 shoulder screw (M4) that screws into an M4 insert in the base. A wave washer under the head removes the play, and a 0.6 mm shim sits under the lower inner race.
- **Objectives:** both are 21 mm from the pivot and the turret rotates 90° between them. Each sits in a printed RMS seat: tap it 0.800"-36, or press in an RMS adapter.
- **Positions:** the tail carries a Ø5 × 2.5 N52 magnet flush in each side face. In each position, a magnet pulls the tail onto a hardened Ø3 × 14 dowel at r 27 (pressed into the base). Any stop error is scaled by 21/27 at the objective.
- **Switching:** a Ø3 pin on the XY plate carriage runs along Y at x = −44.3 in a parking band outside the imaging range. It enters the open slot of the fork (z 121–126, on the post), and the slot turns the turret 90°. The pin leaves the slot exactly as the tail reaches the other stop. Moving −Y switches 10X → 2X; moving +Y switches 2X → 10X. Coming from the wrong side, the pin is blocked, so the firmware picks the direction from the current objective (2X and 10X images are easy to tell apart).
- **Latch option (feature parameter "Latch"):** *Magnets* (above), or *Spring ball plungers*. The spring version has no magnets. Two M4 ball spring plungers (Ø2.5 ball, about 5–8 N, e.g. GN 615 or Misumi) screw up from below into M4 inserts in the base, 3.5° beside each tail position: the 10X plunger at r 17 and the 2X plunger at r 21. Different radii mean neither ball crosses the other groove during a switch. Each ball presses into a Ø2 × 0.4 groove under the tail whose centre is 0.3 mm further from the stop than the ball, so the spring pushes the tail onto its stop and the stop still sets the position. A 30° lead-in ramp under each tail edge cams the free ball down as the tail swings over it. Set each plunger so its ball stands 0.85 mm above the base top at full stroke (0.25 mm above the turret face), then lock it with a jam nut. The detent model (6 N, no friction) gives about 56 N·mm to unlatch 10X and 68 N·mm to unlatch 2X (the magnets give about 54 N·mm). The peak load on the pin is about 72 N·mm, where the free ball climbs its ramp, so roughly 2–3 N at the pin. The Part Studio "Z Stage v4 - PETG (spring turret)" shows this version.
- **Latch option *Over-centre toggle spring*:** one compression strut pushes the turret both ways. A hardened Ø3 crank pin is pressed into a new Ø21 boss under the turret, 8 mm from the pivot (at 180° in the 10X position). A Ø3 anchor dowel is pressed into the base 21 mm from the pivot at 225°. Between them, in a pocket in the base top, sits the strut: cap A with a Ø2 guide rod, a compression spring (OD 4.6, wire 0.6, free length 15, about 1.9 N/mm, solid length 7.5 or less) and cap B. Each cap has a vertical half-round cradle that sits on its pin, so the turret drops onto the strut from above. Compress the strut, place it, then lower the turret. The strut is shortest at 45° of travel (dead centre), so below 45° the spring pushes the turret onto the 10X stop and above 45° onto the 2X stop. The model (no friction) gives about 50 N·mm into each stop and a peak of 59 N·mm for the pin to overcome before dead centre (about 1.5–2.5 N at the pin). The spring is 11.4 mm long (7 N) at the stops and 8 mm (13 N) at dead centre. The crank pin stays 22 mm from the optical axis, clear of the tube lens. The Part Studio "Z Stage v4 - PETG (toggle turret)" shows this version; its interference check is clean in both positions apart from the press fits.
- **Mounting:** the base bolts to the lens mount top with 4 × M3 × 12 into M3 inserts at (16, −21), (16, 19), (−12, −21), (−12, 19). Those holes are new in the lens mount, and an already-printed lens mount can be drilled Ø4 × 6 for the inserts. The flexure is not changed.
- **Checks:** the interference check is clean in both positions, apart from the stop dowels' press fit and the Z-drive placeholders.
- **Simulation:** `docs/turret-sim/index.html`, a top-view kinematics simulation using the same geometry, with a Magnets / Spring ball plungers / Over-centre toggle switch and, for the spring versions, their torque against turret angle.

## Pi HQ camera mount (`pi_hq_camera_mount.fs`, feature "Pi HQ Camera Mount")

For the imported instrument in Part Studio **"X-Y-Optics Assembly"** (Y is up), where the feature is inserted
("Pi HQ Camera Mount 1", camera and lens shown as REF bodies). Replaces the old horizontal camera, SM1 tube lens and
fold mirror: the Raspberry Pi HQ camera (CS mount + C-CS adapter) and a C-mount tube lens stand straight up under
the objective turret, centred where the objectives sit when switched in: **x 85.0, z -5.0** (PLN2X centre in the
model; the RMS10X sits 31 mm further -z, so one 31 mm slider stroke puts it at the same spot).

### v9: lowered 10 mm more, 3-point pitch / roll (current)

- Lens top now y 70 (22 mm under the objectives plate): below the objectives belt-clamp SHCS (y 73.7) and the laser
  break-out board parts (y 71.4), so a fatter real lens no longer hits them. HQ board underside y -2, carrier y -6..-2,
  shelf y -15.5..-9. Feature parameter renamed `lensTopGap` (default 22).
- Pitch / roll: 3 push-pull screw pairs, no springs (Yose: no separate springs; parts in PLA, which creeps, so
  nothing relies on a constant elastic preload). PUSH: 3x M3 x 12 SHCS in hex nuts pocketed in the carrier underside,
  tips on the shelf top, set the 3 mm carrier-shelf gap at (74, -31), (96, -31), (82, +22). PULL: 3x M3 x 18 SHCS +
  DIN 125 M3 washers through the carrier slots into square nuts under the shelf at (81, -31), (89, -31), (91, +22)
  clamp the carrier onto the push tips. Pitch about +-1.6 deg, roll about +-3.9 deg; the slots still give
  x -1..+0.5, z -3..+1. Only the push-nut pocket roofs are bridged.
- Carrier is now a solid 6 mm frame (Yose: remove the thin floor ribs, thicker for stiffness): 39 x 39 straight-through
  opening under the board, solid corner blocks with the 4 HQ holes, 4.5 mm walls at -x / +x (carrier x 61-109, back
  block trimmed to x 59). Shelf 2 mm lower (top y -11, underside -17.5). Pull screws M3 x 18, push screws M3 x 12.
- Adjust: loosen the pull screw next to a corner, turn its push screw, re-tighten the pull screw. Re-check the pull
  screws after a few days (PLA settles under the clamp load).

### v8: lowered 10 mm

Everything below the flange (shelf, carrier, camera, lens) is 10 mm lower for more turret clearance; the bolt holes
on the Z plate are unchanged. Lens front now **12 mm** under the objectives plate (was 2), HQ board underside y 8,
carrier y 4 .. 8, shelf y -2.5 .. 4. Feature parameter "Lens front to objectives plate gap" (default 12).
FE (`calc/run_fea_v8.py`, 1.25 mm mesh): 90.9 Hz (z), 118.8 Hz (x), lens-top sag 5, -16, 24 um.
The Y timing belt (y 9.2 .. 15.2, z -8.6 .. 6.5) now runs through the HQ board / ring level and the back block,
so the base rework has to reroute it. The Y-stage base plate is hidden in the model now.

### v7: support-free camera carrier

The carrier is now one flat 4 mm plate (y 14 .. 18) lying on the shelf top. **Print it face-down on its flat
underside (the face that sits on the shelf): no supports, no overhangs, no bridges.** Everything grows straight up:
the pocket under the HQ board (1.5 mm floor, 2.5 mm board-back clearance) and the 22 mm through window open to the
top, the 4 bosses are plain columns, the 4 clamp slots and the M2.5 pilot holes are vertical. 5.4 cm3.

- Adjustment unchanged: x -1 .. +0.5, z -3 .. +1. The slot ends (4.5 x 7.0 mm) are now the hard stops (M3 shank
  3.0); the shelf opening stays as clearance under the window.
- Clamp: 4 x M3 x 12 + DIN 9021 M4 washers (OD 12) into the square nut traps under the bracket shelf (the bracket
  prints deck-down, so the nut traps open onto the bed).
- Bracket unchanged from v6.

### v6: 72 mm stack, simplified bracket

Same heights and carrier as v5 (below). The bracket is now plain blocks, for tool access and easy printing:
flange + 6.5 mm deck with the carrier opening, a solid **spine** along -z (z -72.5 .. -40) and a solid **back block**
behind the camera (x 54 .. 63.5), both 12 mm above the deck (top y 26), and **one solid wedge** from the flange to the
deck (6.5 mm bores give the hex key a path to the two lower flange screws). No ribs, no gussets and no front wall:
the 4 carrier clamp screws are open from above and from the front (+x).

FE (`calc/run_fea_v6w.py`, PETG, 130 g camera stack, 1.25 mm mesh): first modes **92 Hz (z), 122 Hz (x)**,
lens-top sag 5, -15, 24 um, plastic 108 g. Same mesh without the wedge: 33 Hz, so the wedge stays.
(v5 ribbed version at 1 mm mesh: 49.5 / 70 Hz.)

### v5: 72 mm camera stack

The C mount is extended with a 3D printed part, so the stack from the carrier face (HQ board underside) to the lens
front is **72 mm** (was 61). The lens front stays 2.0 mm under the objectives plate (y 92), so everything drops 11 mm:
HQ board underside y 18, shelf y 7.5 .. 14. Feature parameters: stack height, lens-to-plate gap, lens body diameter.

- The Y stage base is ignored for now (Yose): at this height the shelf sits 2 mm into the Y-stage base plate (top y
  9.5), across the Y timing belt (y 9.2 .. 15.2, z -8.6 .. 6.5) and over base screws and the X axis flag. Nothing
  else (Z carriage, turret, laser parts) is touched: checked against all 510 parts.
- The clamp screws moved from the +x end to the -z / +z sides, so nothing of the mount is beyond x 109.5 (v4: 118.5).
  Carrier: two 5 mm ears with 4.9 x 7.4 slots, 4 x M3 x 12 + DIN 9021 M4 washers (OD 12), nut traps at
  (x 74 / 96, z -31) and (x 88 / 100, z +22). Adjustment unchanged: x -1 .. +0.5, z -3 .. +1.
- Turret clearance: unchanged from v4 (the lens body is the limit; below y 42 the new stack is no wider than v4).
- Stiffness (voxel FE, `calc/run_fea_v5.py`, PETG, camera + lens + printed extension 130 g): first modes
  **49.5 Hz (z), 69.8 Hz (x)** (v4: 53.4 / 89.4), lens-top sag 11, -40, 70 um, plastic 96 g.

### v4 (previous, 61 mm stack)

Two printed parts (v4):

- **Bracket** (orange). Bolts to the +x face of the **Z plate** (Z carriage) with the 4 existing M3 SHCS of the
  lower -z ML9 rail block, at (y, z) = (43.5, -65.6), (43.5, -50.6), (70.5, -65.6), (70.5, -50.6). Replace the
  M3 x 8 with **M3 x 20**, one at a time: heads sit on the 6 mm flange. Ribbed box shelf (6.5 mm deck, ribs up to
  y 40 at z -43.5/-40, -72.5/-69, -32.5/-29, a low rib at z 17.5..20, an end wall at x 114.5..117.5) and two
  triangular gussets from the flange, placed between the rail-block screw heads so a hex key still reaches them.
  4 square M3 nut traps underneath at (x 85 +- 27.5, z -19 / +9).
- **Camera carrier** (blue). Drops into the shelf opening; HQ bosses (30 x 30, M2.5 x 8 thread-forming into 2.2
  pilots, 4 mm standoff) and two ears on the shelf. **Lateral adjustment: x -1 .. +0.5 mm, z -3 .. +1 mm** (walls of
  the opening are hard stops). Clamp with 4 x M3 x 10 + DIN 9021 M5 washers (OD 15) through 9.4 mm ear holes.
- Lens front at y 90 with a 40.5 mm (CIL536-class) lens: 2.0 mm under the objectives plate, constant for any focus
  or turret position (camera and turret both ride the Z carriage).

### Y-axis clearance

The whole Z stage rides the Y carriage along x; the fixed Y belt idler passes under the shelf. Its M5 countersunk
screw (head top y 20.2, z -6.1 .. 3.9) runs in a relief band (z -7.5 .. 5.5) where shelf and carrier undersides are
at y 21.5: **1.3 mm** clearance. The idler flange bearing (top y 17.3) is **1.2 mm** under the shelf. Z only moves up
from the modelled position, so these only grow. Alternative if more margin is wanted: an M5 x 16 idler screw.

### Turret switching clearance

Real tessellated part shapes (0.7 mm sampling), every slider-mounted part swept over the whole rail (-1 .. +49 mm
in z), against lens, adapter, HQ, carrier and bracket:

| Moving part | Nominal | Worst in adjustment range |
|---|---|---|
| Objectives plate / 2X spacer / screw heads under the plate | 2.0 mm (lens front) | 2.0 mm |
| Laser break-out board standoff (M3 x 5) | 1.8 mm | 1.5 mm (x +0.5) |
| Objectives belt clamp screw (SHCS M3 x 8, head toward lens) | 2.0 mm | 1.0 mm at x -1: **swap for BHCS M3 x 8** (about 2.5 mm) |
| Laser distance sensor mount | 2.6 mm | 1.6 mm (z +1) |
| Laser break-out board mount and its screws | 2.5 mm | 2.0 mm |
| Objectives belt clamp | 5.0 mm | >= 3.5 mm |
| Everything else | >= 2.7 mm | >= 2.7 mm |

In x the 30 mm lens sits in a 33.6 mm gap between the belt clamp screw and the laser break-out board standoff, which
is why the x range is small. More x travel needs a slimmer lens or removing the laser break-out board.

### Stiffness (voxel FE, `calc/hq_mount_fea.py`, `calc/run_fea_v4.py`)

PETG (E 1.81 GPa), camera + lens 115 g, flange fixed around the 4 screws.

| | v3 | v4 |
|---|---|---|
| First modes (lens top direction) | 21.8 Hz (z), 30.7 Hz (x) | **53.4 Hz (z), 89.4 Hz (x)** |
| Gravity sag at lens top (x, y, z) | 283, -259, 373 um | 11, -39, 72 um |
| Plastic mass | 45 g | 82 g |

PETG-CF (E about 2.5 GPa) gives about 62 / 104 Hz and 27 % less sag. Not modelled: the HQ board itself (the lens is
carried on a 1.4 mm PCB by 4 M2.5 screws), which will lower the real first mode somewhat.

- Remove: Camera and Lens assembly, both SM1 1" tubes and retaining rings, the SM1 focusing tube parts (still in
  the imported model).
- Print the bracket deck-down (shelf underside on the bed; the relief band bridges 13 mm), carrier plate-down; no supports.
  PETG or PETG-CF, 4 walls, >= 40 % infill.
