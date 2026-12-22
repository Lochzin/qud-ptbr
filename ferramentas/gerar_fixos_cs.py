"""Gera extras/FixosData.cs a partir de propostas/fixos-codigo.tsv (en<TAB>pt). Linhas que começam com # são comentário.
Substituição literal no texto final (PosTexto.Fixos), alternância ordenada do mais longo para o mais curto. O gerar.py chama gerar()."""
import glob
import html
import os
import re

RAIZ = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ENTRADA = os.path.join(RAIZ, "propostas", "fixos-codigo.tsv")
SAIDA = os.path.join(RAIZ, "extras", "FixosData.cs")


def lit(s):
    return '"' + s.replace("\\", "\\\\").replace('"', '\\"').replace("\n", "\\n") + '"'


def gerar():
    pares = {}
    regras = []
    for l in open(ENTRADA, encoding="utf-8").read().split("\n"):
        if not l.strip() or l.startswith("#") or "\t" not in l:
            continue
        en, pt = l.split("\t", 1)
        if en.startswith("re:"):
            regras.append((en[3:], pt))
            continue
        en, pt = en.replace("\\n", "\n"), pt.replace("\\n", "\n")
        if en and en != pt:
            pares[en] = pt
    cats = {}
    for f in glob.glob(os.path.join(RAIZ, "trabalho", "Strings*.xml")):
        for m in re.finditer(r'<string Context="Physics \(Inventory\) Category" ID="([^"]*)">([^<]*)</string>', open(f, encoding="utf-8").read()):
            en, pt = html.unescape(m.group(1)), html.unescape(m.group(2)).replace("\u25b6", "")
            if en and pt and en != pt:
                cats[en] = pt
    cc = ",\n".join("            new string[] { " + lit(a) + ", " + lit(b) + " }" for a, b in sorted(cats.items()))
    ordem = sorted(pares, key=lambda e: (-len(e), e))
    corpo = ",\n".join("            new string[] { " + lit(e) + ", " + lit(pares[e]) + " }" for e in ordem)
    rc = ",\n".join("            new string[] { " + lit(a) + ", " + lit(b) + " }" for a, b in regras)
    with open(SAIDA, "w", encoding="utf-8") as f:
        f.write("// GERADO por ferramentas/gerar_fixos_cs.py a partir de propostas/fixos-codigo.tsv - não editar à mão. C# 5.\n"
                "namespace QudPTBR\n{\n    internal static class FixosData\n    {\n"
                "        internal static readonly string[][] Pares = new string[][]\n        {\n" + corpo + "\n        };\n"
                "        internal static readonly string[][] Categorias = new string[][]\n        {\n" + cc + "\n        };\n"
                "        internal static readonly string[][] Regras = new string[][]\n        {\n" + rc + "\n        };\n    }\n}\n")
    return len(ordem), len(regras)


if __name__ == "__main__":
    print(gerar(), "fixos")
