"""Junta trabalho-spice/*.json em extras/HistorySpice.pt-BR.jsonc (formato por mod do jogo; o gerar.py copia extras/ para o mod).
- Só entram os pedaços que mudaram em relação ao original (pedaço igual ao inglês fica de fora e o jogo usa o inglês).
- Mantém o nó de teste `ptbr_marker` (=ptSpiceTest= confere) e põe "lang": "pt-BR" (sem isso o jogo ignora o arquivo).
- Roda o validador antes; com erros não gera (use --forcar só para depurar).

Uso: python -I -X utf8 ferramentas/spice_gerar.py [--tudo] [--forcar] [--saida CAMINHO]
  --tudo: inclui também pedaços ainda iguais ao original.
"""
import collections
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import spice_lib as L  # noqa: E402
import spice_validar as V  # noqa: E402

CABECALHO = (
    "// GERADO por ferramentas/spice_gerar.py a partir de trabalho-spice/. Não edite aqui.\n"
    "// Formato por mod do HistorySpice: so o objeto \"spice\" é mesclado ao original; chave terminada em '=' SUBSTITUI o nó;\n"
    "// sem '=' listas SOMAM ao inglês. \"lang\" precisa ser igual ao idioma ativo.\n"
)


def funde(dest, src, caminho=""):
    for k, v in src.items():
        if k in dest:
            if isinstance(dest[k], dict) and isinstance(v, dict) and not k.endswith("="):
                funde(dest[k], v, caminho + "." + k)
            else:
                raise SystemExit("conflito de chave '%s%s' entre pedaços" % (caminho, "." + k))
        else:
            dest[k] = v


def main():
    tudo = "--tudo" in sys.argv
    forcar = "--forcar" in sys.argv
    saida = L.SAIDA
    if "--saida" in sys.argv:
        saida = sys.argv[sys.argv.index("--saida") + 1]
    spice, _, _ = L.carregar_original()
    ok = V.carrega_ok()
    out = collections.OrderedDict()
    out["ptbr_marker"] = ["ok"]
    incluidos = pulados = 0
    nerros = 0
    for f in L.listar_pedacos():
        rel, _ = V.valida_arquivo(f, spice, ok)
        nome = os.path.basename(f)
        if rel.erros:
            nerros += len(rel.erros)
            print("ERROS em %s (%d); primeiro: %s" % (nome, len(rel.erros), rel.erros[0]))
            continue
        ped = json.load(open(f, encoding="utf-8"), object_pairs_hook=collections.OrderedDict)
        raizes, _ = L.raizes_de(ped)
        orig = L.montar_pedaco(spice, [c for c, _ in raizes])
        if ped == orig and not tudo:
            pulados += 1
            continue
        funde(out, ped)
        incluidos += 1
    if nerros and not forcar:
        print("%d erros: nada gerado (corrija com spice_validar.py, ou --forcar)." % nerros)
        sys.exit(1)
    doc = collections.OrderedDict([("lang", "pt-BR"), ("spice", out)])
    os.makedirs(os.path.dirname(saida), exist_ok=True)
    with open(saida, "w", encoding="utf-8", newline="\n") as f:
        f.write(CABECALHO)
        json.dump(doc, f, ensure_ascii=False, indent=1)
        f.write("\n")
    print("gerado %s: %d pedaços incluídos, %d ainda em inglês (fora), %d erros" % (saida, incluidos, pulados, nerros))


if __name__ == "__main__":
    main()
