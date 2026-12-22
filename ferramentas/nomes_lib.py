"""Biblioteca do piloto de nomes PT-BR: leitura da tabela, varredura de valores
traduzidos em trabalho/*.xml e regras de concordância."""
import csv
import os
import re

import sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from comum import RAIZ, TRABALHO, ORIGINAL, MARCA

TABELA = os.path.join(RAIZ, "nomes", "piloto.tsv")
REVISAR = os.path.join(RAIZ, "nomes", "revisar.md")
ATRIBUTOS_PROIBIDOS = {"ID", "Name", "Context", "Command", "Load"}


def carregar_tabela(caminho=TABELA):
    nomes = []
    with open(caminho, encoding="utf-8", newline="") as f:
        for r in csv.DictReader(f, delimiter="\t"):
            nomes.append({
                "en": r["ingles"].strip().lower(), "raw": r["ingles"].strip(), "sg": r["pt_singular"].strip(),
                "pl": r["pt_plural"].strip(), "g": r["genero"].strip().lower(),
            })
    return nomes


def montar_regex(nomes):
    """Regex única, formas mais longas primeiro. Chaves da coluna 'ingles' com MAIÚSCULA casam só com
    essa grafia (nomes próprios: Spindle, Stilt); chaves minúsculas casam sem diferenciar caixa.
    Devolve (regex, mapa) e use achar(mapa, token) para buscar a entrada."""
    mapa = {}
    for n in nomes:
        cs = n["raw"] != n["raw"].lower()
        k = n["raw"] if cs else n["en"]
        mapa[k] = (n, False)
        mapa.setdefault(k + "s", (n, True))
    formas = sorted(mapa, key=len, reverse=True)
    ci = [re.escape(f) for f in formas if f == f.lower()]
    cs_ = [re.escape(f) for f in formas if f != f.lower()]
    alt = "|".join(([("(?i:" + "|".join(ci) + ")")] if ci else []) + cs_)
    rx = re.compile(r"(?<![\w\-'])(" + alt + r")(?![\w'])")
    return rx, mapa


def achar(mapa, tok):
    return mapa[tok] if tok in mapa else mapa[tok.lower()]


# --- varredura de valores (atributos e texto) em XML preservando bytes ---
RX_VALOR = re.compile(r'(?P<attr>(?<=\s)(?P<nome>[\w:.-]+)="(?P<av>[^"]*)")|(?P<texto>(?<=>)[^<>]+(?=<))')


def valores(texto):
    """Lista (kind, nome, ini, fim, valor) de cada valor de atributo e nó de texto, em ordem.
    Início/fim apontam só para o conteúdo (sem as aspas)."""
    out = []
    for m in RX_VALOR.finditer(texto):
        if m.group("attr"):
            out.append(("a", m.group("nome"), m.start("av"), m.end("av"), m.group("av")))
        else:
            out.append(("t", None, m.start("texto"), m.end("texto"), m.group("texto")))
    return out


def ler_bytes(caminho):
    with open(caminho, "rb") as f:
        b = f.read()
    bom = b.startswith(b"\xef\xbb\xbf")
    return b.decode("utf-8-sig" if bom else "utf-8"), bom


def escrever_bytes(caminho, texto, bom):
    with open(caminho, "wb") as f:
        f.write((b"\xef\xbb\xbf" if bom else b"") + texto.encode("utf-8"))


