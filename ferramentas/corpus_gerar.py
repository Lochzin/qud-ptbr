#!/usr/bin/env python
# -*- coding: utf-8 -*-
"""Constroi o LibraryCorpus em portugues (cadeia de Markov de ordem 2), no formato do jogo.

Formato (ver propostas/librarycorpus-plano.md): {"order":2,"OpeningWords":[...],"keys":[...],"values":[...]},
valores separados por \\x01. Algoritmo = MarkovChain.BuildChain/AppendCorpus do jogo (IL): divide por ESPACO,
chave = tok[i] + " " + tok[i+1], sucessor = tok[i+2]; abertura = chave cujo token anterior termina em ".".

Uso (rodar com `python -I -X utf8`):
  python -I -X utf8 ferramentas/corpus_gerar.py --fontes corpus-pt/fontes --saida extras/LibraryCorpus.pt-BR.json
Opcoes:
  --sem-jogo           ignora o texto do jogo (so fontes PD)
  --peso-jogo N        repete o texto do jogo N vezes (padrao 1)
  --cmp                tambem grava a copia LibraryCorpus.pt-BR-cmp.json ao lado
  --amostras N         imprime N frases/paragrafos/titulos gerados com o algoritmo do jogo (revisao humana)
  --so-metricas        nao grava; so conta palavras, lore e cobertura
  --max PREFIXO=N      limita fontes cujo nome comeca por PREFIXO a ~N palavras (blocos espalhados)

Fontes PD: arquivos .txt em --fontes. Perfil de limpeza pelo prefixo do nome:
  pg-*   Projeto Gutenberg (corta cabecalho/rodape "*** START/END OF ...")
  ws-*   Wikisource (texto simples ja extraido)
  qualquer outro: texto puro
A ortografia de epoca e MANTIDA (decisao do usuario): este script nao moderniza nada.
Nenhuma rede e usada: o script so le arquivos locais.
"""
import argparse, glob, html, json, os, random, re, sys, unicodedata
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))   # -I nao poe a pasta do script no sys.path
import corpus_limpar

RAIZ = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
TRAB = os.path.join(RAIZ, "trabalho")
SPICE = os.path.join(RAIZ, "trabalho-spice")

# termos de lore (para a metrica; ampliar com o glossario)
LORE = """Qud Joppa Sal Spindle Barathrum Barathrumitas Mecanimista Mecanimistas corvo-luminoso glowcrow vinha-d'água
Freehold sultão sultões Ptoh Resheph Argent Hindriarca Baetilo Baetilos Putus Kasafescência Moghra'yi Gyre Templários Guardião
Girsh Eskhind Chavvah Shekhinah Consórcio Tau Ezra Mehmet Yurl Dagon Bel Carthax Nisroch""".split()

MISTURA_ANTIGA = [("ws-livro-de-esopo", 0.25), ("ws-cantigas", 0.10), ("jogo", 0.15), ("pg-fernao", 0.12), ("pg-bernardim", 0.08),
                  ("pg-gil-vicente", 0.02), ("ws-vieira", 0.08), ("pg-camoes", 0.10), ("ws-sertoes", 0.05), ("ws-eu", 0.03), ("ws-pessoa", 0.02)]

def nfc(s):
    return unicodedata.normalize("NFC", s)

def limpa_basico(t):
    t = html.unescape(t)
    t = t.replace("\r", " ").replace("\n", " ").replace("\t", " ")
    t = t.replace("\u00a0", " ").replace("\u200b", "").replace("\u2060", "")
    t = re.sub(r"[\u201c\u201d\u00ab\u00bb\u201e]", '"', t)
    t = re.sub(r"[\u2018\u2019\u2032]", "'", t)
    t = t.replace("\u2026", "...").replace("\u2013", "-").replace("\u2014", " - ")
    t = re.sub(r"\s+", " ", t).strip()
    return nfc(t)

# ----------------------------------------------------------------- texto do jogo
RE_FICHA = re.compile(r"=[^\s=]*?[=:]")           # igual ao gerador do jogo (remove =fichas=)
RE_TAG = re.compile(r"<[^\s>]*?>")
RE_COR = re.compile(r"\{\{[^|{}]*\|([^{}]*)\}\}")  # {{W|texto}} -> texto
RE_DOIS = re.compile(r"\[\[.*?\]\]", re.S)         # [[ ... ]] = ignorar (marcador do gerador do jogo)

