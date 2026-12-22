"""Gera extras/DescricoesData.cs: blueprint -> Description.Short em INGLÊS (só onde o pt-BR difere),
usado no idioma comparar (pt-BR-cmp) para mostrar o original abaixo da descrição no Olhar.
Uso: python ferramentas/gerar_descricoes.py   (lê o jogo e trabalho/; não altera nada além da saída)"""
import glob
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from comum import TRABALHO, RAIZ, MARCA  # noqa: E402
from gerar_originais import ler_tolerante, BASE_JOGO, efetivo  # noqa: E402

SAIDA = os.path.join(RAIZ, "extras", "DescricoesData.cs")


def ler_shorts(pasta):
    curto, herda = {}, {}
    for f in sorted(glob.glob(os.path.join(pasta, "*.xml"))):
        try:
            raiz = ler_tolerante(f)
        except Exception as e:
            print("AVISO: não li", f, e)
            continue
        for obj in raiz.iter("object"):
            bp = obj.get("Name")
            if not bp:
                continue
            if obj.get("Inherits"):
                herda[bp] = obj.get("Inherits")
            for p in obj.findall("part"):
                if p.get("Name") == "Description" and p.get("Short") is not None:
                    curto[bp] = p.get("Short")
    return curto, herda


def calcular():
    en, herda = ler_shorts(BASE_JOGO)
    pt0, _ = ler_shorts(TRABALHO)
    pt = dict(en)
    pt.update({k: v for k, v in pt0.items() if MARCA not in v})
    tab = {}
    for bp in set(en):
        e = efetivo(bp, en, herda)
        p = efetivo(bp, pt, herda)
        if e and p and e.strip() != p.strip():
            tab[bp] = e.strip()
    return tab


def main():
    tab = calcular()
    esc = lambda s: s.replace("\\", "\\\\").replace('"', '\\"').replace("\r", "").replace("\n", "\\n")
    linhas = ['            { "%s", "%s" },' % (esc(k), esc(tab[k])) for k in sorted(tab)]
    cs = ("// GERADO por ferramentas/gerar_descricoes.py - não editar à mão.\n"
          "// Blueprint -> Description.Short em inglês (só onde difere do pt-BR). Usado só no idioma pt-BR-cmp.\n"
          "using System.Collections.Generic;\n\nnamespace QudPTBR\n{\n"
          "    public static class DescricoesData\n    {\n"
          "        public static readonly Dictionary<string, string> Curtas = new Dictionary<string, string>\n        {\n"
          + "\n".join(linhas) + "\n        };\n    }\n}\n")
    with open(SAIDA, "w", encoding="utf-8", newline="\n") as f:
        f.write(cs)
    print("descrições:", len(tab), "|", round(len(cs) / 1024), "KB |", SAIDA)


if __name__ == "__main__":
    main()
