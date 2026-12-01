#!/bin/bash
B=/path/to/valleycore-arm
export HOME=$B/.dockerhome
REFS=$(for f in $B/game/System.*.dll $B/game/mscorlib.dll $B/game/netstandard.dll $B/game/Microsoft.CSharp.dll; do printf ' -r:/work/game/%s' "$(basename "$f")"; done)
CSC() {
  docker run --rm -v $B:/work -v $B/cscapp:/cscapp -w /cscapp --entrypoint /cscapp/runner valleycore-arm:arm64 "$@"
}
mkdir -p $B/libs
CSC -nologo -target:library -nostdlib $REFS -out:/work/libs/BmFont.dll /work/BmFont.cs > $B/libs/bmfont.log 2>&1; echo BMFONT_RC=$?
CSC -nologo -target:library -nostdlib $REFS -out:/work/libs/TextCopy.dll /work/TextCopy.cs > $B/libs/textcopy.log 2>&1; echo TEXTCOPY_RC=$?
CSC -nologo -target:library -nostdlib $REFS -out:/work/libs/System.Data.HashFunction.Interfaces.dll /work/HashInterfaces.cs > $B/libs/hashif.log 2>&1; echo HASHIF_RC=$?
CSC -nologo -target:library -nostdlib $REFS -r:/work/libs/System.Data.HashFunction.Interfaces.dll -out:/work/libs/System.Data.HashFunction.xxHash.dll /work/XxHash.cs > $B/libs/xxhash.log 2>&1; echo XXHASH_RC=$?
CSC -nologo -target:library -nostdlib $REFS -out:/work/libs/SkiaSharp.dll /work/SkiaStub.cs > $B/libs/skia.log 2>&1; echo SKIA_RC=$?
ls -la $B/libs/*.dll
cp $B/libs/BmFont.dll $B/libs/TextCopy.dll $B/libs/System.Data.HashFunction.Interfaces.dll $B/libs/System.Data.HashFunction.xxHash.dll $B/libs/SkiaSharp.dll $B/game/
echo LIBS_INSTALLED
