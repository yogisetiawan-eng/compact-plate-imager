FeatureScript 3149;
import(path : "onshape/std/common.fs", version : "3149.0");

// Pi HQ camera mount for the "X-Y-Optics Assembly" Part Studio (imported instrument, Y is up).
// v7: 72 mm camera stack (carrier face = HQ board underside, to lens front), because the C mount is extended
// with a 3D printed part. Plain bracket, support-free flat carrier. v8: everything below the flange lowered 10 mm
// (Yose) for more clearance to the turret. v9: another 10 mm, so the lens top (y 70, 22 mm under the objectives
// plate) is below the objectives belt clamp screw (y 73.7) and the laser break-out board parts (y 71.4), whatever
// the real lens diameter; HQ board underside y -2. The carrier sits on 3 push-pull screw pairs for pitch / roll.
// The bolt holes on the Z plate are unchanged. The Y stage base under the shelf (Y belt, belt idler screw and bearing) is
// ignored for now, at Yose's request: the base will be reworked around this.
// The camera and lens stand straight up under the objective turret, centred where the objectives sit when switched
// in (x 85.0, z -5.0: PLN2X / RMS10X centre, 31 mm slider stroke between them).
// Turret switching clearance (real part shapes, slider swept over its whole rail, -1 .. +49 mm in z): the lens body
// (30 mm) is where the limits are, as in v4: >= 1.8 mm at the nominal centre and >= 1.5 mm anywhere in the
// adjustment range x -1 / +0.5, z -3 / +1 (slot ends in the carrier = hard stops). In x the lens sits in a 33.6 mm gap
// between the objectives belt clamp screw (-x; swap that SHCS M3 x 8 for a BHCS before using x < 0) and the laser
// break-out board standoff (+x). In z the limit is the laser distance sensor mount (+z).
// Two printed parts:
//  - BRACKET. Bolts to the +x face of the Z plate (Z carriage, x = 48) with the 4 existing M3 SHCS of the lower -z
//    ML9 rail block (y 43.5 / 70.5, z -65.6 / -50.6), swapped for M3 x 20. 6.5 mm shelf with an opening for the
//    carrier, 3 M3 nut traps underneath (z -31 / +22) for the pull screws, a solid spine and back block 12 mm
//    above the deck and one solid wedge to the flange (6.5 mm key bores to the lower flange screws). No tall walls
//    near the carrier, so the clamp screws are reachable from above and from the front.
//  - CAMERA CARRIER. One solid 6 mm frame printed face-down: 39 x 39 through opening under the board, solid
//    corner blocks with the 4 HQ holes (30 x 30, M2.5 thread-forming), 4.5 mm side walls; 3 slots (4.5 x 7.0)
//    for the PULL screws (3 x M3 x 18 + DIN 125 M3 washers, into the shelf nuts) and 3 hex nut pockets (from the
//    underside, the only bridged feature) for the PUSH screws (3 x M3 x 12 SHCS + M3 nuts, tips on the shelf top). Push-pull pairs, no springs (PLA).
//    Lateral x -1 .. +0.5, z -3 .. +1 (slot ends), pitch about +-1.6 deg, roll about +-3.9 deg (3 mm gap +-1.5 mm).
//    Nothing of the mount sits +x of x 109.5 (the front), so the camera is pulled back from the Y belt idler.
//  - Camera and turret both ride the Z carriage, so the lens-objective gap never changes with focus.

function mkBox(context is Context, id is Id, c1 is Vector, c2 is Vector) returns Query
{
    fCuboid(context, id, { "corner1" : c1 * millimeter, "corner2" : c2 * millimeter });
    return qCreatedBy(id, EntityType.BODY);
}

// vertical (along Y) cylinder at (x, z) from y0 to y1
function cylY(context is Context, id is Id, x is number, z is number, y0 is number, y1 is number, r is number) returns Query
{
    fCylinder(context, id, { "bottomCenter" : vector(x, y0, z) * millimeter, "topCenter" : vector(x, y1, z) * millimeter, "radius" : r * millimeter });
    return qCreatedBy(id, EntityType.BODY);
}

// horizontal (along X) cylinder at (y, z) from x0 to x1
function cylX(context is Context, id is Id, y is number, z is number, x0 is number, x1 is number, r is number) returns Query
{
    fCylinder(context, id, { "bottomCenter" : vector(x0, y, z) * millimeter, "topCenter" : vector(x1, y, z) * millimeter, "radius" : r * millimeter });
    return qCreatedBy(id, EntityType.BODY);
}

