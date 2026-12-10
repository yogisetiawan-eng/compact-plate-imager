FeatureScript 3132;
import(path : "onshape/std/common.fs", version : "3132.0");

// Compact Plate Imager - passive 2-position objective turret (RMS10X Thorlabs + PLN2X Olympus).
// Sits on the Z stage v4 lens mount (same coordinates: optical axis = Z at x = y = 0, objective shoulders at z 86,
// focus at z ~131 for both, parfocal 45 mm). No motor:
//  - Pivot P = (-21, 0), vertical: M4 shoulder screw (Ø5 x 10 shoulder) into an M4 insert in the base,
//    2 x MR105ZZ bearings back-to-back in the turret hub, wave washer under the head = no play.
//  - 90 deg between positions (objectives 21 mm from P, 29.7 mm apart) keeps the pivot clear of the Ø30 tube lens.
//  - Each position: the turret tail presses a flush Ø5 x 2.5 N52 magnet onto a Ø3 hardened dowel stop at r 27
//    (stop error shows at the objective scaled by 21/27). Magnet = passive hold + seating force.
//  - Switching: a Ø3 pin on the XY plate carriage moves along Y at x = -44.3 (parking band outside the imaging
//    range). It enters the open slot of the fork on top of the turret post and swings the turret 90 deg
//    (moving -Y: 10X -> 2X, moving +Y: 2X -> 10X); the magnet catches the other stop.
//  - Latch option SPRING: no magnets. Two M4 ball spring plungers (Ø2.5 ball, ~5-8 N, e.g. GN 615 / Misumi)
//    screw up from below into M4 inserts in the base at r 17 (10X) and r 21 (2X), 3.5 deg beside each tail position. The ball presses
//    into a Ø2 x 0.4 groove under the tail whose centre is 0.3 mm further from the stop, so the spring pushes the
//    tail onto its stop (the stop still sets the position). Set the plunger so the ball stands 0.85 mm above the
//    base top at full stroke (0.25 above the turret face); 30 deg ramps under the tail edges cam the free ball down.
//  - Latch option TOGGLE: one over-centre spring strut pushes the turret both ways. A Ø3 crank pin in a boss under
//    the turret (r 8 from P, at 180 deg in the 10X position) and a Ø3 anchor dowel in the base (r 21 from P at
//    225 deg) carry a compression strut (cradle caps + guide rod + spring OD 4.6, wire 0.6, L0 15, ~1.9 N/mm) in a
//    pocket in the base top. Dead centre is at 45 deg of travel, so the spring holds whichever stop the turret is on
//    (~50 N*mm) and snaps it the rest of the way once the pin has carried it past the middle.
// Printed: turret + base. Bought: objectives, bearings, shoulder screw, dowels, magnets.

export enum TurretPosition
{
    annotation { "Name" : "RMS10X on axis" }
    TEN,
    annotation { "Name" : "PLN2X on axis" }
    TWO
}

export enum TurretLatch
{
    annotation { "Name" : "Magnets (N52 on the stop dowels)" }
    MAGNET,
    annotation { "Name" : "Spring ball plungers (detent grooves)" }
    SPRING,
    annotation { "Name" : "Over-centre toggle spring (strut in the base)" }
    TOGGLE
}

export enum TurretMaterial
{
    annotation { "Name" : "PETG" }
    PETG,
    annotation { "Name" : "PETG-CF" }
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

function rotZ(context is Context, id is Id, q is Query, px is number, py is number, deg is number)
{
    opTransform(context, id, { "bodies" : q,
            "transform" : rotationAround(line(vector(px, py, 0) * millimeter, vector(0, 0, 1)), deg * degree) });
}

function partM(context is Context, id is Id, solids is array, tools is array, name is string, col is Color)
{
    const q = qUnion(solids);
    if (size(solids) > 1)
    {
        opBoolean(context, id + "u", { "tools" : q, "operationType" : BooleanOperationType.UNION });
    }
    if (size(tools) > 0)
    {
        opBoolean(context, id + "c", { "tools" : qUnion(tools), "targets" : q, "operationType" : BooleanOperationType.SUBTRACTION });
    }
    setProperty(context, { "entities" : q, "propertyType" : PropertyType.NAME, "value" : name });
    setProperty(context, { "entities" : q, "propertyType" : PropertyType.APPEARANCE, "value" : col });
}

annotation { "Feature Type Name" : "Objective Turret", "Feature Type Description" : "Passive 2-position turret for RMS10X + PLN2X, magnet-latched hard stops, switched by the XY carriage" }
export const objectiveTurret = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Objective on axis" }
        definition.position is TurretPosition;

