"""Gera extras/OriginaisData.cs: tabela blueprint -> nome inglês, só para objetos cujo
DisplayName em pt-BR difere do inglês. Lê original/*.xml e trabalho/*.xml (nada é alterado).
Uso: python ferramentas/gerar_originais.py
"""
import glob
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from comum import ORIGINAL, TRABALHO, RAIZ, MARCA, ler  # noqa: E402

SAIDA = os.path.join(RAIZ, "extras", "OriginaisData.cs")


def limpar(txt):
    t = txt.replace(MARCA, "")
    prev = None
    while prev != t:                       # {{c|texto}} -> texto (aninhado)
        prev = t
        t = re.sub(r"\{\{[^|{}]*\|([^{}]*)\}\}", r"\1", t)
    t = re.sub(r"[&^][A-Za-z]", "", t)      # códigos de cor &y ^k
    t = re.sub(r"\s+", " ", t).strip()
    return t


BASE_JOGO = r"C:\Program Files (x86)\Steam\steamapps\common\Caves of Qud\CoQ_Data\StreamingAssets\Base\ObjectBlueprints"


def ler_tolerante(f):
    """Lê XML do jogo removendo referências de caractere inválidas (&#0; etc.)."""
    import xml.etree.ElementTree as ET
    def ok(m):
        v = m.group(1)
        n = int(v[1:], 16) if v[:1] in "xX" else int(v)
        return m.group(0) if n in (9, 10, 13) or n >= 32 else ""
    txt = open(f, encoding="utf-8-sig").read()
    txt = re.sub(r"&#([xX][0-9a-fA-F]+|[0-9]+);", ok, txt)
    txt = re.sub(r"^<\?xml[^>]*\?>", "", txt.lstrip())
    return ET.fromstring(txt)


def ler_blueprints(pasta):
    """({bp: DisplayName próprio}, {bp: Titles/Ordinary próprio}, {bp: Inherits}); Load="Merge" e arquivos em ordem."""
    nome, titulo, herda = {}, {}, {}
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
                if p.get("Name") == "Render" and p.get("DisplayName") is not None:
                    nome[bp] = p.get("DisplayName")
                if p.get("Name") == "Titles" and p.get("Ordinary"):
                    titulo[bp] = p.get("Ordinary")
    return nome, titulo, herda


def efetivo(bp, proprio, herda):
    """Valor do blueprint, subindo pela cadeia Inherits (do jogo) quando não tem valor próprio."""
    vistos = set()
    while bp and bp not in vistos:
        if bp in proprio:
            return proprio[bp]
        vistos.add(bp)
        bp = herda.get(bp)
    return None


def nome_final(bp, nomes, titulos, herda):
    n = efetivo(bp, nomes, herda)
    if n is None:
        return None
    n = limpar(n)
    t = efetivo(bp, titulos, herda)
    if t:
        n += ", " + limpar(t)
    return n


def nomes_criativos():
    """Nomes ingleses (coluna 'ingles') de todos os nomes/*.tsv: só criações nossas ganham a linha 'Original:'."""
    out = set()
    for f in sorted(glob.glob(os.path.join(RAIZ, "nomes", "*.tsv"))):
        with open(f, encoding="utf-8-sig") as fh:
            cab = fh.readline().rstrip("\n").split("\t")
            if "ingles" not in cab:
                continue
            i = cab.index("ingles")
            for linha in fh:
                c = linha.rstrip("\n").split("\t")
                if len(c) > i and c[i].strip():
                    out.add(c[i].strip().lower())
    return out


def norm(t):
    t = t.lower()
    return re.sub(r"^(a|an|the|o|os|as|um|uma)\s+", "", t).strip()


def calcular():
    """Devolve ({bp: inglês}, {bp: pt-BR limpo}) só dos nomes criativos."""
    n_en, t_en, herda = ler_blueprints(BASE_JOGO)           # inglês real do jogo (com Inherits)
    n_pt0, t_pt0, _ = ler_blueprints(TRABALHO)               # traduções (só texto, Load="Merge")
    # nome pt-BR por blueprint: tradução se existir, senão o inglês do próprio nó
    n_pt = dict(n_en); n_pt.update({k: v for k, v in n_pt0.items() if MARCA not in v})
    t_pt = dict(t_en); t_pt.update({k: v for k, v in t_pt0.items() if MARCA not in v})
    criativos = nomes_criativos()
    rx = re.compile(r"(?<![\w])(" + "|".join(re.escape(n) for n in sorted(criativos, key=len, reverse=True)) + r")(?![\w])", re.I) if criativos else None
    tabela, pts = {}, {}
    for bp in set(n_en) | set(herda):
        en = nome_final(bp, n_en, t_en, herda)
        br = nome_final(bp, n_pt, t_pt, herda)
        if not en or not br or "=" in en or norm(en) == norm(br):
            continue
        if rx is None or not rx.search(en):   # só nomes criativos (nomes/*.tsv)
            continue
        tabela[bp] = en
        pts[bp] = br
    return tabela, pts


def main():
    tabela, _ = calcular()
    sem_traducao = 0
    linhas = []
    for bp in sorted(tabela):
        esc = lambda s: s.replace("\\", "\\\\").replace('"', '\\"')
        linhas.append('            { "%s", "%s" },' % (esc(bp), esc(tabela[bp])))
    cs = ("// GERADO por ferramentas/gerar_originais.py - não editar à mão.\n"
          "// Blueprint -> nome em inglês. REGRA: entra só se o nome inglês limpo CONTÉM, como palavra inteira (sem diferenciar maiúsculas),\n"
          "// algum nome da coluna 'ingles' de nomes/*.tsv (criações nossas) E o nome pt-BR final difere do inglês. Traduções comuns (sign->placa) ficam de fora.\n"
          "using System.Collections.Generic;\n\nnamespace QudPTBR\n{\n"
          "    public static class OriginaisData\n    {\n"
          "        public static readonly Dictionary<string, string> Nomes = new Dictionary<string, string>\n        {\n"
          + "\n".join(linhas) + "\n        };\n    }\n}\n")
    with open(SAIDA, "w", encoding="utf-8", newline="\n") as f:
        f.write(cs)
    print("entradas:", len(tabela), "| ignoradas por ainda não traduzidas:", sem_traducao, "|", SAIDA)


if __name__ == "__main__":
    main()
