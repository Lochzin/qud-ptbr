"""Divide original/HistorySpice.jsonc em pedaços de trabalho em trabalho-spice/.
Cada pedaço: o MESMO caminho de chaves do original, valores ainda em inglês, e a chave do nó que
será substituído ganha '=' no fim ("cooking=" substitui o nó inteiro; sem '=' o jogo SOMARIA ao inglês).
Nós grandes (> 400 strings) são divididos nos filhos: cooking.recipeNames.ingredients.1.json etc.
Comentários // do original vão para trabalho-spice/_comentarios.txt.

Uso: python -I -X utf8 ferramentas/spice_dividir.py [--limite N] [--refazer]
  Não sobrescreve pedaços que já existem (para não perder tradução) a menos que --refazer.
"""
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import spice_lib as L  # noqa: E402


def main():
    limite = L.LIMITE
    if "--limite" in sys.argv:
        limite = int(sys.argv[sys.argv.index("--limite") + 1])
    refazer = "--refazer" in sys.argv
    spice, com, dup = L.carregar_original()
    if dup:
        print("AVISO: chaves duplicadas no original (a última vale):", dup)
    os.makedirs(L.TRAB, exist_ok=True)
    with open(os.path.join(L.TRAB, "_comentarios.txt"), "w", encoding="utf-8") as f:
        f.write("# Comentários // do HistorySpice.jsonc original (linha: texto). Não vão para o mod.\n")
        for ln, t in com:
            f.write("%d: %s\n" % (ln, t))
    pedacos = L.planejar(spice, limite)
    total = 0
    novos = pulados = 0
    indice = []
    for nome, raizes, n in pedacos:
        caminho = os.path.join(L.TRAB, nome + ".json")
        total += n
        indice.append((nome, n, [r[-1] for r in raizes]))
        if os.path.exists(caminho) and not refazer:
            pulados += 1
            continue
        with open(caminho, "w", encoding="utf-8", newline="\n") as f:
            json.dump(L.montar_pedaco(spice, raizes), f, ensure_ascii=False, indent=2)
            f.write("\n")
        novos += 1
    with open(os.path.join(L.TRAB, "_indice.txt"), "w", encoding="utf-8") as f:
        f.write("# pedaço: nº de strings\n")
        for nome, n, ks in indice:
            f.write("%s: %d%s\n" % (nome, n, ("  [" + ", ".join(ks) + "]") if len(ks) > 1 or ks[0] != nome else ""))
    print("pedaços: %d (novos %d, já existiam %d), strings: %d (original: %d)" % (len(pedacos), novos, pulados, total, L.contar(spice)))


if __name__ == "__main__":
    main()