RE_NEUTRO = re.compile(r"\b(elu|elus|delu|delus|ile|iles|dile|diles|ilu|ilus|dilu|dilus|mesme|mesmes)\b", re.I)

def limpa_jogo_linha(s):
    s = html.unescape(s)
    s = RE_DOIS.sub(" ", s)
    for _ in range(3):
        s = RE_COR.sub(r"\1", s)
    s = RE_FICHA.sub(" ", s)
    s = RE_TAG.sub(" ", s)
    s = s.replace("\u25b6", " ")
    return limpa_basico(s)

def frases_jogo(textos, min_palavras=6):
    """Mantem so prosa legivel: >= min_palavras, sem marcas restantes."""
    saida = []
    for bruto in textos:
        for linha in re.split(r"[\r\n]+", bruto):
            l = limpa_jogo_linha(linha)
            if RE_NEUTRO.search(l):
                continue                                      # sem pronome neutro nos livros (decisao do autor)
            if len(l.split()) < min_palavras:
                continue
            if re.search(r"[={}~|<>\\\[\]_@#]|\bCmd[A-Z]|\bUI:", l):
                continue
            if not re.search(r"[a-zA-Z\u00c0-\u00ff]{3}", l):
                continue
            letras = [c for c in l if c.isalpha()]
            if letras and sum(c.isupper() for c in letras) / len(letras) > 0.4:
                continue                                  # falas em CAIXA ALTA
            l = l.replace("*", "")
            l = re.sub(r"\.{2,}$", "...", l)
            saida.append(l)
    return saida

def textos_xml(caminho, tag_texto):
    t = open(caminho, encoding="utf-8").read()
    return re.findall(r"<%s\b[^>]*>(.*?)</%s>" % (tag_texto, tag_texto), t, re.S)

def carrega_jogo(incluir_spice=True):
    brutos, origem = [], {}
    def add(nome, lista):
        origem[nome] = origem.get(nome, 0) + len(lista)
        brutos.extend(lista)
    for f in sorted(glob.glob(os.path.join(TRAB, "Books.p*.xml"))):
        add("livros", textos_xml(f, "page"))
    for f in sorted(glob.glob(os.path.join(TRAB, "Strings.Conversations.p*.xml"))):
        add("conversas", textos_xml(f, "string"))
    f = os.path.join(TRAB, "Manual.xml")
    if os.path.exists(f):
        add("manual", textos_xml(f, "topic"))
    f = os.path.join(TRAB, "Quests.xml")
    if os.path.exists(f):
        t = open(f, encoding="utf-8").read()
        add("missoes", [html.unescape(v) for v in re.findall(r'(?:Accomplishment|Hagiograph|Gospel|Description)="([^"]*)"', t)])
    for f in sorted(glob.glob(os.path.join(TRAB, "Skills.xml"))):
        t = open(f, encoding="utf-8").read()
        add("habilidades", [html.unescape(v) for v in re.findall(r'(?:Description|Short)="([^"]{40,})"', t)])
    if incluir_spice:
        # gospels/historias: so strings longas e sem fichas restantes (a limpeza descarta o resto)
        for f in sorted(glob.glob(os.path.join(SPICE, "*.json"))):
            try:
                d = json.load(open(f, encoding="utf-8"))
            except Exception:
                continue
            achados = []
            def anda(x):
                if isinstance(x, str):
                    if len(x.split()) >= 8:
                        achados.append(x)
                elif isinstance(x, list):
                    for y in x: anda(y)
                elif isinstance(x, dict):
                    for k, y in x.items():
                        if not str(k).startswith("_"): anda(y)
            anda(d)
            add("spice", achados)
    return frases_jogo(brutos), origem

# ----------------------------------------------------------------- fontes PD
RE_PG_INI = re.compile(r"\*\*\* ?START OF (?:THE|THIS) PROJECT GUTENBERG EBOOK.*?\*\*\*", re.I | re.S)
RE_PG_FIM = re.compile(r"\*\*\* ?END OF (?:THE|THIS) PROJECT GUTENBERG EBOOK", re.I)

