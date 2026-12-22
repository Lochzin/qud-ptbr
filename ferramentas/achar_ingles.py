"""Acha texto ainda em inglês que o validar.py não pega.
Uso: python -I -X utf8 ferramentas/achar_ingles.py [ARQUIVO.xml ...] [--min N] [--ver]
Candidatos: (A) linha igual à do original com texto em inglês; (B) linha traduzida com várias palavras inglesas comuns.
Ignora variáveis =x=, {{x|, tags/atributos técnicos e as linhas listadas em trabalho/_iguais-ok-xml.txt."""
import os, re, sys, glob
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from comum import TRABALHO
RAIZ = os.path.dirname(TRABALHO)
ORIG = os.path.join(RAIZ, "original")
STOP = set("the of you with your to and is are a in that this it for on be as at by from not have has will can but or if they their his her its an was were do does".split())
ATTRS = r'(?:DisplayName|Short|Value|Text|Description|Message|Name|Verb|Adjective|Noun|Title|Label|Prefix|Suffix)'
def limpa(t):
    t = re.sub(r'=[^=\s][^=]*?=', ' ', t)
    t = re.sub(r'\{\{[^|{}]*\|', ' ', t)
    t = re.sub(r'[{}~&^*#%\[\]()]|&#\d+;|&\w+;', ' ', t)
    return t
def segmentos(l):
    s = l.strip()
    if s.startswith('<string'):
        m = re.search(r'>(.*)(</string>)?$', s)
        return [m.group(1)] if m else []
    if not s.startswith('<'):
        return [s]
    return [v for k, v in re.findall(r'(\w+)="([^"]*)"', s) if k not in ("Name", "Context", "ID", "Load", "Command", "Key", "Class", "Type") and re.search(r'[A-Za-z]{3}', v)]
def palavras(t):
    return re.findall(r"[A-Za-z']{2,}", limpa(t))
def ingles_score(t):
    p = [w.lower() for w in palavras(t)]
    return sum(w in STOP for w in p), len(p)
def main():
    args = sys.argv[1:]
    mn = int(args[args.index("--min") + 1]) if "--min" in args else 2
    ver = "--ver" in args
    arqs = [a for a in args if a.endswith(".xml")] or [os.path.basename(f) for f in sorted(glob.glob(os.path.join(TRABALHO, "*.xml")))]
    ok = set()
    p = os.path.join(TRABALHO, "_iguais-ok-xml.txt")
    if os.path.exists(p):
        ok = {l.strip() for l in open(p, encoding="utf-8")}
    tot = 0
    for n in arqs:
        po = os.path.join(ORIG, n)
        if not os.path.exists(po): continue
        a = open(os.path.join(TRABALHO, n), encoding="utf-8", newline="").read().split("\n")
        b = open(po, encoding="utf-8", newline="").read().split("\n")
        if len(a) != len(b): print(n, "linhas diferentes", len(a), len(b)); continue
        ca = cb = 0; ex = []
        for i, (x, y) in enumerate(zip(a, b), 1):
            if "▶" in x: continue
            x = x.rstrip("\r"); y = y.rstrip("\r")
            if x == y:
                if x.lstrip().startswith("</") or not x.strip(): continue
                segs = [s for s in segmentos(x) if ingles_score(s)[0] >= mn or (ingles_score(s)[1] >= 4 and ingles_score(s)[0] >= 1)]
                if segs and not any(("%s #%d" % (n, i)) in o for o in ok):
                    ca += 1; ex.append((i, "A", segs[0]))
            else:
                for s in segmentos(x):
                    sc, nw = ingles_score(s)
                    if sc >= max(mn, 3) and sc * 4 >= nw:
                        cb += 1; ex.append((i, "B", s)); break
        if ca or cb:
            print("%-34s A(igual)=%-4d B(misto)=%-4d" % (n, ca, cb)); tot += ca + cb
            if ver:
                for i, t, s in ex: print("   %6d %s %s" % (i, t, s[:200]))
    print("TOTAL candidatos:", tot)
main()
