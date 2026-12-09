"""Sizing of the 20 mm (+-10 mm) Z flexure: folded parallelogram stages with reinforced leaf springs.

Design rules from JPE Precision Point (leaf spring, reinforced leaf spring pages):
  S-shape leaf: u_max = (1/3) L^2/(E t) * sigma_max
  axial support stiffness with deflection: C = 700 E A I / (L (700 I + u^2 A))  -> kept = 1/(1 + 12/700 (u/t)^2)
  reinforced (lambda = 1/6, gamma = 1/5): bending ~1.4 E b t^3/L^3, width ~1.3 E t b^3/L^3, axial ~2.1 E t b/L
Run: python3 calc/z_flexure.py
"""
import math

S = 20e-3            # total stroke
u = S / 4            # each folded stage takes +-5 mm
LAM, GAM = 1 / 6, 1 / 5
B = 15e-3            # blade width
M, G = 0.33, 9.81    # moving column mass (assumed)
MATS = {"17-7PH spring steel": (204e9, 300e6), "Ti-6Al-4V": (114e9, 300e6), "7075-T6 Al": (72e9, 100e6)}  # E, design stress (assumed)


def blade(E, L, t):
    l = LAM * L
    ll = L - l
    th = u / ll
    s_reinf = E * t * th / (2 * l)
    s_plain = 3 * E * t * u / L ** 2
    keep = 1 / (1 + 12 / 700 * ((th * l / 2) / t) ** 2)
    keep_plain = 1 / (1 + 12 / 700 * (u / t) ** 2)
    return th, s_reinf, s_plain, keep, keep_plain


def table():
    print("== Candidates (reinforced passing its design stress)")
    for L in (30e-3, 40e-3, 50e-3):
        for name, (E, sa) in MATS.items():
            for t in (0.10e-3, 0.15e-3, 0.20e-3, 0.30e-3):
                th, sr, sp, k, kp = blade(E, L, t)
                if sr <= sa:
                    print(f"L {L * 1e3:2.0f} t {t * 1e3:.2f} {name:20s} plain {sp / 1e6:4.0f} MPa ({kp * 100:4.1f}% kept) | "
                          f"reinforced {sr / 1e6:4.0f} MPa, {math.degrees(th):4.1f} deg, {k * 100:3.0f}% kept")


def design(name, E, L, t):
    th, sr, _, keep, _ = blade(E, L, t)
    cz = 1.4 * E * B * t ** 3 / L ** 3
    cw = 1.3 * E * t * B ** 3 / L ** 3
    ca = 2.1 * E * t * B / L
    n = 4                                   # blades per stage: 2 levels x 2 sides; 2 stages in series
    kz, kw, ka = n * cz / 2, n * cw / 2, n * ca * keep / 2
    f = kz * 10e-3
    print(f"\n== {name}: L {L * 1e3:.0f} mm, hinge {t * 1e3:.2f} mm, middle {t / GAM * 1e3:.2f} mm")
    print(f"hinge rotation {math.degrees(th):.1f} deg, stress {sr / 1e6:.0f} MPa, support stiffness kept {keep * 100:.0f}%")
    print(f"Z stiffness {kz / 1e3:.3f} N/mm, {f:.2f} N at +-10 mm; nut load {M * G - f:.2f} to {M * G + f:.2f} N (always down)")
    print(f"lateral {kw / 1e3:.0f} N/mm ({math.sqrt(kw / M) / 2 / math.pi:.0f} Hz) / {ka / 1e3:.0f} N/mm ({math.sqrt(ka / M) / 2 / math.pi:.0f} Hz)")
    par = u ** 2 / (2 * (L - LAM * L))
    print(f"arc error per stage {par * 1e6:.0f} um, residual with 1% mismatch {par * 0.01 * 1e6:.1f} um")
    return kz


if __name__ == "__main__":
    table()
    kz = design("Ti-6Al-4V monolithic EDM (recommended)", 114e9, 40e-3, 0.15e-3)
    design("17-7PH blades + stiffeners (prototype)", 204e9, 40e-3, 0.10e-3)
    lead, eta = 0.5e-3, 0.35
    fmax = M * G + kz * 10e-3 + 0.5
    print(f"\ndrive NEMA 8 + M4x0.5: {fmax * lead / (2 * math.pi * eta) * 1e3:.2f} mNm; step {lead / 200 * 1e6:.2f} um, 1/16 {lead / 3200 * 1e6:.3f} um")
