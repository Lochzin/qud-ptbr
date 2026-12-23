#!/usr/bin/env python
# -*- coding: utf-8 -*-
"""Limpeza rigorosa das fontes de dominio publico do corpus PT (0.3.9b).
Uso por corpus_gerar.py:  texto, estat = limpar(nome_arquivo, texto_bruto)
Relatorio: python -I -X utf8 ferramentas/corpus_limpar.py [--amostras 5]   (nao grava nada, so mede e mostra)
Preserva ortografia de epoca e pontuacao; remove tudo que nao e texto corrido da obra.
estat = {categoria: (linhas_ou_trechos, palavras)}, mais "antes" e "depois" (palavras).
"""
import glob, os, re, random, sys, unicodedata
from collections import OrderedDict

RAIZ = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
FONTES = os.path.join(RAIZ, "corpus-fontes")

# obras em verso: linhas curtas sao versos, nao lixo
VERSO = ("pg-camoes", "pg-gil-vicente", "ws-eu-", "ws-pessoa", "ws-cantigas")

RE_PG_INI = re.compile(r"\*\*\* ?START OF (?:THE|THIS) PROJECT GUTENBERG EBOOK.*?\*\*\*", re.I | re.S)
RE_PG_FIM = re.compile(r"\*\*\* ?END OF (?:THE|THIS) PROJECT GUTENBERG EBOOK", re.I)
RE_URL = re.compile(r"(?:https?://|www\.)\S+|\b\S+@\S+\.\S+")
RE_SO_NUM = re.compile(r"^[\s\[\(\{§#*\-\u2014\u2013.]*(?:\d+|[IVXLCDM]+)\s*[.ªº°)\]}:\-\u2014\u2013*]*\s*(?:[ªº°]\.?)?$")
RE_NOTA_LINHA = re.compile(r"^\s*(?:\u2191|\^|\(\s*\d+\s*\)\s|\[\s*\d+\s*\]\s|\d+\s*[.)]\s|\*+\s*\d+\s|[\u00b9\u00b2\u00b3\u2070-\u2079]+\s)")
RE_MARCA_INLINE = re.compile(r"\[\s*\d+\s*\]|\{\s*\d+\s*\}|\(\s*\d+\s*\)|[\u00b9\u00b2\u00b3\u2070-\u2079]+|\^\d+|\[\s*\*+\s*\]")
RE_COLCH_EDIT = re.compile(r"\[(?:Nota|Nota do [^\]]*|Illustration|Ilustra\u00e7\u00e3o|P\u00e1gina|Fl\.|Pag\.|Pagina|sic|\.\.\.)[^\]]*\]", re.I)
RE_CITACAO = re.compile(r"\(\s*(?:[A-Z\u00c1\u00c9\u00cd\u00d3\u00da][\w\u00e7\u00e3\u00e9\u00ed\u00f3\u00fa]{0,6}\.?\s*\d+\s*[,.:]?\s*\d*[\d,\s\-\u2013.]*|[Ii]bid\.?[^)]*|[Cc]f\.[^)]*)\)")
RE_ESTRANHO = re.compile(r"[\x00-\x08\x0b-\x1f\x7f-\x9f\u2190-\u21ff\u2200-\u22ff\u2300-\u23ff\u25a0-\u27bf\u2b00-\u2bff\u2042\ufffd\u00a4\u00a7\u00b6\u2020\u2021\u2022\u00a9\u00ae\u2122]")

