"""Valida trabalho-spice/*.json contra o HistorySpice original.
Erros (código de saída 1): estrutura diferente (chaves, nº de elementos), fichas alteradas (=...=, {{x|, }}, &y, [xN], ~, quebras),
IDs alterados (professions, referências), falta de '=' na chave raiz, pedaço faltando.
Avisos: strings ainda iguais ao original (pendentes), possível inglês, espaços/maiúscula inicial diferentes.

Uso: python -I -X utf8 ferramentas/spice_validar.py [PEDACO.json ...] [--avisos] [--pendentes]
  sem argumentos: todos os pedaços + conferência de cobertura.
  --avisos: mostra cada aviso (padrão: só a contagem).  --pendentes: lista as strings ainda em inglês.
Strings que devem ficar iguais ao original de propósito: uma por linha em trabalho-spice/_iguais-ok.txt.
"""
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import spice_lib as L  # noqa: E402

INGLES = re.compile(r"\b(the|of|and|with|his|her|their|for|from|who|that|which|into|upon|your|you)\b", re.I)


def sem_fichas(s):
    return L.TOKENS.sub(" ", s)


def neutra(orig):
    """String sem texto traduzível (só fichas, dígitos, símbolos ou <= 2 letras)."""
    letras = re.findall(r"[A-Za-z]", sem_fichas(orig))
    return len(letras) <= 2


def carrega_ok():
    f = os.path.join(L.TRAB, "_iguais-ok.txt")
    if not os.path.exists(f):
        return set()
    return set(l.rstrip("\n") for l in open(f, encoding="utf-8") if l.strip() and not l.startswith("#"))


class Rel:
    def __init__(self):
        self.erros, self.avisos, self.pend = [], [], []
        self.total = self.feitas = self.neutras = 0


def compara(o, t, caminho, rel, ok):
    nome = ".".join(str(c) for c in caminho)
    if isinstance(o, dict):
        if not isinstance(t, dict):
            rel.erros.append("%s: devia ser objeto {}" % nome)
            return
        for k in o:
            if k not in t:
                rel.erros.append("%s: falta a chave '%s'" % (nome, k))
        for k in t:
            if k not in o:
                rel.erros.append("%s: chave '%s' não existe no original (chaves não se traduzem nem se criam)" % (nome, k))
        for k in o:
            if k in t:
                compara(o[k], t[k], caminho + (k,), rel, ok)
    elif isinstance(o, list):
        if not isinstance(t, list):
            rel.erros.append("%s: devia ser lista []" % nome)
            return
        if len(o) != len(t):
            rel.erros.append("%s: %d elementos, o original tem %d (a ordem/quantidade é a mesma; some ou repita para manter)" % (nome, len(t), len(o)))
            return
        ids = L.casa_ids([str(c) for c in caminho])
        for i, (a, b) in enumerate(zip(o, t)):
            if isinstance(a, str) and isinstance(b, str):
                folha(a, b, caminho + (i,), rel, ok, ids)
            else:
                compara(a, b, caminho + (i,), rel, ok)
    elif isinstance(o, str):
        if isinstance(t, str):
            folha(o, t, caminho, rel, ok, L.casa_ids([str(c) for c in caminho]))
        else:
            rel.erros.append("%s: devia ser texto" % nome)
    else:
        if o != t:
            rel.erros.append("%s: valor %r mudou" % (nome, o))


def folha(o, t, caminho, rel, ok, ids):
    nome = ".".join(str(c) for c in caminho)
    rel.total += 1
    if ids:
        if o != t:
            rel.erros.append("%s: ID/referência não pode mudar: %r -> %r" % (nome, o, t))
        rel.neutras += 1
        return
    if L.fichas(o) != L.fichas(t):
        fo, ft = L.fichas(o), L.fichas(t)
        falta = list((fo - ft).elements())
        sobra = list((ft - fo).elements())
        rel.erros.append("%s: fichas diferentes. faltam %s, sobram %s | %r" % (nome, falta, sobra, t[:80]))
        return
    if o == "" and t == "":
        rel.neutras += 1
        return
    if t.strip() == "":
        rel.erros.append("%s: texto vazio" % nome)
        return
    if neutra(o):
        rel.neutras += 1
        return
    if o == t and o not in ok:
        rel.pend.append("%s: %r" % (nome, o[:90]))
        return
    rel.feitas += 1
    esp_o = (len(o) - len(o.lstrip()), len(o) - len(o.rstrip()))
    esp_t = (len(t) - len(t.lstrip()), len(t) - len(t.rstrip()))
    if esp_o != esp_t:
        rel.avisos.append("%s: espaços nas pontas diferentes do original %r -> %r" % (nome, o[:40], t[:40]))
    a, b = sem_fichas(o).lstrip(), sem_fichas(t).lstrip()
    if a[:1].isalpha() and b[:1].isalpha() and a[:1].islower() != b[:1].islower():
        rel.avisos.append("%s: inicial maiúscula/minúscula difere do original %r -> %r" % (nome, o[:40], t[:40]))
    if o != t and INGLES.search(sem_fichas(t)):
        rel.avisos.append("%s: possível inglês sobrando: %r" % (nome, t[:90]))


