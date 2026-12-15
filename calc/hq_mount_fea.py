"""Quick voxel FE check of the Pi HQ camera mount (bracket + carrier + camera/lens as a stiff mass).

Hex8 voxels (h mm), linear elastic, sparse direct solve. Coordinates = X-Y-Optics Assembly Part Studio (Y up, mm).
Static: gravity (-y) on everything. Modal: lowest eigenfrequencies.
Fixed: nodes on the flange face x = 48 within the M3 head footprint (r 2.75) around the 4 screws, plus the
contact patch under each head on the outer face is NOT used (conservative: only the clamped annulus is fixed).
Hex8 with 3-4 elements through 3.5 mm walls is somewhat too stiff in bending; read the results as +-30 %.
"""
import sys, json
import numpy as np
import scipy.sparse as sp
import scipy.sparse.linalg as spla

def hex8_KM(E, nu, h, rho):
    # 2x2x2 Gauss
    g = 1/np.sqrt(3)
    D = E/((1+nu)*(1-2*nu))*np.array([[1-nu,nu,nu,0,0,0],[nu,1-nu,nu,0,0,0],[nu,nu,1-nu,0,0,0],
        [0,0,0,(1-2*nu)/2,0,0],[0,0,0,0,(1-2*nu)/2,0],[0,0,0,0,0,(1-2*nu)/2]])
    nodes = np.array([[-1,-1,-1],[1,-1,-1],[1,1,-1],[-1,1,-1],[-1,-1,1],[1,-1,1],[1,1,1],[-1,1,1]])
    K = np.zeros((24,24)); M = np.zeros((24,24))
    J = h/2
    for a in (-g,g):
        for b in (-g,g):
            for c in (-g,g):
                N = 0.125*(1+nodes[:,0]*a)*(1+nodes[:,1]*b)*(1+nodes[:,2]*c)
                dN = 0.125*np.stack([nodes[:,0]*(1+nodes[:,1]*b)*(1+nodes[:,2]*c),
                                     nodes[:,1]*(1+nodes[:,0]*a)*(1+nodes[:,2]*c),
                                     nodes[:,2]*(1+nodes[:,0]*a)*(1+nodes[:,1]*b)],1)/J
                B = np.zeros((6,24))
                for i in range(8):
                    B[0,3*i]=dN[i,0]; B[1,3*i+1]=dN[i,1]; B[2,3*i+2]=dN[i,2]
                    B[3,3*i]=dN[i,1]; B[3,3*i+1]=dN[i,0]
                    B[4,3*i+1]=dN[i,2]; B[4,3*i+2]=dN[i,1]
                    B[5,3*i]=dN[i,2]; B[5,3*i+2]=dN[i,0]
                K += B.T@D@B*J**3
                Nm = np.zeros((3,24))
                for i in range(8):
                    Nm[0,3*i]=N[i]; Nm[1,3*i+1]=N[i]; Nm[2,3*i+2]=N[i]
                M += rho*Nm.T@Nm*J**3
    return K, M

def run(geom, h=1.0, E=1810e6, nu=0.38, rho=1280, cam_mass=0.115, nmodes=4, label=""):
    """geom: callable(X,Y,Z)->material id array (0 void, 1 plastic, 2 camera column). units mm."""
    x0,x1,y0,y1,z0,z1 = geom.bbox
    xs = np.arange(x0+h/2, x1, h); ys = np.arange(y0+h/2, y1, h); zs = np.arange(z0+h/2, z1, h)
    X,Y,Z = np.meshgrid(xs,ys,zs,indexing='ij')
    mat = geom(X,Y,Z)
    nx,ny,nz = mat.shape
    eidx = np.argwhere(mat>0)
    m = mat[mat>0]
    # node ids
    def nid(i,j,k): return (i*(ny+1)+j)*(nz+1)+k
    off = np.array([[0,0,0],[1,0,0],[1,1,0],[0,1,0],[0,0,1],[1,0,1],[1,1,1],[0,1,1]])
    en = np.stack([nid(eidx[:,0]+o[0],eidx[:,1]+o[1],eidx[:,2]+o[2]) for o in off],1)
    used, inv = np.unique(en, return_inverse=True); en = inv.reshape(en.shape)
    nn = len(used)
    # camera column volume -> density so total = cam_mass
    vcam = (m==2).sum()*(h*1e-3)**3
    rho_cam = cam_mass/vcam if vcam>0 else 0
    hm = h*1e-3
    Kp,Mp = hex8_KM(E,nu,hm,rho); Kc,Mc = hex8_KM(70e9,0.33,hm,rho_cam)
    dofs = (3*en[:,:,None]+np.arange(3)).reshape(len(en),24)
    rows = np.repeat(dofs,24,1).ravel(); cols = np.tile(dofs,(1,24)).ravel()
    Kv = np.where((m==1)[:,None,None],Kp[None],Kc[None]).reshape(len(en),-1).ravel()
    Mv = np.where((m==1)[:,None,None],Mp[None],Mc[None]).reshape(len(en),-1).ravel()
    K = sp.csr_matrix((Kv,(rows,cols)),shape=(3*nn,3*nn)); Mm = sp.csr_matrix((Mv,(rows,cols)),shape=(3*nn,3*nn))
    # node coords
    I = used//((ny+1)*(nz+1)); J_ = (used//(nz+1))%(ny+1); Kk = used%(nz+1)
    nxyz = np.stack([x0+I*h, y0+J_*h, z0+Kk*h],1)
    fixed = geom.fixed(nxyz)
    free = np.setdiff1d(np.arange(3*nn), np.flatnonzero(np.repeat(fixed,3)))
    Kf = K[free][:,free].tocsc(); Mf = Mm[free][:,free].tocsc()
    g = np.zeros(3*nn); g[1::3] = -9.81
    f = Mm@g
    u = np.zeros(3*nn); u[free] = spla.spsolve(Kf, f[free])
    U = u.reshape(-1,3)
    res = {"label":label, "elements":int(len(en)), "plastic_mass_g": float(((m==1).sum()*hm**3*rho)*1e3),
           "fixed_nodes": int(fixed.sum())}
    for name,pt in geom.probes.items():
        k = np.argmin(np.linalg.norm(nxyz-np.array(pt),axis=1))
        res["sag_um_"+name] = [round(float(v*1e6),2) for v in U[k]]
    vals, vecs = spla.eigsh(Kf, k=nmodes, M=Mf, sigma=0, which='LM')
    fr = np.sqrt(np.abs(vals))/(2*np.pi)
    res["modes_Hz"] = [round(float(v),1) for v in fr]
    # dominant direction of each mode at the lens top probe
    k = np.argmin(np.linalg.norm(nxyz-np.array(geom.probes["lens_top"]),axis=1))
    dirs=[]
    for i in range(nmodes):
        full = np.zeros(3*nn); full[free]=vecs[:,i]; v = full.reshape(-1,3)[k]
        dirs.append("xyz"[int(np.argmax(np.abs(v)))])
    res["mode_dir_at_lens_top"] = dirs
    return res