LATIM = frozenset("""et est non quia cum qui quae quod ad ut sed nec enim autem super ab ex sunt vobis tibi mihi eum eos eam dixit dicit domine dominus ero quam nisi quoniam omnes omnis erit eius ipse ipsum illa illi illum haec hoc huic hunc nostri nostrum vestri tui tuae tuum sui suos suis suo suae propter igitur ubi quid quis quem quibus quo atque aut vel sicut supra ne mea meus meum mei meo istis erat fuit eris estis sumus filii patris sanctus sancti domini dei christus jesus iesus ecce caelorum caeli terrae dilexit dilexisset exivit vadit dicimus facere fecit facit fecerunt habet habes habere veritatem veritas veritatis mendax misit servos suos vocare invitatos nuptias nuptiis habitas liber libro libri incipit explicit dies diei eructat verbum multi vero electi vocati pauci nox noctis scientiam sapientia ipsa ipsi ipsis illis illos illas illud quidem quasi tamen tantum semper numquam nunquam omnia omnibus omnium nostra nostro nobis vestra vestro vestris ecclesia mortuis mortuorum vivorum viventium regnum regni gloria gloriae gratia gratiae fides fidei sunt dominum domino dedit dabit dabo mihi tibi""".split())

PT_FORTES = frozenset("o a os as de do da dos das em no na nos nas um uma uns umas para por com sem que se como mas ou não nao mais muito muy seu sua ele ela eles elas isto isso foi era são é há tem têm ao aos".split())


def pal(s):
    return len(s.split())


class Rel(object):
    """Acumula (ocorrencias, palavras) removidas por categoria."""
    def __init__(self):
        self.d = OrderedDict()

    def add(self, cat, texto, n=1):
        o, p = self.d.get(cat, (0, 0))
        self.d[cat] = (o + n, p + pal(texto))


def latim_score(seg):
    toks = [t.strip(".,;:!?\"'()«»") .lower() for t in seg.split()]
    toks = [t for t in toks if t]
    if len(toks) < 2:
        return 0.0, 0
    l = sum(1 for t in toks if t in LATIM)
    p = sum(1 for t in toks if t in PT_FORTES)
    return (l / float(len(toks))) - 0.5 * (p / float(len(toks))), l


def fatia_pg(t):
    m = RE_PG_INI.search(t)
    if m:
        t = t[m.end():]
    m = RE_PG_FIM.search(t)
    if m:
        t = t[:m.start()]
    return t


def corta_ate(linhas, regex, rel, cat, a_partir=True):
    """Descarta tudo antes da primeira linha que casa regex (corpo da obra), registrando."""
    for i, l in enumerate(linhas):
        if re.search(regex, l):
            if i:
                rel.add(cat, " ".join(linhas[:i]), 1)
            return linhas[i:] if a_partir else linhas[i + 1:]
    return linhas


def corta_de(linhas, regex, rel, cat):
    """Descarta da primeira linha que casa regex ate o fim."""
    for i, l in enumerate(linhas):
        if re.search(regex, l):
            rel.add(cat, " ".join(linhas[i:]), 1)
            return linhas[:i]
    return linhas


def so_caixa_alta(l):
    letras = [c for c in l if c.isalpha()]
    return len(letras) >= 3 and sum(1 for c in letras if c.isupper()) / float(len(letras)) >= 0.7


def _fecha(l):
    l = l.rstrip()
    return l if l.endswith((".", "!", "?", "\u2026")) else l.rstrip(",;:-") + "."


