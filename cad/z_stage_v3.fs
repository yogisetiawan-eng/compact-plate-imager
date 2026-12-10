FeatureScript 3132;
import(path : "onshape/std/common.fs", version : "3132.0");

// Compact Plate Imager - Z stage v3: one printed flexure part with built-in travel stops, +-10 mm.
// One-sided folded compound parallelogram in the XZ plane, 54 mm deep (Y), the optical column passes
// through the carrier so the payload sits ON the flexure (no cantilever). Paired blades (2 per level).
// Carrier is a U open to the front; a separate lens mount slides in and bolts from the back.
// Fixed stops: the carrier ears hit the frame stubs at +-10.7 mm (both directions), part of the same print.
// NEMA 11 external lead-screw stepper sits face-down in a pocket on the top bar; its screw runs down through
// clearance holes at the blade mid-length (zero bending moment) to a nut on the carrier wing.
// Print the flexure lying on its back face (y = +27): blades are vertical walls, no supports.
// Version (material) sets blade thickness / length from printed-part data (Bambu TDS, 100 % infill, X-Y):
//   PETG     : E 1810 MPa, tensile 34 MPa (PETG HF)        -> t 0.6, L 42 mm
//   PETG-CF  : E 2460 MPa, tensile 35-59 MPa (PETG-CF)     -> t 0.6, L 48 mm
// Design limit for reversed bending of printed blades: <= ~10 MPa (~30 % of printed tensile strength).
// All dimensions mm. Column axis = Z at x = y = 0, nominal (Z = 0) position.

export enum StageMaterial
{
    annotation { "Name" : "PETG (blades 0.6 x 42 mm)" }
    PETG,
    annotation { "Name" : "PETG-CF (blades 0.6 x 48 mm)" }
    PETG_CF
}

function mkBox(context is Context, id is Id, c1 is Vector, c2 is Vector) returns Query
{
    fCuboid(context, id, { "corner1" : c1 * millimeter, "corner2" : c2 * millimeter });
    return qCreatedBy(id, EntityType.BODY);
}

function mkCyl(context is Context, id is Id, bottom is Vector, top is Vector, r is number) returns Query
{
    fCylinder(context, id, { "bottomCenter" : bottom * millimeter, "topCenter" : top * millimeter, "radius" : r * millimeter });
    return qCreatedBy(id, EntityType.BODY);
}

function Zh(x is number, y is number, lo is number, hi is number, d is number) returns map
{
    return { "ax" : "z", "x" : x, "y" : y, "lo" : lo, "hi" : hi, "d" : d };
}

function Xh(y is number, z is number, lo is number, hi is number, d is number) returns map
{
    return { "ax" : "x", "y" : y, "z" : z, "lo" : lo, "hi" : hi, "d" : d };
}

function Yh(x is number, z is number, lo is number, hi is number, d is number) returns map
{
    return { "ax" : "y", "x" : x, "z" : z, "lo" : lo, "hi" : hi, "d" : d };
}

function makeTools(context is Context, id is Id, specs is array) returns array
{
    var out = [];
    for (var i = 0; i < size(specs); i += 1)
    {
        const s = specs[i];
        var a;
        var b;
        if (s.ax == "z")
        {
            a = vector(s.x, s.y, s.lo);
            b = vector(s.x, s.y, s.hi);
        }
        else if (s.ax == "y")
        {
            a = vector(s.x, s.lo, s.z);
            b = vector(s.x, s.hi, s.z);
        }
        else
        {
            a = vector(s.lo, s.y, s.z);
            b = vector(s.hi, s.y, s.z);
        }
        out = append(out, mkCyl(context, id + ("t" ~ i), a, b, s.d / 2));
    }
    return out;
}

