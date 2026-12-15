FeatureScript 3149;
import(path : "onshape/std/common.fs", version : "3149.0");

// Pi HQ camera mount for the "X-Y-Optics Assembly" Part Studio (imported instrument, Y is up).
// Replaces the old horizontal camera + SM1 tube + fold mirror: the Raspberry Pi HQ camera (CS mount, C-CS adapter)
// and a C-mount tube lens stand straight up under the objective turret, on the optical-axis reference line
// ("Optical Axis" part: x 84.8, z -1.1).
//  - One printed part. It bolts to the +x face of the Z plate (the Z carriage, x = 48) with the 4 existing
//    M3 SHCS that hold the lower -z ML9 rail block (y 43.5 / 70.5, z -65.6 / -50.6, heads now recessed in
//    counterbores). Swap them for M3 x 20 so the heads sit on the 6 mm flange: tip moves from x 35 to x 34
//    (5 mm thread in the rail block instead of 4, still 3 mm short of the block underside at x 31).
//  - Camera and turret both ride the Z carriage, so the lens-objective gap never changes with focus.
//  - The HQ board sits on 4 bosses (30 x 30, M2.5 x 8 thread-forming into Ø2.2 pilots), sensor up.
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

annotation { "Feature Type Name" : "Pi HQ Camera Mount", "Feature Type Description" : "Printed Raspberry Pi HQ camera mount under the objective turret, on the Z plate" }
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
        annotation { "Name" : "Board standoff height" }
        isLength(definition.standoff, { (millimeter) : [3, 4, 8] } as LengthBoundSpec);
        annotation { "Name" : "Show camera and lens (reference)" }
        definition.showRef is boolean;
    }
    {
        // ---- frame of the instrument (mm) ----
        const ax = 84.8;     // optical axis x
        const az = -1.1;     // optical axis z
        const xF = 48;       // Z plate +x face
        const tF = 6;        // flange thickness
        const yS0 = 18.5;    // shelf underside
        const tS = 3.5;      // shelf thickness
        const yS1 = yS0 + tS;
        const so = definition.standoff / millimeter;
        const yB = yS1 + so; // HQ board underside
        const half = 15;     // HQ hole pattern 30 x 30
        const zLo = -71;     // -z end of flange and arm
        const fy0 = 36;
        const fy1 = 73.5;    // stays below the FFC clamp at y 75
        const fz1 = -47.6;   // stays clear of the objectives belt idler holder (z >= -47)

        var solids = [];
        var tools = [];
        // flange on the Z plate face (4 x M3 through)
        solids = append(solids, mkBox(context, id + "flange", vector(xF, fy0, zLo), vector(xF + tF, fy1, fz1)));
        // web from the flange down to the shelf, kept 2 mm off the Y base plate edge (x 48)
        solids = append(solids, mkBox(context, id + "web", vector(xF + 2, yS0, zLo), vector(xF + tF, fy0 + 1, fz1)));
        // shelf: arm along x, then the camera pad around the axis
        solids = append(solids, mkBox(context, id + "arm", vector(xF + 2, yS0, zLo), vector(ax + 21, yS1, -40)));
        solids = append(solids, mkBox(context, id + "pad", vector(ax - 21.5, yS0, -40.5), vector(ax + 21, yS1, az + 20.5)));
        // ribs: along x on the -z edge of the pad, and along x on the arm's -z edge
        solids = append(solids, mkBox(context, id + "rib1", vector(xF + tF, yS1 - 0.5, -43.5), vector(ax + 21, yS1 + 10, -40)));
        solids = append(solids, mkBox(context, id + "rib2", vector(xF + tF, yS1 - 0.5, zLo), vector(ax - 10, yS1 + 10, zLo + 3.5)));
        // rib along z on the +x edge of the pad (beside the board, below the laser break-out board mount)
        solids = append(solids, mkBox(context, id + "rib3", vector(ax + 21 - 3, yS1 - 0.5, -40.5), vector(ax + 21, yS1 + so - 0.5, az + 20.5)));
        // board bosses
        var k = 0;
        for (var sx in [-1, 1])
            for (var sz in [-1, 1])
            {
                solids = append(solids, cylY(context, id + ("boss" ~ k), ax + sx * half, az + sz * half, yS1 - 0.5, yB, 3.25));
                tools = append(tools, cylY(context, id + ("pilot" ~ k), ax + sx * half, az + sz * half, yS0 - 1, yB + 1, 1.1));
                k += 1;
            }
        // window under the board (connector / components / weight)
        tools = append(tools, mkBox(context, id + "win", vector(ax - 10, yS0 - 1, az - 10), vector(ax + 10, yS1 + 1, az + 10)));
        // M3 clearance holes for the existing rail-block screws, through flange
        k = 0;
        for (var hy in [43.5, 70.5])
            for (var hz in [-65.6, -50.6])
            {
                tools = append(tools, cylX(context, id + ("m3_" ~ k), hy, hz, xF - 1, xF + tF + 1, 1.7));
                k += 1;
            }
        finish(context, id + "mount", solids, tools, "Pi HQ camera mount", color(0.95, 0.55, 0.1));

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
            r = append(r, mkBox(context, id + "pcb", vector(ax - 19, yB, az - 19), vector(ax + 19, yB + tPcb, az + 19)));
            for (var sx in [-1, 1])
                for (var sz in [-1, 1])
                    rt = append(rt, cylY(context, id + ("ph" ~ (sx + 1) ~ (sz + 1)), ax + sx * half, az + sz * half, yB - 1, yB + tPcb + 1, 1.25));
            r = append(r, cylY(context, id + "ring", ax, az, yB + tPcb, yCS, 18));
            r = append(r, cylY(context, id + "adapter", ax, az, yCS, yC, 15.5));
            finish(context, id + "hq", r, rt, "REF Pi HQ camera (CS) + C-CS adapter", color(0.1, 0.45, 0.15));
            const ql = cylY(context, id + "lens", ax, az, yC, yC + lensL, lensD / 2);
            setProperty(context, { "entities" : ql, "propertyType" : PropertyType.NAME, "value" : "REF tube lens" });
            setProperty(context, { "entities" : ql, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.15, 0.15, 0.15) });
            reportFeatureInfo(context, id, "Lens front at y " ~ roundToPrecision(yC + lensL, 1) ~ " (objectives plate underside y 92)");
        }
    }, { lens : HqLens.CIL536, lensLength : 40.5 * millimeter, lensDia : 30 * millimeter, standoff : 4 * millimeter, showRef : true });
