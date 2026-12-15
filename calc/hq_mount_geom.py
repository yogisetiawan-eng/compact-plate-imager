"""Geometry of the Pi HQ mount for the voxel FE check (mirrors cad/pi_hq_camera_mount.fs)."""
import numpy as np

def box(X,Y,Z,x0,x1,y0,y1,z0,z1):
    return (X>=x0)&(X<=x1)&(Y>=y0)&(Y<=y1)&(Z>=z0)&(Z<=z1)
def cyly(X,Y,Z,cx,cz,y0,y1,r):
    return ((X-cx)**2+(Z-cz)**2<=r*r)&(Y>=y0)&(Y<=y1)

class Geom:
    def __init__(self, solids, cuts, cam, screws, probes, bbox):
        self.solids, self.cuts, self.cam, self.screws, self.probes, self.bbox = solids, cuts, cam, screws, probes, bbox
    def __call__(self, X,Y,Z):
        m = np.zeros(X.shape, np.int8)
        for s in self.solids: m[s(X,Y,Z)] = 1
        for c in self.cuts: m[c(X,Y,Z)] = 0
        for c in self.cam: m[c(X,Y,Z)] = 2
        return m
    def fixed(self, P):
        f = np.zeros(len(P), bool)
        for (y,z) in self.screws:
            f |= (np.abs(P[:,0]-48)<1e-6)&((P[:,1]-y)**2+(P[:,2]-z)**2<=2.75**2+1e-9)
            f |= (np.abs(P[:,0]-48)<1e-6)&((P[:,1]-y)**2+(P[:,2]-z)**2<=5.0**2)  # clamped footprint under the head (6 mm flange)
        return f

AX, AZ = 85.0, -5.0
SCREWS = [(43.5,-65.6),(43.5,-50.6),(70.5,-65.6),(70.5,-50.6)]
def camera(cx=AX, cz=AZ):
    return [lambda X,Y,Z: box(X,Y,Z,cx-19,cx+19,26,27.5,cz-19,cz+19),
            lambda X,Y,Z: cyly(X,Y,Z,cx,cz,27.4,41.5,18)&~cyly(X,Y,Z,cx,cz,27.4,41.5,16),
            lambda X,Y,Z: cyly(X,Y,Z,cx,cz,41.5,87,15)&~cyly(X,Y,Z,cx,cz,41.5,87,13)]
# camera + lens as thin-walled stiff tubes (2 mm wall, metal barrels); density set so the stack weighs cam_mass
def carrier(cx=AX, cz=AZ):
    s = [lambda X,Y,Z: box(X,Y,Z,cx-20,cx+20,18.5,22,cz-20,cz+20),
         lambda X,Y,Z: box(X,Y,Z,cx-33.5,cx-18,22,25,cz-17,cz+17),
         lambda X,Y,Z: box(X,Y,Z,cx+18,cx+33.5,22,25,cz-17,cz+17)]
    for sx in (-1,1):
        for sz in (-1,1):
            s.append(lambda X,Y,Z,sx=sx,sz=sz: cyly(X,Y,Z,cx+sx*15,cz+sz*15,22,26,3.25))
    c = [lambda X,Y,Z: box(X,Y,Z,cx-10,cx+10,17,27,cz-10,cz+10)]
    return s, c
PROBES = {"lens_top": (AX, 87, AZ), "board": (AX+19, 26, AZ), "shelf_tip": (117, 20, AZ)}
