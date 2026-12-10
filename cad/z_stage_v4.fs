FeatureScript 3132;
import(path : "onshape/std/common.fs", version : "3132.0");

// Compact Plate Imager - Z stage v4 (from v3): +-10 mm, built-in fixed stops, 4 printed parts.
// Changes from v3:
//  1. Motor mount is its own part: a 4 mm plate that drops into a 1 mm locating pocket on the frame top bar
//     (4 x M3 + washers into short heat-set inserts; Ø5 holes and a 1 mm wider pocket give +-0.8 mm float
//     to line the lead screw up with the nut before tightening). The NEMA 11 bolts to the plate on the bench (4 x M2.5 from below,
//     heads sit in clearance pockets in the top bar), so the motor clamp no longer needs set screws.
//  2. The lead nut bolts to a small "nut block" on the bench. The block slides into a slot in the carrier wing
//     from the open front (-y), guided by two rails, and is side-mounted: its front flange bolts to the wing's
//     front face with 2 x M3 x 12 screws driven horizontally from the front (bolted joint = no play). All nut
//     fasteners are reachable from the front; nut-specific holes live on the cheap block, not on the flexure.
//  3. Inner blade pairs 2 mm further apart so the thicker wing (7.6 mm) clears the blades at the stops.
// Blades unchanged (0.6 mm): sag of the free carrier under its own weight (~1 mm) is the travel-direction
// stiffness doing its job; the lead screw holds position. See cad/README.md for the thickness trade-off.
// Print the flexure lying on its back face (y = +27): blades are vertical walls, no supports.
//   PETG     : E 1810 MPa, tensile 34 MPa (PETG HF)        -> t 0.6, L 42 mm
//   PETG-CF  : E 2460 MPa, tensile 35-59 MPa (PETG-CF)     -> t 0.6, L 48 mm
// Drive (default): Dings 11N2110R4-137SMSEC-FMX-002 non-captive actuator, size 11, 33.35 mm body + rear encoder
// (assumed 16 mm), Ø4.77 screw, lead 5.08 mm (0.0254 mm per full step), 137 mm screw, M3x0.5 x 6 end. Motor and
// nut are static, hung face-up under the base on a 4 mm plate (4 x M3 from below, Ø5 float holes); the screw
// moves with the carrier and is gripped by a split clamp block in the wing (clamp screw from the front).
// All dimensions mm. Column axis = Z at x = y = 0, nominal (Z = 0) position.

export enum DriveType
{
    annotation { "Name" : "Non-captive, motor under base (Dings 11N2110R4-137)" }
    NONCAPTIVE,
    annotation { "Name" : "External lead screw, motor on top" }
    EXTERNAL
}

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


