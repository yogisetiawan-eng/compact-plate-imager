FeatureScript 3149;
import(path : "onshape/std/common.fs", version : "3149.0");

// Pi HQ camera mount for the "X-Y-Optics Assembly" Part Studio (imported instrument, Y is up).
// Replaces the old horizontal camera + SM1 tube + fold mirror: the Raspberry Pi HQ camera (CS mount, C-CS adapter)
// and a C-mount tube lens stand straight up under the objective turret, centred where the objectives sit when
// switched in (x 85.0, z -5.0: PLN2X / RMS10X centre in the model, 31 mm slider stroke between them). The old
// "Optical Axis" reference line (z -1.1) is 3.9 mm further +z; there the lens would hit the laser distance sensor
// mount, which rides on the objective slider (0.3-0.8 mm overlap).
// Turret switching clearance (real part shapes, slider swept over its whole rail, -1 .. +49 mm in z):
// >= 1.8 mm everywhere at the nominal centre, and >= 1.5 mm anywhere in the carrier's adjustment range, which the
// shelf opening limits to x -1 / +0.5, z -3 / +1. In x the 30 mm lens sits in a 33.6 mm gap between the objectives
// belt clamp screw (-x) and the laser break-out board standoff (+x), both riding the slider; swap that belt clamp
// SHCS M3 x 8 for a BHCS M3 x 8 (head faces the lens) before using x < 0. In z the limit is the laser distance
// sensor mount (+z). Lens front to objectives plate: 2.0 mm, constant (both ride the Z carriage).
// Y axis: the whole Z stage rides the Y carriage along x, and the fixed Y belt idler screw (M5 countersunk, head
// top y 20, z -6 .. 4, x 120 .. 130) passes under the shelf. Over that band (z -7.5 .. 5.5) the shelf and the
// carrier underside are raised to y 21.5 (1.5 mm over the head); elsewhere the shelf underside is y 18.5, above
// every other fixed part on the path (y <= 17).
// Stiffness (voxel FE, PETG E 1.81 GPa, camera + lens 115 g): ribbed box shelf, 4 ribs, 2 flange gussets.
// Two printed parts:
//  - BRACKET. Bolts to the +x face of the Z plate (the Z carriage, x = 48) with the 4 existing M3 SHCS that hold
//    the lower -z ML9 rail block (y 43.5 / 70.5, z -65.6 / -50.6, heads now recessed in counterbores). Swap them
//    for M3 x 20 so the heads sit on the 6 mm flange: tip moves from x 35 to x 34 (5 mm thread instead of 4).
//    Its shelf has an opening around the axis and 4 M3 nut traps underneath (z -19 / +9, clear of the screw band).
//  - CAMERA CARRIER. A 40 x 40 plate that drops into the opening, with the 4 HQ bosses (30 x 30, M2.5 x 8
//    thread-forming) and two ears that rest on the shelf. The ears have 9.4 mm holes over the M3 nuts: 4 x M3 x 10
//    with DIN 9021 M5 washers (OD 15) clamp it anywhere in x -1 .. +0.5, z -3 .. +1 (the opening walls are the
//    stops). Align, then tighten.
//  - Camera and turret both ride the Z carriage, so the lens-objective gap never changes with focus.
//    Lens front (CIL536 class) at y 90, 2 mm under the objectives plate (y 92).