        annotation { "Name" : "Latch" }
        definition.latch is TurretLatch;

        annotation { "Name" : "Material (colour)" }
        definition.version is TurretMaterial;

        annotation { "Name" : "Show XY carriage pin (reference)" }
        definition.showPin is boolean;
    }
    {
        var cP = color(0.95, 0.75, 0.35);
        if (definition.version == TurretMaterial.PETG_CF)
        {
            cP = color(0.50, 0.51, 0.55);
        }
        const cSteel = color(0.72, 0.72, 0.76);
        const cBlack = color(0.1, 0.1, 0.12);

        // ---- layout (Z stage v4 coordinates)
        const PX = -21;                        // pivot
        const PY = 0;
        const D = 21;                          // objective radius from pivot
        const ZB0 = 71;                        // base bottom = lens mount top
        const ZB1 = 80;                        // base top (tube lens top is at 80, through a Ø31 bore)
        const ZT0 = 80.6;                      // turret plate bottom
        const ZS = 86;                         // objective shoulder plane (turret top)
        const ZH1 = 90.6;                      // hub top
        const TA = 135;                        // tail direction in the 10X position (deg)
        const RS = 27;                         // stop radius (clears the seats by 1.2 mm)
        const TW = 3;                          // tail half width
        const SA = asin(4.5 / RS) / degree;    // stop angular offset (tail half width + pin radius)
        const RF = 33;                         // fork outer radius
        const ZF0 = 121;                       // fork plate (just below the plate carriage)
        const ZF1 = 126;
        const phi = definition.position == TurretPosition.TWO ? 90 : 0;
        const spring = definition.latch == TurretLatch.SPRING;
        const toggle = definition.latch == TurretLatch.TOGGLE;
        const RB = 8;                          // toggle crank pin radius (turret)
        const DT = 21;                         // toggle anchor distance from P, at 225 deg (dead centre at 45 deg of travel)
        const ZA = 78;                         // strut axis height (in a pocket in the base top)
        const AT = [PX + DT * cos(225 * degree), PY + DT * sin(225 * degree)];
        const RD1 = 17;                        // 10X plunger radius from the pivot
        const RD2 = 21;                        // 2X plunger radius (different, so no ball crosses the other groove)
        const DA = 3.5;                        // plunger angle beside the tail centre (deg)
        const GO = 0.3;                        // groove offset away from the stop (mm)
        const D1 = [PX + RD1 * cos((TA + DA) * degree), PY + RD1 * sin((TA + DA) * degree)];
        const D2 = [PX + RD2 * cos((TA + 90 - DA) * degree), PY + RD2 * sin((TA + 90 - DA) * degree)];

        const ux = cos(TA * degree);
        const uy = sin(TA * degree);
        const tx = -uy;                        // CCW tangent of the tail
        const ty = ux;

        // ================= BASE (printed, bolts to the lens mount top) =================
        var bs = [mkBox(context, id + "bB", vector(-41, -27, ZB0), vector(23, 26, ZB1))];
        var bt = [];
        bt = append(bt, mkCyl(context, id + "bLens", vector(0, 0, ZB0 - 1), vector(0, 0, ZB1 + 1), 15.5));
        var k = 0;
        for (var pt in [[16, -21], [16, 19], [-12, -21], [-12, 19]])
        {
            bt = append(bt, mkCyl(context, id + ("bh" ~ k), vector(pt[0], pt[1], ZB0 - 1), vector(pt[0], pt[1], ZB1 + 1), 1.7));
            bt = append(bt, mkCyl(context, id + ("bc" ~ k), vector(pt[0], pt[1], ZB1 - 3.2), vector(pt[0], pt[1], ZB1 + 1), 3.1));
            k += 1;
        }
        bt = append(bt, mkCyl(context, id + "bIns", vector(PX, PY, ZB1 - 8), vector(PX, PY, ZB1 + 1), 2.8));   // M4 heat-set insert
        const s1a = (TA - SA) * degree;
        const s2a = (TA + 90 + SA) * degree;
        const S1 = [PX + RS * cos(s1a), PY + RS * sin(s1a)];
        const S2 = [PX + RS * cos(s2a), PY + RS * sin(s2a)];
        bt = append(bt, mkCyl(context, id + "bS1", vector(S1[0], S1[1], ZB1 - 8), vector(S1[0], S1[1], ZB1 + 1), 1.45));   // Ø3 dowel, press
        bt = append(bt, mkCyl(context, id + "bS2", vector(S2[0], S2[1], ZB1 - 8), vector(S2[0], S2[1], ZB1 + 1), 1.45));
        if (spring)
        {
            for (var i = 0; i < 2; i += 1)
            {
                const dp = i == 0 ? D1 : D2;
                bt = append(bt, mkCyl(context, id + ("bP" ~ i), vector(dp[0], dp[1], ZB0 - 1), vector(dp[0], dp[1], ZB1 - 1.2), 2.8));   // M4 insert from below
                bt = append(bt, mkCyl(context, id + ("bQ" ~ i), vector(dp[0], dp[1], ZB1 - 1.5), vector(dp[0], dp[1], ZB1 + 1), 1.5));    // ball exit
            }
        }
        if (toggle)
        {
            bt = append(bt, mkCyl(context, id + "kA", vector(AT[0], AT[1], ZA - 2.5), vector(AT[0], AT[1], ZB1 + 1), 3.4));
            bt = append(bt, mkCyl(context, id + "kAd", vector(AT[0], AT[1], ZB0 + 1), vector(AT[0], AT[1], ZA - 2), 1.45));   // anchor dowel, press
            for (var j = 0; j <= 12; j += 1)
            {
                const th = 7.5 * j;
                const bx = PX + RB * cos((180 + th) * degree);
                const by = PY + RB * sin((180 + th) * degree);
                const ln = sqrt((bx - AT[0]) ^ 2 + (by - AT[1]) ^ 2);
                const an = atan2(by - AT[1], bx - AT[0]) / degree;
                bt = append(bt, mkCyl(context, id + ("kB" ~ j), vector(bx, by, ZA - 2.5), vector(bx, by, ZB1 + 1), 2.1));
                const fb = mkBox(context, id + ("kF" ~ j), vector(AT[0], AT[1] - 2.8, ZA - 2.5), vector(AT[0] + ln, AT[1] + 2.8, ZB1 + 1));
                rotZ(context, id + ("kFr" ~ j), fb, AT[0], AT[1], an);
                bt = append(bt, fb);
            }
        }
        partM(context, id + "base", bs, bt, "Turret base (bolts to lens mount, 4 x M3 x 12)", cP);

        // ================= TURRET (printed), built in the RMS10X-on-axis position =================
        var ts = [];
        ts = append(ts, mkCyl(context, id + "tHub", vector(PX, PY, ZT0), vector(PX, PY, ZH1), 7.5));
        ts = append(ts, mkCyl(context, id + "tSa", vector(PX + D, PY, ZT0), vector(PX + D, PY, ZS), 13));
        ts = append(ts, mkCyl(context, id + "tSb", vector(PX, PY - D, ZT0), vector(PX, PY - D, ZS), 13));
        ts = append(ts, mkBox(context, id + "tWeb", vector(PX, PY - D, ZT0), vector(PX + D, PY, ZS)));
        // tail, post and fork along TA
        const tail = mkBox(context, id + "tTail", vector(PX, PY - TW, ZT0), vector(PX + RS + 7, PY + TW, ZS));
        rotZ(context, id + "rTail", tail, PX, PY, TA);
        ts = append(ts, tail);
        const pr = 31;
        ts = append(ts, mkCyl(context, id + "tPost", vector(PX + pr * ux, PY + pr * uy, ZS - 0.5), vector(PX + pr * ux, PY + pr * uy, ZF0 + 0.5), 3));
        ts = append(ts, mkCyl(context, id + "tPostB", vector(PX + pr * ux, PY + pr * uy, ZT0), vector(PX + pr * ux, PY + pr * uy, ZS), 3));
        const fork = mkBox(context, id + "tFork", vector(PX + 17, PY - 5, ZF0), vector(PX + RF, PY + 5, ZF1));
        rotZ(context, id + "rFork", fork, PX, PY, TA);
        ts = append(ts, fork);

        var tt = [];
        tt = append(tt, mkCyl(context, id + "tRa", vector(PX + D, PY, ZT0 - 1), vector(PX + D, PY, ZS + 1), 10.16));   // RMS 0.800"-36, tap it
        tt = append(tt, mkCyl(context, id + "tRb", vector(PX, PY - D, ZT0 - 1), vector(PX, PY - D, ZS + 1), 10.16));
        tt = append(tt, mkCyl(context, id + "tBr1", vector(PX, PY, ZT0 - 1), vector(PX, PY, ZT0 + 4), 5));             // MR105ZZ
        tt = append(tt, mkCyl(context, id + "tLip", vector(PX, PY, ZT0 + 3.9), vector(PX, PY, ZT0 + 6.1), 4));
        tt = append(tt, mkCyl(context, id + "tBr2", vector(PX, PY, ZT0 + 6), vector(PX, PY, ZH1 + 1), 5));             // MR105ZZ
        const slot = mkBox(context, id + "tSlot", vector(PX + 19, PY - 1.7, ZF0 - 1), vector(PX + RF + 1, PY + 1.7, ZF1 + 1));
        rotZ(context, id + "rSlot", slot, PX, PY, TA);
        tt = append(tt, slot);
        // magnet pockets in both tail side faces at r 27 (Ø5 x 2.5, flush)
        const cx = PX + RS * ux;
        const cy = PY + RS * uy;
        const zm = (ZT0 + ZS) / 2;
        if (toggle)
        {
            ts = append(ts, mkCyl(context, id + "kBoss", vector(PX, PY, ZT0), vector(PX, PY, ZS), 10.5));
            tt = append(tt, mkCyl(context, id + "kPh", vector(PX - RB, PY, ZT0 - 1), vector(PX - RB, PY, ZT0 + 4), 1.45));   // crank pin, press
        }
        if (spring)
        {
            for (var i = 0; i < 2; i += 1)
            {
                const rd = i == 0 ? RD1 : RD2;
                const off = i == 0 ? (rd * sin(DA * degree) + GO) : -(rd * sin(DA * degree) + GO);
                const g = mkCyl(context, id + ("tG" ~ i), vector(PX + rd - 2, PY + off, ZT0 - 0.6), vector(PX + rd + 2, PY + off, ZT0 - 0.6), 1.0);
                rotZ(context, id + ("rG" ~ i), g, PX, PY, TA);
                tt = append(tt, g);
                // 30 deg lead-in ramp on the tail underside, so a free ball is cammed down instead of hitting the side face
                const sg = i == 0 ? 1 : -1;
                const rp = mkBox(context, id + ("tR" ~ i), vector(PX + 14, PY + sg * (TW - 0.5), ZT0 - 3), vector(PX + 25, PY + sg * (TW + 3.5), ZT0));
                opTransform(context, id + ("rRx" ~ i), { "bodies" : rp,
                        "transform" : rotationAround(line(vector(PX, PY + sg * (TW - 0.5), ZT0) * millimeter, vector(1, 0, 0)), sg * 30 * degree) });
                rotZ(context, id + ("rR" ~ i), rp, PX, PY, TA);
                tt = append(tt, rp);
            }
        }
        if (!spring && !toggle)
        {
        tt = append(tt, mkCyl(context, id + "tM1", vector(cx - (TW + 0.1) * tx, cy - (TW + 0.1) * ty, zm), vector(cx - (TW - 2.5) * tx, cy - (TW - 2.5) * ty, zm), 2.55));
        tt = append(tt, mkCyl(context, id + "tM2", vector(cx + (TW + 0.1) * tx, cy + (TW + 0.1) * ty, zm), vector(cx + (TW - 2.5) * tx, cy + (TW - 2.5) * ty, zm), 2.55));
        }
        if (phi != 0)
        {
            rotZ(context, id + "swT", qUnion(concatenateArrays([ts, tt])), PX, PY, phi);
        }
        partM(context, id + "tur", ts, tt, "Objective turret (tap 2 x RMS)", cP);

        // ================= BOUGHT PARTS =================
        // RMS10X Thorlabs: f 18, WD 10.6, 38.8 long incl. thread, parfocal 45
        const o10 = [mkCyl(context, id + "o10t", vector(PX + D, PY, ZS - 4.4), vector(PX + D, PY, ZS), 10.16),
                mkCyl(context, id + "o10b", vector(PX + D, PY, ZS), vector(PX + D, PY, ZS + 30), 12),
                mkCyl(context, id + "o10n", vector(PX + D, PY, ZS + 30), vector(PX + D, PY, ZS + 34.4), 7)];
        // PLN2X Olympus: f 90, WD 5.8, max Ø24, 39.1 long excl. thread, parfocal 45
        const o2 = [mkCyl(context, id + "o2t", vector(PX, PY - D, ZS - 4.4), vector(PX, PY - D, ZS), 10.16),
                mkCyl(context, id + "o2b", vector(PX, PY - D, ZS), vector(PX, PY - D, ZS + 35), 12),
                mkCyl(context, id + "o2n", vector(PX, PY - D, ZS + 35), vector(PX, PY - D, ZS + 39.1), 9)];
        var mags = [];
        if (!spring && !toggle)
        {
            mags = [mkCyl(context, id + "m1c", vector(cx - TW * tx, cy - TW * ty, zm), vector(cx - (TW - 2.5) * tx, cy - (TW - 2.5) * ty, zm), 2.5),
            mkCyl(context, id + "m2c", vector(cx + TW * tx, cy + TW * ty, zm), vector(cx + (TW - 2.5) * tx, cy + (TW - 2.5) * ty, zm), 2.5)];
        }
        if (phi != 0)
        {
            rotZ(context, id + "swO", qUnion(concatenateArrays([o10, o2, mags])), PX, PY, phi);
        }
        partM(context, id + "o10", o10, [], "RMS10X Thorlabs (10X, NA 0.25, WD 10.6)", cBlack);
        partM(context, id + "o2", o2, [], "PLN2X Olympus (2X, NA 0.06, WD 5.8)", color(0.85, 0.85, 0.88));
        if (!spring && !toggle)
        {
            partM(context, id + "m1", [mags[0]], [], "Magnet N52 Ø5 x 2.5 (10X stop)", cSteel);
            partM(context, id + "m2", [mags[1]], [], "Magnet N52 Ø5 x 2.5 (2X stop)", cSteel);
        }
        else if (spring)
        {
            for (var i = 0; i < 2; i += 1)
            {
                const dp = i == 0 ? D1 : D2;
                // ball top: 0.25 above the turret face at full stroke (free), 0.10 when seated on the groove edge (latched)
                const latched = (i == 0 && phi == 0) || (i == 1 && phi != 0);
                const zb = (latched ? ZT0 + 0.09 : ZT0 + 0.25) - 1.25;
                opSphere(context, id + ("plK" ~ i), { "center" : vector(dp[0], dp[1], zb) * millimeter, "radius" : 1.25 * millimeter });
                partM(context, id + ("pl" ~ i), [mkCyl(context, id + ("plB" ~ i), vector(dp[0], dp[1], ZB0 - 4), vector(dp[0], dp[1], ZB1 - 1.6), 2),
                            mkCyl(context, id + ("plS" ~ i), vector(dp[0], dp[1], ZB1 - 1.6), vector(dp[0], dp[1], zb), 1.25),
                            qCreatedBy(id + ("plK" ~ i), EntityType.BODY)], [],
                    i == 0 ? "Ball spring plunger M4 (10X detent)" : "Ball spring plunger M4 (2X detent)", cSteel);
            }
        }

        else
        {
            // over-centre strut, drawn at the current position
            const bx = PX + RB * cos((180 + phi) * degree);
            const by = PY + RB * sin((180 + phi) * degree);
            const ln = sqrt((bx - AT[0]) ^ 2 + (by - AT[1]) ^ 2);
            const an = atan2(by - AT[1], bx - AT[0]) / degree;
            const ax = AT[0];
            const ay = AT[1];
            partM(context, id + "kPin", [mkCyl(context, id + "kPinC", vector(bx, by, ZA - 1.5), vector(bx, by, ZT0 + 4), 1.5)], [],
                "Toggle crank pin Ø3 x 8.1, hardened (pressed into turret boss)", cSteel);
            partM(context, id + "kDow", [mkCyl(context, id + "kDowC", vector(ax, ay, ZB0 + 1), vector(ax, ay, ZB1), 1.5)], [],
                "Toggle anchor dowel Ø3 x 8, hardened (pressed into base)", cSteel);
            const cA = [mkCyl(context, id + "kcA", vector(ax, ay, ZA), vector(ax + 2.5, ay, ZA), 2.3),
                    mkCyl(context, id + "kRod", vector(ax + 2.5, ay, ZA), vector(ax + 9.5, ay, ZA), 1.0)];
            const cAt = mkCyl(context, id + "kcAt", vector(ax, ay, ZA - 3), vector(ax, ay, ZA + 3), 1.55);
            const cB = [mkCyl(context, id + "kcB", vector(ax + ln - 2.5, ay, ZA), vector(ax + ln, ay, ZA), 2.3)];
            const cBt = mkCyl(context, id + "kcBt", vector(ax + ln, ay, ZA - 3), vector(ax + ln, ay, ZA + 3), 1.55);
            const sp = [mkCyl(context, id + "kSp", vector(ax + 2.5, ay, ZA), vector(ax + ln - 2.5, ay, ZA), 2.3)];
            const spt = mkCyl(context, id + "kSpt", vector(ax + 2.4, ay, ZA), vector(ax + ln - 2.4, ay, ZA), 1.7);
            rotZ(context, id + "kRot", qUnion(concatenateArrays([cA, cB, sp, [cAt, cBt, spt]])), ax, ay, an);
            partM(context, id + "kCapA", cA, [cAt], "Toggle strut cap A + Ø2 guide rod (anchor end, cradle on dowel)", cSteel);
            partM(context, id + "kCapB", cB, [cBt], "Toggle strut cap B (crank end, cradle on pin)", cSteel);
            partM(context, id + "kSpr", sp, [spt], "Toggle spring: compression, OD 4.6, wire 0.6, L0 15, ~1.9 N/mm, solid <= 7.5", color(0.55, 0.6, 0.7));
        }

        // fixed: stops, pivot stack
        partM(context, id + "s1", [mkCyl(context, id + "s1c", vector(S1[0], S1[1], ZB1 - 8), vector(S1[0], S1[1], ZS), 1.5)], [],
            "Stop dowel Ø3 x 14, hardened (10X)", cSteel);
        partM(context, id + "s2", [mkCyl(context, id + "s2c", vector(S2[0], S2[1], ZB1 - 8), vector(S2[0], S2[1], ZS), 1.5)], [],
            "Stop dowel Ø3 x 14, hardened (2X)", cSteel);
        partM(context, id + "b1", [mkCyl(context, id + "b1o", vector(PX, PY, ZT0), vector(PX, PY, ZT0 + 4), 5)],
            [mkCyl(context, id + "b1i", vector(PX, PY, ZT0 - 1), vector(PX, PY, ZT0 + 5), 2.5)], "MR105ZZ bearing", cSteel);
        partM(context, id + "b2", [mkCyl(context, id + "b2o", vector(PX, PY, ZT0 + 6), vector(PX, PY, ZH1), 5)],
            [mkCyl(context, id + "b2i", vector(PX, PY, ZT0 + 5), vector(PX, PY, ZH1 + 1), 2.5)], "MR105ZZ bearing", cSteel);
        partM(context, id + "sc", [mkCyl(context, id + "scS", vector(PX, PY, ZB1), vector(PX, PY, ZH1 + 0.6), 2.5),
                    mkCyl(context, id + "scH", vector(PX, PY, ZH1 + 0.6), vector(PX, PY, ZH1 + 3.6), 4),
                    mkCyl(context, id + "scT", vector(PX, PY, ZB1 - 7), vector(PX, PY, ZB1), 2)], [],
            "Shoulder screw ISO 7379 Ø5 x 10, M4 (+ wave washer, 0.6 shim)", cSteel);

        if (definition.showPin)
        {
            const e = RF * cos(45 * degree);
            partM(context, id + "pin", [mkCyl(context, id + "pinC", vector(PX - e, PY + e, ZF0 + 1), vector(PX - e, PY + e, 134), 1.5)], [],
                "REF XY carriage pin Ø3 (moves along Y at x = -44.3)", color(0.8, 0.2, 0.2));
        }
    }, { position : TurretPosition.TEN, latch : TurretLatch.MAGNET, version : TurretMaterial.PETG, showPin : true });
