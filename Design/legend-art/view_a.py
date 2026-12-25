"""view_a.py <class>: one 1100x700 proof: sheet context, 500px context, window"""
import sys; from PIL import Image; T='/home/claude/design/tmp_a/'; n=sys.argv[1]
C=Image.new('RGB',(1330,700),'#222'); C.paste(Image.open(T+f'ctx_{n}.png').resize((802,700),Image.LANCZOS),(0,0))
C.paste(Image.open(T+f'window_{n}.png').convert('RGB').resize((351,700),Image.LANCZOS),(806,0)); C.paste(Image.open(T+f'ctx_{n}_s.png').resize((170,148),Image.LANCZOS),(1159,0)); C.save(T+f'view_{n}.png')
