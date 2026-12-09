FeatureScript 3132;
import(path : "onshape/std/common.fs", version : "3132.0");

// Compact Plate Imager - Z flexure PROTOTYPE (simpler, fewer parts, more compact), +-10 mm travel.
// One printed PETG-CF (or PETG) monolith: frame + 8 integral blades + 2 floating trusses + carrier (mount key + nut arm).
// Planar symmetric folded compound parallelogram (profile in XZ, extruded 16 mm in Y), sitting behind the column.
// Print it lying on its back face (y = 46) : every blade is a vertical wall (0.6 mm PETG-CF / 0.8 mm PETG), no supports.
// Separate printed parts: swappable lens mount (split clamp, 3 x M3 from the carrier back), an L motor bracket and a
// Z stopper (C-frame catching a tab on the carrier; 2 adjustable M3 stop screws set to +-10.3 mm, solid faces at +-11).
// Bought: NEMA 11 external lead-screw stepper (motor face down) + nut.
// All dimensions in mm. Column axis = Z at x = y = 0, nominal (Z = 0) position.

const T_BOUNDS = { (millimeter) : [0.4, 0.6, 2.0] } as LengthBoundSpec;

export enum PrintMaterial
{
    annotation { "Name" : "PETG-CF (blades 0.6 mm)" }
    PETG_CF,
    annotation { "Name" : "PETG (blades 0.8 mm)" }
    PETG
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

function part(context is Context, id is Id, solids is array, specs is array, extra is array, name is string, col is Color)
{
    partM(context, id, solids, specs, extra, name, col, undefined);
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

annotation { "Feature Type Name" : "Z Flexure Prototype", "Feature Type Description" : "Monolithic printed 20 mm Z flexure + motor for the compact plate imager" }
export const zFlexurePrototype = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Print material" }
        definition.printMaterial is PrintMaterial;

        annotation { "Name" : "Blade thickness" }
        isLength(definition.thickness, T_BOUNDS);

        annotation { "Name" : "Show optical column (reference)" }
        definition.showColumn is boolean;
    }
    {
        const t = definition.thickness / millimeter;
        const hb = t / 2;

        // ---- layout (mm)
        const Y0 = 30;                // slab front face (behind the column; clears the turret, r 27 at x -13)
        const Y1 = 46;                // slab back face  -> blade width 16
        const XR = 13;                // blade root line (carrier ears / frame stubs)
        const XT = 61;                // truss inner face -> blade free length 48
        const XTo = 67;               // truss outer face
        const XP = 69;                // frame post inner face
        const XPo = 75;               // frame post outer face
        const ZLo = 14;               // lower outer blade
        const ZLi = 28;               // lower inner blade
        const ZUi = 72;               // upper inner blade (44 mm above the lower one)
        const ZUo = 86;               // upper outer blade
        const ZTB = 94;               // top bar underside
        const ZTop = 100;             // top bar top
        const MX = 37;                // lead screw / motor axis
        const MY = 8;

        // fasteners
        const dIns = 4.0;             // M3 heat-set insert
        const dC = 3.4;               // M3 clearance
        const dCB = 6.2;              // M3 counterbore
        const cb = 3.2;

        // printed-part material (density for mass properties); PETG-CF datasheets list ~1.29-1.34 g/cm3
        var mat = material("PETG-CF", 1.30 * gram / centimeter ^ 3);
        var cFlex = color(0.36, 0.37, 0.40);
        var cMount = color(0.50, 0.51, 0.55);
        if (definition.printMaterial == PrintMaterial.PETG)
        {
            mat = material("PETG", 1.27 * gram / centimeter ^ 3);
            cFlex = color(0.95, 0.55, 0.15);
            cMount = color(0.95, 0.75, 0.35);
        }
        const cBr = color(0.30, 0.50, 0.90);
        const cBlack = color(0.1, 0.1, 0.12);

        // ================= MONOLITH =================
        var s = [];
        // frame: base under the slab, front-right platform, posts, top bar, centre drop, root stubs
        s = append(s, mkBox(context, id + "fBase", vector(-XPo, Y0, 0), vector(XPo, Y1, 6)));
        s = append(s, mkBox(context, id + "fPlat", vector(23, -28, 0), vector(62, Y0 + 0.5, 6)));
        s = append(s, mkBox(context, id + "fPR", vector(XP, Y0, 0), vector(XPo, Y1, ZTop)));
        s = append(s, mkBox(context, id + "fPL", vector(-XPo, Y0, 0), vector(-XP, Y1, ZTop)));
        s = append(s, mkBox(context, id + "fTop", vector(-XPo, Y0, ZTB), vector(XPo, Y1, ZTop)));
        s = append(s, mkBox(context, id + "fDrop", vector(-XR, Y0, 87.5), vector(XR, Y1, ZTB + 0.5)));
        for (var sx in [1, -1])
        {
            const nm = sx > 0 ? "R" : "L";
            s = append(s, mkBox(context, id + ("fSl" ~ nm), vector(sx * 9, Y0, 5.5), vector(sx * XR, Y1, ZLo + hb)));
            s = append(s, mkBox(context, id + ("fSu" ~ nm), vector(sx * 9, Y0, ZUo - hb), vector(sx * XR, Y1, 88)));
            // floating truss (intermediate body, moves half the carrier travel)
            s = append(s, mkBox(context, id + ("tr" ~ nm), vector(sx * XT, Y0, ZLo - 1.4), vector(sx * XTo, Y1, ZUo + 1.4)));
            // carrier ears (inner blade roots)
            s = append(s, mkBox(context, id + ("eL" ~ nm), vector(sx * 7.5, Y0, ZLi - 2), vector(sx * XR, Y1, ZLi + 2)));
            s = append(s, mkBox(context, id + ("eU" ~ nm), vector(sx * 7.5, Y0, ZUi - 2), vector(sx * XR, Y1, ZUi + 2)));
            // four blades per side, 48 x 16 x t, overlapping 0.5 into their roots
            var k = 0;
            for (var zb in [ZLo, ZLi, ZUi, ZUo])
            {
                s = append(s, mkBox(context, id + ("b" ~ nm ~ k), vector(sx * (XR - 0.5), Y0, zb - hb), vector(sx * (XT + 0.5), Y1, zb + hb)));
                k += 1;
            }
        }
        // carrier: block in the slab, mounting key for the lens mount, wing + arm for the lead-screw nut
        // Lens-mount interface (keep it for any future mount): key 16 wide x 3 proud of the slab, front face y = 27,
        // z 23.5..71; 3 x M3 from the back of the carrier at x = 0, z = 30 / 48 / 64 into inserts in the mount.
        s = append(s, mkBox(context, id + "cBlk", vector(-8, Y0, 23.5), vector(8, Y1, 76)));
        s = append(s, mkBox(context, id + "cKey", vector(-8, 27, 23.5), vector(8, Y0 + 0.5, 71)));
        s = append(s, mkBox(context, id + "cWing", vector(7.5, Y0, 44), vector(55, Y1, 52)));
        s = append(s, mkBox(context, id + "cArm", vector(24, -10, 44), vector(50, Y0 + 0.5, 52)));
        // stop tab on the arm: caught by the Z stopper (10 wide x 6 thick, holds a stalled-motor push)
        s = append(s, mkBox(context, id + "cTab", vector(26, -19, 45), vector(36, -9.5, 51)));

        const mountZ = [30, 48, 64];
        var mh = [];
        // lens-mount screws from the back of the carrier (counterbored)
        for (var z in mountZ)
        {
            mh = append(mh, Yh(0, z, 26, Y1 + 1, dC));
            mh = append(mh, Yh(0, z, Y1 - cb, Y1 + 1, dCB));
        }
        // lead-screw nut: bore + 2 x M3 inserts for the flange (match your nut)
        mh = append(mh, Zh(MX, MY, 43, 53, 10.5));
        mh = append(mh, Zh(MX - 7.5, MY, 43, 53, dIns));
        mh = append(mh, Zh(MX + 7.5, MY, 43, 53, dIns));
        // module mounting: M3 inserts from below
        for (var p in [[72, 38], [-72, 38], [-40, 38], [40, -8]])
        {
            mh = append(mh, Zh(p[0], p[1], -1, 5, dIns));
        }
        // motor bracket screws from below (counterbored)
        for (var p in [[55.5, -2], [55.5, 18]])
        {
            mh = append(mh, Zh(p[0], p[1], -1, 7, dC));
            mh = append(mh, Zh(p[0], p[1], -1, cb, dCB));
        }
        // Z stopper: blind M3 inserts in the platform top, screws go in from above through the stopper flange
        for (var y in [-23.5, -15.5])
        {
            mh = append(mh, Zh(45, y, 1, 7, dIns));
        }
        partM(context, id + "mono", s, mh, [], "Z flexure monolith", cFlex, mat);

        // ================= LENS MOUNT (swappable) =================
        // split clamp for the C-mount body (Ø36) and tube lens (Ø30); print standing on its bottom face
        var lh = [];
        lh = append(lh, Zh(0, 0, 20, 39.5, 36.2));
        lh = append(lh, Zh(0, 0, 39.4, 72, 30.2));
        for (var z in [30, 62])
        {
            // clamp screws across the slit (M3 x 35 from -x, insert on +x)
            lh = append(lh, Xh(-23, z, -23, 14, dC));
            lh = append(lh, Xh(-23, z, -23, -22 + cb, dCB));
            lh = append(lh, Xh(-23, z, 14, 23, dIns));
        }
        for (var z in mountZ)
        {
            lh = append(lh, Yh(0, z, 19.5, 28, dIns));
        }
        const slit = mkBox(context, id + "slit", vector(-0.75, -29, 20), vector(0.75, -17.5, 72));
        const groove = mkBox(context, id + "groove", vector(-8.15, 27, 20), vector(8.15, 29, 72));
        partM(context, id + "lmount", [mkBox(context, id + "lmountB", vector(-22, -28, 21), vector(22, 28.5, 71))],
            lh, [slit, groove], "Lens mount", cMount, mat);

        // ================= MOTOR BRACKET =================
        var bh = [];
        bh = append(bh, Zh(MX, MY, 67, 73, 22.4));
        for (var p in [[11.5, 11.5], [-11.5, 11.5], [11.5, -11.5], [-11.5, -11.5]])
        {
            bh = append(bh, Zh(MX + p[0], MY + p[1], 67, 73, 2.9));
        }
        for (var y in [-2, 18])
        {
            bh = append(bh, Zh(55.5, y, 5, 14, dIns));
        }
        partM(context, id + "brk", [mkBox(context, id + "brP", vector(23, -7, 68), vector(59, 23, 72)),
                    mkBox(context, id + "brL", vector(52, -7, 6), vector(59, 23, 68.5))],
            bh, [], "Motor bracket", cBr, mat);

        // ================= Z STOPPER =================
        // C-frame in front of the carrier tab (tab z 45..51 at nominal). Solid jaw faces at -11 / +11 mm, inside the
        // built-in ear stops (+-11.5). M3 stop screws in inserts, tips set to -10.3 / +10.3 mm, locked with a nut.
        const zTabLo = 45;
        const zTabHi = 51;
        const tAdj = 10.3;
        const tHard = 11;
        var sh = [];
        // flange screws (M3 x 10 from above, clear of the post and jaws)
        for (var y in [-23.5, -15.5])
        {
            sh = append(sh, Zh(45, y, 5, 12, dC));
        }
        sh = append(sh, Zh(31, -16.5, zTabLo - tHard - 6, zTabLo - tHard + 0.5, dIns));
        sh = append(sh, Zh(31, -16.5, zTabHi + tHard - 0.5, zTabHi + tHard + 6, dIns));
        partM(context, id + "stop", [mkBox(context, id + "stF", vector(23, -27, 6), vector(50, -12, 11)),
                    mkBox(context, id + "stP", vector(24, -26, 10.5), vector(38, -21, zTabHi + tHard + 5)),
                    mkBox(context, id + "stL", vector(24, -21.5, zTabLo - tHard - 5), vector(38, -14, zTabLo - tHard)),
                    mkBox(context, id + "stU", vector(24, -21.5, zTabHi + tHard), vector(38, -14, zTabHi + tHard + 5))],
            sh, [], "Z stopper", color(0.85, 0.20, 0.20), mat);
        const cScrew = color(0.6, 0.6, 0.65);
        part(context, id + "ssL", [mkCyl(context, id + "ssLs", vector(31, -16.5, zTabLo - tHard - 7), vector(31, -16.5, zTabLo - tAdj), 1.5),
                    mkCyl(context, id + "ssLh", vector(31, -16.5, zTabLo - tHard - 10), vector(31, -16.5, zTabLo - tHard - 7), 2.75)],
            [], [], "Stop screw M3 x 10, lower (tip at -10.3 mm)", cScrew);
        part(context, id + "ssU", [mkCyl(context, id + "ssUs", vector(31, -16.5, zTabHi + tAdj), vector(31, -16.5, zTabHi + tHard + 7), 1.5),
                    mkCyl(context, id + "ssUh", vector(31, -16.5, zTabHi + tHard + 7), vector(31, -16.5, zTabHi + tHard + 10), 2.75)],
            [], [], "Stop screw M3 x 10, upper (tip at +10.3 mm)", cScrew);

        // ================= BOUGHT PARTS (placeholders) =================
        part(context, id + "mot", [mkBox(context, id + "motB", vector(MX - 14, MY - 14, 72), vector(MX + 14, MY + 14, 106)),
                    mkCyl(context, id + "motP", vector(MX, MY, 70), vector(MX, MY, 72.5), 11)],
            [], [], "NEMA 11 external lead-screw stepper (placeholder)", cBlack);
        part(context, id + "scr", [mkCyl(context, id + "scrC", vector(MX, MY, 16), vector(MX, MY, 70), 3)], [], [], "Lead screw (placeholder)", color(0.6, 0.6, 0.65));
        part(context, id + "nut", [mkCyl(context, id + "nutF", vector(MX, MY, 52), vector(MX, MY, 55.4), 8.9),
                    mkCyl(context, id + "nutB", vector(MX, MY, 33), vector(MX, MY, 52.5), 5.1)],
            [], [], "Lead nut (placeholder)", color(0.75, 0.6, 0.3));

        if (definition.showColumn)
        {
            const cRef = color(0.2, 0.2, 0.22);
            part(context, id + "rCam", [mkBox(context, id + "cam", vector(-19, -19, 17), vector(19, 19, 18.6))], [], [], "REF HQ camera", color(0.12, 0.5, 0.25));
            part(context, id + "rCm", [mkCyl(context, id + "cmount", vector(0, 0, 18.6), vector(0, 0, 39.5), 18)], [], [], "REF C-mount body", cRef);
            part(context, id + "rLens", [mkCyl(context, id + "lens", vector(0, 0, 39.5), vector(0, 0, 80), 15)], [], [], "REF tube lens CIL536", cBlack);
            part(context, id + "rTur", [mkCyl(context, id + "turret", vector(-13, 0, 82.5), vector(-13, 0, 86), 27)], [], [], "REF turret", cRef);
            part(context, id + "rO10", [mkCyl(context, id + "obj10", vector(0, 0, 86), vector(0, 0, 120.4), 10)], [], [], "REF RMS10X", cRef);
            part(context, id + "rO2", [mkCyl(context, id + "obj2", vector(-26, 0, 86), vector(-26, 0, 125.2), 10)], [], [], "REF PLN2X", cRef);
        }
    }, { printMaterial : PrintMaterial.PETG_CF, thickness : 0.6 * millimeter, showColumn : true });