def limpa_cantigas(linhas, rel):
    """Cantigas de Santa Maria (arquivo do corpus_baixar: blocos '\u00a7\u00a7 N', rubrica 'R| ...', estrofes separadas por linha vazia).
    Refrao: a 1a estrofe fica UMA vez; nas demais saem as linhas '...' (refrao abreviado) e as que repetem uma linha do refrao.
    Saem tambem o numero da cantiga e marcas do bot. Cada estrofe e rubrica terminam em ponto (cria aberturas/frases)."""
    blocos, atual = [], None
    for l in linhas:
        if l.startswith("\u00a7\u00a7"):
            rel.add("numero de cantiga", l)
            atual = []; blocos.append(atual); continue
        if atual is None:
            rel.add("cabecalho/marcas do bot", l); continue
        atual.append(l)
    saida = []
    for b in blocos:
        rub = [l[3:].strip() for l in b if l.startswith("R| ")]
        corpo = [l for l in b if not l.startswith("R| ")]
        estrofes, cur = [], []
        for l in corpo:
            if l.strip():
                cur.append(l.strip())
            elif cur:
                estrofes.append(cur); cur = []
        if cur:
            estrofes.append(cur)
        for r in rub:
            saida.append(_fecha(r))
        if not estrofes:
            continue
        refrao = estrofes[0]
        refs = set(x.lower().rstrip(".,;:! ") for x in refrao)
        saida.append(_fecha(" ".join(refrao)))
        for e in estrofes[1:]:
            keep = []
            for x in e:
                xl = x.lower().rstrip(".,;:! ")
                if x.rstrip().endswith("...") or x.rstrip().endswith("\u2026") or xl in refs:
                    rel.add("refrao repetido", x); continue
                keep.append(x)
            if keep:
                saida.append(_fecha(" ".join(keep)))
    return saida


def perfil_obra(nome, linhas, rel):
    """Corte de inicio/fim e titulos proprios de cada obra."""
    n = nome
    if n.startswith("pg-fernao-lopes"):
        linhas = corta_ate(linhas, r"^\*?CAPITULO I\*?\s*$", rel, "prefacio/capa")
        linhas = corta_de(linhas, r"^Fim da Chronica|^Capitulo I--", rel, "indice de capitulos (fim)")
        out, pular, em_sub = [], False, False
        for l in linhas:
            if em_sub:
                rel.add("sumario de capitulo", l)
                if l.rstrip().endswith(("_", "_.", "_;", "_:")):
                    em_sub = False
                continue
            if re.match(r"^\*?CAPITULO\s+[IVXLCDM]+\*?\s*$", l):
                rel.add("titulo de capitulo", l); pular = True; continue
            if pular and l.strip():
                pular = False
                if l.startswith("_"):
                    rel.add("sumario de capitulo", l)
                    em_sub = not l.rstrip().endswith(("_", "_.", "_;", "_:"))
                    continue
            out.append(l)
        linhas = out
    elif n.startswith("pg-bernardim"):
        linhas = corta_ate(linhas, r"^CAPITULO I\s*$", rel, "prefacio/capa/advertencia")
        linhas = corta_de(linhas, r"^CAPITULO I--", rel, "indice de capitulos (fim) e anuncios do editor")
        out, pular = [], 0
        for l in linhas:
            if re.match(r"^CAPITULO\s+[IVXLCDM]+\s*$", l):
                rel.add("titulo de capitulo", l); pular = 1; continue
            if pular and l.strip():
                pular = 0
                if pal(l) <= 14 and not l.rstrip().endswith((".", "!", "?", ",", ";")):
                    rel.add("sumario de capitulo", l); continue
            out.append(l)
        linhas = out
    elif n.startswith("pg-camoes"):
        linhas = corta_ate(linhas, r"^Canto Primeiro\s*$", rel, "capa")
        linhas = [l for l in linhas if not re.match(r"^Canto\s+\w+\s*$", l) or rel.add("titulo de canto", l) or False]
    elif n.startswith("pg-gil-vicente-maria-parda"):
        k = [i for i, l in enumerate(linhas) if re.match(r"^\*PRANTO DE MARIA PARDA\*\s*$", l)]
        if k:
            rel.add("capa/edicao/advertencia", " ".join(linhas[:k[-1] + 2]))
            linhas = linhas[k[-1] + 2:]
    elif n.startswith("pg-gil-vicente-vaqueiro"):
        k = [i for i, l in enumerate(linhas) if re.match(r"^\s*_Vaqueiro:?_\s*$", l)]
        if k:
            rel.add("capa/personagens/prologo", " ".join(linhas[:k[0]]))
            linhas = linhas[k[0]:]
        linhas = corta_de(linhas, r"^\+Nota\+\s*$", rel, "nota do editor/errata")
        linhas = [l for l in linhas if not re.match(r"^\s*(?:Ouve-se|\u00abEntram|\u00abEntra)", l) or rel.add("indicacao cenica/personagem", l) or False]
    elif n.startswith("ws-livro-de-esopo"):
        linhas = corta_de(linhas, r"^\u2042\s*$|^EXPLICIT LIBER", rel, "comentario moderno/anotacoes")
        out = []
        for l in linhas:
            if re.match(r"^[IVXLCDM]+\.\s*\[.*\]\s*$", l):
                rel.add("titulo de fabula", l); continue
            out.append(l)
        linhas = out
    elif n.startswith("ws-sertoes"):
        k = [i for i, l in enumerate(linhas) if l.strip() == "I"]
        if k and k[0] > 0:
            rel.add("titulo/indice do livro", " ".join(linhas[:k[0]]))
            linhas = linhas[k[0]:]
        out = []
        for l in linhas:
            if re.match(r"^(?:A TERRA|O HOMEM|A LUTA)\s*$", l):
                rel.add("titulo de parte", l); continue
            out.append(l)
        linhas = out
    elif n.startswith("ws-cantigas"):
        linhas = limpa_cantigas(linhas, rel)
    elif n.startswith("ws-vieira"):
        linhas = [l for l in linhas if l.strip().rstrip(".") not in ("Roma", "Lisboa", "Maranh\u00e3o", "Bahia") or rel.add("rodape/colofao/subtitulo", l) or False]
    return linhas


