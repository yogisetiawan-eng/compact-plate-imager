FeatureScript 3149;
import(path : "onshape/std/common.fs", version : "3149.0");

// Pi HQ camera mount for the "X-Y-Optics Assembly" Part Studio (imported instrument, Y is up).
// Replaces the old horizontal camera + SM1 tube + fold mirror: the Raspberry Pi HQ camera (CS mount, C-CS adapter)
// and a C-mount tube lens stand straight up under the objective turret, centred where the objectives sit when
// switched in (x 85.0, z -5.0: PLN2X / RMS10X centre in the model, 31 mm slider stroke between them). The old
// "Optical Axis" reference line (z -1.1) is 3.9 mm further +z; there the lens would hit the laser distance sensor
// mount, which rides on the objective slider (0.3-0.8 mm overlap).
// Turret switching clearance (real part shapes, slider swept over its whole rail, -1 .. +49 mm in z):
// >= 2.6 mm everywhere at the nominal centre (closest: laser distance sensor mount at the 2X end), and
// >= 1.5 mm anywhere in the carrier's adjustment range, which the shelf opening limits to x -3 / +2, z -3 / +1
// (further +x the lens nears the laser break-out board mount, further +z the laser distance sensor mount).
// Two printed parts:
//  - BRACKET. Bolts to the +x face of the Z plate (the Z carriage, x = 48) with the 4 existing M3 SHCS that hold
//    the lower -z ML9 rail block (y 43.5 / 70.5, z -65.6 / -50.6, heads now recessed in counterbores). Swap them
//    for M3 x 20 so the heads sit on the 6 mm flange: tip moves from x 35 to x 34 (5 mm thread instead of 4).
//    Its shelf has an opening around the axis and 4 M3 nut traps underneath.
//  - CAMERA CARRIER. A 40 x 40 plate that drops into the opening, with the 4 HQ bosses (30 x 30, M2.5 x 8
//    thread-forming) and two ears that rest on the shelf. The ears have Ø9.4 holes over the M3 nuts: 4 x M3 x 8
//    with DIN 9021 M5 washers (OD 15) clamp it anywhere in x -3 .. +2, z -3 .. +1 (the opening walls are the
//    stops). Align, then tighten.
//  - Camera and turret both ride the Z carriage, so the lens-objective gap never changes with focus.
//  - Shelf underside at y 18.5: 3.5 mm above the Y timing belt (top y 15). Z only moves up from the modelled
//    position (Z plate is on its rubber bumper), so this gap only grows.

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
        annotation { "Name" : "Carrier shift x (alignment, -3 .. +2)" }
        isLength(definition.dx, { (millimeter) : [-3, 0, 2] } as LengthBoundSpec);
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
        const tS = 3.5;      // shelf thickness
        const yS1 = yS0 + tS;
        const so = 4;        // board standoff
        const yB = yS1 + so; // HQ board underside
        const half = 15;     // HQ hole pattern 30 x 30
        const zLo = -71;     // -z end of flange and arm
        const fy0 = 36;
        const fy1 = 73.5;    // stays below the FFC clamp at y 75
        const fz1 = -47.6;   // stays clear of the objectives belt idler holder (z >= -47)
        // shelf opening = hard stops for the carrier (half-size 20): x -3 / +2, z -3 / +1 (see clearance note above)
        const opX0 = 23;
        const opX1 = 22;
        const opZ0 = 23;
        const opZ1 = 21;
        const sx0 = 27.5;    // clamp screws at x = ax +- 27.5, z = az +- 9
        const sz0 = 9;
        const padX0 = xF + 2;
        const padX1 = ax + 32.5;   // 117.5: stays short of the Y belt idler bearing at x 118
        const padZ1 = az + 24.5;   // 19.5: below the laser-scanner connector (z 24, x < 72)

        // ===== BRACKET =====
        var solids = [];
        var tools = [];
        solids = append(solids, mkBox(context, id + "flange", vector(xF, fy0, zLo), vector(xF + tF, fy1, fz1)));
        solids = append(solids, mkBox(context, id + "web", vector(xF + 2, yS0, zLo), vector(xF + tF, fy0 + 1, fz1)));
        solids = append(solids, mkBox(context, id + "arm", vector(padX0, yS0, zLo), vector(padX1, yS1, -40)));
        solids = append(solids, mkBox(context, id + "pad", vector(padX0, yS0, -40.5), vector(padX1, yS1, padZ1)));
        solids = append(solids, mkBox(context, id + "rib1", vector(xF + tF, yS1 - 0.5, -43.5), vector(padX1, yS1 + 10, -40)));
        solids = append(solids, mkBox(context, id + "rib2", vector(xF + tF, yS1 - 0.5, zLo), vector(ax - 10, yS1 + 10, zLo + 3.5)));
        // opening for the carrier; its walls stop the carrier at the edge of the clash-free range
        tools = append(tools, mkBox(context, id + "open", vector(ax - opX0, yS0 - 1, az - opZ0), vector(ax + opX1, yS1 + 1, az + opZ1)));
        // clamp screws: Ø3.4 through + square M3 nut trap (5.6 wide, 2.6 deep) from below
        var k = 0;
        for (var sx in [-1, 1])
            for (var sz in [-1, 1])
            {
                const px = ax + sx * sx0;
                const pz = az + sz * sz0;
                tools = append(tools, cylY(context, id + ("cs" ~ k), px, pz, yS0 - 1, yS1 + 1, 1.7));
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
        cs = append(cs, mkBox(context, id + "cmain", vector(cx - 20, yS0, cz - 20), vector(cx + 20, yS1, cz + 20)));
        // ears resting on the shelf top
        // (only outside the board footprint, so nothing sits under the HQ back-side parts)
        cs = append(cs, mkBox(context, id + "cearL", vector(cx - sx0 - 6, yS1, cz - sz0 - 8), vector(cx - 18, yS1 + 3, cz + sz0 + 8)));
        cs = append(cs, mkBox(context, id + "cearR", vector(cx + 18, yS1, cz - sz0 - 8), vector(cx + sx0 + 6, yS1 + 3, cz + sz0 + 8)));
        k = 0;
        for (var sx in [-1, 1])
            for (var sz in [-1, 1])
            {
                cs = append(cs, cylY(context, id + ("boss" ~ k), cx + sx * half, cz + sz * half, yS1, yB, 3.25));
                ct = append(ct, cylY(context, id + ("pilot" ~ k), cx + sx * half, cz + sz * half, yS0 - 1, yB + 1, 1.1));
                ct = append(ct, cylY(context, id + ("slot" ~ k), cx + sx * sx0, cz + sz * sz0, yS0 - 1, yS1 + 4, 4.7));
                k += 1;
            }
        // central window under the board (components / connector)
        ct = append(ct, mkBox(context, id + "cwin", vector(cx - 10, yS0 - 1, cz - 10), vector(cx + 10, yS1 + 4, cz + 10)));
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
