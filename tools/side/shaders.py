# shaders.py [folder with the .shader files] [name ...]: compiles every pass of our shaders with Windows' own compiler, without Unity, and says what does not compile and how long each program is.
# Only a check: Unity still has to build them. Needs fxc (Windows SDK) and Unity's CGIncludes.
import glob, os, re, subprocess, sys, tempfile
from concurrent.futures import ThreadPoolExecutor
fxc = sorted(glob.glob(r'C:\Program Files (x86)\Windows Kits\10\bin\*\x64\fxc.exe'))[-1]
inc = sorted(glob.glob(r'C:\Program Files\Unity\Hub\Editor\*\Editor\Data\Resources\CGIncludes'))[-1]
here = os.path.dirname(os.path.abspath(__file__)); folder = sys.argv[1] if len(sys.argv) > 1 else os.path.join(here, r'..\..\client\Assets\Resources\World3D'); names = sys.argv[2:]
work = tempfile.mkdtemp()
def jobs():
    for f in sorted(glob.glob(os.path.join(folder, '*.shader'))):
        name = os.path.splitext(os.path.basename(f))[0]
        if names and name not in names: continue
        s = open(f, encoding='utf-8-sig').read(); s = re.sub(r'//[^\n]*', '', s); common = ''.join(re.findall(r'(?:CG|HLSL)INCLUDE(.*?)END(?:CG|HLSL)', s, re.S))
        for i, m in enumerate(re.finditer(r'(CG|HLSL)PROGRAM(.*?)END(?:CG|HLSL)', s, re.S)):
            body = m.group(2); instanced = 'multi_compile_instancing' in body; shadow = 'multi_compile_shadowcaster' in body; base = 'multi_compile_fwdbase' in body
            defs = ['SHADER_API_D3D11=1', 'SHADER_TARGET=45', 'UNITY_VERSION=60000600', 'SHADER_AVAILABLE_COMPUTE=1'] + (['INSTANCING_ON=1'] if instanced else []) + (['SHADOWS_DEPTH=1', 'UNITY_PASS_SHADOWCASTER=1'] if shadow else ['UNITY_PASS_FORWARDBASE=1', 'DIRECTIONAL=1'] + (['SHADOWS_SCREEN=1'] if base else []))
            text = '#include "HLSLSupport.cginc"\n#include "UnityShaderVariables.cginc"\n' + common + body
            for stage, kind in (('vertex', 'vs'), ('fragment', 'ps')):
                e = re.search(r'#pragma\s+' + stage + r'\s+(\w+)', body)
                if e: yield name, i, kind, e.group(1), text, defs
def run(j):
    name, i, kind, entry, text, defs = j; src = os.path.join(work, f'{name}{i}{kind}.hlsl'); open(src, 'w', encoding='utf-8').write(text); out = src + '.txt'
    stage = 'SHADER_STAGE_VERTEX' if kind == 'vs' else 'SHADER_STAGE_FRAGMENT'
    r = subprocess.run([fxc, '/nologo', '/Gec', '/T', kind + '_5_0', '/E', entry, '/I', inc, '/I', folder, '/I', os.path.join(folder, '..'), '/Fc', out, src] + [x for d in defs + [stage + '=1'] for x in ('/D', d)], capture_output=True, text=True)
    bad = [l for l in (r.stdout + r.stderr).splitlines() if ': error' in l]; size = 0
    if os.path.exists(out): m = re.search(r'Approximately (\d+)', open(out, errors='ignore').read()); size = int(m.group(1)) if m else 0
    return name, i, kind, size, bad
fails = 0
with ThreadPoolExecutor(8) as pool:
    for name, i, kind, size, bad in pool.map(run, list(jobs())):
        fails += bool(bad); print(f'{name} pass {i} {kind}: ' + ('FAILS ' + bad[0].split('\\')[-1] if bad else f'{size} instructions'))
print(f'{fails} failed'); sys.exit(1 if fails else 0)
