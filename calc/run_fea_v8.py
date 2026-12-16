# Pi HQ mount v5: 72 mm stack (carrier face / board underside to lens front), lens front 2 mm under the
# objectives plate (y 92) -> board underside y 18. Base (Y stage) ignored per Yose.
import sys, json, time
sys.path.insert(0, '/home/user/compact-plate-imager/calc')
import numpy as np
from hq_mount_geom import box, cyly, Geom
from hq_mount_fea import run

AX, AZ = 85.0, -5.0
SCREWS = [(43.5,-65.6),(43.5,-50.6),(70.5,-65.6),(70.5,-50.6)]
STACK = 72.0
yB = 92.0 - 12.0 - STACK          # board underside 18
yTop = yB - 4                    # shelf top 14
yS0 = yTop - 6.5                 # shelf underside 7.5
yRib = 40
def tri(X,Y,Z,z0,z1, p):
    (x1,y1),(x2,y2),(x3,y3) = p
    d = (y2-y3)*(x1-x3)+(x3-x2)*(y1-y3)
    a = ((y2-y3)*(X-x3)+(x3-x2)*(Y-y3))/d; b = ((y3-y1)*(X-x3)+(x1-x3)*(Y-y3))/d; c = 1-a-b
    return (a>=0)&(b>=0)&(c>=0)&(Z>=z0)&(Z<=z1)
def geom_v5(cx=AX, cz=AZ):
    zLo = -72.5
    g = [(53.9,yTop-0.5),(53.9,66),(92,yTop-0.5)]
    hB = float(__import__('os').environ.get('HBLK', '12'))   # block height above the deck
    yBl = yTop + hB
    br = [lambda X,Y,Z: box(X,Y,Z,48,54,36,73.5,zLo,-47.6),
          lambda X,Y,Z: box(X,Y,Z,50,54,yS0,37,zLo,-47.6),
          lambda X,Y,Z: box(X,Y,Z,50,109.5,yS0,yTop,zLo,20),
          lambda X,Y,Z: box(X,Y,Z,73.5,109.5,yS0,yTop,19,32.5),
          lambda X,Y,Z: box(X,Y,Z,54,109.5,yTop-0.5,yBl,zLo,-40),     # -z spine (solid)
          lambda X,Y,Z: box(X,Y,Z,54,63.5,yTop-0.5,yBl,zLo,20),       # back block behind the camera
          lambda X,Y,Z: tri(X,Y,Z,zLo,-47.6,g) & ~((np.hypot(Y-43.5,Z+65.6)<3.25)|(np.hypot(Y-43.5,Z+50.6)<3.25))]   # one wedge, key holes
    brc = [lambda X,Y,Z: box(X,Y,Z,AX-21,AX+20.5,yS0-1,yTop+0.01,AZ-23,AZ+21)]
    car = [lambda X,Y,Z: box(X,Y,Z,cx-20,cx+20,yTop-3.5,yTop,cz-20,cz+20),
           lambda X,Y,Z: box(X,Y,Z,cx-18,cx+18,yTop,yTop+5,cz-31,cz-20),
           lambda X,Y,Z: box(X,Y,Z,cx-7,cx+20.5,yTop,yTop+5,cz+20,cz+33)]
    for sx in (-1,1):
        for sz in (-1,1):
            car.append(lambda X,Y,Z,sx=sx,sz=sz: cyly(X,Y,Z,cx+sx*15,cz+sz*15,yTop,yB,3.25))
    carc = [lambda X,Y,Z: box(X,Y,Z,cx-10,cx+10,yTop-4.5,yB+1,cz-10,cz+10)]
    cam = [lambda X,Y,Z: box(X,Y,Z,cx-19,cx+19,yB,yB+1.5,cz-19,cz+19),
           lambda X,Y,Z: cyly(X,Y,Z,cx,cz,yB+1.4,yB+18,18)&~cyly(X,Y,Z,cx,cz,yB+1.4,yB+18,16),
           lambda X,Y,Z: cyly(X,Y,Z,cx,cz,yB+18,yB+STACK,15)&~cyly(X,Y,Z,cx,cz,yB+18,yB+STACK,13)]
    class G(Geom):
        def __call__(self,X,Y,Z):
            m = np.zeros(X.shape, np.int8)
            for s in br: m[s(X,Y,Z)] = 1
            for c in brc: m[c(X,Y,Z)] = 0
            for s in car: m[s(X,Y,Z)] = 1
            for c in carc: m[c(X,Y,Z)] = 0
            for c in cam: m[c(X,Y,Z)] = 2
            return m
    probes = {"lens_top": (cx, yB+STACK-1, cz), "board": (cx+19, yB, cz), "shelf_tip": (108, yTop-1, cz)}
    return G([],[],[],SCREWS,probes,(48,110,yS0,yB+STACK+1,-73,33))
if __name__ == "__main__":
    E = float(sys.argv[1]) if len(sys.argv)>1 else 1810e6
    m = float(sys.argv[2]) if len(sys.argv)>2 else 0.13
    t=time.time(); r = run(geom_v5(), h=float(__import__("os").environ.get("H","1.0")), E=E, cam_mass=m, label=f"v8 lowered 10 block {__import__('os').environ.get('HBLK','12')} 72mm stack E={E/1e6:.0f}MPa cam {m*1000:.0f} g"); r["time_s"]=round(time.time()-t,1)
    print(json.dumps(r))