def linhas_basicas(linhas, nome, rel):
    verso = nome.startswith(VERSO)
    out = []
    ant_term = True
    for l in linhas:
        s = l.strip()
        if not s:
            continue
        # notas
        if s in ("Notas", "Nota", "Notas:", "Referências", "Referencias", "Ver também", "Índice", "Indice", "Sumário", "Sumario", "Conteúdo", "Bibliografia", "Notas de rodapé"):
            rel.add("notas/indices (cabecalho)", s); continue
        if s.startswith("Redireciona para") or s.startswith("Redirecionamento"):
            rel.add("redireciona", s); continue
        if RE_NOTA_LINHA.match(s) and not re.match(r"^\d+\s+[A-Za-z\u00c0-\u00ff]{3,}.*[a-z]", s) or s.startswith("\u2191"):
            rel.add("nota de rodape", s); continue
        if re.match(r"^\d+\s+\u00a7|^\u00a7\s*[IVXLCDM0-9]+\.?\s*$|^\u00a7\s*[IVXLCDM0-9]+\s", s) and pal(s) <= 6:
            rel.add("sumario/§", s); continue
        if re.search(r"deve ler-se .*detalhes\s*$", s):
            rel.add("aparato editorial", s); continue
        if RE_SO_NUM.match(s):
            rel.add("numeracao isolada", s); continue
        if RE_URL.search(s):
            s2 = RE_URL.sub(" ", s)
            if pal(s2) < 6:
                rel.add("url/licenca", s); continue
            rel.add("url/licenca", s, 0); s = s2
        if re.match(r"^\s*[\*\u2042\u2022\u00b7_\-\u2014=~#\s]+$", s):
            rel.add("separador", s); continue
        if re.match(r"^(?:LIVRO|PARTE|CAP[I\u00cd]TULO|CAP\.|PR[O\u00d3]LOGO|ARGUMENTO|PREF[A\u00c1]CIO|PROEMIO|PROÉMIO|INTRODU\w+|ADVERT\w+|NOTA|ÍNDICE|INDICE|EP[I\u00cd]LOGO|FIM|FINIS|ACTO|ATO|CENA)\b[\s.:IVXLCDM0-9\u00ba\u00aa]*$", s, re.I):
            rel.add("titulo/cabecalho de secao", s); continue
        if not verso and pal(s) <= 20:
            sc, lt = latim_score(s)
            if (lt >= 3 and sc >= 0.25) or (lt >= 2 and sc >= 0.5):
                rel.add("latim solto", s); continue
        if re.match(r"^(?:Pregado |Pregou-se |Ano de \d{4}|Concorrendo no mesmo dia|End of (?:the )?Project Gutenberg|Final de |-+\s*oOo)", s, re.I):
            rel.add("rodape/colofao/subtitulo", s); continue
        if re.match(r"^cap[i\u00ed]tulo\s+[IVXLCDM]+\s*(?:--|[-\u2014.:])", s, re.I):
            rel.add("indice de capitulos", s); continue
        if so_caixa_alta(s) and pal(s) <= 14 and not verso:
            rel.add("linha em caixa alta (titulo)", s); continue
        if so_caixa_alta(s) and verso and pal(s) <= 8:
            rel.add("caixa alta (personagem/titulo)", s); continue
        # italico inteiro (indicacoes cenicas, nomes de personagem) em Gil Vicente
        if nome.startswith("pg-gil-vicente") and re.match(r"^_.*_[.:]?\s*$", s):
            rel.add("indicacao cenica/personagem", s); continue
        if nome.startswith("pg-gil-vicente") and re.match(r"^\(.*\)\s*$", s):
            rel.add("indicacao cenica/personagem", s); continue
        if not verso and ant_term and (pal(s) == 1 or (pal(s) == 2 and not s.endswith((".", "!", "?", "\u2026")))):
            rel.add("linha curta isolada (<=2 palavras)", s); continue
        out.append(s)
        ant_term = s.endswith((".", "!", "?", "\u2026", ":", "\u00bb", '"')) or s.endswith(("\u201d",))
    return out


