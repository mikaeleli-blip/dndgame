#!/bin/sh
# builds the preview: build.sh [output file]
cd "$(dirname "$0")" && g++ -std=c++17 -O3 -march=native -ffast-math -fsingle-precision-constant -fopenmp -Wall -Wno-unknown-pragmas -Wno-unused-variable preview.cpp -lpng -o "${1:-./preview}"
