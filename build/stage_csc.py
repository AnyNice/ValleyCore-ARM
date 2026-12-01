#!/usr/bin/env python3
"""Stage a runnable csc (C# compiler) app on the NAS from the game dir runtime
plus the NuGet compilers toolset, then compile the GalaxyCSharp stub."""
import json, os, shutil, zipfile

BASE = '/path/to/valleycore-arm'
GAME = os.path.join(BASE, 'game')
APP = os.path.join(BASE, 'cscapp')
os.makedirs(APP, exist_ok=True)

# 1) deps + steamworks into game dir
for f in ['StardewModdingAPI.deps.json', 'Stardew Valley.deps.json', 'Steamworks.NET.dll']:
    shutil.copy(os.path.join(BASE, f), os.path.join(GAME, f))
print('game files placed')

# 2) runtime files into cscapp
count = 0
for f in os.listdir(GAME):
    if f.endswith('.dll') or f.endswith('.so'):
        shutil.copy(os.path.join(GAME, f), os.path.join(APP, f))
        count += 1
print('runtime files copied', count)

# 3) apphost renamed to csc
shutil.copy(os.path.join(GAME, 'Stardew Valley'), os.path.join(APP, 'csc'))
os.chmod(os.path.join(APP, 'csc'), 0o755)

# 4) csc payload from toolset
z = zipfile.ZipFile(os.path.join(BASE, 'toolset.nupkg'))
for n in z.namelist():
    if n.startswith('tasks/net6.0/bincore/') and not n.endswith('/'):
        name = n.split('/')[-1]
        open(os.path.join(APP, name), 'wb').write(z.read(n))
print('csc payload extracted')

# 5) runtimeconfig (self-contained style, same as SMAPI template)
rc = {
    "runtimeOptions": {
        "tfm": "net6.0",
        "includedFrameworks": [
            {"name": "Microsoft.NETCore.App", "version": "6.0.0", "rollForward": "latestMinor"}
        ],
        "configProperties": {"System.Runtime.TieredCompilation": False},
    }
}
json.dump(rc, open(os.path.join(APP, 'csc.runtimeconfig.json'), 'w'), indent=1)

# 6) deps: clone game deps, swap app entry, add CodeAnalysis library
d = json.load(open(os.path.join(GAME, 'Stardew Valley.deps.json')))
tg = d['targets']['.NETCoreApp,Version=v6.0']
del tg['Stardew Valley/1.6.15']
del tg['StardewValley.GameLibs/1.6.15']
del d['libraries']['Stardew Valley/1.6.15']
del d['libraries']['StardewValley.GameLibs/1.6.15']
tg['csc/4.1.0'] = {"runtime": {"csc.dll": {}}}
d['libraries']['csc/4.1.0'] = {"type": "project", "serviceable": False, "sha512": ""}
ca = ["Microsoft.CodeAnalysis.dll", "Microsoft.CodeAnalysis.CSharp.dll",
      "System.Collections.Immutable.dll", "System.Reflection.Metadata.dll",
      "System.Runtime.CompilerServices.Unsafe.dll", "System.Memory.dll",
      "System.Threading.Tasks.Extensions.dll", "System.Numerics.Vectors.dll"]
tg['Roslyn/4.1.0'] = {"runtime": {x: {} for x in ca}}
d['libraries']['Roslyn/4.1.0'] = {"type": "project", "serviceable": False, "sha512": ""}
json.dump(d, open(os.path.join(APP, 'csc.deps.json'), 'w'), indent=1)
print('cscapp ready')