MIUDAS = frozenset("a o as os de da do das dos e em no na nos nas um uma ao aos à às por para com sem sob que ou ó oh ante após até entre desde".split())

def eh_titulo_caixa_titulo(l):
    """Title Case: toda palavra com mais de 3 letras comeca com maiuscula (versos quase nunca)."""
    ps = [w.strip(".,;:!?\"'()\u00ab\u00bb\u2014-") for w in l.split()]
    ps = [w for w in ps if w and w.lower() not in MIUDAS]
    return bool(ps) and all(w[0].isupper() for w in ps if w[0].isalpha())

def titulos_de_poema(linhas, rel):
    """Obras em verso da Wikisource: titulo do poema = linha curta sem pontuacao final, depois de linha que fecha com ponto/!/?"""
    out = []
    for i, l in enumerate(linhas):
        prev = out[-1] if out else ""
        nxt = linhas[i + 1] if i + 1 < len(linhas) else ""
        if (pal(l) <= 7 and eh_titulo_caixa_titulo(l) and not l.rstrip().endswith((",", ";", ":", ".", "!", "?", "\u2026", "\u00bb", '"', "-")) and
                (not prev or prev.rstrip().endswith((".", "!", "?", "\u2026", "\u00bb", '"'))) and nxt and (nxt[0].isupper() or nxt[0] in "\u2014\u00ab\"-")):
            rel.add("titulo de poema", l); continue
        out.append(l)
    return out


