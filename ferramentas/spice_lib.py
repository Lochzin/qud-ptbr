"""Biblioteca comum das ferramentas spice_*.py (HistorySpice.jsonc -> trabalho-spice/ -> extras/).
Não rode direto. Sempre use `python -I -X utf8`.
"""
import glob
import json
import os
import re
import collections

RAIZ = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ORIGINAL = os.path.join(RAIZ, "original", "HistorySpice.jsonc")
JOGO = r"C:\Program Files (x86)\Steam\steamapps\common\Caves of Qud\CoQ_Data\StreamingAssets\Base\HistorySpice.jsonc"
TRAB = os.path.join(RAIZ, "trabalho-spice")
SAIDA = os.path.join(RAIZ, "extras", "HistorySpice.pt-BR.jsonc")
LIMITE = 400  # strings por pedaço; nós maiores são divididos nos filhos

# Caminhos cujos valores são IDs/referências lidos pelo código: NUNCA mudam.
# '*' casa qualquer chave de um nível.
IDS = [
    "elements.*.@professions",          # chaves de professions
    "tombstones.*._failureredirect",    # caminho de outro nó
    "extradimensional.cultSymbols",     # códigos CP437
    "digits",                           # dígitos hexadecimais
    "bigNumbers",                       # só referências =^:digits...=
]

TOKENS = re.compile(
    r"=(?!=)[^=]+="                  # =spice:...=, =var=, =item.a=
    r"|\[x\d+\]"                     # [x3]valor (peso)
    r"|\{\{[^|{}]*\|"                # {{W|  {{emote|
    r"|\}\}"
    r"|\{[A-Za-z0-9_]+\}"            # {chaves}
    r"|[&^][A-Za-z]"                 # &y ^k
    r"|~"
    r"|\\n|\n|\t"
)


def ler_jsonc(caminho):
    """Lê JSONC. Devolve (dados, comentarios[(linha, texto)], duplicatas[caminho]). Preserva a ordem das chaves."""
    src = open(caminho, encoding="utf-8-sig").read()
    out = []
    com = []
    i, n, instr = 0, len(src), False
    while i < n:
        c = src[i]
        if instr:
            out.append(c)
            if c == "\\":
                out.append(src[i + 1])
                i += 2
                continue
            if c == '"':
                instr = False
            i += 1
            continue
        if c == '"':
            instr = True
            out.append(c)
            i += 1
            continue
        if src.startswith("//", i):
            j = src.find("\n", i)
            j = n if j < 0 else j
            com.append((src.count("\n", 0, i) + 1, src[i:j].rstrip()))
            i = j
            continue
        if src.startswith("/*", i):
            j = src.find("*/", i) + 2
            com.append((src.count("\n", 0, i) + 1, src[i:j]))
            i = j
            continue
        out.append(c)
        i += 1
    dup = []

    def hook(pares):
        d = collections.OrderedDict()
        for k, v in pares:
            if k in d:
                dup.append(k)
            d[k] = v
        return d
    dados = json.loads("".join(out), object_pairs_hook=hook)
    return dados, com, dup


def contar(x):
    if isinstance(x, str):
        return 1
    if isinstance(x, list):
        return sum(contar(y) for y in x)
    if isinstance(x, dict):
        return sum(contar(y) for y in x.values())
    return 0


def carregar_original():
    caminho = ORIGINAL if os.path.exists(ORIGINAL) else JOGO
    dados, com, dup = ler_jsonc(caminho)
    return dados["spice"], com, dup


def casa_ids(caminho):
    """True se o caminho (lista de chaves) é uma lista de IDs que não se traduz."""
    for padrao in IDS:
        p = padrao.split(".")
        if len(p) == len(caminho) and all(a == "*" or a == b for a, b in zip(p, caminho)):
            return True
    return False


def tira_igual(d):
    """Remove o '=' final das chaves (forma 'substitui o nó') em qualquer nível."""
    if isinstance(d, dict):
        return collections.OrderedDict((k[:-1] if k.endswith("=") else k, tira_igual(v)) for k, v in d.items())
    if isinstance(d, list):
        return [tira_igual(x) for x in d]
    return d


