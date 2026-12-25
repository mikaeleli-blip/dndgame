"""Bake lining figures into the default digits so Unity TextCore needs no OpenType features. Writes TTF."""
from fontTools.ttLib import TTFont
def bake(src,dst,feats=('lnum',)):
    f=TTFont('../node_modules/@fontsource/'+src); G=f['GSUB'].table; m={}
    for ft in feats:
        for r in G.FeatureList.FeatureRecord:
            if r.FeatureTag!=ft: continue
            for li in r.Feature.LookupListIndex:
                for st in G.LookupList.Lookup[li].SubTable:
                    st=getattr(st,'ExtSubTable',st)
                    if hasattr(st,'mapping'): m.update({k:v for k,v in st.mapping.items()})
    for t in f['cmap'].tables:
        for c,g in list(t.cmap.items()):
            if 48<=c<=57 or c in(43,8722): t.cmap[c]=m.get(g,g)
    f.flavor=None; f.save('../fonts/'+dst+'.ttf'); print(dst,len(m))
for w in (600,800,900): bake(f'grenze/files/grenze-latin-{w}-normal.woff2',f'Grenze-{w}')
for w in (500,700): bake(f'alegreya-sans/files/alegreya-sans-latin-{w}-normal.woff2',f'AlegreyaSans-{w}')
bake('alegreya-sans/files/alegreya-sans-latin-500-italic.woff2','AlegreyaSans-500i')
