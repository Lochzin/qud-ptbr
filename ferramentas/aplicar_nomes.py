"""Troca os nomes ingleses do piloto (nomes/piloto.tsv) pelos nomes PT-BR no texto JÁ TRADUZIDO
de trabalho/*.xml (trechos sem ▶), ajustando o determinante anterior (gênero/número).

Uso (da pasta do projeto, com python -I -X utf8):
  python -I -X utf8 ferramentas/aplicar_nomes.py                 # DRY-RUN (padrão): não escreve em trabalho/
  python -I -X utf8 ferramentas/aplicar_nomes.py --aplicar       # grava
  python -I -X utf8 ferramentas/aplicar_nomes.py Creatures.p01.xml Foods.xml   # só alguns arquivos
  python -I -X utf8 ferramentas/aplicar_nomes.py --exemplos 40   # mais exemplos

Nunca toca atributos ID/Name/Context/Command/Load, nem =variáveis=, {{shader|, &códigos, entidades,
nem valores cujo original não tinha ▶. Contexto ambíguo -> não troca; vai para nomes/revisar.md.
Mantém CRLF e UTF-8 (com/sem BOM como estava).
"""
import argparse
import collections
import glob
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from nomes_lib import (TRABALHO, REVISAR, DETERMINANTES, AMBIGUOS, SEGURAS, COPULAS, FAMILIAS,
                       carregar_tabela, montar_regex, achar, pares, mascarar, desmascarar, numero_linha,
                       escrever_bytes, flexionar, casar_capitalizacao, gravar_secao)

INVARIAVEIS = {"glowfish", "goatfolk"}  # plural igual ao singular em inglês
PAL = r"[\w\u00c0-\u00ff'\-]+"
RX_PREV = re.compile(r"(?:^|[\s(\[«\"“])(" + PAL + r")\s+$")
RX_PROX = re.compile(r"^\s+(" + PAL + r")")


def arriscado(palavra, genero_novo):
    """True se a palavra (depois/antes do nome) provavelmente concorda em gênero e não dá para ajustar."""
    p = palavra.lower().strip("'-")
    if p in SEGURAS or len(p) < 4 or "\x00" in p:
        return False
    if genero_novo == "f":
        return p.endswith(("o", "os"))
    return p.endswith(("a", "as")) and not p.endswith(("ista",))


def proxima_palavra_risco(resto, genero_novo):
    m = RX_PROX.match(resto)
    if not m:
        return None
    w = m.group(1)
    if arriscado(w, genero_novo):
        return w
    if w.lower() in COPULAS:  # "o snapjaw está morto": olha mais uma palavra
        m2 = RX_PROX.match(resto[m.end():])
        if m2 and arriscado(m2.group(1), genero_novo):
            return m2.group(1)
    return None


