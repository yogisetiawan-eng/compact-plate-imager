FeatureScript 3132;
import(path : "onshape/std/common.fs", version : "3132.0");

// Compact Plate Imager - Z flexure mechanism, 20 mm travel (+-10 mm)
// Folded compound parallelograms (one per side, two blade levels), reinforced leaf springs,
// 2:1 slaving lever for the intermediate bodies, lead-screw drive placeholder.
// Iteration 1: PETG printed blades (hinge 1.2 mm, middle 4 mm, ends 3 mm).
// Iteration 2: 301 spring-temper sheet 0.020 in (0.508 mm) strips + 3 mm stiffeners over the middle.
// All dimensions in mm. Column axis = Z, nominal (Z = 0) position.

export enum FlexureIteration
{
    annotation { "Name" : "1 - PETG printed blades" }
    PETG,
    annotation { "Name" : "2 - 301 stainless 0.020 in blades" }
    SS301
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

function finish(context is Context, id is Id, bodies is array, name is string, col is Color)
{
    var q = qUnion(bodies);
    if (size(bodies) > 1)
    {
        opBoolean(context, id, { "tools" : q, "operationType" : BooleanOperationType.UNION });
    }
    setProperty(context, { "entities" : q, "propertyType" : PropertyType.NAME, "value" : name });
    setProperty(context, { "entities" : q, "propertyType" : PropertyType.APPEARANCE, "value" : col });
}

function tag(context is Context, q is Query, name is string, col is Color)
{
    setProperty(context, { "entities" : q, "propertyType" : PropertyType.NAME, "value" : name });
    setProperty(context, { "entities" : q, "propertyType" : PropertyType.APPEARANCE, "value" : col });
}

annotation { "Feature Type Name" : "Z Flexure Mechanism", "Feature Type Description" : "20 mm travel Z flexure for the compact plate imager" }
export const zFlexureMechanism = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Iteration" }
        definition.iteration is FlexureIteration;