// prism along Z: polygon pts (x, y) extruded from z0 to z1
function prismZ(context is Context, id is Id, pts is array, z0 is number, z1 is number) returns Query
{
    const sk = newSketchOnPlane(context, id + "sk", { "sketchPlane" : plane(vector(0, 0, z0) * millimeter, vector(0, 0, 1), vector(1, 0, 0)) });
    var p = [];
    for (var q in pts)
        p = append(p, vector(q[0], q[1]) * millimeter);
    p = append(p, p[0]);
    skPolyline(sk, "poly", { "points" : p });
    skSolve(sk);
    opExtrude(context, id + "ex", { "entities" : qSketchRegion(id + "sk"), "direction" : vector(0, 0, 1),
                "endBound" : BoundingType.BLIND, "endDepth" : (z1 - z0) * millimeter });
    opDeleteBodies(context, id + "del", { "entities" : qCreatedBy(id + "sk") });
    return qCreatedBy(id + "ex", EntityType.BODY);
}

// vertical (along Y) hexagonal prism, across flats af, at (x, z) from y0 to y1
function hexY(context is Context, id is Id, x is number, z is number, y0 is number, y1 is number, af is number) returns Query
{
    // sketch x = world x, sketch y = world -z
    const sk = newSketchOnPlane(context, id + "sk", { "sketchPlane" : plane(vector(0, y0, 0) * millimeter, vector(0, 1, 0), vector(1, 0, 0)) });
    const rc = af / sqrt(3);
    var p = [];
    for (var i = 0; i < 7; i += 1)
        p = append(p, vector(x + rc * cos(i * 60 * degree), -z + rc * sin(i * 60 * degree)) * millimeter);
    skPolyline(sk, "poly", { "points" : p });
    skSolve(sk);
    opExtrude(context, id + "ex", { "entities" : qSketchRegion(id + "sk"), "direction" : vector(0, 1, 0),
                "endBound" : BoundingType.BLIND, "endDepth" : (y1 - y0) * millimeter });
    opDeleteBodies(context, id + "del", { "entities" : qCreatedBy(id + "sk") });
    return qCreatedBy(id + "ex", EntityType.BODY);
}

function finish(context is Context, id is Id, solids is array, tools is array, name is string, col is Color)
{
    const q = qUnion(solids);
    if (size(solids) > 1)
        opBoolean(context, id + "u", { "tools" : q, "operationType" : BooleanOperationType.UNION });
    if (size(tools) > 0)
        opBoolean(context, id + "c", { "tools" : qUnion(tools), "targets" : q, "operationType" : BooleanOperationType.SUBTRACTION });
    setProperty(context, { "entities" : q, "propertyType" : PropertyType.NAME, "value" : name });
    setProperty(context, { "entities" : q, "propertyType" : PropertyType.APPEARANCE, "value" : col });
}