RE_ROMANO = re.compile(r"^[IVXLCDM]{1,8}\.?$")
RE_NOTA_NUM = re.compile(r"^\(\s*\d+\s*\)\s")
RE_INDICE = re.compile(r"^[IVXLCDM]{1,8}\.\s+[\u2014-]\s")           # linha de indice: "I. - Preliminares..."

def limpa_wikisource(t):
    """Tira comentario moderno da Wikisource: secoes 'Notas', linhas '↑', redirecionamentos, indices, numeracao, quebras '/'."""
    saida = []
    for l in t.split("\n"):
        s = l.strip()
        if not s:
            continue
        if s in ("Notas", "Nota", "Referências", "Ver também") or s.startswith("\u2191") or s.startswith("Redireciona para"):
            continue
        if RE_ROMANO.match(s) or RE_NOTA_NUM.match(s) or RE_INDICE.match(s):
            continue
        if re.search(r"deve ler-se .*detalhes\s*$", s):
            continue
        saida.append(s)
    t = " ".join(saida)
    t = re.sub(r"(\w)/\s*(\w)", r"\1\2", t)          # "despre/çam" -> "despreçam" (quebra de linha no manuscrito)
    t = re.sub(r"\s/\s?|/\s", " ", t)                   # "e/ fruytos" -> "e fruytos"
    t = re.sub(r"\[([^\]\n]{1,30})\]", r"\1", t)        # [os] -> os (palavra suprida pelo editor)
    return t