        annotation { "Name" : "Show optical column (reference)" }
        definition.showColumn is boolean;
    }
    {
        const steel = definition.iteration == FlexureIteration.SS301;

        // ---- key dimensions (mm)
        const ZL = [30, 80];          // blade planes (two levels, 50 mm apart)
        const B = 10;                 // blade width
        const YA = -42.5;             // -y clamp zone start
        const YF0 = -32.5;            // free span start
        const YM0 = -13;              // stiff middle start
        const YM1 = 13;               // stiff middle end
        const YF1 = 32.5;             // free span end
        const YB = 42.5;              // +y clamp zone end
        const XI = 24;                // inner (carrier-stage) blade band x 24..34
        const XO = 38;                // outer (frame-stage) blade band x 38..48
        var tc = 3;                   // blade thickness in the clamps
        if (steel)
        {
            tc = 0.508;
        }
        const h = tc / 2;

        const cFrame = color(0.72, 0.75, 0.80);
        const cCarrier = color(0.30, 0.50, 0.90);
        const cInter = color(0.20, 0.70, 0.40);
        const cLever = color(0.85, 0.20, 0.20);
        const cClamp = color(0.25, 0.27, 0.30);
        var cBlade = color(0.95, 0.55, 0.15);
        if (steel)
        {
            cBlade = color(0.80, 0.82, 0.85);
        }

        // ---- fixed frame: base, side walls, back wall, outer-blade clamp blocks, lever pivot, motor mount
        var frame = [];
        frame = append(frame, mkBox(context, id + "base", vector(-58, -72, 0), vector(58, 78, 6)));
        frame = append(frame, mkBox(context, id + "wallR", vector(48, -50, 6), vector(56, 70, 100)));
        frame = append(frame, mkBox(context, id + "wallL", vector(-56, -50, 6), vector(-48, 70, 100)));
        frame = append(frame, mkBox(context, id + "wallB", vector(-56, 70, 6), vector(56, 78, 100)));
        frame = append(frame, mkBox(context, id + "pivot", vector(-8, 66, 40), vector(8, 70, 54)));
        for (var lv = 0; lv < 2; lv += 1)
        {
            const z = ZL[lv];
            frame = append(frame, mkBox(context, id + ("fcR" ~ lv), vector(XO, YA, z - 8), vector(48, YF0, z - h)));
            frame = append(frame, mkBox(context, id + ("fcL" ~ lv), vector(-48, YA, z - 8), vector(-XO, YF0, z - h)));
        }
        finish(context, id + "frameU", frame, "Frame", cFrame);

        // ---- carrier: plates at both levels, spine, inner-blade clamp blocks, lever arm, nut bracket
        var car = [];
        for (var lv = 0; lv < 2; lv += 1)
        {
            const z = ZL[lv];
            const plate = mkBox(context, id + ("cp" ~ lv), vector(-22, -26, z - 6), vector(22, 26, z - 2));
            // through-hole for the optical column
            opBoolean(context, id + ("cph" ~ lv), {
                        "tools" : mkCyl(context, id + ("cpt" ~ lv), vector(0, 0, z - 7), vector(0, 0, z - 1), 18.5),
                        "targets" : plate,
                        "operationType" : BooleanOperationType.SUBTRACTION });
            car = append(car, plate);
            car = append(car, mkBox(context, id + ("ccR" ~ lv), vector(20, YA, z - 8), vector(XI + B, -24, z - h)));
            car = append(car, mkBox(context, id + ("ccL" ~ lv), vector(-(XI + B), YA, z - 8), vector(-20, -24, z - h)));
        }
        car = append(car, mkBox(context, id + "csR", vector(20, -26, ZL[0] - 6), vector(22, 26, ZL[1] - 2)));
        car = append(car, mkBox(context, id + "csL", vector(-22, -26, ZL[0] - 6), vector(-20, 26, ZL[1] - 2)));
        car = append(car, mkBox(context, id + "csB", vector(-22, 24, ZL[0] - 6), vector(22, 26, ZL[1] - 2)));
        car = append(car, mkBox(context, id + "csF", vector(-22, -26, ZL[0] - 6), vector(22, -24, ZL[1] - 2)));
        car = append(car, mkBox(context, id + "arm", vector(-6, 24, 38), vector(6, 38, 44)));
        car = append(car, mkBox(context, id + "nut", vector(-8, -58, 60), vector(8, -26, 68)));
        finish(context, id + "carU", car, "Carrier", cCarrier);

        // ---- intermediate body: +y bars at both levels and sides, side posts, back tie, link to lever
        var inter = [];
        for (var lv = 0; lv < 2; lv += 1)
        {
            const z = ZL[lv];
            inter = append(inter, mkBox(context, id + ("ibR" ~ lv), vector(XI, YF1, z - 8), vector(48, YB, z - h)));
            inter = append(inter, mkBox(context, id + ("ibL" ~ lv), vector(-48, YF1, z - 8), vector(-XI, YB, z - h)));
        }
        inter = append(inter, mkBox(context, id + "ipR", vector(XI, YB, ZL[0] - 8), vector(48, 48.5, ZL[1] - h)));
        inter = append(inter, mkBox(context, id + "ipL", vector(-48, YB, ZL[0] - 8), vector(-XI, 48.5, ZL[1] - h)));
        inter = append(inter, mkBox(context, id + "itie", vector(-48, 48.5, 52), vector(48, 54.5, 58)));
        inter = append(inter, mkBox(context, id + "ilink", vector(-2, 48.5, 50), vector(2, 50.5, 52)));
        finish(context, id + "intU", inter, "Intermediate body", cInter);

        // ---- slaving lever: pivot at the frame block (y 66), intermediate link at y 49.5 (16.5 mm), carrier arm at y 33 (33 mm) -> 2:1
        tag(context, mkBox(context, id + "lever", vector(-3, 29, 44), vector(3, 66, 50)), "Slaving lever 2:1", cLever);

        // ---- blades and clamp bars: 2 sides x 2 levels x (inner, outer)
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
                    const bid = "bl" ~ nb;
                    if (steel)
                    {
                        // flat 301 strip + 6061 stiffener plates above and below the middle
                        tag(context, mkBox(context, id + bid, vector(xa, YA, z - h), vector(xb, YB, z + h)), "Blade 301 " ~ nb, cBlade);
                        tag(context, mkBox(context, id + (bid ~ "s1"), vector(xa, YM0, z + h), vector(xb, YM1, z + h + 3)), "Stiffener " ~ nb ~ "a", cClamp);
                        tag(context, mkBox(context, id + (bid ~ "s2"), vector(xa, YM0, z - h - 3), vector(xb, YM1, z - h)), "Stiffener " ~ nb ~ "b", cClamp);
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
                        finish(context, id + (bid ~ "u"), seg, "Blade PETG " ~ nb, cBlade);
                    }
                    // clamp bars over both blade ends
                    tag(context, mkBox(context, id + (bid ~ "c1"), vector(xa, YA, z + h), vector(xb, YF0, z + h + 3)), "Clamp bar " ~ nb ~ "a", cClamp);
                    tag(context, mkBox(context, id + (bid ~ "c2"), vector(xa, YF1, z + h), vector(xb, YB, z + h + 3)), "Clamp bar " ~ nb ~ "b", cClamp);
                    nb += 1;
                }
            }
        }

        // ---- drive placeholder: NEMA 11 on the base, M4 x 0.5 lead screw to the carrier nut bracket
        tag(context, mkBox(context, id + "motor", vector(-14, -64, 6), vector(14, -36, 38)), "NEMA 11 (placeholder)", color(0.1, 0.1, 0.12));
        tag(context, mkCyl(context, id + "screw", vector(0, -50, 38), vector(0, -50, 96), 2), "Lead screw M4x0.5", color(0.6, 0.6, 0.65));

        // ---- optional reference column: camera, tube lens, turret, objectives
        if (definition.showColumn)
        {
            tag(context, mkBox(context, id + "cam", vector(-19, -19, 17), vector(19, 19, 18.6)), "REF HQ camera", color(0.12, 0.5, 0.25));
            tag(context, mkCyl(context, id + "cmount", vector(0, 0, 18.6), vector(0, 0, 39.5), 18), "REF C-mount body", color(0.2, 0.2, 0.22));
            tag(context, mkCyl(context, id + "lens", vector(0, 0, 39.5), vector(0, 0, 80), 15), "REF tube lens CIL536", color(0.08, 0.08, 0.1));
            tag(context, mkCyl(context, id + "turret", vector(-13, 0, 82.5), vector(-13, 0, 86), 27), "REF turret", color(0.2, 0.2, 0.22));
            tag(context, mkCyl(context, id + "obj10", vector(0, 0, 86), vector(0, 0, 120.4), 10), "REF RMS10X", color(0.15, 0.15, 0.17));
            tag(context, mkCyl(context, id + "obj2", vector(-26, 0, 86), vector(-26, 0, 125.2), 10), "REF PLN2X", color(0.15, 0.15, 0.17));
        }
    }, { iteration : FlexureIteration.PETG, showColumn : true });
