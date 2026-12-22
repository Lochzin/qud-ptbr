#!/usr/bin/env python
# -*- coding: utf-8 -*-
"""Baixa as 11 fontes APROVADAS do corpus PT (Gutenberg e Wikisource) para corpus-fontes/.
NAO foi executado: so roda depois da confirmacao DIRETA do usuario (ver propostas/librarycorpus-plano.md).

Uso:  python -I -X utf8 ferramentas/corpus_baixar.py --confirmo-aprovacao-do-usuario
Regras: UTF-8, User-Agent generico "qud-ptbr-corpus", ~1 requisicao por segundo, sem cookies/dados pessoais.
O conteudo baixado e DADO NAO CONFIAVEL: este script so grava texto puro (tags removidas), nunca executa nada.
Ortografia de epoca preservada. Cabecalho/rodape do Gutenberg ficam no .txt e sao cortados por corpus_gerar.py.
"""
import argparse, html, json, os, re, sys, time, urllib.parse, urllib.request
from html.parser import HTMLParser

RAIZ = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DEST = os.path.join(RAIZ, "corpus-fontes")
UA = "qud-ptbr-corpus/1.0 (leitura de textos em dominio publico para um mod de traducao de jogo; uso pessoal e nao comercial)"
PAUSA = 2.5

PG = {  # arquivo -> id Gutenberg
    "pg-fernao-lopes-d-pedro-i.txt": 16633,
    "pg-gil-vicente-vaqueiro.txt": 24129,
    "pg-gil-vicente-maria-parda.txt": 21287,
    "pg-bernardim-menina-e-moca.txt": 27725,
    "pg-camoes-lusiadas.txt": 3333,
}
WS = "https://pt.wikisource.org/w/api.php"


def pega(url, binario=False):
    """Baixa com o curl.exe do Windows (repositorio de certificados do sistema, TLS verificado).
    Em 429/503 espera e tenta de novo (30s, 60s, 120s, 240s)."""
    import subprocess
    for tentativa, espera in enumerate([0, 30, 60, 120, 240]):
        time.sleep(PAUSA + espera)
        r = subprocess.run(["curl.exe", "-sS", "-L", "--fail", "--max-time", "60", "-A", UA, url], capture_output=True)
        if r.returncode == 0:
            return r.stdout if binario else r.stdout.decode("utf-8", "replace")
        erro = r.stderr.decode("utf-8", "replace").strip()
        if r.returncode == 22 and ("429" in erro or "503" in erro) and tentativa < 4:
            print("  servidor pediu calma (%s); aguardando %ds e tentando de novo..." % ("429" if "429" in erro else "503", [30, 60, 120, 240][tentativa]))
            continue
        raise RuntimeError("curl falhou (%d) em %s: %s" % (r.returncode, url, erro))


class Texto(HTMLParser):
    """HTML da Wikisource -> texto puro; descarta navegacao, tabelas, notas, scripts.
    Usa uma pilha de tags abertas para fechar corretamente cada bloco ignorado."""
    PULA = {"style", "script", "table", "sup"}
    VAZIAS = {"br", "img", "hr", "meta", "link", "input", "wbr", "source"}
    QUEBRA = {"p", "br", "div", "li", "dd", "dt", "h1", "h2", "h3", "h4"}

    def __init__(self):
        super().__init__(convert_charrefs=True)
        self.partes, self.pilha, self.fundo = [], [], 0

    def handle_starttag(self, tag, attrs):
        cls = dict(attrs).get("class", "") or ""
        if tag in self.VAZIAS:
            if tag == "br" and not self.fundo:
                self.partes.append("\n")
            return
        pula = tag in self.PULA or "mw-editsection" in cls or "noprint" in cls or "ws-noexport" in cls
        self.pilha.append((tag, pula))
        if pula:
            self.fundo += 1
        elif tag in self.QUEBRA and not self.fundo:
            self.partes.append("\n")

    def handle_startendtag(self, tag, attrs):
        if tag == "br" and not self.fundo:
            self.partes.append("\n")

    def handle_endtag(self, tag):
        if tag in self.VAZIAS:
            return
        # fecha ate a tag correspondente (HTML mal formado nao desbalanceia a pilha)
        for i in range(len(self.pilha) - 1, -1, -1):
            if self.pilha[i][0] == tag:
                for _t, pula in self.pilha[i:]:
                    if pula:
                        self.fundo -= 1
                del self.pilha[i:]
                break
        if tag in ("p", "div", "li", "dd", "dt") and not self.fundo:
            self.partes.append("\n")

    def handle_data(self, d):
        if not self.fundo:
            self.partes.append(d)


