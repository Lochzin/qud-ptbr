"""Inventário dos padrões de variável =...= nos trechos FASE2.

Varre trabalho/*.xml (linhas ainda com ▶ e classificadas FASE2 por listar.eh_fase2),
extrai cada =...=, agrupa por replacer e escreve propostas/gramatica-inventario.md.
O texto vem da própria linha (idêntico ao de original/, pois a estrutura é a mesma).

Uso: python -I ferramentas/inventario_fase2.py
"""
import os
import re
import sys
from collections import Counter, defaultdict

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from comum import TRABALHO, RAIZ, MARCA
from listar import eh_fase2, VAR, VERBO_SOLTO

SAIDA = os.path.join(RAIZ, "propostas", "gramatica-inventario.md")


def classificar(v):
    """(replacer, forma). Regra da wiki: antes do 1º '.' é a variável; o resto é o nome do replacer;
    ':' abre parâmetros; '|' abre pós-processadores."""
    corpo, *pos = v.split("|")
    pp = "".join("|" + p.split(":")[0] for p in pos)
    nome_param = corpo.split(":", 1)
    cabeca = nome_param[0]
    param = ":<p>" if len(nome_param) > 1 else ""
    if "." in cabeca:
        var, rep = cabeca.split(".", 1)
    else:
        var, rep = None, cabeca
    rep = re.sub(r"#\w+", "#<arg>", rep)
    chave = rep
    forma = ("<var>." if var else "") + rep + param + pp
    return chave, forma


def main():
    por_rep = defaultdict(lambda: defaultdict(list))  # replacer -> forma -> [(arq, linha, texto)]
    verbos = Counter()
    alvos = Counter()
    soltos = []
    total = 0
    arquivos = Counter()
    for nome in sorted(os.listdir(TRABALHO)):
        if not nome.endswith(".xml"):
            continue
        with open(os.path.join(TRABALHO, nome), encoding="utf-8") as f:
            for i, l in enumerate(f.read().split("\n"), 1):
                if MARCA not in l or not eh_fase2(l):
                    continue
                total += 1
                arquivos[nome] += 1
                if VERBO_SOLTO.search(l):
                    soltos.append((nome, i, l.strip()))
                for v in VAR.findall(l):
                    # só as variáveis gramaticais
                    from listar import FASE2
                    if not FASE2.search(v):
                        continue
                    rep, forma = classificar(v)
                    por_rep[rep][forma].append((nome, i, l.strip()))
                    if v.startswith("verb:"):
                        verbos[v.split(":")[1]] += 1
                    p = v.split(".")[0]
                    if "." in v:
                        alvos[p] += 1
    out = [f"# Inventário FASE2 (gerado por ferramentas/inventario_fase2.py)\n",
           f"Linhas FASE2 pendentes: **{total}**. Atributos com verbo solto (`*Verb=`): {len(soltos)}.\n",
           "## Linhas por arquivo\n"]
    for n, c in arquivos.most_common():
        out.append(f"- {n}: {c}")
    out.append("\n## Alvos (primeiro componente antes do `.`)\n")
    for a, c in alvos.most_common():
        out.append(f"- `{a}`: {c}")
    out.append("\n## Replacers (por nome) e formas\n")
    for rep, formas in sorted(por_rep.items(), key=lambda kv: -sum(len(x) for x in kv[1].values())):
        tot = sum(len(x) for x in formas.values())
        out.append(f"### `{rep}` — {tot} ocorrências, {len(formas)} formas\n")
        for forma, lst in sorted(formas.items(), key=lambda kv: -len(kv[1]))[:25]:
            out.append(f"- `{forma}` × {len(lst)}")
            vistos = set()
            for arq, ln, txt in lst:
                if len(vistos) >= 2:
                    break
                if txt in vistos:
                    continue
                vistos.add(txt)
                out.append(f"  - {arq}:{ln}: `{txt[:220].replace('`', "'")}`")
        if len(formas) > 25:
            out.append(f"- … mais {len(formas) - 25} formas")
        out.append("")
    out.append("## Verbos usados em `=verb:X=` (contagem)\n")
    out.append(", ".join(f"{v}({c})" for v, c in verbos.most_common()))
    out.append("\n## Atributos com verbo solto (`*Verb=`), amostra\n")
    for arq, ln, txt in soltos[:15]:
        out.append(f"- {arq}:{ln}: `{txt[:200]}`")
    os.makedirs(os.path.dirname(SAIDA), exist_ok=True)
    with open(SAIDA, "w", encoding="utf-8") as f:
        f.write("\n".join(out) + "\n")
    print(f"{total} linhas FASE2; {len(por_rep)} replacers; escrito {SAIDA}")


if __name__ == "__main__":
    main()
