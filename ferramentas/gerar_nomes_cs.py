"""Gera extras/NomesData.cs: tabela pt -> inglês (singular e plural) a partir de nomes/*.tsv.
Colunas usadas: ingles, pt_singular, pt_plural. Uso: python ferramentas/gerar_nomes_cs.py
"""
import glob
import os
import sys

RAIZ = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SAIDA = os.path.join(RAIZ, "extras", "NomesData.cs")


def main():
    tab = {}
    for f in sorted(glob.glob(os.path.join(RAIZ, "nomes", "*.tsv"))):
        with open(f, encoding="utf-8-sig") as fh:
            cab = fh.readline().rstrip("\r\n").split("\t")
            if not {"ingles", "pt_singular", "pt_plural"} <= set(cab):
                continue
            i, s, p = cab.index("ingles"), cab.index("pt_singular"), cab.index("pt_plural")
            for ln in fh:
                c = ln.rstrip("\r\n").split("\t")
                if len(c) <= max(i, s, p) or not c[i].strip():
                    continue
                en = c[i].strip()
                for forma in (c[s], c[p]):
                    # "a / b" ou "a (b)" -> formas separadas
                    for parte in forma.replace("(", "/").replace(")", "").split("/"):
                        parte = parte.strip().lower()
                        if parte and len(parte) >= 4:        # evita palavras curtas ambíguas
                            tab.setdefault(parte, en)
    # nomes compostos pt -> en (blueprints de OriginaisData cujo nome pt contém uma palavra criativa)
    sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
    import gerar_originais
    simples = set(tab)
    en_bp, pt_bp = gerar_originais.calcular()
    compostos = 0
    for bp, pt in pt_bp.items():
        k = pt.strip().lower()
        if len(k) < 4 or k in simples or " " not in k:      # só nomes com mais de uma palavra
            continue
        if not any(w in k for w in simples):
            continue
        if k not in tab:
            compostos += 1
        tab.setdefault(k, en_bp[bp])
        # plural ingênuo da 1ª palavra: "fazendeiro de x" -> "fazendeiros de x"
        pri, _, resto = k.partition(" ")
        if not pri.endswith("s"):
            tab.setdefault(pri + "s " + resto, en_bp[bp])
    print("compostos:", compostos)
    esc = lambda t: t.replace("\\", "\\\\").replace('"', '\\"')
    linhas = ['            { "%s", "%s" },' % (esc(k), esc(tab[k])) for k in sorted(tab)]
    cs = ("// GERADO por ferramentas/gerar_nomes_cs.py a partir de nomes/*.tsv - não editar à mão.\n"
          "// pt (singular e plural, minúsculas) -> nome inglês. Usado pelo sublinhado/hover (TextoOriginais.cs).\n"
          "using System.Collections.Generic;\n\nnamespace QudPTBR\n{\n"
          "    public static class NomesData\n    {\n"
          "        public static readonly Dictionary<string, string> PtParaEn = new Dictionary<string, string>\n        {\n"
          + "\n".join(linhas) + "\n        };\n    }\n}\n")
    with open(SAIDA, "w", encoding="utf-8", newline="\n") as f:
        f.write(cs)
    print("formas pt:", len(tab), "->", SAIDA)


if __name__ == "__main__":
    main()
