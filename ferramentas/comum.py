"""Utilitários compartilhados pelos scripts do projeto de tradução PT-BR de Caves of Qud."""
import os
import re
import xml.etree.ElementTree as ET

RAIZ = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
TRABALHO = os.path.join(RAIZ, "trabalho")
ORIGINAL = os.path.join(RAIZ, "original")
MOD = os.path.join(os.path.dirname(RAIZ), "Mods", "QudPTBR")
EXEMPLOS = r"C:\Program Files (x86)\Steam\steamapps\common\Caves of Qud\CoQ_Data\StreamingAssets\Base\ExampleLanguage"
LANG = "pt-BR"
MARCA = "\u25b6"  # ▶ marca texto ainda não traduzido


def ler(caminho):
    parser = ET.XMLParser(target=ET.TreeBuilder(insert_comments=True))
    return ET.parse(caminho, parser=parser)


# Fichas que NUNCA podem mudar entre original e tradução.
PADROES = [
    ("variável", re.compile(r"=[^=\s][^=\n]*?=")),            # =subject.T=, =verb:stare=
    ("shader", re.compile(r"\{\{([^|{}]+)\|")),               # {{W|  {{emote|
    ("cor", re.compile(r"[&^][A-Za-z]")),                    # &y ^k
    ("pronome", re.compile(r"@[a-zA-Z]+")),                  # @they
    ("tecla", re.compile(r"~(?:Cmd[\w:]*|UI:\w+|Take A Step|Gamepad\w*)")),  # ~CmdUse (Manual); "~" sozinho é separador
    ("$var", re.compile(r"\$[a-zA-Z_]+")),                   # $day $month
]


def fichas(texto):
    out = {}
    for nome, rx in PADROES:
        achados = sorted(rx.findall(texto))
        if achados:
            out[nome] = achados
    return out
