"""pull single icons out of game-icons (CC BY 3.0) as standalone SVG"""
import json,re
d=json.load(open('../node_modules/@iconify-json/game-icons/icons.json'))
def ic(n,cls=''): return f'<svg class="i {cls}" viewBox="0 0 512 512">{d["icons"][n]["body"]}</svg>'
