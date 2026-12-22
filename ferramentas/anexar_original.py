"""Acrescenta ao fim da descrição (Description -> Short) das criaturas do piloto uma linha cinza
`{{K|Original: <nome em inglês>}}`, para o jogador achar o nome original (wiki em inglês).

Uso (da pasta do projeto, com python -I -X utf8):
  python -I -X utf8 ferramentas/anexar_original.py                  # DRY-RUN (padrão)
  python -I -X utf8 ferramentas/anexar_original.py --aplicar        # grava em trabalho/
  python -I -X utf8 ferramentas/anexar_original.py Creatures.p01.xml --exemplos 40

Critério: o DisplayName do Render no ORIGINAL (inglês) contém um nome de nomes/piloto.tsv.
O texto anexado usa o nome inglês completo da criatura (ex.: "snapjaw scavenger").
- Short ainda com ▶ (não traduzido): pulado (rode de novo depois de traduzir; conta como pendente).
- Short que já termina com a linha: pulado (idempotente).
- Objeto sem Short: listado em nomes/revisar.md (cadáveres são ignorados).
Mantém CRLF/UTF-8.
"""
import argparse
import collections
import glob
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from nomes_lib import (ORIGINAL, TRABALHO, MARCA, carregar_tabela, montar_regex, achar, ler_bytes,
                       escrever_bytes, numero_linha, gravar_secao)

RX_OBJ = re.compile(r'<object Name="([^"]+)"[^>]*?(?<!/)>(.*?)</object>', re.S)
RX_RENDER = re.compile(r'<part Name="Render"[^>]*?DisplayName="([^"]*)"')
RX_DESC = re.compile(r'<part Name="Description"[^>]*?>', re.S)
RX_SHORT = re.compile(r'Short="([^"]*)"')
RX_SHADER = re.compile(r"\{\{[^|{}]*\|([^{}]*)\}\}")


def limpar_nome(dn):
    dn = dn.replace(MARCA, "")
    while True:
        novo = RX_SHADER.sub(r"\1", dn)
        if novo == dn:
            break
        dn = novo
    return dn.strip()


def xml_escape(s):
    return s.replace("&", "&amp;").replace('"', "&quot;").replace("<", "&lt;")


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("arquivos", nargs="*")
    ap.add_argument("--aplicar", action="store_true")
    ap.add_argument("--exemplos", type=int, default=20)
    a = ap.parse_args()
    rx, mapa = montar_regex(carregar_tabela())
    arquivos = a.arquivos or sorted(os.path.basename(p) for p in glob.glob(os.path.join(TRABALHO, "Creatures.p*.xml")))

    por_nome, por_arq = collections.Counter(), collections.Counter()
    exemplos, revisar = [], []
    ja, pendentes, corpos = 0, 0, 0
    total = 0
    for arq in arquivos:
        orig, _ = ler_bytes(os.path.join(ORIGINAL, arq))
        trab, bom = ler_bytes(os.path.join(TRABALHO, arq))
        corpos_trab = {m.group(1): m for m in RX_OBJ.finditer(trab)}
        edits = []
        for mo in RX_OBJ.finditer(orig):
            nome, corpo = mo.group(1), mo.group(2)
            r = RX_RENDER.search(corpo)
            if not r:
                continue
            dn = limpar_nome(r.group(1))
            mt = rx.search(dn)
            if not mt:
                continue
            if nome.endswith("Corpse") or "corpse" in dn.lower():
                corpos += 1
                continue
            entrada = achar(mapa, mt.group(1))[0]
            mtr = corpos_trab.get(nome)
            if not mtr:
                revisar.append(f"- {arq} — objeto `{nome}` não encontrado em trabalho/")
                continue
            tcorpo = mtr.group(2)
            base = mtr.start(2)
            d = RX_DESC.search(tcorpo)
            s = RX_SHORT.search(d.group(0)) if d else None
            if not s:
                linha = numero_linha(trab, mtr.start())
                revisar.append(f"- {arq}:{linha} — `{nome}` («{dn}») sem Description/Short: herda a descrição do objeto-base; ver se precisa da linha.")
                continue
            ini = base + d.start() + s.start(1)
            fim = base + d.start() + s.end(1)
            curto = trab[ini:fim]
            if MARCA in curto:
                pendentes += 1
                continue
            if "{{K|Original:" in curto:
                ja += 1
                continue
            linha_orig = "{{K|Original: " + xml_escape(dn) + "}}"
            novo = curto.rstrip() + "&#10;&#10;" + linha_orig
            edits.append((ini, fim, novo))
            por_nome[entrada["en"]] += 1; por_arq[arq] += 1; total += 1
            exemplos.append((arq, numero_linha(trab, ini), nome, curto[-50:], linha_orig))
        if a.aplicar and edits:
            for ini, fim, novo in sorted(edits, reverse=True):
                trab = trab[:ini] + novo + trab[fim:]
            escrever_bytes(os.path.join(TRABALHO, arq), trab, bom)

    gravar_secao("anexar_original", ["Objetos do piloto sem Short (a linha «Original:» não foi anexada):", ""] + revisar)
    print(("APLICADO" if a.aplicar else "DRY-RUN (nada foi gravado em trabalho/)") +
          f": {total} descrições receberiam a linha; {pendentes} ainda com ▶ (pendentes), {ja} já tinham a linha, "
          f"{corpos} cadáveres ignorados, {len(revisar)} sem Short (revisar.md)")
    print("\nPor nome:")
    for k, v in por_nome.most_common():
        print(f"  {v:5d}  {k}")
    print("\nPor arquivo:")
    for k, v in por_arq.most_common():
        print(f"  {v:5d}  {k}")
    n = min(a.exemplos, len(exemplos))
    print(f"\n{n} exemplos:")
    passo = max(1, len(exemplos) // max(1, n))
    for arq, linha, nome, fimtxt, l in exemplos[::passo][:n]:
        print(f"  {arq}:{linha} {nome}: …{fimtxt}  +  {l}")


if __name__ == "__main__":
    main()
