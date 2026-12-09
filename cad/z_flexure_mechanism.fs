FeatureScript 3132;
import(path : "onshape/std/common.fs", version : "3132.0");

// Compact Plate Imager - Z flexure mechanism, 20 mm travel (+-10 mm)
// Folded compound parallelograms (one per side, two blade levels), reinforced leaf springs,
// 2:1 slaving lever on pins and slots, NEMA 11 lead-screw drive.
// Iteration 1: PETG printed blades (hinge 1.2 mm, middle 4 mm, ends 3 mm).
// Iteration 2: 301 spring-temper sheet 0.020 in (0.508 mm) strips + 3 mm 6061 stiffeners screwed over the middle.
// v2: every joint is fastened. Parts are split so each prints flat without supports (or machines from plate):
//   Base plate, Side wall L/R (with outer-blade clamp blocks), Back wall (with lever pivot tongue), Motor mount,
//   Carrier body (lower plate, spines, corner posts, lever fin), Carrier top plate (with nut arm),
//   Intermediate side L/R, Intermediate tie (with lever tongue), Slaving lever.
//   Blade clamps: 2 x M3 per blade end through clamp bar + blade into the block.
// All dimensions in mm. Column axis = Z, nominal (Z = 0) position.

export enum FlexureIteration
{
    annotation { "Name" : "1 - PETG printed blades" }
    PETG,
    annotation { "Name" : "2 - 301 stainless 0.020 in blades" }
    SS301
}

export enum ThreadHoles
{
    annotation { "Name" : "M3 heat-set inserts (printed parts)" }
    INSERT,
    annotation { "Name" : "M3 tapped (machined aluminium parts)" }
    TAPPED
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

// hole specs: axis, position, extent along the axis, diameter
function Zh(x is number, y is number, lo is number, hi is number, d is number) returns map
{
    return { "ax" : "z", "x" : x, "y" : y, "lo" : lo, "hi" : hi, "d" : d };
}

function Yh(x is number, z is number, lo is number, hi is number, d is number) returns map
{
    return { "ax" : "y", "x" : x, "z" : z, "lo" : lo, "hi" : hi, "d" : d };
}

function Xh(y is number, z is number, lo is number, hi is number, d is number) returns map
{
    return { "ax" : "x", "y" : y, "z" : z, "lo" : lo, "hi" : hi, "d" : d };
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

// union the solids, cut the holes (and any extra tool bodies), name and colour the part
function part(context is Context, id is Id, solids is array, specs is array, extra is array, name is string, col is Color)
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
}

annotation { "Feature Type Name" : "Z Flexure Mechanism", "Feature Type Description" : "20 mm travel Z flexure for the compact plate imager" }
export const zFlexureMechanism = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Iteration" }
        definition.iteration is FlexureIteration;

        annotation { "Name" : "Threaded holes" }
        definition.threads is ThreadHoles;

