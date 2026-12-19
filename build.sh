#!/bin/bash
set -e

cmake -S /app -B /build
cmake --build /build -j"$(nproc)"

echo ""
/build/VisualBasicCompiler "$@"