annotation { "Feature Type Name" : "Z Stage v4", "Feature Type Description" : "Printed Z flexure with built-in stops, separate motor mount and slide-in nut block, +-10 mm" }
export const zStageV4 = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Version (material)" }
        definition.version is StageMaterial;

        annotation { "Name" : "Drive" }
        definition.drive is DriveType;

        annotation { "Name" : "Show optical column (reference)" }
        definition.showColumn is boolean;
    }
    {
        const cf = definition.version == StageMaterial.PETG_CF;
        const nc = definition.drive == DriveType.NONCAPTIVE;

        // ---- blade sizing (printed-part data, see header); materials assigned as Custom in the Part Studio
        const t = 0.6;
        var L = 42;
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
        const W = 27;
        const XC = 27;
        const XCi = 23.2;
        const YB = 23.2;
        const XS = 28.5;
        const XR = 32.5;
        const XT = XR + L;
        const XTo = XT + 5;
        const XP = XTo + 2;
        const XPo = XP + 5;
        const XM = XR + L / 2;                 // lead-screw axis = blade mid-length (zero bending moment)
        const p = 3.0;
        const hg = p / 2 + hb;                 // 1.8
        const e = hg + 1.6;                    // 3.4
        const sStop = 10.7;
        const ZLo = 14.2;
        const ZLi = ZLo + hg + sStop + e;      // 30.1
        const ZUi = ZLi + 24;                  // 54.1 (v3: +22)
        const ZUo = ZUi + e + sStop + hg;      // 70.0
        const zTrB = ZLo - hg - 0.5;
        const zTrT = ZUo + hg + 0.5;
        const ZTB = zTrT + 5.35 + 1.6;         // top bar underside
        const ZTT = ZTB + 6;                   // top bar top
        const ZPB = ZTT - 1;                   // motor plate sits in a 1 mm locating pocket
        const ZMF = ZPB + 4;                   // motor face (plate 4 mm)
        const zC0 = 21;
        const zC1 = 71;
        const zW0 = (ZLi + ZUi) / 2 - 3.8;     // wing 7.6 thick, centred between the inner pairs
        const zW1 = zW0 + 7.6;

        // nut block / slot
        const BX = 11.2;                       // block half width (x)
        const GI = 9.7;                        // groove inner face (block)
        const YBE = 12;                        // block back end (slot end) y
        const SX = BX + 0.1;                   // slot half width
        const RI = GI + 0.1;                   // rail inner edge
        const XW1 = XM + SX + 5.7;             // wing far end (wall carries the far side-mount screw)
        const zWm = (zW0 + zW1) / 2;
        const xS1 = XM - 15;                   // side-mount screw, near side
        const xS2 = XM + SX + 2.85;            // side-mount screw, far side (centre of the far wall)

        // non-captive drive: motor face-up under the base
        const ZF = -4;                         // motor face (plate z -4..0)
        const LM = 33.35;                      // Dings 11-2110 body length
        const LE = 16;                         // rear encoder housing (assumed, measure yours)
        const SB = -40;                        // screw bottom at mid travel (stays inside motor + encoder)
        const SLen = 137;                      // screw length incl. 6 mm M3 end

        const dIns = 4.0;
        const dC = 3.4;
        const dCB = 6.2;
        const cb = 3.2;

        // ================= FLEXURE MONOLITH =================
        var s = [];
        s = append(s, mkBox(context, id + "fBase", vector(-XC, -W, 0), vector(XPo, W, 5)));
        s = append(s, mkBox(context, id + "fPost", vector(XP, -W, 0), vector(XPo, W, ZTT)));
        s = append(s, mkBox(context, id + "fTop", vector(XS, -W, ZTB), vector(XPo, W, ZTT)));
        s = append(s, mkBox(context, id + "fStL", vector(XS, -W, 4.5), vector(XR, W, ZLo + hg)));
        s = append(s, mkBox(context, id + "fStU", vector(XS, -W, ZUo - hg), vector(XR, W, ZTB + 0.5)));
        s = append(s, mkBox(context, id + "tr", vector(XT, -W, zTrB), vector(XTo, W, zTrT)));
        s = append(s, mkBox(context, id + "cWp", vector(XCi, -W, zC0), vector(XC, W, zC1)));
        s = append(s, mkBox(context, id + "cWm", vector(-XC, -W, zC0), vector(-XCi, W, zC1)));
        s = append(s, mkBox(context, id + "cBk", vector(-XC, YB, zC0), vector(XC, W, zC1)));
        s = append(s, mkBox(context, id + "cEl", vector(XC - 0.5, -W, ZLi - e), vector(XR, W, ZLi + e)));
        s = append(s, mkBox(context, id + "cEu", vector(XC - 0.5, -W, ZUi - e), vector(XR, W, ZUi + e)));
        s = append(s, mkBox(context, id + "cWg", vector(XC - 0.5, -W, zW0), vector(XW1, W, zW1)));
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
        // top bar: Ø8 screw clearance, M3 inserts for the motor plate, clearance pockets for the motor screw heads
        mh = append(mh, Zh(XM, 0, ZTB - 1, ZTT + 1, 8));
        if (nc)
        {
            mh = append(mh, Zh(XM, 0, -1, 6, 8));                                   // screw through the base
            for (var sx in [-12, 12])
            {
                for (var sy in [-22, 22])
                {
                    mh = append(mh, Zh(XM + sx, sy, -1, 4.5, dIns));             // M3 x 4 insert, plate from below
                }
            }
            for (var sx in [-11.5, 11.5])
            {
                for (var sy in [-11.5, 11.5])
                {
                    mh = append(mh, Zh(XM + sx, sy, -1, 3, 5.5));                // motor screw heads
                }
            }
        }
        for (var sx in (nc ? [] : [-12, 12]))
        {
            for (var sy in [-22, 22])
            {
                mh = append(mh, Zh(XM + sx, sy, ZTB - 1, ZPB + 0.5, dIns));     // M3 x 4 short insert
            }
        }
        for (var sx in (nc ? [] : [-11.5, 11.5]))
        {
            for (var sy in [-11.5, 11.5])
            {
                mh = append(mh, Zh(XM + sx, sy, ZPB - 3, ZTT + 1, 5.5));
            }
        }
        for (var zc in [ZLo, ZLi, ZUi, ZUo])
        {
            mh = append(mh, Zh(XM, 0, zc - hg - 1, zc + hg + 1, 12.5));
        }
        // lens mount screws from the back, clamp-screw access holes
        for (var pt in [[-12, 30], [12, 30], [-12, 62], [12, 62]])
        {
            mh = append(mh, Yh(pt[0], pt[1], YB - 1, W + 1, dC));
            mh = append(mh, Yh(pt[0], pt[1], W - cb, W + 1, dCB));
        }
        for (var z in [30, 62])
        {
            mh = append(mh, Xh(-23, z, -XC - 1, -XCi + 1, 7));
        }
        for (var pt in [[-22, -22], [-22, 22], [XPo - 3, -22], [XPo - 3, 22]])
        {
            mh = append(mh, Zh(pt[0], pt[1], -1, 4, dIns));
        }
        // side-mount screws for the nut block: M3 thread-forming into the wing front face
        for (var xs in [xS1, xS2])
        {
            mh = append(mh, Yh(xs, zWm, -W - 1, -W + 10, 2.6));
        }
        // extra cutters: motor-plate locating pocket, nut-block slot (guide rails left in the wing)
        var ex = [];
        if (!nc)
        {
            ex = append(ex, mkBox(context, id + "pk", vector(XM - 17, -W - 1, ZPB), vector(XM + 17, W + 1, ZTT + 1)));   // +-1 mm float in x (y open)
        }
        ex = append(ex, mkBox(context, id + "slL", vector(XM - SX, -W - 1, zW0 - 1), vector(XM + SX, YBE + 0.1, zW0 + 1.05)));
        ex = append(ex, mkBox(context, id + "slM", vector(XM - RI, -W - 1, zW0 + 0.9), vector(XM + RI, YBE + 0.1, zW0 + 3.1)));
        ex = append(ex, mkBox(context, id + "slU", vector(XM - SX, -W - 1, zW0 + 2.95), vector(XM + SX, YBE + 0.1, zW1 + 1)));
        partM(context, id + "mono", s, mh, ex, "Z stage v4 flexure (single part, stops built in)", cFlex, mat);

        // ================= NUT BLOCK (slides into the wing from the front) =================
        var nh = [];
        var ng = [];
        if (nc)
        {
            // split clamp on the lead screw: slit in the y = 0 plane toward +x, M3 clamp screw from the front
            nh = append(nh, Zh(XM, 0, zW0 - 1, zW1 + 1, 4.9));
            nh = append(nh, Yh(XM + 7, zWm, -W - 5, -0.3, 3.4));
            nh = append(nh, Yh(XM + 7, zWm, 0.3, YBE - 1, 2.6));               // M3 x 40 clamp screw, thread-forming
            ng = append(ng, mkBox(context, id + "csl", vector(XM, -0.4, zW0 - 1), vector(XM + BX + 1, 0.4, zW1 + 1)));
        }
        else
        {
            nh = append(nh, Zh(XM, 0, zW0 - 1, zW1 + 1, 10.5));                // nut body
            nh = append(nh, Zh(XM, 0, zW1 - 3.6, zW1 + 1, 18.4));              // flange recess (flush)
            nh = append(nh, Zh(XM, -7.5, zW0 - 1, zW1, 2.6));                  // 2 x M3 thread-forming, match your nut
            nh = append(nh, Zh(XM, 7.5, zW0 - 1, zW1, 2.6));
        }
        for (var xs in [xS1, xS2])
        {
            nh = append(nh, Yh(xs, zWm, -W - 5, -W + 1, 3.4));                 // side-mount screws, M3 x 12
        }
        ng = append(ng, mkBox(context, id + "gp", vector(XM + GI, -W - 1, zW0 + 1.0), vector(XM + BX + 1, YBE + 1, zW0 + 3.0)));
        ng = append(ng, mkBox(context, id + "gm", vector(XM - BX - 1, -W - 1, zW0 + 1.0), vector(XM - GI, YBE + 1, zW0 + 3.0)));
        partM(context, id + "nb", [mkBox(context, id + "nbB", vector(XM - BX, -W, zW0), vector(XM + BX, YBE, zW1)),
                    mkBox(context, id + "nbF", vector(xS1 - 4.5, -W - 4, zW0), vector(xS2 + 3, -W, zW1))],
            nh, ng, nc ? "Screw clamp block (side-mounted from the front)" : "Nut block (side-mounted from the front)", cMount, mat);

        // ================= MOTOR MOUNT PLATE =================
        var p0 = ZPB;
        var p1 = ZMF;
        if (nc)
        {
            p0 = ZF;
            p1 = 0;
        }
        var ph = [];
        ph = append(ph, Zh(XM, 0, p0 - 1, p1 + 1, 22.4));                      // NEMA 11 pilot boss
        for (var sx in [-11.5, 11.5])
        {
            for (var sy in [-11.5, 11.5])
            {
                ph = append(ph, Zh(XM + sx, sy, p0 - 1, p1 + 1, 2.9));         // M2.5 x 6 into the motor face (2.5 deep min)
            }
        }
        for (var sx in [-12, 12])
        {
            for (var sy in [-22, 22])
            {
                ph = append(ph, Zh(XM + sx, sy, p0 - 1, p1 + 1, 5.0));         // M3 x 8 + washer, oversized: +-0.8 mm alignment float
            }
        }
        partM(context, id + "mp", [mkBox(context, id + "mpB", vector(XM - 16, -W, p0), vector(XM + 16, W, p1))],
            ph, [], "Motor mount plate", cMount, mat);

        // ================= LENS MOUNT (unchanged) =================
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
        if (nc)
        {
            partM(context, id + "mot", [mkBox(context, id + "motB", vector(XM - 14, -14, ZF - LM), vector(XM + 14, 14, ZF)),
                        mkCyl(context, id + "motP", vector(XM, 0, ZF - 0.5), vector(XM, 0, ZF + 1.5), 11)],
                [], [], "Dings 11N2110R4-137 non-captive stepper (placeholder)", cBlack, undefined);
            partM(context, id + "enc", [mkCyl(context, id + "encC", vector(XM, 0, ZF - LM - LE), vector(XM, 0, ZF - LM), 13.5)], [], [],
                "Rear encoder (placeholder, length assumed)", cBlack, undefined);
            partM(context, id + "scr", [mkCyl(context, id + "scrC", vector(XM, 0, SB), vector(XM, 0, SB + SLen - 6), 2.385),
                        mkCyl(context, id + "scrE", vector(XM, 0, SB + SLen - 6.5), vector(XM, 0, SB + SLen), 1.5)], [], [],
                "Lead screw 4.77 x 137, moves with the carrier (placeholder)", color(0.6, 0.6, 0.65), undefined);
        }
        else
        {
            partM(context, id + "mot", [mkBox(context, id + "motB", vector(XM - 14, -14, ZMF), vector(XM + 14, 14, ZMF + 32)),
                        mkCyl(context, id + "motP", vector(XM, 0, ZMF - 2), vector(XM, 0, ZMF + 0.5), 11)],
                [], [], "NEMA 11 external lead-screw stepper (placeholder)", cBlack, undefined);
            partM(context, id + "scr", [mkCyl(context, id + "scrC", vector(XM, 0, 8), vector(XM, 0, ZMF - 2), 3)], [], [],
                "Lead screw (placeholder)", color(0.6, 0.6, 0.65), undefined);
            partM(context, id + "nut", [mkCyl(context, id + "nutF", vector(XM, 0, zW1 - 3.6), vector(XM, 0, zW1 - 0.2), 8.9),
                        mkCyl(context, id + "nutB", vector(XM, 0, zW0 - 7), vector(XM, 0, zW1 - 3.5), 5.1)],
                [], [], "Lead nut, anti-backlash (placeholder)", color(0.75, 0.6, 0.3), undefined);
        }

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
    }, { version : StageMaterial.PETG, drive : DriveType.NONCAPTIVE, showColumn : true });