        annotation { "Name" : "Show optical column (reference)" }
        definition.showColumn is boolean;
    }
    {
        const steel = definition.iteration == FlexureIteration.SS301;

        // ---- key dimensions (mm)
        const ZL = [30, 70];          // blade planes (two levels, 40 mm apart; upper level kept below the turret)
        const B = 10;                 // blade width
        const YA = -47.5;             // -y clamp zone start (15 mm clamp)
        const YF0 = -32.5;            // free span start
        const YM0 = -13;              // stiff middle start
        const YM1 = 13;               // stiff middle end
        const YF1 = 32.5;             // free span end
        const YB = 47.5;              // +y clamp zone end
        const XI = 24;                // inner (carrier-stage) blade band x 24..34
        const XO = 38;                // outer (frame-stage) blade band x 38..48
        const XW = 50;                // side wall inner face
        var tc = 3;                   // blade thickness in the clamps
        if (steel)
        {
            tc = 0.508;
        }
        const h = tc / 2;

        // fasteners
        var dT = 4.0;                 // M3 heat-set insert hole
        if (definition.threads == ThreadHoles.TAPPED)
        {
            dT = 2.5;                 // M3 tap drill
        }
        const dC = 3.4;               // M3 clearance
        const dCB = 6.2;              // M3 socket-head counterbore
        const cb = 3.2;               // counterbore depth
        const dep = 8;                // blind threaded-hole depth
        const dPress = 2.9;           // 3 mm dowel, press fit in tongues
        const dPin = 3.1;             // 3 mm dowel, running fit in the lever
        const yLo = [YA + 4, YA + 11];  // clamp screw rows, -y ends
        const yHi = [YB - 11, YB - 4];  // clamp screw rows, +y ends

        // lever pins (x-axis): carrier, intermediate, pivot; (PP - PC) = 2 (PP - PI)
        const PZ = 47;
        const PC = 32;
        const PI = 48;
        const PP = 64;

        const cFrame = color(0.72, 0.75, 0.80);
        const cWall = color(0.62, 0.66, 0.72);
        const cCarrier = color(0.30, 0.50, 0.90);
        const cInter = color(0.20, 0.70, 0.40);
        const cLever = color(0.85, 0.20, 0.20);
        const cClamp = color(0.25, 0.27, 0.30);
        var cBlade = color(0.95, 0.55, 0.15);
        if (steel)
        {
            cBlade = color(0.80, 0.82, 0.85);
        }

        // ================= FIXED PARTS =================
        // ---- base plate: screws come up from below (counterbored) into the walls and motor mount
        var bh = [];
        const baseScrews = [[54, -40], [54, 10], [54, 60], [-54, -40], [-54, 10], [-54, 60],
                            [-30, 74], [0, 74], [30, 74],
                            [12, -67.5], [-12, -67.5], [12, -32.5], [-12, -32.5]];
        for (var p in baseScrews)
        {
            bh = append(bh, Zh(p[0], p[1], -1, 7, dC));
            bh = append(bh, Zh(p[0], p[1], -1, cb, dCB));
        }
        // module mounting holes (to the XY stage), heads on top
        for (var p in [[54, -66], [-54, -66], [44, 64], [-44, 64]])
        {
            bh = append(bh, Zh(p[0], p[1], -1, 7, dC));
        }
        part(context, id + "base", [mkBox(context, id + "baseB", vector(-60, -72, 0), vector(60, 78, 6))], bh, [], "Base plate", cFrame);

        // ---- side walls with outer-blade clamp blocks (print lying on the outer face)
        for (var sd = 0; sd < 2; sd += 1)
        {
            var s = 1;
            var nm = "R";
            if (sd == 1)
            {
                s = -1;
                nm = "L";
            }
            var sol = [];
            sol = append(sol, mkBox(context, id + ("w" ~ nm), vector(s * XW, -50, 6), vector(s * (XW + 8), 70, 80)));
            var wh = [];
            for (var lv = 0; lv < 2; lv += 1)
            {
                const z = ZL[lv];
                sol = append(sol, mkBox(context, id + ("w" ~ nm ~ "b" ~ lv), vector(s * XO, YA, z - 8), vector(s * (XW + 1), YF0, z - h)));
                for (var y in yLo)
                {
                    wh = append(wh, Zh(s * (XO + B / 2), y, z - 9, z, dT));
                }
            }
            for (var y in [-40, 10, 60])
            {
                wh = append(wh, Zh(s * (XW + 4), y, 5, 6 + dep, dT));
            }
            for (var z in [25, 65])
            {
                wh = append(wh, Yh(s * (XW + 4), z, 70 - dep, 71, dT));
            }
            part(context, id + ("wall" ~ nm), sol, wh, [], "Side wall " ~ nm, cWall);
        }

        // ---- back wall with the lever pivot tongue (print lying on the outer face)
        var bw = [];
        for (var x in [-54, 54])
        {
            for (var z in [25, 65])
            {
                bw = append(bw, Yh(x, z, 69, 79, dC));
                bw = append(bw, Yh(x, z, 78 - cb, 79, dCB));
            }
        }
        for (var x in [-30, 0, 30])
        {
            bw = append(bw, Zh(x, 74, 5, 6 + dep, dT));
        }
        bw = append(bw, Xh(PP, PZ, -3, 3, dPress));
        part(context, id + "back", [mkBox(context, id + "backW", vector(-(XW + 8), 70, 6), vector(XW + 8, 78, 80)),
                    mkBox(context, id + "backT", vector(-2, 60, 43), vector(2, 70.5, 51))],
            bw, [], "Back wall + pivot", cWall);

        // ---- motor mount: NEMA 11 face-down onto the top plate (pilot 22, M2.5 on 23 mm square)
        var mh = [];
        mh = append(mh, Zh(0, -50, 37, 43, 22.4));
        for (var p in [[11.5, -38.5], [-11.5, -38.5], [11.5, -61.5], [-11.5, -61.5]])
        {
            mh = append(mh, Zh(p[0], p[1], 37, 43, 2.9));
        }
        for (var p in [[12, -67.5], [-12, -67.5], [12, -32.5], [-12, -32.5]])
        {
            mh = append(mh, Zh(p[0], p[1], 5, 6 + dep, dT));
        }
        part(context, id + "mm", [mkBox(context, id + "mmP", vector(-18.5, -71, 38), vector(18.5, -29, 42)),
                    mkBox(context, id + "mmF", vector(-18.5, -71, 6), vector(18.5, -64, 38.5)),
                    mkBox(context, id + "mmB", vector(-18.5, -36, 6), vector(18.5, -29, 38.5))],
            mh, [], "Motor mount", cFrame);

        // ================= CARRIER (moves +-10) =================
        // ---- carrier body: lower plate + lower clamp blocks + spines + corner posts + lever fin (prints plate-down)
        {
            const z = ZL[0];
            var sol = [];
            sol = append(sol, mkBox(context, id + "cbP", vector(-22, -26, z - 8), vector(22, 26, z - h)));
            sol = append(sol, mkBox(context, id + "cbBR", vector(20, YA, z - 8), vector(XI + B, -24, z - h)));
            sol = append(sol, mkBox(context, id + "cbBL", vector(-(XI + B), YA, z - 8), vector(-20, -24, z - h)));
            sol = append(sol, mkBox(context, id + "cbSR", vector(20, -26, z - h), vector(22, 26, ZL[1] - 8)));
            sol = append(sol, mkBox(context, id + "cbSL", vector(-22, -26, z - h), vector(-20, 26, ZL[1] - 8)));
            sol = append(sol, mkBox(context, id + "cbSB", vector(-22, 24, z - h), vector(22, 26, ZL[1] - 8)));
            sol = append(sol, mkBox(context, id + "cbSF", vector(-22, -26, z - h), vector(22, -24, ZL[1] - 8)));
            var ch = [];
            var k = 0;
            for (var sx in [1, -1])
            {
                for (var sy in [1, -1])
                {
                    sol = append(sol, mkBox(context, id + ("cbC" ~ k), vector(sx * 15, sy * 19, z - h), vector(sx * 22, sy * 26, ZL[1] - 8)));
                    ch = append(ch, Zh(sx * 18.5, sy * 22.5, ZL[1] - 8 - dep, ZL[1] - 7, dT));
                    k += 1;
                }
                for (var y in yLo)
                {
                    ch = append(ch, Zh(sx * (XI + B / 2), y, z - 9, z, dT));
                }
            }
            sol = append(sol, mkBox(context, id + "cbFin", vector(-2, 25, z - 8), vector(2, 35, 51)));
            ch = append(ch, Zh(0, 0, z - 9, z, 37));
            ch = append(ch, Xh(PC, PZ, -3, 3, dPress));
            part(context, id + "cbody", sol, ch, [], "Carrier body", cCarrier);
        }

        // ---- carrier top plate: upper plate + upper clamp blocks + lead-screw nut arm (prints upside down)
        {
            const z = ZL[1];
            var sol = [];
            sol = append(sol, mkBox(context, id + "ctP", vector(-22, -26, z - 8), vector(22, 26, z - h)));
            sol = append(sol, mkBox(context, id + "ctBR", vector(20, YA, z - 8), vector(XI + B, -24, z - h)));
            sol = append(sol, mkBox(context, id + "ctBL", vector(-(XI + B), YA, z - 8), vector(-20, -24, z - h)));
            sol = append(sol, mkBox(context, id + "ctArm", vector(-13, -60, z - 10), vector(13, -25, z - h)));
            var th = [];
            th = append(th, Zh(0, 0, z - 9, z, 37));
            for (var sx in [1, -1])
            {
                for (var sy in [1, -1])
                {
                    th = append(th, Zh(sx * 18.5, sy * 22.5, z - 9, z, dC));
                    th = append(th, Zh(sx * 18.5, sy * 22.5, z - h - cb, z, dCB));
                }
                for (var y in yLo)
                {
                    th = append(th, Zh(sx * (XI + B / 2), y, z - 9, z, dT));
                }
                th = append(th, Zh(sx * 8.5, -50, z - 11, z, dT));   // flange-nut screws (match your nut)
            }
            th = append(th, Zh(0, -50, z - 11, z, 8));               // nut bore (match your nut)
            part(context, id + "ctop", sol, th, [], "Carrier top plate", cCarrier);
        }

        // ================= INTERMEDIATE BODY (moves +-5) =================
        // ---- side frames: post + bars at both levels (print lying on the outer face)
        for (var sd = 0; sd < 2; sd += 1)
        {
            var s = 1;
            var nm = "R";
            if (sd == 1)
            {
                s = -1;
                nm = "L";
            }
            var sol = [];
            sol = append(sol, mkBox(context, id + ("ip" ~ nm), vector(s * XI, YB, ZL[0] - 8), vector(s * 48, 53.5, ZL[1] - h)));
            var ih = [];
            for (var lv = 0; lv < 2; lv += 1)
            {
                const z = ZL[lv];
                sol = append(sol, mkBox(context, id + ("ib" ~ nm ~ lv), vector(s * XI, YF1, z - 8), vector(s * 48, YB + 0.5, z - h)));
                for (var y in yHi)
                {
                    ih = append(ih, Zh(s * (XI + B / 2), y, z - 9, z, dT));
                    ih = append(ih, Zh(s * (XO + B / 2), y, z - 9, z, dT));
                }
            }
            for (var x in [30, 42])
            {
                ih = append(ih, Yh(s * x, 63, 53.5 - 5.7, 54, dT));
            }
            part(context, id + ("iside" ~ nm), sol, ih, [], "Intermediate side " ~ nm, cInter);
        }

        // ---- tie with the lever tongue (print on the z = 68 face)
        {
            var th = [];
            for (var x in [-42, -30, 30, 42])
            {
                th = append(th, Yh(x, 63, 53, 59, dC));
                th = append(th, Yh(x, 63, 58.5 - cb, 59, dCB));
            }
            th = append(th, Xh(PI, PZ, -3, 3, dPress));
            part(context, id + "tie", [mkBox(context, id + "tieB", vector(-48, 53.5, 58), vector(48, 58.5, 68)),
                        mkBox(context, id + "tieU", vector(-6, 44, 57), vector(6, 58.5, 68)),
                        mkBox(context, id + "tieL", vector(-2, 44, 42), vector(2, 52, 57.5))],
                th, [], "Intermediate tie", cInter);
        }

        // ================= SLAVING LEVER =================
        // two cheeks + two webs; round hole on the pivot pin, slots on the carrier and intermediate pins
        {
            const y0 = PP - 36.6;
            const y1 = PP + 4;
            var sol = [];
            sol = append(sol, mkBox(context, id + "lvR", vector(2.25, y0, 43), vector(5, y1, 51)));
            sol = append(sol, mkBox(context, id + "lvL", vector(-5, y0, 43), vector(-2.25, y1, 51)));
            sol = append(sol, mkBox(context, id + "lvW1", vector(-5, 37.5, 43), vector(5, 41.5, 47)));
            sol = append(sol, mkBox(context, id + "lvW2", vector(-5, 54.5, 43), vector(5, 57.5, 47)));
            const w = dPin;
            var slots = [];
            // carrier pin rides at r = 32..33.6 from the pivot, intermediate pin at r = 16..16.8
            const sl = [[PP - 33.8, PP - 31.8], [PP - 17.0, PP - 15.8]];
            for (var i = 0; i < 2; i += 1)
            {
                slots = append(slots, mkBox(context, id + ("lvS" ~ i), vector(-6, sl[i][0], PZ - w / 2), vector(6, sl[i][1], PZ + w / 2)));
                slots = append(slots, mkCyl(context, id + ("lvSa" ~ i), vector(-6, sl[i][0], PZ), vector(6, sl[i][0], PZ), w / 2));
                slots = append(slots, mkCyl(context, id + ("lvSb" ~ i), vector(-6, sl[i][1], PZ), vector(6, sl[i][1], PZ), w / 2));
            }
            part(context, id + "lever", sol, [Xh(PP, PZ, -6, 6, dPin)], slots, "Slaving lever 2:1", cLever);
        }

        // ================= BLADES AND CLAMP BARS =================
        var nb = 0;
        for (var lv = 0; lv < 2; lv += 1)
        {
            const z = ZL[lv];
            for (var sd = 0; sd < 2; sd += 1)
            {
                for (var band = 0; band < 2; band += 1)
                {
                    var x0 = XI;
                    if (band == 1)
                    {
                        x0 = XO;
                    }
                    var xa = x0;
                    var xb = x0 + B;
                    if (sd == 1)
                    {
                        xa = -(x0 + B);
                        xb = -x0;
                    }
                    const xc = (xa + xb) / 2;
                    const bid = "bl" ~ nb;
                    var endHoles = [];
                    for (var y in concatenateArrays([yLo, yHi]))
                    {
                        endHoles = append(endHoles, Zh(xc, y, z - 4, z + 4, dC));
                    }
                    if (steel)
                    {
                        // flat 301 strip + 6061 stiffeners above and below the middle, 2 x M2.5 through, bottom one tapped
                        var sh = endHoles;
                        for (var y in [-8, 8])
                        {
                            sh = append(sh, Zh(xc, y, z - 2, z + 2, 2.9));
                        }
                        part(context, id + bid, [mkBox(context, id + (bid ~ "s"), vector(xa, YA, z - h), vector(xb, YB, z + h))], sh, [], "Blade 301 " ~ nb, cBlade);
                        part(context, id + (bid ~ "A"), [mkBox(context, id + (bid ~ "a"), vector(xa, YM0, z + h), vector(xb, YM1, z + h + 3))],
                            [Zh(xc, -8, z, z + 5, 2.9), Zh(xc, 8, z, z + 5, 2.9)], [], "Stiffener " ~ nb ~ "a", cClamp);
                        part(context, id + (bid ~ "B"), [mkBox(context, id + (bid ~ "b"), vector(xa, YM0, z - h - 3), vector(xb, YM1, z - h))],
                            [Zh(xc, -8, z - 5, z, 2.05), Zh(xc, 8, z - 5, z, 2.05)], [], "Stiffener " ~ nb ~ "b (M2.5 tapped)", cClamp);
                    }
                    else
                    {
                        // printed PETG strip: ends 3 mm, hinges 1.2 mm, middle 4 mm (all centred on the blade plane)
                        var seg = [];
                        seg = append(seg, mkBox(context, id + (bid ~ "e1"), vector(xa, YA, z - 1.5), vector(xb, YF0, z + 1.5)));
                        seg = append(seg, mkBox(context, id + (bid ~ "h1"), vector(xa, YF0, z - 0.6), vector(xb, YM0, z + 0.6)));
                        seg = append(seg, mkBox(context, id + (bid ~ "m"), vector(xa, YM0, z - 2), vector(xb, YM1, z + 2)));
                        seg = append(seg, mkBox(context, id + (bid ~ "h2"), vector(xa, YM1, z - 0.6), vector(xb, YF1, z + 0.6)));
                        seg = append(seg, mkBox(context, id + (bid ~ "e2"), vector(xa, YF1, z - 1.5), vector(xb, YB, z + 1.5)));
                        part(context, id + bid, seg, endHoles, [], "Blade PETG " ~ nb, cBlade);
                    }
                    // clamp bars over both blade ends, 2 x M3 each
                    part(context, id + (bid ~ "C1"), [mkBox(context, id + (bid ~ "c1"), vector(xa, YA, z + h), vector(xb, YF0, z + h + 3))],
                        [Zh(xc, yLo[0], z, z + 5, dC), Zh(xc, yLo[1], z, z + 5, dC)], [], "Clamp bar " ~ nb ~ "a", cClamp);
                    part(context, id + (bid ~ "C2"), [mkBox(context, id + (bid ~ "c2"), vector(xa, YF1, z + h), vector(xb, YB, z + h + 3))],
                        [Zh(xc, yHi[0], z, z + 5, dC), Zh(xc, yHi[1], z, z + 5, dC)], [], "Clamp bar " ~ nb ~ "b", cClamp);
                    nb += 1;
                }
            }
        }

        // ================= BOUGHT PARTS (placeholders) =================
        const cBlack = color(0.1, 0.1, 0.12);
        part(context, id + "motor", [mkBox(context, id + "motorB", vector(-14, -64, 6.5), vector(14, -36, 38)),
                    mkCyl(context, id + "motorP", vector(0, -50, 37.5), vector(0, -50, 40), 11)],
            [], [], "NEMA 11 (placeholder)", cBlack);
        part(context, id + "screw", [mkCyl(context, id + "screwC", vector(0, -50, 40), vector(0, -50, 88), 2)], [], [], "Lead screw M4x0.5", color(0.6, 0.6, 0.65));
        const pinCol = color(0.75, 0.75, 0.78);
        part(context, id + "pinP", [mkCyl(context, id + "pinPc", vector(-5, PP, PZ), vector(5, PP, PZ), 1.5)], [], [], "Dowel 3x10 pivot", pinCol);
        part(context, id + "pinI", [mkCyl(context, id + "pinIc", vector(-5, PI, PZ), vector(5, PI, PZ), 1.5)], [], [], "Dowel 3x10 intermediate", pinCol);
        part(context, id + "pinC", [mkCyl(context, id + "pinCc", vector(-5, PC, PZ), vector(5, PC, PZ), 1.5)], [], [], "Dowel 3x10 carrier", pinCol);

        // ---- optional reference column: camera, tube lens, turret, objectives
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
    }, { iteration : FlexureIteration.PETG, threads : ThreadHoles.INSERT, showColumn : true });
