#!/bin/bash
B=/path/to/valleycore-arm
export HOME=$B/.dockerhome
rm -f $B/refpack.nupkg $B/refpack.nupkg.b64
REFS=$(for f in $B/game/System.*.dll $B/game/mscorlib.dll $B/game/netstandard.dll $B/game/Microsoft.CSharp.dll; do printf " -r:/work/game/%s" "$(basename "$f")"; done)
docker run --rm -v $B:/work -v $B/cscapp:/cscapp -w /cscapp --entrypoint /cscapp/runner valleycore-arm:arm64 -nologo -target:exe -nostdlib $REFS -out:/work/RefAudit.dll /work/RefAudit2.cs > $B/audit-compile.log 2>&1
echo COMPILE_RC=$?
ls -la $B/RefAudit.dll >> $B/audit-compile.log 2>&1
cp $B/game/StardewModdingAPI.dll $B/game/StardewModdingAPI.dll.bak
cp $B/RefAudit.dll $B/game/StardewModdingAPI.dll
docker run --rm -v $B/game:/game -v $B/saves:/root/.config/StardewValley -w /game --entrypoint /game/StardewModdingAPI valleycore-arm:arm64 '/game/Stardew Valley.dll' /game/StardewValley.GameData.dll /game/MonoGame.Framework.dll > $B/audit-out.txt 2>&1
echo AUDIT_RC=$?
mv $B/game/StardewModdingAPI.dll.bak $B/game/StardewModdingAPI.dll
echo AUDIT_DONE
