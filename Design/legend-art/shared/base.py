"""Common set-up: uses the approved renderer in heroic/src read only."""
import sys,os
sys.dont_write_bytecode=True
SRC=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../heroic/src'); sys.path.insert(0,SRC)
import glasslib,scene
from glasslib import *
from scene import GOLD,GOLD2,PALE,astro_ring,polar_sky,wreath
ART=os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../art'))+'/'
CX,CY=550,440   # ring centre inside the 1100x960 ring/wreath canvas
# round joins in the alpha pass too, otherwise sharp corners get black specks outside the lead
_svg=Panel.svg
Panel.svg=lambda s,mode:_svg(s,mode).replace('stroke="#000"','stroke="#000" stroke-linejoin="round"') if mode=='a' else _svg(s,mode)
