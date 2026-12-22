"""Cobertura: quais padrões FASE2 ainda não têm replacer pt-BR (extras/*.cs). Escreve propostas/gramatica-cobertura.md.
Uso: python -I ferramentas/cobertura_fase2.py"""
import os, re, sys
from collections import defaultdict, Counter
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from comum import TRABALHO, RAIZ, MARCA
from listar import eh_fase2, VAR, FASE2
from inventario_fase2 import classificar

# chaves cobertas (minúsculas na 1ª letra). Verbos e nomes: ver extras/Gramatica*.cs
COBERTAS = {
 "pluralize.word","the.name","a.name","t","de.the.name","em.the.name","a.the.name","por.the.name",
 "verb","does","possessive","possessiveafter","pluralize","things",
 "personterm","immaturepersonterm","formaladdressterm","offspringterm","siblingterm","parentterm","apparentspecies",
 "subjective","it","they","objective","them","reflexive","itself","themselves","its","their","possessiveadjective","substantivepossessive",
 "is","it.is","it.does","ifplural","ifpluralorstack","isplural",
 # lote 4 (extras/GramaticaExtra.cs)
 "doesly","didly","doesly.if","didly.if","ternaryverb","thiscreature","this.creature","this","indicativeproximal","that","indicativedistal",
 "the.name's","name's","t's","a.name's","an's","the.name's.item","possessive.item","a.name's.item","its.item","its_","poss",
 "a.number","cardinal.things","an","the.basename","a.damage.source","refname","refname's","thirdperson","pasttense","did","a.short","a.shortname","the.or.a.name","shortsingle's","basename's",
 # nativos: o motor inglês já faz o certo com os parâmetros traduzidos ou com as strings de Strings.p03 (direções)
 "ifplayerplural","if","ternary","sign","ifany","ifnot",
 "to.the.direction","from.the.direction","to.its.direction","from.its.direction","directionifany","generaldirection","generaldirectionifany",
}
# seletores: o motor escolhe um dos parâmetros; o texto dos parâmetros pode ser traduzido
SELETORES = {"if","ifnot","ifany","ternary","sign","isplural","ifplural","ifpluralorstack","ifplayerplural"}
# 0.3.8: replacers cujo texto de parâmetro é livre (tradução do parâmetro permitida); THRESHOLD_1: o 1º parâmetro (número/chave) fica fixo
LIVRES_TEXTO = {"poss", "possessive", "range", "word"}
LIVRES_1 = {"threshold", "tag"}
MAIS_ODIADA = re.compile(r"^(second)?mostHatedFaction(\.(t|name|the\.name))?$", re.I)

def norm_var(v):
    """Normaliza variáveis equivalentes: mostHatedFaction[.t|.name|.the.name] -> mostHatedFaction."""
    m = MAIS_ODIADA.match(v)
    return (("second" if m.group(1) else "") + "mostHatedFaction") if m else v

def esqueleto(v):
    """Seletor (if/sign/ifPlural...): só a estrutura conta (nome, replacer, nº de parâmetros); o texto dos parâmetros é livre."""
    corpo, _, pp = v.partition("|")
    cab, dois, params = corpo.partition(":")
    if not dois: return v
    ult = re.sub(r"#.*$", "", cab.split(".")[-1]).lower()
    if ult in SELETORES or ult in LIVRES_TEXTO:
        return cab + ":#" + str(params.count(":") + 1) + ("|" + pp if pp else "")
    if ult in LIVRES_1:
        primeiro, _, resto = params.partition(":")
        return cab + ":" + primeiro + ":#" + str(resto.count(":") + 1 if resto else 0) + ("|" + pp if pp else "")
    return v

def tem_seletor(trecho):
    return any(esqueleto(v) != v for v in VAR.findall(trecho) if not v.startswith('"'))
def chave(rep):
    rep = re.sub(r"#(<arg>|\w+)", "", rep)
    return rep.lower()

