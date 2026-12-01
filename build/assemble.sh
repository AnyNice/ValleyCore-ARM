#!/bin/bash
# Assemble the ValleyCore game dir on the NAS from the headless package's game files.
set -x
BASE=/path/to/valleycore-arm
SRC=/path/to/headless-package/app
mkdir -p $BASE/game $BASE/saves
cd $BASE/game || exit 1
cp "$SRC/Stardew Valley.dll" . 2>/dev/null
for f in StardewValley.GameData.dll MonoGame.Framework.dll xTile.dll Lidgren.Network.dll; do
  cp "$SRC/$f" . 2>/dev/null
done
[ -d Content ] || cp -r "$SRC/Content" .
tar xzf $BASE/ValleyCore.tar.gz -C .
tar xzf $BASE/ValleyCore-SMAPI.tar.gz -C .
mkdir -p Mods
tar xzf $BASE/mods.tar.gz -C /tmp/mods-extract --strip-components=0 2>/dev/null || { mkdir -p /tmp/mods-extract && tar xzf $BASE/mods.tar.gz -C /tmp/mods-extract; }
cp -r /tmp/mods-extract/mods/* Mods/ 2>/dev/null
chmod +x "Stardew Valley" StardewModdingAPI patch.sh smapi-wrapper.sh unix-launcher.sh 2>/dev/null
bash patch.sh || true
ls
echo ASSEMBLY_DONE