def limpa_inline(texto, rel):
    n0 = pal(texto)
    t = RE_COLCH_EDIT.sub(" ", texto)
    n_col = len(re.findall(r"(?:^|\s):+(?=[\w\u00c0-\u00ff\u00ab\"'])|(?:^|\s)[:;]+(?=\s|$)", t))
    if n_col:
        rel.add("marcas ':' ';' soltas/indentacao wikitexto", "", n_col)
    t = re.sub(r"(^|\s):+(?=[\w\u00c0-\u00ff\u00ab\"'])", r"\1", t)           # ':' / '::::' de indentacao colado na palavra
    t = re.sub(r"(^|\s)[:;]+(?=\s|$)", " ", t)                                          # ' :' ou ' ;' soltos (marcas de hemistiquio)
    if "|" in t:
        rel.add("barra de hemistiquio (|)", "", t.count("|"))
        t = re.sub(r"\s*\|\s*", " ", t)
    t = re.sub(r"\(\s*\)", " ", t)
    t2 = RE_CITACAO.sub(" ", t)
    if t2 != t:
        rel.add("referencia/citacao biblica entre parenteses", "", len(RE_CITACAO.findall(t)))
    t = t2
    m = RE_MARCA_INLINE.findall(t)
    if m:
        rel.add("marcador de nota inline", "", len(m))
    t = RE_MARCA_INLINE.sub(" ", t)
    t = re.sub(r"\(\s*\)", " ", t)
    t = re.sub(r"<([A-Za-z\u00c0-\u00ff]{1,3})>", r"\1", t)                  # lhe<s> -> lhes
    t = re.sub(r"\[([^\]\n]{1,30})\]", r"\1", t)                  # [os] -> os (supressao do editor)
    t = re.sub(r"(\w)/\s*(\w)", r"\1\2", t)                          # quebra de linha do manuscrito
    t = re.sub(r"\s/\s?", " ", t)
    t = t.replace("_", "").replace("*", "").replace("+", " ").replace("\u00a0", " ")
    t = t.replace("\u2019", "'").replace("\u2018", "'")
    ch = RE_ESTRANHO.findall(t)
    if ch:
        rel.add("simbolos estranhos", "", len(ch))
    t = RE_ESTRANHO.sub(" ", t)
    return t


def tira_latim(texto, rel):
    """Remove segmentos em latim (e outras linguas) por pontuacao forte."""
    segs = re.split(r"(?<=[.!?:;])\s+", texto)
    out = []
    for s in segs:
        sc, l = latim_score(s)
        if (l >= 3 and sc >= 0.25) or (l >= 2 and sc >= 0.5) or (l >= 1 and pal(s) <= 4 and sc >= 0.5):
            rel.add("latim solto", s); continue
        out.append(s)
    return " ".join(out)


_VOCAB = {}
RE_PAL = re.compile(r"[A-Za-z\u00c0-\u00ff]{2,}")
RE_TERM_LAT = re.compile(r"(?:um|us|ibus|orum|arum|tur|ntur|bat|isse|erunt|ebat|avit|uit|ere|ntes|nem|tem|tis)$")


def vocab_sem(nome):
    """Palavras portuguesas conhecidas = todas as OUTRAS fontes (cru, minusculas). Serve para achar o que NAO e portugues (latim) numa obra."""
    if nome not in _VOCAB:
        v = set()
        for f in glob.glob(os.path.join(FONTES, "*.txt")):
            if os.path.basename(f) != nome:
                v.update(re.findall(r"[a-z\u00e7\u00e3\u00f5\u00e1\u00e9\u00ed\u00f3\u00fa\u00e2\u00ea\u00f4\u00e0\u00fc\u00f1]+", open(f, encoding="utf-8-sig").read().lower()))
        _VOCAB[nome] = v
    return _VOCAB[nome]


def eh_latim_vocab(seg, voc):
    tk = [w.lower() for w in RE_PAL.findall(seg)]
    if len(tk) < 2:
        return False
    desc = sum(1 for w in tk if w not in voc)
    lat = sum(1 for w in tk if w in LATIM or (len(w) > 4 and RE_TERM_LAT.search(w) and w not in voc))
    r = desc / float(len(tk))
    return (len(tk) >= 4 and r >= 0.6) or (len(tk) >= 3 and r >= 0.45 and lat >= 1) or (r >= 0.99 and lat >= 1)