function partM(context is Context, id is Id, solids is array, specs is array, extra is array, name is string, col is Color, mat)
{
    const q = qUnion(solids);
    if (size(solids) > 1)
    {
        opBoolean(context, id + "u", { "tools" : q, "operationType" : BooleanOperationType.UNION });
    }
    var tools = makeTools(context, id + "h", specs);
    tools = concatenateArrays([tools, extra]);
    if (size(tools) > 0)
    {
        opBoolean(context, id + "c", { "tools" : qUnion(tools), "targets" : q, "operationType" : BooleanOperationType.SUBTRACTION });
    }
    setProperty(context, { "entities" : q, "propertyType" : PropertyType.NAME, "value" : name });
    setProperty(context, { "entities" : q, "propertyType" : PropertyType.APPEARANCE, "value" : col });
    if (mat != undefined)
    {
        setProperty(context, { "entities" : q, "propertyType" : PropertyType.MATERIAL, "value" : mat });
    }
}

annotation { "Feature Type Name" : "Z Stage v3", "Feature Type Description" : "Compact single-part printed Z flexure with built-in stops, +-10 mm" }
export const zStageV3 = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Version (material)" }
        definition.version is StageMaterial;

        annotation { "Name" : "Show optical column (reference)" }
        definition.showColumn is boolean;
    }
    {
        const cf = definition.version == StageMaterial.PETG_CF;

        // ---- printed-part material and blade sizing
        const t = 0.6;                         // blade thickness (two 0.3 mm lines, or Arachne)
        var L = 42;                            // blade free length
        // Materials: FeatureScript can only carry name + density, and a feature-set material blocks the
        // Custom material (E, Poisson, strength) assigned in the Part Studio, so the printed parts get their
        // full printed properties from "Edit material > Custom" in each Part Studio instead (see cad/README.md).
        const mat = undefined;
        var cFlex = color(0.95, 0.55, 0.15);
        var cMount = color(0.95, 0.75, 0.35);
        if (cf)
        {
            L = 48;
            cFlex = color(0.36, 0.37, 0.40);
            cMount = color(0.50, 0.51, 0.55);
        }
        const hb = t / 2;

        // ---- layout
        const W = 27;                          // half depth (Y): slab y -27..27, blade width 54
        const XC = 27;                         // carrier wall outer face (+x)
        const XCi = 23.2;                      // carrier U inner face (lens mount x +-23)
        const YB = 23.2;                       // carrier back wall inner face
        const XS = 28.5;                       // frame stub inner face
        const XR = 32.5;                       // blade root line
        const XT = XR + L;                     // truss inner face
        const XTo = XT + 5;                    // truss outer face
        const XP = XTo + 2;                    // post inner face
        const XPo = XP + 5;                    // post outer face
        const XM = XR + L / 2;                 // blade mid-length = lead-screw axis
        const p = 3.0;                         // blade pair spacing (centre to centre)
        const hg = p / 2 + hb;                 // pair half-height (1.8)
        const e = hg + 1.6;                    // ear half-height (3.4)
        const sStop = 10.7;                    // stop gap = travel limit
        const ZLo = 14.2;                      // lower outer pair
        const ZLi = ZLo + hg + sStop + e;      // lower inner pair (30.1)
        const ZUi = ZLi + 22;                  // upper inner pair (52.1)
        const ZUo = ZUi + e + sStop + hg;      // upper outer pair (68.0)
        const zTrB = ZLo - hg - 0.5;           // truss bottom
        const zTrT = ZUo + hg + 0.5;           // truss top
        const ZTB = zTrT + 5.35 + 1.6;         // top bar underside
        const ZTT = ZTB + 10;                  // top bar top (10 thick: carries the motor reaction)
        const zC0 = 21;                        // carrier / lens mount bottom
        const zC1 = 71;                        // carrier / lens mount top
        const zWg0 = 37.5;                     // nut wing (clears the blades over +-10.7 mm)
        const zWg1 = 42.5;

        const dIns = 4.0;
        const dC = 3.4;
        const dCB = 6.2;
        const cb = 3.2;

        // ================= FLEXURE MONOLITH (frame + blades + trusses + carrier + stops) =================
        var s = [];
        // frame
        s = append(s, mkBox(context, id + "fBase", vector(-XC, -W, 0), vector(XPo, W, 5)));
        s = append(s, mkBox(context, id + "fPost", vector(XP, -W, 0), vector(XPo, W, ZTT)));
        s = append(s, mkBox(context, id + "fTop", vector(XS, -W, ZTB), vector(XPo, W, ZTT)));
        s = append(s, mkBox(context, id + "fStL", vector(XS, -W, 4.5), vector(XR, W, ZLo + hg)));      // lower stub = lower stop face
        s = append(s, mkBox(context, id + "fStU", vector(XS, -W, ZUo - hg), vector(XR, W, ZTB + 0.5))); // upper stub = upper stop face
        // motor pocket walls on the top bar (NEMA 11, 28 mm square)
        s = append(s, mkBox(context, id + "fMw1", vector(XM - 17.2, -W, ZTT - 0.5), vector(XM - 14.2, W, ZTT + 14)));
        s = append(s, mkBox(context, id + "fMw2", vector(XM + 14.2, -W, ZTT - 0.5), vector(XM + 17.2, W, ZTT + 14)));
        // floating truss
        s = append(s, mkBox(context, id + "tr", vector(XT, -W, zTrB), vector(XTo, W, zTrT)));
        // carrier: U open to the front (-y), ears (blade roots + stop faces), nut wing
        s = append(s, mkBox(context, id + "cWp", vector(XCi, -W, zC0), vector(XC, W, zC1)));
        s = append(s, mkBox(context, id + "cWm", vector(-XC, -W, zC0), vector(-XCi, W, zC1)));
        s = append(s, mkBox(context, id + "cBk", vector(-XC, YB, zC0), vector(XC, W, zC1)));
        s = append(s, mkBox(context, id + "cEl", vector(XC - 0.5, -W, ZLi - e), vector(XR, W, ZLi + e)));
        s = append(s, mkBox(context, id + "cEu", vector(XC - 0.5, -W, ZUi - e), vector(XR, W, ZUi + e)));
        s = append(s, mkBox(context, id + "cWg", vector(XC - 0.5, -W, zWg0), vector(XM + 9, W, zWg1)));
        // blades: 4 pairs, 54 wide, overlapping 0.5 into roots and truss
        var k = 0;
        for (var zc in [ZLo, ZLi, ZUi, ZUo])
        {
            for (var dz in [-p / 2, p / 2])
            {
                s = append(s, mkBox(context, id + ("b" ~ k), vector(XR - 0.5, -W, zc + dz - hb), vector(XT + 0.5, W, zc + dz + hb)));
                k += 1;
            }
        }

        var mh = [];
        // lead-screw path: pilot recess + clearance in the top bar, holes at blade mid-length
        mh = append(mh, Zh(XM, 0, ZTT - 2.5, ZTT + 1, 22.4));
        mh = append(mh, Zh(XM, 0, ZTB - 1, ZTT + 1, 8));
        for (var zc in [ZLo, ZLi, ZUi, ZUo])
        {
            mh = append(mh, Zh(XM, 0, zc - hg - 1, zc + hg + 1, 12.5));    // screw / nut body passes, zero-moment point
        }
        // nut on the wing: bore + 2 x M3 thread-forming holes for the flange (match your nut)
        mh = append(mh, Zh(XM, 0, zWg0 - 1, zWg1 + 1, 10.5));
        mh = append(mh, Zh(XM, -7.5, zWg0 - 1, zWg1 + 1, 2.6));   // M3 thread-forming (bore too close for inserts)
        mh = append(mh, Zh(XM, 7.5, zWg0 - 1, zWg1 + 1, 2.6));
        // motor clamp: 2 x M3 set screws through the -x pocket wall (inserts)
        for (var y in [-9, 9])
        {
            mh = append(mh, Xh(y, ZTT + 8, XM - 18, XM - 13.5, dIns));
        }
        // lens mount screws from the back of the carrier (counterbored), access holes for the clamp screws
        for (var pt in [[-12, 30], [12, 30], [-12, 62], [12, 62]])
        {
            mh = append(mh, Yh(pt[0], pt[1], YB - 1, W + 1, dC));
            mh = append(mh, Yh(pt[0], pt[1], W - cb, W + 1, dCB));
        }
        for (var z in [30, 62])
        {
            mh = append(mh, Xh(-23, z, -XC - 1, -XCi + 1, 7));
        }
        // module mounting: M3 inserts from below
        for (var pt in [[-22, -22], [-22, 22], [XPo - 3, -22], [XPo - 3, 22]])
        {
            mh = append(mh, Zh(pt[0], pt[1], -1, 4, dIns));
        }
        partM(context, id + "mono", s, mh, [], "Z stage v3 flexure (single part, stops built in)", cFlex, mat);

        // ================= LENS MOUNT (slides into the carrier U from the front) =================
        var lh = [];
        lh = append(lh, Zh(0, 0, zC0 - 1, 39.5, 36.2));
        lh = append(lh, Zh(0, 0, 39.4, zC1 + 1, 30.2));
        for (var z in [30, 62])
        {
            lh = append(lh, Xh(-23, z, -24, 14, dC));
            lh = append(lh, Xh(-23, z, -24, -23 + cb, dCB));
            lh = append(lh, Xh(-23, z, 14, 24, dIns));
        }
        for (var pt in [[-12, 30], [12, 30], [-12, 62], [12, 62]])
        {
            lh = append(lh, Yh(pt[0], pt[1], 17, 24, dIns));
        }
        const slit = mkBox(context, id + "slit", vector(-0.75, -28, zC0 - 1), vector(0.75, -17.5, zC1 + 1));
        partM(context, id + "lm", [mkBox(context, id + "lmB", vector(-23, -W, zC0), vector(23, 23, zC1))],
            lh, [slit], "Lens mount", cMount, mat);

        // ================= BOUGHT PARTS (placeholders) =================
        const cBlack = color(0.1, 0.1, 0.12);
        partM(context, id + "mot", [mkBox(context, id + "motB", vector(XM - 14, -14, ZTT), vector(XM + 14, 14, ZTT + 32)),
                    mkCyl(context, id + "motP", vector(XM, 0, ZTT - 2), vector(XM, 0, ZTT + 0.5), 11)],
            [], [], "NEMA 11 external lead-screw stepper (placeholder)", cBlack, undefined);
        partM(context, id + "scr", [mkCyl(context, id + "scrC", vector(XM, 0, 8), vector(XM, 0, ZTT - 2), 3)], [], [],
            "Lead screw (placeholder)", color(0.6, 0.6, 0.65), undefined);
        partM(context, id + "nut", [mkCyl(context, id + "nutF", vector(XM, 0, zWg1), vector(XM, 0, zWg1 + 3.4), 8.9),
                    mkCyl(context, id + "nutB", vector(XM, 0, zWg0 - 7), vector(XM, 0, zWg1 + 0.5), 5.1)],
            [], [], "Lead nut, anti-backlash (placeholder)", color(0.75, 0.6, 0.3), undefined);

        if (definition.showColumn)
        {
            const cRef = color(0.2, 0.2, 0.22);
            partM(context, id + "rCam", [mkBox(context, id + "cam", vector(-19, -19, 17), vector(19, 19, 18.6))], [], [], "REF HQ camera", color(0.12, 0.5, 0.25), undefined);
            partM(context, id + "rCm", [mkCyl(context, id + "cmount", vector(0, 0, 18.6), vector(0, 0, 39.5), 18)], [], [], "REF C-mount body", cRef, undefined);
            partM(context, id + "rLens", [mkCyl(context, id + "lens", vector(0, 0, 39.5), vector(0, 0, 80), 15)], [], [], "REF tube lens CIL536", cBlack, undefined);
            partM(context, id + "rTur", [mkCyl(context, id + "turret", vector(-13, 0, 82.5), vector(-13, 0, 86), 27)], [], [], "REF turret", cRef, undefined);
            partM(context, id + "rO10", [mkCyl(context, id + "obj10", vector(0, 0, 86), vector(0, 0, 120.4), 10)], [], [], "REF RMS10X", cRef, undefined);
            partM(context, id + "rO2", [mkCyl(context, id + "obj2", vector(-26, 0, 86), vector(-26, 0, 125.2), 10)], [], [], "REF PLN2X", cRef, undefined);
        }
    }, { version : StageMaterial.PETG, showColumn : true });
