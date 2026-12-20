#!/bin/bash
set -e

cmake -S /app -B /build
cmake --build /build -j"$(nproc)"

mkdir -p /build/rtl
if [ -n "$(find /app/rtl -name '*.java' 2>/dev/null)" ]; then
    javac -d /build/rtl $(find /app/rtl -name '*.java')
fi

rm -rf /app/out
mkdir -p /app/out

echo ""
export VB_OUT=/app/out
/build/VisualBasicCompiler "$@"

if [ -f /app/out/.main ]; then
    exec java -cp /app/out:/build/rtl "$(cat /app/out/.main)"
fi
