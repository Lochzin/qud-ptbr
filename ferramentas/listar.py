"""Lista os trechos ainda não traduzidos (com ▶) de um arquivo de trabalho/.
Trechos marcados [FASE2] usam gramática automática do inglês: NÃO traduza na fase 1.

Uso: python -I ferramentas/listar.py Items.p01.xml [--max 50] [--sem-fase2|--fase2-coberta]
"""
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from comum import TRABALHO, MARCA

VAR = re.compile(r"=([^=\s][^=\n]*?)=")
FASE2 = re.compile(
    r"(verb|\.[Tt]$|\.[Tt][.|]|\.[Aa]n?\b|\.[Tt]he\b|pluralize|\.things|[Ss]ubjective|[Oo]bjective|[Pp]ossessive"
    r"|[Rr]eflexive|\.its\b|\.Its\b|\.their\b|\.them\b|\.[Dd]oes\b|\.is\b|\.are\b|\.has\b|isplural|ifPlural"
    r"|ifplayerplural|\.it\.|\.indicative|\.thisCreature|\|'s|'s\b|article|[Ii]ndefiniteArticle"
    r"|[Ss]ubjectPronoun|[Oo]bjectPronoun"
    r"|ternaryVerb|[Dd]oesly|[Dd]idly|\.[Tt]his\b|\.[Tt]hat\b|descriptiveCategory|\.poss\b|pastTense|thirdPerson|refname|cardinal\.)"
)
# Atributos que guardam um verbo inglês solto que o motor conjuga ("whizzes past you").
VERBO_SOLTO = re.compile(r'(Name|Key)="(PassByVerb|ActivationVerb|VerbOnBoot\w*|HarvestVerb|Verb|\w*Verb)"|\b\w*Verb="')


def eh_fase2(trecho):
    # variáveis que começam com aspas são restos de atributos XML (Context="... (verb gerund)" ID=, Name="IndefiniteArticle" Value=), não são variáveis
    return bool(VERBO_SOLTO.search(trecho)) or any(FASE2.search(v) for v in VAR.findall(trecho) if not v.startswith('"'))


def main():
    args = sys.argv[1:]
    nome = args[0]
    maximo = int(args[args.index("--max") + 1]) if "--max" in args else 10**9
    sem_f2 = "--sem-fase2" in args
    so_cob = "--fase2-coberta" in args
    with open(os.path.join(TRABALHO, nome), encoding="utf-8") as f:
        linhas = f.read().split("\n")
    n = f2 = 0
    for i, l in enumerate(linhas, 1):
        if MARCA not in l:
            continue
        marca = "[FASE2] " if eh_fase2(l) else ""
        f2 += bool(marca)
        if sem_f2 and marca:
            continue
        if so_cob:
            from cobertura_fase2 import linha_coberta
            if not marca or not linha_coberta(l):
                continue
        if n < maximo:
            print(f"{i:6d}: {marca}{l.strip()[:300]}")
        n += 1
    print(f"-- {n} linhas pendentes listadas ({f2} são FASE2)")


if __name__ == "__main__":
    main()