POS_COB = {"article","'s","makepossessive","pluralize","plural","a.to.an","scanforan"}  # pós-processadores com versão pt-BR

def var_ok(v):
    """True se a variável não depende de gramática inglesa sem versão pt-BR (replacer, pós-processadores, pronomes de entity)."""
    v = norm_var(v)
    if v.startswith('"') or not FASE2.search(v): return True
    corpo, *pos = v.split("|")
    cab, _, params = corpo.partition(":")
    if "." in cab:
        rep = cab.split(".", 1)[1]
        if FASE2.search("x." + rep) and chave(rep) not in COBERTAS: return False
        if chave(rep) == "entity" and "pronoun" in params.lower(): return False
    elif FASE2.search(cab) and chave(cab) not in COBERTAS:
        return False
    for p in pos:
        n = p.split(":")[0]
        if FASE2.search("|" + n) and n.lower() not in POS_COB: return False
    return True

def linha_coberta(l):
    """True se todos os replacers gramaticais da linha têm replacer pt-BR (e não há *Verb= solto)."""
    from listar import VERBO_SOLTO
    if VERBO_SOLTO.search(l): return False
    for v in VAR.findall(l):
        if not var_ok(v): return False
    return True

def variaveis_permitidas(orig, trad):
    """Para trechos FASE2: devolve lista de problemas de variáveis (vazia = ok)."""
    from collections import Counter as C
    vo = [norm_var(v) for v in VAR.findall(orig) if not v.startswith('"')]
    vt = [norm_var(v) for v in VAR.findall(trad) if not v.startswith('"')]
    ng_o = C(esqueleto(v) for v in vo if not FASE2.search(v)); ng_t = C(esqueleto(v) for v in vt if not FASE2.search(v))
    prob = []
    if ng_o != ng_t: prob.append(f"variáveis comuns mudaram: {dict(ng_o)} -> {dict(ng_t)}")
    for v in vt:
        if v not in vo and not var_ok(v):
            prob.append(f"variável gramatical sem replacer pt-BR: ={v}=")
    return prob

def main():
    cob = Counter(); nao = defaultdict(list); n_lin = 0; n_ok = 0
    for nome in sorted(os.listdir(TRABALHO)):
        if not nome.endswith(".xml"): continue
        for i, l in enumerate(open(os.path.join(TRABALHO, nome), encoding="utf-8").read().split("\n"), 1):
            if MARCA not in l or not eh_fase2(l): continue
            n_lin += 1; ok = True
            for v in VAR.findall(l):
                if v.startswith('"'): continue
                v = norm_var(v)
                if not FASE2.search(v): continue
                rep, forma = classificar(v)
                if var_ok(v): cob[chave(rep)] += 1
                else:
                    ok = False; nao[forma].append((nome, i, l.strip()))
            n_ok += ok
    out = ["# Cobertura da gramática pt-BR (gerado por ferramentas/cobertura_fase2.py)\n",
           f"Linhas FASE2: **{n_lin}**; linhas cujos replacers estão todos cobertos (lotes 1-4, ainda a validar em jogo): **{n_ok}**; bloqueadas: **{n_lin-n_ok}**.\n",
           "## Padrões SEM replacer pt-BR (por contagem)\n"]
    for forma, lst in sorted(nao.items(), key=lambda kv: -len(kv[1])):
        out.append(f"- `{forma}` × {len(lst)}  — ex.: {lst[0][0]}:{lst[0][1]} `{lst[0][2][:150].replace('`',chr(39))}`")
    out.append("\n## Cobertos (contagem de usos)\n")
    out.append(", ".join(f"{k}({c})" for k, c in cob.most_common()))
    open(os.path.join(RAIZ, "propostas", "gramatica-cobertura.md"), "w", encoding="utf-8").write("\n".join(out) + "\n")
    print(n_lin, n_ok)
if __name__ == "__main__":
    main()