def processar_valor(valor, rx, mapa):
    """Devolve (novo_valor, trocas[(en, antes, depois)], pendencias[(motivo, trecho)])."""
    mascarado, guard = mascarar(valor)
    out, pos, trocas, pend = [], 0, [], []
    for m in rx.finditer(mascarado):
        tok = m.group(1)
        entrada, plural_s = achar(mapa, tok)
        antes_txt, depois_txt = mascarado[:m.start()], mascarado[m.end():]
        trecho = desmascarar(mascarado[max(0, m.start() - 35):m.end() + 35], guard)
        if depois_txt[:1] == "-":
            pend.append(("hífen colado ao nome", trecho)); continue
        mp = RX_PREV.search(antes_txt)
        prev = mp.group(1) if mp else None
        novo_g = entrada["g"]
        det_info, velho_g, plural = None, None, plural_s
        if prev and prev.lower() in DETERMINANTES and prev.lower() not in AMBIGUOS:
            det_info = DETERMINANTES[prev.lower()][0]
            velho_g = det_info[1]
            plural = plural or bool(det_info[2])
        elif prev and prev.lower() in AMBIGUOS:
            if novo_g == "m":
                pend.append(("'a' ambíguo (artigo ou preposição) antes de nome masculino", trecho)); continue
        elif entrada["en"] in INVARIAVEIS and mascarado.strip() != tok:
            pend.append(("plural/singular indefinido (forma inglesa invariável, sem determinante)", trecho)); continue
        elif prev and arriscado(prev, novo_g):
            pend.append(("palavra anterior parece concordar em gênero (adjetivo/quantificador?)", trecho)); continue
        if (velho_g is None or velho_g != novo_g):
            w = proxima_palavra_risco(depois_txt, novo_g)
            if w:
                pend.append((f"palavra seguinte «{w}» pode concordar em gênero", trecho)); continue
        novo_nome = casar_capitalizacao(tok, entrada["pl"] if plural else entrada["sg"])
        # reescreve o determinante anterior, se mudou
        pref_fim = m.start()
        trecho_prev_ini = None
        if det_info:
            novo_det = flexionar(det_info[0], novo_g, int(plural))
            if novo_det and novo_det != prev.lower():
                trecho_prev_ini = mp.start(1)
                novo_det = casar_capitalizacao(prev, novo_det)
        if trecho_prev_ini is not None:
            out.append(mascarado[pos:trecho_prev_ini]); out.append(novo_det)
            out.append(mascarado[mp.end(1):m.start()]); pos_ini = m.start()
        else:
            out.append(mascarado[pos:m.start()])
        out.append(novo_nome)
        pos = m.end()
        depois_v = desmascarar(mascarado[max(0, m.start() - 35):m.start()], guard)
        trocas.append((entrada["en"], trecho, None, (prev, novo_det if trecho_prev_ini is not None else None, tok, novo_nome)))
    out.append(mascarado[pos:])
    return desmascarar("".join(out), guard), trocas, pend


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("arquivos", nargs="*")
    ap.add_argument("--aplicar", action="store_true", help="grava em trabalho/ (padrão: dry-run)")
    ap.add_argument("--exemplos", type=int, default=20)
    ap.add_argument("--tabela", nargs="+", default=None,
                    help="outra tabela (ex.: nomes/lote2.tsv); as pendências vão para nomes/revisar-<tabela>.md")
    ap.add_argument("--revisar", default=None, help="nome do arquivo de pendências em nomes/ (padrão: revisar-<1ª tabela>.md)")
    a = ap.parse_args()

    dn = os.path.dirname(REVISAR)
    if a.tabela:
        nomes = []
        for t in a.tabela:
            nomes += carregar_tabela(t if os.path.isabs(t) else os.path.join(dn, os.path.basename(t)))
        destino = os.path.join(dn, a.revisar or "revisar-" + os.path.splitext(os.path.basename(a.tabela[0]))[0] + ".md")
    else:
        nomes = carregar_tabela()
        destino = REVISAR
    rx, mapa = montar_regex(nomes)
    arquivos = a.arquivos or sorted(os.path.basename(p) for p in glob.glob(os.path.join(TRABALHO, "*.xml")))
    por_nome, por_arq = collections.Counter(), collections.Counter()
    exemplos, revisar, pulados = [], [], []
    total = 0
    for arq in arquivos:
        trab, bom, lista = pares(arq)
        if lista is None:
            pulados.append(arq); continue
        edits = []
        for kind, nome, ini, fim, val, orig in lista:
            novo, trocas, pend = processar_valor(val, rx, mapa)
            linha = numero_linha(trab, ini)
            for motivo, trecho in pend:
                revisar.append((arq, linha, motivo, trecho))
            if trocas:
                edits.append((ini, fim, novo))
                for en, trecho, _, (prev, ndet, tok, nn) in trocas:
                    por_nome[en] += 1; por_arq[arq] += 1; total += 1
                    antes = f"{prev+' ' if prev else ''}{tok}"
                    depois = f"{(ndet or prev) + ' ' if prev else ''}{nn}"
                    exemplos.append((arq, linha, antes, depois, trecho))
        if a.aplicar and edits:
            for ini, fim, novo in sorted(edits, reverse=True):
                trab = trab[:ini] + novo + trab[fim:]
            escrever_bytes(os.path.join(TRABALHO, arq), trab, bom)

    linhas = ["Trechos NÃO alterados por serem ambíguos (arquivo:linha — motivo — trecho).", ""]
    for arq, linha, motivo, trecho in revisar:
        linhas.append(f"- {arq}:{linha} — {motivo} — `{trecho.replace(chr(10), ' ').replace(chr(13), '')}`")
    if pulados:
        linhas += ["", "Arquivos pulados (estrutura difere do original; revisar à mão): " + ", ".join(pulados)]
    gravar_secao("aplicar_nomes", linhas, destino)

    print(("APLICADO" if a.aplicar else "DRY-RUN (nada foi gravado em trabalho/)") + f": {total} trocas, {len(revisar)} pendências para revisão")
    print("\nPor nome:")
    for k, v in por_nome.most_common():
        print(f"  {v:5d}  {k}")
    print("\nPor arquivo:")
    for k, v in por_arq.most_common():
        print(f"  {v:5d}  {k}")
    if pulados:
        print("\nPulados:", ", ".join(pulados))
    print(f"\n{min(a.exemplos, len(exemplos))} exemplos (antes -> depois):")
    n = min(a.exemplos, len(exemplos))
    passo = max(1, len(exemplos) // max(1, n))
    for arq, linha, antes, depois, trecho in exemplos[::passo][:n]:
        print(f"  {arq}:{linha}  [{antes}] -> [{depois}]   …{trecho.strip()}…")
    print(f"\nRevisão manual: {os.path.relpath(destino)}")


if __name__ == "__main__":
    main()
