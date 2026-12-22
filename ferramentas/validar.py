"""Confere arquivos de trabalho/ contra original/: estrutura igual, atributos-chave
intocados, variáveis/marcações preservadas. Mostra o progresso (trechos sem ▶).

Uso: python -I ferramentas/validar.py               (todos os arquivos)
     python -I ferramentas/validar.py Items.p01.xml  (só alguns)
Sai com código 1 se houver ERRO.
"""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from comum import ORIGINAL, TRABALHO, MARCA, fichas, ler


def compara(orig, trad, onde, erros, avisos, cont):
    if MARCA not in orig:
        if orig.strip() != trad.strip():
            erros.append(f"{onde}: valor que não é para traduzir foi alterado: {orig[:60]!r} -> {trad[:60]!r}")
        return
    cont[1] += 1
    if MARCA in trad:
        return  # ainda não traduzido (ou parcialmente)
    cont[0] += 1
    fo, ft = fichas(orig.replace(MARCA, "")), fichas(trad)
    from listar import eh_fase2
    from cobertura_fase2 import variaveis_permitidas, tem_seletor
    fase2 = eh_fase2(orig) or tem_seletor(orig)
    for tipo in set(fo) | set(ft):
        if tipo == "variável" and fase2:
            for pr in variaveis_permitidas(orig.replace(MARCA, ""), trad):
                erros.append(f"{onde}: {pr}")
            continue
        if fo.get(tipo) != ft.get(tipo):
            erros.append(f"{onde}: {tipo} diferente. original={fo.get(tipo)} tradução={ft.get(tipo)}")
    for sep in ("~", "|"):
        if orig.count(sep) != trad.count(sep):
            avisos.append(f"{onde}: quantidade de '{sep}' mudou ({orig.count(sep)} -> {trad.count(sep)})")
    # vazio só é erro se o original tinha conteúdo (separador de um espaço, bloco só com
    # linhas de estatística etc. são válidos)
    if not trad.strip() and orig.replace(MARCA, "").strip():
        erros.append(f"{onde}: tradução vazia")


def valida(nome):
    erros, avisos, cont = [], [], [0, 0]
    try:
        to = ler(os.path.join(ORIGINAL, nome)).getroot()
        tt = ler(os.path.join(TRABALHO, nome)).getroot()
    except Exception as e:  # XML quebrado
        return [f"XML inválido: {e}"], [], cont
    eo, et = list(to.iter()), list(tt.iter())
    if len(eo) != len(et):
        erros.append(f"número de elementos mudou ({len(eo)} -> {len(et)}). Não adicione nem remova tags.")
    # Elemento cujo texto inicial tem ▶ e que tem filhos (ex.: <description>▶<p>..</p></description>):
    # todo o conteúdo interno (texto e rabo dos filhos) é um único trecho traduzível.
    dentro = set()
    blocos = set()
    for a in eo:
        if isinstance(a.tag, str) and MARCA in (a.text or "") and len(a) and id(a) not in dentro:
            blocos.add(id(a))
            for d in a.iter():
                if d is not a:
                    dentro.add(id(d))
    for i, (a, b) in enumerate(zip(eo, et)):
        onde = f"{nome} #{i} <{a.tag if isinstance(a.tag, str) else 'comentário'} {a.get('ID') or a.get('Name') or ''}>"
        if a.tag != b.tag:
            erros.append(f"{onde}: tag mudou para <{b.tag}>")
            break
        if not isinstance(a.tag, str):
            continue
        if set(a.attrib) != set(b.attrib):
            erros.append(f"{onde}: atributos mudaram {sorted(a.attrib)} -> {sorted(b.attrib)}")
        for k, v in a.attrib.items():
            compara(v, b.get(k, ""), f"{onde} @{k}", erros, avisos, cont)
        if id(a) in blocos:
            ia, ib = "".join(a.itertext()), "".join(b.itertext())
            # texto só-espaços antes do primeiro filho é válido aqui
            compara(ia, ib, f"{onde} bloco", erros, avisos, cont)
        elif id(a) not in dentro:
            compara(a.text or "", b.text or "", f"{onde} texto", erros, avisos, cont)
        if id(a) not in dentro:
            compara(a.tail or "", b.tail or "", f"{onde} rabo", erros, avisos, cont)
    return erros, avisos, cont


def main():
    nomes = sys.argv[1:] or sorted(n for n in os.listdir(TRABALHO) if n.endswith(".xml"))
    tot = [0, 0]
    falhou = False
    for n in nomes:
        erros, avisos, (feito, total) = valida(n)
        tot[0] += feito
        tot[1] += total
        pct = 100 * feito / total if total else 100
        print(f"{n:45s} {feito:5d}/{total:<5d} {pct:5.1f}%  erros={len(erros)} avisos={len(avisos)}")
        for e in erros[:30]:
            print("   ERRO  ", e)
        for a in avisos[:10]:
            print("   aviso ", a)
        falhou |= bool(erros)
    print(f"TOTAL {tot[0]}/{tot[1]} ({100 * tot[0] / max(tot[1], 1):.1f}%)")
    sys.exit(1 if falhou else 0)


if __name__ == "__main__":
    main()