export enum HqLens
{
    annotation { "Name" : "50 mm C-mount, 30 dia x 40.5 (CIL536 class)" }
    CIL536,
    annotation { "Name" : "Custom length / diameter" }
    CUSTOM
}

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
        annotation { "Name" : "Tube lens" }
        definition.lens is HqLens;
        if (definition.lens == HqLens.CUSTOM)
        {
            annotation { "Name" : "Lens length (C-mount flange to front)" }
            isLength(definition.lensLength, { (millimeter) : [5, 40.5, 60] } as LengthBoundSpec);
            annotation { "Name" : "Lens diameter" }
            isLength(definition.lensDia, { (millimeter) : [10, 30, 40] } as LengthBoundSpec);
        }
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
        const yS0 = 18.5;    // shelf underside
        const yB0 = 21.5;    // shelf / carrier underside over the Y idler screw band
        const yTop = 25;     // shelf top (6.5 mm shelf, 3.5 mm over the band)
        const bandZ0 = -7.5; // Y idler screw head z -6 .. 4, +-1.5
        const bandZ1 = 5.5;
        const so = 4;        // board standoff
        const yB = yTop + so;// HQ board underside
        const half = 15;     // HQ hole pattern 30 x 30
        const zLo = -72.5;   // -z end of flange and arm
        const fy0 = 36;
        const fy1 = 73.5;    // stays below the FFC clamp at y 75
        const fz1 = -47.6;   // stays clear of the objectives belt idler holder (z >= -47)
        const yRib = 40;     // rib top
        // shelf opening = hard stops for the carrier (half-size 20): x -1 / +0.5, z -3 / +1 (see clearance note above)
        const opX0 = 21;
        const opX1 = 20.5;
        const opZ0 = 23;
        const opZ1 = 21;
        const sx0 = 27.5;    // clamp screws at x = ax +- 27.5, z = -19 / +9
        const clampZ = [-19, 9];
        const padX0 = xF + 2;
        const padX1 = 117.5;   // stays short of the Y belt idler bearing at x 118
        const padZ1 = 20;      // below the laser-scanner connector (z 23.6)

        // ===== BRACKET =====
        var solids = [];
        var tools = [];
        solids = append(solids, mkBox(context, id + "flange", vector(xF, fy0, zLo), vector(xF + tF, fy1, fz1)));
        solids = append(solids, mkBox(context, id + "web", vector(padX0, yS0, zLo), vector(xF + tF, fy0 + 1, fz1)));
        solids = append(solids, mkBox(context, id + "arm", vector(padX0, yS0, zLo), vector(padX1, yTop, -40)));
        solids = append(solids, mkBox(context, id + "pad", vector(padX0, yS0, -40.5), vector(padX1, yTop, padZ1)));
        // ribs (box shelf); they stay outside the carrier's ear / washer zone (z -27.5 .. 17)
        solids = append(solids, mkBox(context, id + "ribA", vector(xF + tF, yTop - 0.5, -43.5), vector(padX1, yRib, -40)));
        solids = append(solids, mkBox(context, id + "ribB", vector(xF + tF, yTop - 0.5, zLo), vector(padX1, yRib, -69)));
        solids = append(solids, mkBox(context, id + "ribC", vector(xF + tF, yTop - 0.5, -32.5), vector(padX1, yRib, -29)));
        solids = append(solids, mkBox(context, id + "ribD", vector(padX0, yTop - 0.5, 17.5), vector(padX1, 30, padZ1)));   // top y 30: 2.8 mm under the laser scanner (y 32.8)
        solids = append(solids, mkBox(context, id + "endwall", vector(padX1 - 3, yTop - 0.5, zLo), vector(padX1, yRib, -29)));
        // flange gussets, between the rail-block screw heads
        const gus = [[xF + 5.9, yTop - 0.5], [xF + 5.9, 66], [92, yTop - 0.5]];
        solids = append(solids, prismZ(context, id + "gus1", gus, zLo, -69));
        solids = append(solids, prismZ(context, id + "gus2", gus, -60.5, -57));
        // opening for the carrier; its walls stop the carrier at the edge of the clash-free range
        tools = append(tools, mkBox(context, id + "open", vector(ax - opX0, yS0 - 1, az - opZ0), vector(ax + opX1, yTop + 1, az + opZ1)));
        // relief over the Y belt idler screw path
        tools = append(tools, mkBox(context, id + "band", vector(padX0 - 1, yS0 - 1, bandZ0), vector(padX1 + 1, yB0, bandZ1)));
        // clamp screws: 3.4 through + square M3 nut trap (5.6 wide, 2.6 deep) from below
        var k = 0;
        for (var sx in [-1, 1])
            for (var pz in clampZ)
            {
                const px = ax + sx * sx0;
                tools = append(tools, cylY(context, id + ("cs" ~ k), px, pz, yS0 - 1, yTop + 1, 1.7));
                tools = append(tools, mkBox(context, id + ("nt" ~ k), vector(px - 2.8, yS0 - 1, pz - 2.8), vector(px + 2.8, yS0 + 2.6, pz + 2.8)));
                k += 1;
            }
        for (var hy in [43.5, 70.5])
            for (var hz in [-65.6, -50.6])
            {
                tools = append(tools, cylX(context, id + ("m3_" ~ k), hy, hz, xF - 1, xF + tF + 1, 1.7));
                k += 1;
            }
        finish(context, id + "bracket", solids, tools, "Pi HQ mount - bracket", color(0.95, 0.55, 0.1));

        // ===== CAMERA CARRIER =====
        var cs = [];
        var ct = [];
        cs = append(cs, mkBox(context, id + "cmain", vector(cx - 20, yB0, cz - 20), vector(cx + 20, yTop, cz + 20)));
        // ears resting on the shelf top (only outside the board footprint)
        cs = append(cs, mkBox(context, id + "cearL", vector(cx - 32.5, yTop, cz - 19.5), vector(cx - 18, yTop + 3, cz + 21)));
        cs = append(cs, mkBox(context, id + "cearR", vector(cx + 18, yTop, cz - 19.5), vector(cx + 33.5, yTop + 3, cz + 21)));
        k = 0;
        for (var sx in [-1, 1])
            for (var sz in [-1, 1])
            {
                cs = append(cs, cylY(context, id + ("boss" ~ k), cx + sx * half, cz + sz * half, yTop, yB, 3.25));
                ct = append(ct, cylY(context, id + ("pilot" ~ k), cx + sx * half, cz + sz * half, yB0 - 1, yB + 1, 1.1));
                k += 1;
            }
        // 9.4 mm clamp holes, centred on the middle of the adjustment range (screw sits at -dx, -dz from nominal)
        k = 0;
        for (var sx in [-1, 1])
            for (var pz in clampZ)
            {
                ct = append(ct, cylY(context, id + ("slot" ~ k), cx + sx * sx0 + 0.25, cz + (pz - az) + 1, yTop - 1, yTop + 4, 4.7));
                k += 1;
            }
        // central window under the board (components / connector)
        ct = append(ct, mkBox(context, id + "cwin", vector(cx - 10, yB0 - 1, cz - 10), vector(cx + 10, yB + 1, cz + 10)));
        finish(context, id + "carrier", cs, ct, "Pi HQ mount - camera carrier", color(0.2, 0.5, 0.9));

        if (definition.showRef)
        {
            const lensL = definition.lens == HqLens.CUSTOM ? definition.lensLength / millimeter : 40.5;
            const lensD = definition.lens == HqLens.CUSTOM ? definition.lensDia / millimeter : 30;
            const tPcb = 1.4;
            const ySensor = yB + tPcb + 1.6;     // approx. sensor surface
            const yCS = ySensor + 12.5;           // CS flange at minimum back focus
            const yC = yCS + 5;                   // C-CS adapter ring
            var r = [];
            var rt = [];
            r = append(r, mkBox(context, id + "pcb", vector(cx - 19, yB, cz - 19), vector(cx + 19, yB + tPcb, cz + 19)));
            for (var sx in [-1, 1])
                for (var sz in [-1, 1])
                    rt = append(rt, cylY(context, id + ("ph" ~ (sx + 1) ~ (sz + 1)), cx + sx * half, cz + sz * half, yB - 1, yB + tPcb + 1, 1.25));
            r = append(r, cylY(context, id + "ring", cx, cz, yB + tPcb, yCS, 18));
            r = append(r, cylY(context, id + "adapter", cx, cz, yCS, yC, 15.5));
            finish(context, id + "hq", r, rt, "REF Pi HQ camera (CS) + C-CS adapter", color(0.1, 0.45, 0.15));
            const ql = cylY(context, id + "lens", cx, cz, yC, yC + lensL, lensD / 2);
            setProperty(context, { "entities" : ql, "propertyType" : PropertyType.NAME, "value" : "REF tube lens" });
            setProperty(context, { "entities" : ql, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.15, 0.15, 0.15) });
            reportFeatureInfo(context, id, "Lens front at y " ~ roundToPrecision(yC + lensL, 1) ~ " (objectives plate underside y 92)");
        }
    }, { lens : HqLens.CIL536, lensLength : 40.5 * millimeter, lensDia : 30 * millimeter, dx : 0 * millimeter, dz : 0 * millimeter, showRef : true });