def tira_latim_vocab(texto, nome, rel):
    """Vieira: frases e trechos (por . ! ? : ; e virgula) cujo vocabulario nao e portugues: citacoes em latim, titulos do tipo 'Ut videret discumbentes'."""
    voc = vocab_sem(nome)
    out = []
    for seg in re.split(r"(?<=[.!?:;])\s+", texto):
        if eh_latim_vocab(seg, voc):
            rel.add("latim (vocabulario nao portugues)", seg); continue
        partes = re.split(r"(?<=,)\s+", seg)
        if len(partes) > 1:
            novas = []
            for pt in partes:
                if eh_latim_vocab(pt, voc) and not any(w.lower() in voc for w in RE_PAL.findall(pt)[:1] if len(w) > 4):
                    rel.add("latim (vocabulario nao portugues)", pt); continue
                novas.append(pt)
            seg = " ".join(novas)
        if seg.strip():
            out.append(seg)
    return " ".join(out)


def tira_isolados(texto, rel):
    """Numeros arabicos/romanos soltos que sobram no meio do texto; tokens de 1 letra maiuscula-romana sozinhos."""
    toks = texto.split(" ")
    out = []
    for w in toks:
        s = w.strip(".,;:!?()\"'\u00ab\u00bb")
        if not s:
            out.append(w); continue
        if re.fullmatch(r"\d{1,3}(?:[.,]\d+)?(?:[\u00aa\u00ba\u00b0])?", s) and not re.search(r"[A-Za-z\u00c0-\u00ff]", w):
            rel.add("numero solto", w); continue
        if re.fullmatch(r"[IVXLCDM]{2,8}", s) and w == s:
            rel.add("romano solto", w); continue
        out.append(w)
    return " ".join(out)


def limpar(nome, bruto):
    rel = Rel()
    antes = pal(bruto)
    t = bruto.replace("\ufeff", "")
    if nome.startswith("pg-"):
        n = pal(t)
        t = fatia_pg(t)
        rel.add("cabecalho/rodape/licenca Gutenberg", "", 1)
        rel.d["cabecalho/rodape/licenca Gutenberg"] = (1, n - pal(t))
    linhas = [l.strip() for l in t.split("\n")]
    linhas = perfil_obra(nome, linhas, rel)
    linhas = linhas_basicas(linhas, nome, rel)
    if nome.startswith("ws-eu-") or nome.startswith("ws-pessoa"):
        linhas = titulos_de_poema(linhas, rel)
    t = " ".join(linhas)
    t = limpa_inline(t, rel)
    t = tira_latim(t, rel)
    if nome.startswith("ws-vieira"):
        t = tira_latim_vocab(t, nome, rel)
    t = tira_isolados(t, rel)
    t = re.sub(r"\(\s*\)", " ", t)
    t = re.sub(r"\s+(?:Roma|Lisboa)\.$", ".", t) if nome.startswith("ws-vieira") else t
    t = unicodedata.normalize("NFC", re.sub(r"\s+", " ", t)).strip()
    if t and t[-1] not in ".!?":
        t += "."
    return t, rel.d, antes


def main():
    random.seed(5)
    nam = int(sys.argv[sys.argv.index("--amostras") + 1]) if "--amostras" in sys.argv else 5
    tot_a = tot_d = 0
    for f in sorted(glob.glob(os.path.join(FONTES, "*.txt"))):
        nome = os.path.basename(f)
        bruto = open(f, encoding="utf-8-sig").read()
        t, rel, antes = limpar(nome, bruto)
        depois = pal(t)
        tot_a += antes; tot_d += depois
        print("\n##### %s  antes=%d depois=%d (%.0f%%)" % (nome, antes, depois, 100.0 * depois / max(1, antes)))
        for k, (o, p) in rel.items():
            print("   - %-48s %6d ocorr. %7d palavras" % (k, o, p))
        toks = t.split(" ")
        for _ in range(nam):
            i = random.randrange(0, max(1, len(toks) - 40))
            print("   >> " + " ".join(toks[i:i + 28]))
    print("\nTOTAL antes=%d depois=%d" % (tot_a, tot_d))


if __name__ == "__main__":
    main()
