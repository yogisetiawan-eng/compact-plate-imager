"""Sizing calculations for the Compact Plate Imager (3-axis stage + LED array).

Plain Python, no dependencies. Values marked "assumed" need confirming against
the real parts. Run: python3 calc/sizing.py
"""
import math

# ---------------------------------------------------------------- optics (reference C)
F_TUBE = 50.0            # mm, C-mount 50 mm f/2.8 as tube lens
PIX = 1.55               # um, IMX477
SENSOR = (6.287, 4.712)  # mm
OBJS = {"PLN2X": (90.0, 0.06), "RMS10X": (18.0, 0.25)}  # f_obj mm (180 mm tube), NA


def optics():
    print("== Optics")
    for name, (f_obj, na) in OBJS.items():
        m = F_TUBE / f_obj
        px = PIX / m
        fov = (SENSOR[0] / m, SENSOR[1] / m)
        res = 0.61 * 0.52 / na
        print(f"{name}: M={m:.2f}x pixel@sample {px:.2f} um FOV {fov[0]:.2f} x {fov[1]:.2f} mm "
              f"Rayleigh {res:.2f} um Nyquist {'ok' if px <= res / 2 else 'under'}")


# ---------------------------------------------------------------- XY travel
FORMATS = {  # cols, rows, pitch mm, well dia mm; 96/384/1536 per ANSI/SLAS 4, others typical (assumed)
    "6": (3, 2, 39.12, 34.8), "12": (4, 3, 26.01, 22.1), "24": (6, 4, 19.3, 15.6),
    "48": (8, 6, 13.08, 11.0), "96": (12, 8, 9.0, 6.9), "384": (24, 16, 4.5, 3.7),
    "1536": (48, 32, 2.25, 1.7)}


def travel():
    print("== Travel (full-well coverage with 10X field)")
    m = F_TUBE / 18.0
    fx, fy = SENSOR[0] / m, SENSOR[1] / m
    for k, (c, r, p, d) in FORMATS.items():
        print(f"{k:>5}-well needs X {(c - 1) * p + d - fx:6.1f}  Y {(r - 1) * p + d - fy:5.1f} mm")
    print("chosen: imaging 112 x 76, mechanical stroke 114 x 78")


# ---------------------------------------------------------------- XY drive
def xy_drive():
    print("== XY drive: NEMA 8 + 6x2 C5 ball screw, folded 1:1 belt")
    lead, eta, a, vmax = 2e-3, 0.9, 2.0, 0.040
    j_rotor, j_pulleys = 3.6e-7, 1.0e-7          # kg m^2 (ST2018M rotor 3.6 g cm^2)
    t_avail = 0.015                               # N m usable at ~1200 rpm/24 V (assumed: half of 3 Ncm)
    for ax, m, f_fric, l_screw in (("Y", 0.25, 3.0, 0.115), ("X", 0.60, 4.0, 0.155)):
        ms = 7850 * math.pi * 0.003 ** 2 * l_screw
        js = 0.5 * ms * 0.003 ** 2
        t_load = (f_fric + m * a) * lead / (2 * math.pi * eta)
        t_inert = (j_rotor + js + j_pulleys) * a * 2 * math.pi / lead
        t = t_load + t_inert
        print(f"{ax}: {t * 1e3:.2f} mNm needed, margin {t_avail / t:.1f}x")
    step = lead / 200 * 1e6
    print(f"full step {step:.1f} um, 1/16 {step / 16:.3f} um, speed {vmax / lead * 60:.0f} rpm at 40 mm/s")

    def tmove(d, v=vmax, acc=a):
        da = v * v / acc
        return 2 * math.sqrt(d / acc) if d < da else d / v + v / acc
    t96 = 96 * (tmove(9e-3) + 0.05 + 0.03)
    print(f"9 mm move {tmove(9e-3):.3f} s; 96-well 1 image/well {t96:.0f} s, with 0.25 s AF {t96 + 96 * 0.25:.0f} s")


