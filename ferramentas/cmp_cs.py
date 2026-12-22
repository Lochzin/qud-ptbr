"""Gera, a partir de extras/*.cs, a versão pt-BR-cmp das classes [HasVariableReplacer(Lang = "pt-BR"...)].
Cada classe atribuída é copiada com o nome X_cmp e Lang = "pt-BR-cmp" (o jogo casa o idioma por igualdade).
Classes auxiliares (Cap, Pessoa, Conjugador...) não são copiadas: as cópias usam as originais.
Uso: python -I -X utf8 ferramentas/cmp_cs.py <pasta_extras> <saida.cs>   (o gerar.py chama gerar())"""
import os
import re
import sys

RX = re.compile(r'^[ \t]*\[HasVariableReplacer\(([^)]*)\)\][ \t]*\r?\n', re.M)


def _fim_bloco(t, i):
    """índice logo após a '}' que fecha o bloco aberto na primeira '{' a partir de i (ignora strings/chars/comentários)."""
    n = len(t)
    prof = 0
    ini = False
    while i < n:
        c = t[i]
        if t.startswith("//", i):
            i = t.find("\n", i)
            if i < 0:
                return n
        elif t.startswith("/*", i):
            i = t.find("*/", i) + 2
            continue
        elif c == '@' and t.startswith('@"', i):
            i += 2
            while i < n:
                if t[i] == '"':
                    if t.startswith('""', i):
                        i += 2
                        continue
                    break
                i += 1
        elif c == '"':
            i += 1
            while t[i] != '"':
                i += 2 if t[i] == "\\" else 1
        elif c == "'":
            i += 1
            while t[i] != "'":
                i += 2 if t[i] == "\\" else 1
        elif c == "{":
            prof += 1
            ini = True
        elif c == "}":
            prof -= 1
            if ini and prof == 0:
                return i + 1
        i += 1
    raise ValueError("bloco não fechado")


def gerar(pasta, saida):
    """Escreve um arquivo CmpX.cs por arquivo de origem em 'saida' (pasta), cada um com os usings do original."""
    os.makedirs(saida, exist_ok=True)
    total = 0
    for nome in sorted(os.listdir(pasta)):
        if not nome.endswith(".cs"):
            continue
        with open(os.path.join(pasta, nome), encoding="utf-8-sig") as f:
            t = f.read()
        corpos = []
        for m in RX.finditer(t):
            if '"pt-BR"' not in m.group(1):
                continue
            bloco = t[m.start():_fim_bloco(t, m.end())]
            mc = re.search(r'\bclass\s+(\w+)', bloco)
            novo = bloco.replace('Lang = "pt-BR"', 'Lang = "pt-BR-cmp"', 1)
            novo = re.sub(r'\bclass\s+' + mc.group(1) + r'\b', 'class ' + mc.group(1) + '_cmp', novo, count=1)
            corpos.append(novo)
        if not corpos:
            continue
        usos = re.findall(r'^using [^;]+;', t, re.M)
        out = ["// GERADO por ferramentas/cmp_cs.py a partir de " + nome + " (idioma pt-BR-cmp). Não edite. C# 5."]
        out += usos
        out.append("namespace QudPTBR\n{")
        out += corpos
        out.append("}\n")
        with open(os.path.join(saida, "Cmp" + nome), "w", encoding="utf-8") as f:
            f.write("\n".join(out))
        total += len(corpos)
    return total


if __name__ == "__main__":
    print(gerar(sys.argv[1], sys.argv[2]), "classes")
