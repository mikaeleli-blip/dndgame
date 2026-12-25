#!/bin/sh
# rebuild everything (run from this folder; needs npm i first)
python3 icons.py && python3 roundel.py && python3 panels.py center wingl wingr wheel tablet && python3 parts.py && python3 bg.py
for n in sheet class; do python3 shot.py "$PWD/../$n.html" "../$n.png" 1920 1080; done
