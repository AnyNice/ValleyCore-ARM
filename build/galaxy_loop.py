#!/usr/bin/env python3
"""Iteratively grow the GalaxyCSharp stub: boot the game, harvest missing
type names from the loader exceptions, add empty stub types, recompile."""
import os, re, subprocess, sys

BASE = '/path/to/valleycore-arm'
GAME = os.path.join(BASE, 'game')
SRC = os.path.join(BASE, 'GalaxyCSharp.cs')
TYPES_FILE = os.path.join(BASE, 'galaxy-types.txt')
DOCKER_HOME = os.path.join(BASE, '.dockerhome')
ENV = dict(os.environ, HOME=DOCKER_HOME)

def sh(cmd, timeout=120):
    return subprocess.run(cmd, shell=True, env=ENV, capture_output=True,
                          text=True, timeout=timeout)

def compile_stub(types):
    by_ns = {}
    for t in types:
        ns, _, name = t.rpartition('.')
        by_ns.setdefault(ns, []).append(name)
    lines = ['using System.Reflection;', '',
             '[assembly: AssemblyVersion("3.133.7.0")]',
             '[assembly: AssemblyFileVersion("3.133.7.0")]',
             '[assembly: AssemblyTitle("GalaxyCSharp")]', '']
    for ns, names in sorted(by_ns.items()):
        lines.append(f'namespace {ns} {{')
        for name in sorted(names):
            lines.append(f'    public class {name} {{ }}')
        lines.append('}')
    open(SRC, 'w').write('\n'.join(lines) + '\n')
    r = sh(f"docker run --rm -m 2g -v {BASE}/cscapp:/cscapp -v {GAME}:/game "
           f"-v {BASE}:/base -w /cscapp --entrypoint ./runner "
           f"valleycore-arm:arm64 -nologo -target:library "
           f"-out:/game/GalaxyCSharp.dll -nostdlib -r:System.Private.CoreLib.dll "
           f"/base/GalaxyCSharp.cs")
    return r.returncode, r.stdout + r.stderr

def boot():
    sh(f"docker run --rm -m 2g -v {GAME}:/game -v {BASE}/saves:/root/.config/StardewValley "
       f"-w /game --entrypoint /bin/bash valleycore-arm:arm64 -c "
       f"'Xvfb :99 -screen 0 1200x900x24 >/dev/null 2>&1 & sleep 2; "
       f"DISPLAY=:99 timeout 30 \"./Stardew Valley\" > /game/boot-out.txt 2>&1'",
       timeout=90)
    try:
        return open(os.path.join(GAME, 'boot-out.txt')).read()
    except OSError:
        return ''

def main():
    types = set()
    if os.path.exists(TYPES_FILE):
        types = set(x.strip() for x in open(TYPES_FILE) if x.strip())
    for rnd in range(1, 16):
        rc, out = compile_stub(types)
        if rc != 0:
            print(f'round {rnd}: COMPILE FAILED\n{out[-1500:]}', flush=True)
            return
        log = boot()
        missing = set(re.findall(
            r"Could not load type '([\w\.]+)' from assembly 'GalaxyCSharp", log))
        new = missing - types
        print(f'round {rnd}: {len(types)} types known, {len(new)} new: '
              f'{sorted(new)[:6]}', flush=True)
        if not new:
            print('--- no new missing types; final boot log tail ---', flush=True)
            print('\n'.join(log.splitlines()[:15]), flush=True)
            return
        types |= new
        open(TYPES_FILE, 'w').write('\n'.join(sorted(types)) + '\n')
    print('hit round limit', flush=True)

if __name__ == '__main__':
    main()