def planejar(spice, limite=LIMITE):
    """Divide `spice` em pedaços. Devolve [(nome, {caminho: raiz})], onde cada pedaço é uma lista
    de caminhos-raiz (tuplas de chaves) que serão substituídos inteiros (chave com '=').
    Nós <= limite viram um pedaço; nós maiores descem aos filhos, agrupando filhos pequenos em ordem."""
    pedacos = []

    def desce(caminho, no):
        # devolve lista de raízes (caminho, nó) já atômicas
        if contar(no) <= limite or not isinstance(no, dict):
            return [(caminho, no)]
        raizes = []
        for k, v in no.items():
            raizes.extend(desce(caminho + (k,), v))
        return raizes

    todas = []
    for k, v in spice.items():
        todas.extend(desce((k,), v))
    # agrupar raízes consecutivas com o mesmo caminho-pai até o limite; nome = pai + número
    grupos = []  # (pai, [(caminho,no)], total)
    for caminho, no in todas:
        pai = caminho[:-1]
        t = contar(no)
        if grupos and grupos[-1][0] == pai and grupos[-1][2] + t <= limite:
            grupos[-1][1].append((caminho, no))
            grupos[-1][2] += t
        else:
            grupos.append([pai, [(caminho, no)], t])
    visto = collections.Counter()
    for pai, itens, total in grupos:
        base = ".".join(pai) if pai else None
        if not pai:
            # raízes de topo: um arquivo por chave
            for caminho, no in itens:
                pedacos.append((caminho[0], [caminho], contar(no)))
            continue
        visto[pai] += 1
        nome = base + "." + str(visto[pai])
        pedacos.append((nome, [c for c, _ in itens], total))
    return pedacos


def montar_pedaco(spice, raizes):
    """Monta o JSON do pedaço: mesmo caminho de chaves, chave raiz com '='."""
    out = collections.OrderedDict()
    for caminho in raizes:
        no = spice
        for k in caminho:
            no = no[k]
        cur = out
        for k in caminho[:-1]:
            cur = cur.setdefault(k, collections.OrderedDict())
        cur[caminho[-1] + "="] = no
    return out


def raizes_de(pedaco):
    """Caminhos-raiz (chave com '=') de um pedaço já montado. Erros: lista de mensagens."""
    raizes, erros = [], []

    def anda(no, caminho):
        for k, v in no.items():
            if k.endswith("="):
                raizes.append((caminho + (k[:-1],), v))
            elif isinstance(v, dict):
                anda(v, caminho + (k,))
            else:
                erros.append("%s: falta '=' no fim da chave (lista/texto fora de um nó '=' somaria ao inglês)" % ".".join(caminho + (k,)))
    anda(pedaco, ())
    return raizes, erros


LIVRES = ("article", "a", "A")  # pós-processadores que podem mudar de ficha (artigo vai para o substantivo em PT)


def _sem_artigo(t):
    if t.startswith("=") and t.endswith("=") and len(t) > 2:
        partes = t[1:-1].split("|")
        # o verbo de .verb:x / .does:x / =verb:x= pode ser traduzido (o resto da ficha continua estrito)
        partes[0] = re.sub(r"\b(verb|does):[^:.|]+", r"\1:*", partes[0])
        # idem: texto livre dos parâmetros de poss/range/word; em threshold/tag o 1º parâmetro fica fixo
        partes[0] = re.sub(r"(\.(?:poss|possessive|range|word)):.*$", r"\1:*", partes[0], flags=re.I)
        partes[0] = re.sub(r"(\.(?:threshold|tag):[^:]*):.*$", r"\1:*", partes[0], flags=re.I)
        return "=" + "|".join([partes[0]] + [x for x in partes[1:] if x not in LIVRES]) + "="
    return t


def fichas(s):
    """Fichas do texto; ignora os sufixos |article/|a/|A (livres). O resto (nó, outros modificadores, nº de fichas) é estrito."""
    return collections.Counter(_sem_artigo(t) for t in TOKENS.findall(s))


def listar_pedacos():
    return sorted(f for f in glob.glob(os.path.join(TRAB, "*.json")) if not os.path.basename(f).startswith("_"))