def ws_pagina(titulo):
    q = urllib.parse.urlencode({"action": "parse", "prop": "text", "redirects": 1, "disablelimitreport": 1, "format": "json", "page": titulo})
    j = json.loads(pega(WS + "?" + q))
    if "parse" not in j:
        return ""
    p = Texto(); p.feed(j["parse"]["text"]["*"])
    t = "".join(p.partes)
    t = re.sub(r"[ \t\u00a0]+", " ", t)
    return re.sub(r"\n\s*\n+", "\n", t).strip()


def ws_subpaginas(prefixo):
    r, cont = [], ""
    while True:
        q = {"action": "query", "list": "allpages", "aplimit": 500, "apprefix": prefixo, "format": "json"}
        if cont:
            q["apcontinue"] = cont
        j = json.loads(pega(WS + "?" + urllib.parse.urlencode(q)))
        r += [x["title"] for x in j["query"]["allpages"]]
        cont = j.get("continue", {}).get("apcontinue")
        if not cont:
            return r


def ws_links(titulo, filtro):
    q = {"action": "query", "prop": "links", "pllimit": 500, "titles": titulo, "format": "json"}
    j = json.loads(pega(WS + "?" + urllib.parse.urlencode(q)))
    pg = list(j["query"]["pages"].values())[0]
    return [l["title"] for l in pg.get("links", []) if filtro(l["title"])]


# limpeza de comentario moderno e marcas editoriais
RE_CAB = re.compile(r"^(?:←|Unidade de texto|Transcri[cç][aã]o e Notas|Vid\. tamb[eé]m|\d{4,}O Livro de Esopo|O Livro de Esopo\s+por).*$", re.M)
RE_FL = re.compile(r"\[Fl\.[^\]]*\]\.?")
RE_INICIAL = re.compile(r"\[([A-Za-z\u00c0-\u00ff])\]")      # [C]omta-sse -> Comta-sse


def limpa_esopo(t):
    t = RE_CAB.sub("", t)
    t = RE_FL.sub("", t)
    t = RE_INICIAL.sub(r"\1", t)
    t = re.sub(r"\[[^\]\n]{0,40}\]", lambda m: m.group(0) if re.match(r"\[[A-Z\u00c0-\u00dd ]{8,}\]", m.group(0)) is None else "", t)
    return re.sub(r"\n\s*\n+", "\n", t).strip()


def baixa_esopo():
    indice = pega(WS + "?" + urllib.parse.urlencode({"action": "query", "prop": "revisions", "rvprop": "content", "rvslots": "main", "titles": "O Livro de Esopo", "format": "json"}))
    wikitexto = list(json.loads(indice)["query"]["pages"].values())[0]["revisions"][0]["slots"]["main"]["*"]
    titulos = re.findall(r"\[\[(O Livro de Esopo/[^\]|]+)", wikitexto)
    ruins = re.compile(r"Dedicat|Advert|Introdu|Vocabul|Considera|Notas|Indice|Glossar", re.I)   # comentario moderno
    titulos = [t for t in titulos if not ruins.search(t)]
    print("esopo: %d paginas (66 fabulas + prologo esperados)" % len(titulos))
    return "\n".join(limpa_esopo(ws_pagina(t)) for t in titulos)


def baixa_sertoes(parte):
    return "\n".join(ws_pagina("Os Sertões/%s/%s" % (parte, n)) for n in ["I", "II", "III", "IV", "V"])


def baixa_eu():
    poemas = [t for t in ws_subpaginas("Eu (Augusto dos Anjos, 1912)/")]
    print("eu: %d poemas" % len(poemas))
    return "\n".join(ws_pagina(t) for t in poemas)


def baixa_pessoa():
    titulos = ws_links("Mensagem (Fernando Pessoa)", lambda t: ":" not in t and not t.startswith("Mensagem (Fernando Pessoa)/") and t != "Mensagem")
    print("mensagem: %d paginas de poemas" % len(titulos))
    return "\n".join(ws_pagina(t) for t in titulos)


def baixa_vieira():
    titulos = ["Sermão da Dominga XIX depois do Pentecoste", "Sermão do Mandato (1655)", "Sermão da Quinta Dominga da Quaresma"]
    return "\n".join(ws_pagina(t) for t in titulos)


# ---------------------------------------------------------------- Cantigas de Santa Maria (so rubricas + ~100 cantigas)
ROMANOS = {"I": 1, "V": 5, "X": 10, "L": 50, "C": 100, "D": 500, "M": 1000}


def romano(s):
    n, ant = 0, 0
    for c in reversed(s):
        v = ROMANOS[c]
        n += v if v >= ant else -v
        ant = max(ant, v)
    return n


def escolhe_cantigas(wikitexto_indice):
    """Do indice da obra: Prologo + cantigas cujo numero n tem n%4==1 (=100 cantigas espalhadas; as de loor, n%10==0, ficam de fora)."""
    achados = re.findall(r"\[\[(Cantigas de Santa Maria/([IVXLCDM]+))\|", wikitexto_indice)
    escolhidas = []
    for titulo, rom in achados:
        n = romano(rom)
        if n % 4 == 1 and n % 10 != 0 and titulo not in [x[0] for x in escolhidas]:
            escolhidas.append((titulo, n))
    return [("Cantigas de Santa Maria/Pr\u00f3logo", 0)] + escolhidas