def valida_arquivo(caminho, spice, ok):
    rel = Rel()
    try:
        ped = json.load(open(caminho, encoding="utf-8"), object_pairs_hook=lambda p: __import__("collections").OrderedDict(p))
    except Exception as e:
        rel.erros.append("JSON inválido: %s" % e)
        return rel, []
    raizes, erros = L.raizes_de(ped)
    rel.erros.extend(erros)
    cobertos = []
    for cam, valor in raizes:
        no = spice
        try:
            for k in cam:
                no = no[k]
        except (KeyError, TypeError):
            rel.erros.append("%s: caminho não existe no original" % ".".join(cam))
            continue
        # dentro do nó '=' não pode haver outra chave com '=' no fim
        compara(no, L.tira_igual(valor) if _tem_igual(valor) else valor, cam, rel, ok)
        if _tem_igual(valor):
            rel.erros.append("%s: chave com '=' dentro de um nó já substituído" % ".".join(cam))
        cobertos.append(cam)
    return rel, cobertos


def _tem_igual(x):
    if isinstance(x, dict):
        return any(k.endswith("=") or _tem_igual(v) for k, v in x.items())
    if isinstance(x, list):
        return any(_tem_igual(v) for v in x)
    return False


def main():
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    mostra_avisos = "--avisos" in sys.argv
    mostra_pend = "--pendentes" in sys.argv
    spice, _, dup = L.carregar_original()
    ok = carrega_ok()
    todos = L.listar_pedacos()
    if args:
        arqs = [a if os.path.isabs(a) or os.path.exists(a) else os.path.join(L.TRAB, a) for a in args]
    else:
        arqs = todos
    erros_total = 0
    t_tot = t_fei = t_pend = 0
    cobertura = {}
    print("%-38s %6s %6s %6s %5s %5s" % ("pedaço", "strs", "feitas", "pend.", "erros", "avisos"))
    for f in arqs:
        rel, cob = valida_arquivo(f, spice, ok)
        nome = os.path.basename(f)
        for c in cob:
            cobertura[c] = nome
        print("%-38s %6d %6d %6d %5d %5d" % (nome[:-5], rel.total, rel.feitas, len(rel.pend), len(rel.erros), len(rel.avisos)))
        for e in rel.erros[:40]:
            print("   ERRO", e)
        if len(rel.erros) > 40:
            print("   ... +%d erros" % (len(rel.erros) - 40))
        if mostra_avisos:
            for a in rel.avisos:
                print("   aviso", a)
        if mostra_pend:
            for p in rel.pend:
                print("   pendente", p)
        erros_total += len(rel.erros)
        t_tot += rel.total
        t_fei += rel.feitas
        t_pend += len(rel.pend)
    if not args:
        planejados = [n for n, _, _ in L.planejar(spice)]
        existentes = set(os.path.basename(f)[:-5] for f in todos)
        faltam = [n for n in planejados if n not in existentes]
        extras = [n for n in existentes if n not in planejados]
        if faltam:
            erros_total += len(faltam)
            print("ERRO pedaços faltando (rode spice_dividir.py):", ", ".join(faltam))
        if extras:
            print("AVISO pedaços fora do plano (spice_dividir --limite diferente?):", ", ".join(extras))
    print("TOTAL: %d strings, %d traduzidas, %d pendentes (iguais ao original), %d erros" % (t_tot, t_fei, t_pend, erros_total))
    sys.exit(1 if erros_total else 0)


if __name__ == "__main__":
    main()
