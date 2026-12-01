#!/bin/bash
B=/path/to/valleycore-arm
export HOME=$B/.dockerhome
REFS=$(for f in $B/game/System.*.dll $B/game/mscorlib.dll $B/game/netstandard.dll; do printf ' -r:/work/game/%s' "$(basename "$f")"; done)
docker run --rm -v $B:/work -v $B/cscapp:/cscapp -w /cscapp --entrypoint /cscapp/runner valleycore-arm:arm64 -nologo -target:library -nostdlib $REFS -out:/work/libs/GalaxyCSharp.dll /work/GalaxyStub.cs > $B/libs/galaxy2.log 2>&1
echo GALAXY2_RC=$?
cp $B/libs/GalaxyCSharp.dll $B/game/GalaxyCSharp.dll && echo GALAXY_INSTALLED