def limpa_wikitexto(w):
    """wikitexto -> rubrica + estrofes (estrofes separadas por linha em branco). Sem rede: testavel offline."""
    for _ in range(6):                                           # modelos {{...}} (navegar, textQuality...), do mais interno para fora
        novo = re.sub(r"\{\{[^{}]*\}\}", "", w)
        if novo == w:
            break
        w = novo
    w = re.sub(r"\[\[(?:Categoria|Category|Ficheiro|File|Imagem):[^\]]*\]\]", "", w, flags=re.I)
    w = re.sub(r"\[\[(?:[^\]|]*\|)?([^\]]*)\]\]", r"\1", w)
    w = re.sub(r"<ref[^>]*>.*?</ref>|<ref[^>]*/>|<!--.*?-->", "", w, flags=re.S)
    m = re.search(r"<poem[^>]*>(.*?)</poem>", w, flags=re.S | re.I)
    if m:
        rubrica = w[:m.start()]
        versos = m.group(1)
    else:
        rubrica, versos = w, ""
    def cura(x):
        x = re.sub(r"<br\s*/?>", "\n", x, flags=re.I)
        x = re.sub(r"<[^>]+>", "", x)
        x = x.replace("\'\'\'", "").replace("\'\'", "").replace("&nbsp;", " ")
        x = html.unescape(x)
        return re.sub(r"[ \t\u00a0]+", " ", x).strip()
    rubrica = " ".join(l.strip() for l in cura(rubrica).split("\n") if l.strip())
    versos = "\n".join(l.strip() for l in cura(versos).split("\n"))
    versos = re.sub(r"\n{3,}", "\n\n", versos).strip()
    return ("R| " + rubrica + "\n" if rubrica else "") + versos


def baixa_cantigas():
    indice = pega(WS.replace("api.php", "index.php") + "?" + urllib.parse.urlencode({"title": "Cantigas de Santa Maria", "action": "raw"}))
    sel = escolhe_cantigas(indice)
    print("cantigas: %d paginas (Prologo + ~100 cantigas; ~5 min a 2,5 s por pagina)" % len(sel))
    blocos = []
    for titulo, n in sel:
        w = pega(WS.replace("api.php", "index.php") + "?" + urllib.parse.urlencode({"title": titulo, "action": "raw"}))
        txt = limpa_wikitexto(w)
        if txt:
            blocos.append("\u00a7\u00a7 %d\n%s" % (n, txt))
    return "\n\n".join(blocos)


def grava(nome, texto):
    os.makedirs(DEST, exist_ok=True)
    cam = os.path.join(DEST, nome)
    with open(cam, "w", encoding="utf-8", newline="\n") as f:
        f.write(texto)
    print("gravado %-36s %8d bytes %7d palavras" % (nome, os.path.getsize(cam), len(texto.split())))


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--confirmo-aprovacao-do-usuario", action="store_true")
    a = ap.parse_args()
    if not a.confirmo_aprovacao_do_usuario:
        print("Nada baixado. Rode com --confirmo-aprovacao-do-usuario depois do OK direto do usuario."); return 1
    for nome, pid in PG.items():
        if os.path.exists(os.path.join(DEST, nome)):
            print("ja existe %s (pulado)" % nome); continue
        grava(nome, pega("https://www.gutenberg.org/cache/epub/%d/pg%d.txt" % (pid, pid)))
    if not os.path.exists(os.path.join(DEST, "ws-livro-de-esopo.txt")):
        grava("ws-livro-de-esopo.txt", baixa_esopo())
    if not os.path.exists(os.path.join(DEST, "ws-sertoes-a-terra.txt")):
        grava("ws-sertoes-a-terra.txt", baixa_sertoes("A Terra"))
    if not os.path.exists(os.path.join(DEST, "ws-sertoes-o-homem.txt")):
        grava("ws-sertoes-o-homem.txt", baixa_sertoes("O Homem"))
    if not os.path.exists(os.path.join(DEST, "ws-eu-augusto-dos-anjos.txt")):
        grava("ws-eu-augusto-dos-anjos.txt", baixa_eu())
    if not os.path.exists(os.path.join(DEST, "ws-pessoa-mensagem.txt")):
        grava("ws-pessoa-mensagem.txt", baixa_pessoa())
    if not os.path.exists(os.path.join(DEST, "ws-vieira-sermoes.txt")):
        grava("ws-vieira-sermoes.txt", baixa_vieira())
    if not os.path.exists(os.path.join(DEST, "ws-cantigas-santa-maria.txt")):
        grava("ws-cantigas-santa-maria.txt", baixa_cantigas())
    return 0


if __name__ == "__main__":
    sys.exit(main())