def amostra_blocos(t, limite, bloco=1500):
    """Reduz t a ~limite palavras com blocos espalhados (determinístico), para não perder o meio e o fim da obra."""
    pal = t.split(" ")
    if len(pal) <= limite:
        return t
    n = max(1, limite // bloco)
    passo = len(pal) / n
    partes = []
    for i in range(n):
        ini = int(i * passo)
        partes.append(" ".join(pal[ini:ini + bloco]).rstrip(".,;:") + ".")
    return " ".join(partes)

RE_CAP = re.compile(r"\*?\s*CAP[I\u00cd]TULO\s+[IVXLCDM0-9]+\.?\s*\*?", re.I)
RE_FAB = re.compile(r"\bFab\.\s+[ivxlcdm]+\.?", re.I)

def limpa_marcas(t):
    """Marcas de edicao que sobram: _italico_, *negrito*, 'CAPITULO XXXI', 'Fab. xxxiv.', numeros de verso/pagina, romanos soltos."""
    t = RE_CAP.sub(" ", t)
    t = RE_FAB.sub(" ", t)
    t = t.replace("_", "").replace("*", "").replace("+", " ")
    toks = []
    for w in t.split(" "):
        s = w.strip(".,;:!?()\"'")
        if not s:
            toks.append(w); continue
        if re.fullmatch(r"\d+(?:\.[\u00aa\u00ba])?", s):          # 63, 59.a
            continue
        if re.fullmatch(r"[IVXLCDM]{2,8}", s) or s in ("I", "V", "X"):   # romanos
            continue
        toks.append(w)
    return re.sub(r"\s+", " ", " ".join(toks)).strip()

def ajusta(texto, alvo):
    """Leva texto a ~alvo palavras: repete inteiro k vezes + amostra de blocos do resto (ou reduz por blocos)."""
    n = len(texto.split(" "))
    if alvo <= n:
        return amostra_blocos(texto, alvo)
    k, resto = divmod(alvo, n)
    extra = amostra_blocos(texto, resto) if resto >= 500 else ""
    return " ".join([texto] * k + ([extra] if extra else []))

def aplica_fracoes(partes, fracoes, total_alvo=0):
    """fracoes: prefixo -> fracao do total final. As demais partes ficam como estao."""
    alvo = {n: [] for n in partes_nomes(partes, fracoes)}
    fixas = [(n, p) for n, p in partes if not casa(n, fracoes)]
    mov = [(n, p) for n, p in partes if casa(n, fracoes)]
    o = sum(len(p.split(" ")) for _, p in fixas)
    s = sum(fracoes[c] for c in {casa(n, fracoes) for n, _ in mov})
    total = total_alvo or (o / (1.0 - s) if s < 0.999 else sum(len(p.split(' ')) for _, p in partes))
    saida = list(fixas)
    presentes = {casa(n, fracoes) for n, _ in mov}
    for k in fracoes:
        if k not in presentes:
            print("AVISO: fonte '%s' ausente em corpus-fontes/ (ignorada; as demais fracoes sao reescaladas)" % k)
    if total_alvo and not fixas:
        soma = sum(fracoes[c] for c in presentes) or 1.0
        fracoes = {c: fracoes[c] / soma for c in presentes}
    for c in presentes:
        grupo = [p for n, p in mov if casa(n, fracoes) == c]
        base = " ".join(grupo)
        saida.append((c, ajusta(base, int(total * fracoes[c]))))
    return saida

def casa(nome, fracoes):
    for k in fracoes:
        if nome == k or nome.startswith(k):
            return k
    return None

def partes_nomes(partes, fracoes):
    return [n for n, _ in partes]

def carrega_pd(pasta, maximos=None):
    maximos = maximos or {}
    textos, info = [], []
    for f in sorted(glob.glob(os.path.join(pasta, "*.txt"))):
        nome = os.path.basename(f)
        t = open(f, encoding="utf-8-sig").read()
        t, _rel, _antes = corpus_limpar.limpar(nome, t)          # limpeza rigorosa por obra (relatorio: ferramentas/corpus_limpar.py)
        t = limpa_basico(t)
        t = limpa_marcas(t)
        if t and t[-1] not in ".!?":
            t += "."
        for pref, lim in maximos.items():
            if nome.startswith(pref):
                t = amostra_blocos(t, lim)
        textos.append(t)
        info.append((nome, len(t.split())))
    return textos, info

# ----------------------------------------------------------------- cadeia (= BuildChain do jogo)
def constroi(texto, ordem=2):
    toks = texto.split(" ")
    cadeia, abertura = {}, []
    ant_ponto = True
    for i in range(len(toks) - ordem):
        chave = " ".join(t.strip(" ") for t in toks[i:i + ordem])
        if ant_ponto:
            abertura.append(chave)
        ant_ponto = toks[i].endswith(".")        # o jogo olha o token ANTERIOR ao da chave
        cadeia.setdefault(chave, []).append(toks[i + ordem])
    return cadeia, abertura

def monta_json(cadeia, abertura, ordem=2):
    chaves = list(cadeia.keys())
    valores = ["\x01".join(cadeia[k]) for k in chaves]
    return {"order": ordem, "OpeningWords": abertura, "keys": chaves, "values": valores}

def valida(d):
    assert d["order"] == 2
    assert len(d["keys"]) == len(d["values"]) > 1000, "keys/values com tamanhos diferentes (o jogo lanca excecao)"
    ks = set(d["keys"])
    assert all(len(k.split(" ")) == 2 for k in d["keys"][:5000])
    faltam = [o for o in d["OpeningWords"] if o not in ks]
    assert not faltam, "aberturas sem chave: %r" % faltam[:3]

# ----------------------------------------------------------------- gerador (= GenerateSentence/Title, simplificado)
def gera_frase(d, rnd, mapa):
    ini = rnd.choice(d["OpeningWords"])
    toks = ini.split(" ")
    ult = ini
    for _ in range(100):
        suc = mapa.get(ult)
        if not suc:
            break
        n = rnd.choice(suc)
        toks.append(n)
        if "." in n:
            break
        ult = toks[-2] + " " + toks[-1]
    return " ".join(toks)

def amostras(d, n, seed=7):
    rnd = random.Random(seed)
    mapa = {k: v.split("\x01") for k, v in zip(d["keys"], d["values"])}
    print("\n--- %d paragrafos ---" % n)
    for _ in range(n):
        print(" ".join(gera_frase(d, rnd, mapa) for _ in range(rnd.randint(3, 6))), "\n")
    print("--- %d titulos (fragmentos de 1 a 5 palavras de chaves sorteadas) ---" % n)
    chaves = d["keys"]
    for _ in range(n):
        ult = rnd.choice(chaves); toks = ult.split(" ")
        for _ in range(rnd.randint(1, 5)):
            n2 = rnd.choice(mapa[ult]); toks.append(n2); ult = toks[-2] + " " + toks[-1]
        print("  ", re.sub(r"[,.\"()]", "", " ".join(toks)).strip())

def metricas(texto, nome):
    pal = texto.split()
    lore = sum(1 for p in pal if p.strip(".,;:!?\"'()") in set(LORE))
    print("  %-14s %8d palavras; lore %5d (%.2f%%)" % (nome, len(pal), lore, 100.0 * lore / max(1, len(pal))))

def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--fontes", default=os.path.join(RAIZ, "corpus-pt", "fontes"))
    ap.add_argument("--saida", default=os.path.join(RAIZ, "extras", "LibraryCorpus.pt-BR.json"))
    ap.add_argument("--sem-jogo", action="store_true")
    ap.add_argument("--sem-spice", action="store_true")
    ap.add_argument("--peso-jogo", type=int, default=1)
    ap.add_argument("--cmp", action="store_true")
    ap.add_argument("--amostras", type=int, default=0)
    ap.add_argument("--so-metricas", action="store_true")
    ap.add_argument("--fracao", action="append", default=[], metavar="PREFIXO=F",
                    help="faz a fonte (ou 'jogo') ocupar a fracao F do total, repetindo ou amostrando blocos (ex.: --fracao ws-livro-de-esopo=0.12 --fracao jogo=0.25)")
    ap.add_argument("--mistura", choices=["antiga"], help="mistura pronta (0.3.9b: Esopo 25%%, Cantigas 10%%, jogo 15%%...; total 250 mil)")
    ap.add_argument("--total", type=int, default=0, help="total alvo de palavras quando --fracao cobre tudo (ex.: 250000)")
    ap.add_argument("--max", action="append", default=[], metavar="PREFIXO=N",
                    help="limita uma fonte a ~N palavras por blocos espalhados (ex.: --max ws-sertoes=30000)")
    a = ap.parse_args()
    maximos = {k: int(v) for k, v in (x.split("=", 1) for x in a.max)}
    if a.mistura == "antiga":      # 0.3.9b: mistura arcaica com as Cantigas (some se o arquivo nao existir)
        a.fracao = a.fracao or ["%s=%s" % kv for kv in MISTURA_ANTIGA]
        a.total = a.total or 250000
    fracoes = {k: float(v) for k, v in (x.split("=", 1) for x in a.fracao)}

    partes = []          # lista de (nome, texto)
    if not a.sem_jogo:
        frases, origem = carrega_jogo(not a.sem_spice)
        jogo = " ".join(f if f.endswith((".", "!", "?")) else f + "." for f in frases)
        print("texto do jogo:", origem)
        metricas(jogo, "jogo")
        partes.extend([("jogo", jogo)] * max(1, a.peso_jogo))
    if os.path.isdir(a.fontes):
        pd, info = carrega_pd(a.fontes, maximos)
        for (n, w), t in zip(info, pd):
            metricas(t, n[:14])
        partes.extend(zip([n for n, _ in info], pd))
    elif not a.sem_jogo:
        print("(sem pasta de fontes PD: %s; so texto do jogo)" % a.fontes)
    if fracoes:
        partes = aplica_fracoes(partes, fracoes, a.total)
    texto = " ".join(p for _, p in partes if p)
    if not texto:
        print("nada para construir"); return 1
    print("TOTAL: %d palavras" % len(texto.split()))
    cadeia, abertura = constroi(texto)
    d = monta_json(cadeia, abertura)
    valida(d)
    unicos = sum(1 for v in d["values"] if "\x01" not in v)
    print("chaves=%d aberturas=%d chaves de sucessor unico=%.1f%% (ingles: 82,6%%)" % (len(d["keys"]), len(d["OpeningWords"]), 100.0 * unicos / len(d["keys"])))
    if a.amostras:
        amostras(d, a.amostras)
    if a.so_metricas:
        return 0
    os.makedirs(os.path.dirname(a.saida), exist_ok=True)
    destinos = [a.saida]
    if a.cmp:
        destinos.append(a.saida.replace("pt-BR.json", "pt-BR-cmp.json"))
    for dest in destinos:
        with open(dest, "w", encoding="utf-8", newline="") as f:     # UTF-8 sem BOM
            json.dump(d, f, ensure_ascii=False, separators=(",", ":"))
        print("gravado", dest, "%.1f MB" % (os.path.getsize(dest) / 1e6))
    return 0

if __name__ == "__main__":
    sys.exit(main())