annotation { "Feature Type Name" : "Pi HQ Camera Mount", "Feature Type Description" : "Printed Raspberry Pi HQ camera mount under the objective turret, on the Z plate, with a laterally adjustable carrier" }
export const piHqCameraMount = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Stack height (HQ board underside to lens front)" }
        isLength(definition.stackH, { (millimeter) : [55, 72, 80] } as LengthBoundSpec);
        annotation { "Name" : "Lens front to objectives plate gap" }
        isLength(definition.lensTopGap, { (millimeter) : [0.5, 22, 30] } as LengthBoundSpec);
        annotation { "Name" : "Lens body diameter" }
        isLength(definition.lensDia, { (millimeter) : [10, 30, 34] } as LengthBoundSpec);
        annotation { "Name" : "Carrier shift x (alignment, -1 .. +0.5)" }
        isLength(definition.dx, { (millimeter) : [-1, 0, 0.5] } as LengthBoundSpec);
        annotation { "Name" : "Carrier shift z (alignment, -3 .. +1)" }
        isLength(definition.dz, { (millimeter) : [-3, 0, 1] } as LengthBoundSpec);
        annotation { "Name" : "Show camera and lens (reference)" }
        definition.showRef is boolean;
    }
    {
        // ---- frame of the instrument (mm) ----
        const ax = 85.0;     // objective centre x (bracket nominal)
        const az = -5.0;     // objective centre z
        const cx = ax + definition.dx / millimeter;   // carrier / camera centre
        const cz = az + definition.dz / millimeter;
        const xF = 48;       // Z plate +x face
        const tF = 6;        // flange thickness
        const yPlate = 92;   // objectives plate underside
        const stackH = definition.stackH / millimeter;
        const so = 4;        // board standoff
        const yB = yPlate - definition.lensTopGap / millimeter - stackH;   // HQ board underside (-2 for 72 / 22)
        const tC = 6;                  // carrier plate thickness (solid frame, no thin floor)
        const gS = 3;                  // gap between carrier and shelf, set by the push screws (pitch / roll travel +-1.5)
        const yC0 = yB - tC;           // carrier underside
        const yTop = yC0 - gS;         // shelf top
        const yS0 = yTop - 6.5;        // shelf underside
        const half = 15;     // HQ hole pattern 30 x 30
        const zLo = -72.5;   // -z end of flange and arm
        const fy0 = 36;
        const fy1 = 73.5;    // stays below the FFC clamp at y 75
        const fz1 = -47.6;   // stays clear of the objectives belt idler holder (z >= -47)
        const yBlk = yTop + 12;   // top of the spine and back block
        // shelf opening: clearance under the carrier window (the carrier's slots are the stops)
        const opX0 = 21;
        const opX1 = 20.5;
        const opZ0 = 23;
        const opZ1 = 21;
        // 3-point levelling with push-pull screw pairs (no springs: PLA creeps, so nothing is held under a constant
        // printed-spring load). PUSH screws (M3 x 12, in hex nuts in the carrier) stand on the shelf top and set the
        // height of each corner; PULL screws (M3 x 18, through the carrier slots into nuts under the shelf) clamp the
        // carrier down onto the push tips. Pitch: +z push against the -z pair (53 mm apart); roll: the two -z pushes
        // (22 mm apart). The pull slots still give the lateral adjustment.
        const clamps = [[ax - 4, az - 26], [ax + 4, az - 26], [ax + 6, az + 27]];   // pull screws (bracket nominal)
        const pushes = [[ax - 11, az - 26], [ax + 11, az - 26], [ax - 3, az + 27]]; // push screws (carrier nominal)
        const padX0 = xF + 2;
        const padX1 = ax + 24.5;   // 109.5: +x end (front) of the bracket, pulled back from the Y belt idler
        const padZ1 = 20;          // below the laser-scanner connector (z 23.6, x < 72) ...
        const padZ2 = 32.5;        // ... beyond x 73.5 the shelf runs out to z 32.5 under the +z ear
        const xZ2 = 73.5;
        
        // ===== BRACKET =====
        var solids = [];
        var tools = [];
        solids = append(solids, mkBox(context, id + "flange", vector(xF, fy0, zLo), vector(xF + tF, fy1, fz1)));
        solids = append(solids, mkBox(context, id + "web", vector(padX0, yS0, zLo), vector(xF + tF, fy0 + 1, fz1)));
        solids = append(solids, mkBox(context, id + "deck", vector(padX0, yS0, zLo), vector(padX1, yTop, padZ1)));
        solids = append(solids, mkBox(context, id + "deck2", vector(xZ2, yS0, padZ1 - 1), vector(padX1, yTop, padZ2)));
        // stiffening, kept plain: a solid spine along -z and a solid block behind the camera (-x), both 12 mm above
        // the deck, and one solid wedge from the flange to the deck. Nothing tall in front (+x) of or beside the
        // carrier, so the 4 clamp screws are open from above and from the front for a hex key.
        solids = append(solids, mkBox(context, id + "spine", vector(xF + tF, yTop - 0.5, zLo), vector(padX1, yBlk, -40)));
        solids = append(solids, mkBox(context, id + "backblk", vector(xF + tF, yTop - 0.5, zLo), vector(ax - 26, yBlk, padZ1)));
        solids = append(solids, prismZ(context, id + "wedge", [[xF + 5.9, yTop - 0.5], [xF + 5.9, 66], [92, yTop - 0.5]], zLo, fz1));
        // opening under the carrier (extra depth under its window)
        tools = append(tools, mkBox(context, id + "open", vector(ax - opX0, yS0 - 1, az - opZ0), vector(ax + opX1, yTop + 1, az + opZ1)));
        // pull screws: 3.4 through + square M3 nut trap (5.6 wide, 2.6 deep) from below
        var k = 0;
        for (var c in clamps)
        {
            tools = append(tools, cylY(context, id + ("cs" ~ k), c[0], c[1], yS0 - 1, yTop + 1, 1.7));
            tools = append(tools, mkBox(context, id + ("nt" ~ k), vector(c[0] - 2.8, yS0 - 1, c[1] - 2.8), vector(c[0] + 2.8, yS0 + 2.6, c[1] + 2.8)));
            k += 1;
        }
        for (var hy in [43.5, 70.5])
            for (var hz in [-65.6, -50.6])
            {
                tools = append(tools, cylX(context, id + ("m3_" ~ k), hy, hz, xF - 1, xF + tF + 1, 1.7));
                // 6.5 mm access bore through the wedge for the screw head and the hex key
                tools = append(tools, cylX(context, id + ("kb_" ~ k), hy, hz, xF + tF, 100, 3.25));
                k += 1;
            }
        finish(context, id + "bracket", solids, tools, "Pi HQ mount - bracket", color(0.95, 0.55, 0.1));

        // ===== CAMERA CARRIER =====
        // One solid 6 mm frame standing 3 mm above the shelf on 3 push screws, printed face-down on its underside.
        // A straight-through 39 x 39 opening under the board (no thin floor strips), with solid corner blocks that
        // carry the 4 HQ holes (board sits on them); 4.5 mm walls at -x / +x, 11.5 / 13.5 mm at -z / +z.
        const pcX0 = 24;     // plate x extent: cx - 24 .. cx + 24 (back block cut back to x 59, bracket end at x 109.5)
        const pcX1 = 24;
        const pcZ0 = 31;     // plate z extent: cz - 31 .. cz + 33 (spine at z -40, deck end at z 32.5)
        const pcZ1 = 33;
        const op = 19.5;     // half opening (board is 38 x 38)
        const cb = 11.75;    // corner blocks from 11.75 to 19.5 around the 30 x 30 holes
        const plate = mkBox(context, id + "cplate", vector(cx - pcX0, yC0, cz - pcZ0), vector(cx + pcX1, yB, cz + pcZ1));
        opBoolean(context, id + "cop", { "tools" : mkBox(context, id + "copen", vector(cx - op, yC0 - 1, cz - op), vector(cx + op, yB + 1, cz + op)),
                "targets" : plate, "operationType" : BooleanOperationType.SUBTRACTION });
        var cs = [plate];
        var ct = [];
        k = 0;
        for (var sx in [-1, 1])
            for (var sz in [-1, 1])
            {
                cs = append(cs, mkBox(context, id + ("cblk" ~ k), vector(cx + min(sx * cb, sx * (op + 0.1)), yC0, cz + min(sz * cb, sz * (op + 0.1))), vector(cx + max(sx * cb, sx * (op + 0.1)), yB, cz + max(sz * cb, sz * (op + 0.1)))));
                ct = append(ct, cylY(context, id + ("pilot" ~ k), cx + sx * half, cz + sz * half, yC0 - 1, yB + 1, 1.1));
                k += 1;
            }
        // clamp slots 4.5 (x) x 7.0 (z): an M3 shank (3.0) travels x -1 .. +0.5, z -3 .. +1 and then stops on the
        // slot ends (screw sits at -dx, -dz from nominal); DIN 125 M3 washers (OD 7) cover them
        k = 0;
        for (var c in clamps)
        {
            const sxc = cx + (c[0] - ax) + 0.25;
            const szc = cz + (c[1] - az) + 1;
            ct = append(ct, mkBox(context, id + ("slot" ~ k), vector(sxc - 2.25, yC0 - 1, szc - 3.5), vector(sxc + 2.25, yB + 1, szc + 3.5)));
            k += 1;
        }
        // push screws: M3 hex nut pocket from the underside (5.6 AF, 2.5 deep), so the shelf reaction presses the nut
        // into the carrier; its small roof over the 3.4 hole is the only bridge (nut pockets may use support)
        k = 0;
        for (var q in pushes)
        {
            const pxc = cx + (q[0] - ax);
            const pzc = cz + (q[1] - az);
            ct = append(ct, cylY(context, id + ("ph_" ~ k), pxc, pzc, yC0 - 1, yB + 1, 1.7));
            ct = append(ct, hexY(context, id + ("pn_" ~ k), pxc, pzc, yC0 - 1, yC0 + 2.5, 5.6));
            k += 1;
        }
        finish(context, id + "carrier", cs, ct, "Pi HQ mount - camera carrier", color(0.2, 0.5, 0.9));

        if (definition.showRef)
        {
            // HQ board + CS ring (36 dia, 18 mm), printed C-mount extension (31 dia, 6 mm), lens body to the top
            const tPcb = 1.4;
            var r = [];
            var rt = [];
            r = append(r, mkBox(context, id + "pcb", vector(cx - 19, yB, cz - 19), vector(cx + 19, yB + tPcb, cz + 19)));
            for (var sx in [-1, 1])
                for (var sz in [-1, 1])
                    rt = append(rt, cylY(context, id + ("ph" ~ (sx + 1) ~ (sz + 1)), cx + sx * half, cz + sz * half, yB - 1, yB + tPcb + 1, 1.25));
            r = append(r, cylY(context, id + "ring", cx, cz, yB + tPcb, yB + 18, 18));
            r = append(r, cylY(context, id + "adapter", cx, cz, yB + 18, yB + 24, 15.5));
            finish(context, id + "hq", r, rt, "REF Pi HQ camera + printed C-mount extension", color(0.1, 0.45, 0.15));
            const ql = cylY(context, id + "lens", cx, cz, yB + 24, yB + stackH, definition.lensDia / millimeter / 2);
            setProperty(context, { "entities" : ql, "propertyType" : PropertyType.NAME, "value" : "REF tube lens" });
            setProperty(context, { "entities" : ql, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.15, 0.15, 0.15) });
            // levelling hardware (reference). PULL: M3 x 18 SHCS + DIN 125 M3 washer on the carrier, square nut under
            // the shelf. PUSH: M3 x 12 SHCS in a hex nut in the carrier, tip on the shelf top (head 3 mm proud at the nominal 3 mm gap).
            var hw = [];
            k = 0;
            for (var c in clamps)
            {
                hw = append(hw, cylY(context, id + ("wsh" ~ k), c[0], c[1], yB, yB + 0.5, 3.5));
                hw = append(hw, cylY(context, id + ("head" ~ k), c[0], c[1], yB + 0.5, yB + 3.5, 2.75));
                hw = append(hw, cylY(context, id + ("shank" ~ k), c[0], c[1], yB + 0.5 - 18, yB + 0.5, 1.5));
                hw = append(hw, mkBox(context, id + ("nut" ~ k), vector(c[0] - 2.75, yS0 + 0.2, c[1] - 2.75), vector(c[0] + 2.75, yS0 + 2.0, c[1] + 2.75)));
                k += 1;
            }
            var pw = [];
            k = 0;
            for (var q in pushes)
            {
                const pxc = cx + (q[0] - ax);
                const pzc = cz + (q[1] - az);
                pw = append(pw, cylY(context, id + ("phd" ~ k), pxc, pzc, yTop + 12, yTop + 15, 2.75));
                pw = append(pw, cylY(context, id + ("psh" ~ k), pxc, pzc, yTop, yTop + 12, 1.5));
                pw = append(pw, hexY(context, id + ("pnt" ~ k), pxc, pzc, yC0, yC0 + 2.4, 5.5));
                k += 1;
            }
            setProperty(context, { "entities" : qUnion(hw), "propertyType" : PropertyType.NAME, "value" : "REF pull screw / washer / nut" });
            setProperty(context, { "entities" : qUnion(hw), "propertyType" : PropertyType.APPEARANCE, "value" : color(0.75, 0.75, 0.78) });
            setProperty(context, { "entities" : qUnion(pw), "propertyType" : PropertyType.NAME, "value" : "REF push screw / nut" });
            setProperty(context, { "entities" : qUnion(pw), "propertyType" : PropertyType.APPEARANCE, "value" : color(0.85, 0.1, 0.1) });
            reportFeatureInfo(context, id, "HQ board underside y " ~ roundToPrecision(yB, 1) ~ ", lens front y " ~ roundToPrecision(yB + stackH, 1) ~ ", shelf underside y " ~ roundToPrecision(yS0, 1));
        }
    }, { stackH : 72 * millimeter, lensTopGap : 22 * millimeter, lensDia : 30 * millimeter, dx : 0 * millimeter, dz : 0 * millimeter, showRef : true });