def pares(nome_arquivo):
    """Pareia (original, trabalho) por ordem; só valores onde o original tem ▶.
    Devolve (texto_trabalho, bom, lista de (kind,nome,ini,fim,val_trab,val_orig)) ou None se estrutura difere."""
    orig, _ = ler_bytes(os.path.join(ORIGINAL, nome_arquivo))
    trab, bom = ler_bytes(os.path.join(TRABALHO, nome_arquivo))
    vo, vt = valores(orig), valores(trab)
    if len(vo) != len(vt) or any(a[0] != b[0] or a[1] != b[1] for a, b in zip(vo, vt)):
        return trab, bom, None
    lista = []
    for a, b in zip(vo, vt):
        # Name/ID/Context/Command/Load são chaves, MAS quando o original traz ▶ o valor é texto a traduzir
        # (ex.: Name="▶Six Day Stilt" em Worlds/Quests/Naming); sem ▶ nunca entra.
        if MARCA in a[4] and MARCA not in b[4]:
            lista.append((b[0], b[1], b[2], b[3], b[4], a[4]))
    return trab, bom, lista


def numero_linha(texto, pos):
    return texto.count("\n", 0, pos) + 1


# --- máscara: o que nunca pode ser tocado dentro de um valor ---
RX_PROTEGIDO = re.compile(
    r"&#?\w+;"                              # entidades
    r"|=[^=\s][^=\n]*?="                    # =variáveis=
    r"|\{\{[^|{}]*\|"                        # {{shader|
    r"|\$[A-Za-z_]+|@[A-Za-z]+"              # $day, @they
    r"|~(?:Cmd[\w:]*|UI:\w+|Take A Step|Gamepad\w*)"
    r"|[&^][A-Za-z]"                         # códigos de cor
)


def mascarar(valor):
    guardados = []

    def troca(m):
        guardados.append(m.group(0))
        return "\x00%d\x00" % (len(guardados) - 1)
    return RX_PROTEGIDO.sub(troca, valor), guardados


def desmascarar(valor, guardados):
    return re.sub(r"\x00(\d+)\x00", lambda m: guardados[int(m.group(1))], valor)


# --- concordância ---
# forma -> (genero, plural, categoria). Categoria define a família de flexão.
FAMILIAS = {
    "art":   {("m", 0): "o", ("f", 0): "a", ("m", 1): "os", ("f", 1): "as"},
    "ind":   {("m", 0): "um", ("f", 0): "uma", ("m", 1): "uns", ("f", 1): "umas"},
    "de":    {("m", 0): "do", ("f", 0): "da", ("m", 1): "dos", ("f", 1): "das"},
    "em":    {("m", 0): "no", ("f", 0): "na", ("m", 1): "nos", ("f", 1): "nas"},
    "a":     {("m", 0): "ao", ("f", 0): "à", ("m", 1): "aos", ("f", 1): "às"},
    "por":   {("m", 0): "pelo", ("f", 0): "pela", ("m", 1): "pelos", ("f", 1): "pelas"},
    "dum":   {("m", 0): "dum", ("f", 0): "duma", ("m", 1): "duns", ("f", 1): "dumas"},
    "num":   {("m", 0): "num", ("f", 0): "numa", ("m", 1): "nuns", ("f", 1): "numas"},
    "este":  {("m", 0): "este", ("f", 0): "esta", ("m", 1): "estes", ("f", 1): "estas"},
    "esse":  {("m", 0): "esse", ("f", 0): "essa", ("m", 1): "esses", ("f", 1): "essas"},
    "aquele": {("m", 0): "aquele", ("f", 0): "aquela", ("m", 1): "aqueles", ("f", 1): "aquelas"},
    "neste": {("m", 0): "neste", ("f", 0): "nesta", ("m", 1): "nestes", ("f", 1): "nestas"},
    "nesse": {("m", 0): "nesse", ("f", 0): "nessa", ("m", 1): "nesses", ("f", 1): "nessas"},
    "deste": {("m", 0): "deste", ("f", 0): "desta", ("m", 1): "destes", ("f", 1): "destas"},
    "desse": {("m", 0): "desse", ("f", 0): "dessa", ("m", 1): "desses", ("f", 1): "dessas"},
    "daquele": {("m", 0): "daquele", ("f", 0): "daquela", ("m", 1): "daqueles", ("f", 1): "daquelas"},
    "todo":  {("m", 0): "todo", ("f", 0): "toda", ("m", 1): "todos", ("f", 1): "todas"},
    "outro": {("m", 0): "outro", ("f", 0): "outra", ("m", 1): "outros", ("f", 1): "outras"},
    "mesmo": {("m", 0): "mesmo", ("f", 0): "mesma", ("m", 1): "mesmos", ("f", 1): "mesmas"},
    "algum": {("m", 0): "algum", ("f", 0): "alguma", ("m", 1): "alguns", ("f", 1): "algumas"},
    "nenhum": {("m", 0): "nenhum", ("f", 0): "nenhuma", ("m", 1): "nenhuns", ("f", 1): "nenhumas"},
    "meu":   {("m", 0): "meu", ("f", 0): "minha", ("m", 1): "meus", ("f", 1): "minhas"},
    "seu":   {("m", 0): "seu", ("f", 0): "sua", ("m", 1): "seus", ("f", 1): "suas"},
    "nosso": {("m", 0): "nosso", ("f", 0): "nossa", ("m", 1): "nossos", ("f", 1): "nossas"},
    "muito": {("m", 0): "muito", ("f", 0): "muita", ("m", 1): "muitos", ("f", 1): "muitas"},
    "pouco": {("m", 0): "pouco", ("f", 0): "pouca", ("m", 1): "poucos", ("f", 1): "poucas"},
    "dois":  {("m", 1): "dois", ("f", 1): "duas"},
}
# Forma -> (família, genero, plural). "a" sozinho é ambíguo (artigo/preposição): tratado à parte.
DETERMINANTES = {}
for fam, tab in FAMILIAS.items():
    for (g, pl), forma in tab.items():
        DETERMINANTES.setdefault(forma, []).append((fam, g, pl))