# ---------------------------------------------------------------- Z flexure + wedge
def z_axis():
    print("== Z: compound parallelogram flexure + 1:4 wedge")
    e, t, l, w = 193e9, 0.20e-3, 18e-3, 10e-3
    stroke = 3.0e-3
    d_blade = stroke / 2 / 2
    sigma = 3 * e * t * d_blade / l ** 2
    kb = 12 * e * (w * t ** 3 / 12) / l ** 3
    k = 2 * (2 * kb) / 2
    f = k * stroke / 2
    load = f + 0.06 * 9.81
    push = load * 0.25 + 0.01 * load
    torque = push * 0.5e-3 / (2 * math.pi * 0.30)
    step = 0.5e-3 / 200 * 0.25 * 1e6
    print(f"stress {sigma / 1e6:.0f} MPa, stiffness {k / 1e3:.2f} N/mm, end force {f:.1f} N")
    print(f"wedge push {push:.2f} N, screw torque {torque * 1e3:.2f} mNm (NEMA 6 holding 6.2 mNm)")
    print(f"Z per full step {step:.3f} um, per 1/16 {step / 16:.4f} um")


# ---------------------------------------------------------------- error budget
def error_budget():
    print("== XY error budget (open loop, assumed component values)")
    terms = {"C5 lead error": 18.0, "thermal 2 K over 116 mm": (23e-6 - 11.5e-6) * 2 * 116e3,
             "microstep": 0.5, "nut/belt hysteresis": 1.5, "home sensor": 1.0,
             "Abbe 20 arcsec x 60 mm": 60e-3 * 20 / 206265 * 1e6}
    rss = math.sqrt(sum(v * v for v in terms.values()))
    mapped = dict(terms, **{"C5 lead error": 2.0})
    rep = math.sqrt(0.5 ** 2 + 1.5 ** 2 + 1.0 ** 2)
    print(f"absolute {rss:.1f} um, after grid-slide map {math.sqrt(sum(v * v for v in mapped.values())):.1f} um, "
          f"repeatability {rep:.1f} um")


# ---------------------------------------------------------------- LED array
def leds_within(rmax, p):
    n = int(rmax / p) + 2
    return sum(1 for i in range(-n, n + 1) for j in range(-n, n + 1) if math.hypot(i * p, j * p) <= rmax + 1e-9)


def led_array(h=40.0, p=2.5):
    print(f"== LED array h={h} mm, pitch {p} mm")
    t_a = lambda na: h * math.tan(math.asin(na))
    r10, r2 = t_a(0.25), t_a(0.06)
    semi2 = math.hypot(*SENSOR) / (F_TUBE / 90) / 2
    print(f"NA per LED {p / h:.4f}; 10X cone r {r10:.2f} mm; 2X cone r {r2:.2f} mm")
    n = int(r10 / p) + 2
    half = sum(1 for i in range(-n, n + 1) for j in range(-n, n + 1)
               if math.hypot(i * p, j * p) <= r10 and j * p > 0.01)  # strict half, centre row excluded
    print(f"10X brightfield sigma 0.5: {leds_within(0.5 * r10, p)} LEDs; DPC half-disk {half} LEDs")
    print(f"10X darkfield NA 0.28-0.40: {leds_within(t_a(0.40), p) - leds_within(t_a(0.28), p)} LEDs")
    print(f"2X brightfield disk r {semi2 + r2:.1f} mm: {leds_within(semi2 + r2, p)} LEDs")
    ax, ay = 112 + 2 * t_a(0.40), 76 + 2 * t_a(0.40)
    nx, ny = math.floor(ax / p) + 1, math.floor(ay / p) + 1
    print(f"array {nx} x {ny} = {nx * ny} LEDs")


def layouts():
    print("== Layout envelopes incl. LED array")
    tx, ty, wall = 114, 78, 4
    optics_len = 17.5 + 49.5 + 6.5 + 45     # camera+mount, lens, gap at mid-Z, objective
    led = 40 + 0.6 + 1.6 + 2.5               # LED faces 40 mm over sample + board + cover
    a = (166, 144, 5 + 22 + 8 + 5 + 8 + 4 + optics_len + led)
    b = (228, 130, 119.5 + led)
    sample_c = 5 + 3 + optics_len            # camera board 3 mm above the 5 mm base
    hx0 = wall + 22.5 / 2 + 36               # X beam end block + beam-to-axis offset
    hy0 = max(wall + 18.5 + 18, 24 + 16 + 1)
    c = (math.ceil(hx0 + tx + 22 + wall), math.ceil(max(hy0 + ty + 22 + wall, hy0 + ty + 18 + 18.5)), sample_c + led)
    for name, (x, y, h) in (("A upright", a), ("B folded", b), ("C straight", c)):
        print(f"{name:10s} {x:.0f} x {y:.0f} x {h:.1f} mm, {x * y * h / 1e6:.2f} L")


if __name__ == "__main__":
    optics(); travel(); xy_drive(); z_axis(); error_budget(); led_array(); layouts()
