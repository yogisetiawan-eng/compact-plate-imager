import sys, json, time
sys.path.insert(0, '/home/user/compact-plate-imager/calc')
from hq_mount_geom import *
from hq_mount_fea import run
s_c, c_c = carrier()
solids = [lambda X,Y,Z: box(X,Y,Z,48,54,36,73.5,-71,-47.6),
          lambda X,Y,Z: box(X,Y,Z,50,54,18.5,37,-71,-47.6),
          lambda X,Y,Z: box(X,Y,Z,50,117.5,18.5,22,-71,-40),
          lambda X,Y,Z: box(X,Y,Z,50,117.5,18.5,22,-40.5,19.5),
          lambda X,Y,Z: box(X,Y,Z,54,117.5,21.5,32,-43.5,-40),
          lambda X,Y,Z: box(X,Y,Z,54,75,21.5,32,-71,-67.5)] + s_c
cuts = [lambda X,Y,Z: box(X,Y,Z,62,107,17,23,-28,16)]
# carrier added after the cut
class G(Geom):
    def __call__(self,X,Y,Z):
        m = np.zeros(X.shape, np.int8)
        for s in solids[:6]: m[s(X,Y,Z)] = 1
        for c in cuts: m[c(X,Y,Z)] = 0
        for s in s_c: m[s(X,Y,Z)] = 1
        for c in c_c: m[c(X,Y,Z)] = 0
        for c in camera(): m[c(X,Y,Z)] = 2
        return m
g = G(solids, cuts, camera(), SCREWS, PROBES, (48,118,18.5,88.5,-71,20))
t=time.time(); r = run(g, h=1.0, label="v3 PETG"); r["time_s"]=round(time.time()-t,1)
print(json.dumps(r))