AMBIGUOS = {"a", "as", "à"}   # "a" = artigo f. ou preposição; "as" = art. f.pl (não ambíguo) - ver abaixo
AMBIGUOS = {"a"}
# palavras que, antes/depois do nome, não exigem concordância
SEGURAS = set("""de do da dos das em no na nos nas num numa com sem para por pelo pela pelos pelas
e ou mas que se não nao como quando onde porque pois já ainda também só mais menos muito
ao aos às é são foi era eram está estão estava estavam será sendo ser ter tem têm tinha
vai vão fez faz fica ficou ficam parece parecem pode podem deve devem há ali aqui lá
então até sobre entre sob contra durante desde através ante após perante antes depois
você vocês nós eu ele ela eles elas lhe lhes me te nos seu sua seus suas meu minha nosso nossa
catador caçador espingardeiro brutamontes guerreiro senhor""".split())
COPULAS = set("é são foi eram era está estão estava estavam fica ficou parece parecem será seria".split())


def flexionar(familia, genero, plural):
    return FAMILIAS[familia].get((genero, plural))


def casar_capitalizacao(modelo, novo):
    if modelo.isupper() and len(modelo) > 1:
        return novo.upper()
    if modelo[:1].isupper():
        return novo[:1].upper() + novo[1:]
    return novo


def gravar_secao(titulo, linhas, caminho=REVISAR):
    """Grava/atualiza a seção '## titulo' de nomes/revisar.md sem perder as outras seções."""
    secoes = {}
    ordem = []
    if os.path.exists(caminho):
        atual = None
        for l in open(caminho, encoding="utf-8", newline="").read().splitlines():
            if l.startswith("## "):
                atual = l[3:].strip(); secoes[atual] = []; ordem.append(atual)
            elif atual is not None:
                secoes[atual].append(l)
    if titulo not in secoes:
        ordem.append(titulo)
    secoes[titulo] = [""] + list(linhas)
    with open(caminho, "w", encoding="utf-8", newline="") as f:
        f.write("# Revisão manual dos nomes do piloto\r\n")
        for t in ordem:
            f.write(f"\r\n## {t}\r\n")
            for l in secoes[t]:
                f.write(l + "\r\n")
