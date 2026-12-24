#!/bin/sh
# rebuilds everything: npm install first (fonts, icons), pip: shapely numpy scipy pillow fonttools brotli playwright
cd "$(dirname "$0")" && python3 fonts.py && python3 scene.py && python3 classes.py && python3 bits.py && python3 sheet.py && python3 class.py && cd .. && python3 shot.py sheet.html sheet.png class.html class.png
