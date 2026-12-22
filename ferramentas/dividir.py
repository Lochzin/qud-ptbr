"""Copia os modelos oficiais (ExampleLanguage) para original/ e trabalho/, dividindo os
arquivos grandes em partes de ~TAMANHO bytes. Só rode UMA vez (não sobrescreve trabalho/).

Uso: python -I ferramentas/dividir.py
"""
import copy
import os
import sys
import xml.etree.ElementTree as ET

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from comum import EXEMPLOS, ORIGINAL, TRABALHO, LANG, ler

TAMANHO = 90_000
NAO_DIVIDIR = {"Naming"}


def salvar(raiz, destino):
    ET.ElementTree(raiz).write(destino, encoding="utf-8", xml_declaration=True)


def main():
    for nome in sorted(os.listdir(EXEMPLOS)):
        if not nome.endswith(".example.xml"):
            continue
        base = nome[: -len(".example.xml")]
        raiz = ler(os.path.join(EXEMPLOS, nome)).getroot()
        raiz.set("Lang", LANG)
        filhos = [f for f in raiz if f.tag is not ET.Comment or True]
        partes, atual, tam = [], [], 0
        for f in filhos:
            t = len(ET.tostring(f, encoding="utf-8"))
            if atual and tam + t > TAMANHO and base not in NAO_DIVIDIR:
                partes.append(atual)
                atual, tam = [], 0
            atual.append(f)
            tam += t
        if atual:
            partes.append(atual)
        for i, grupo in enumerate(partes, 1):
            nova = ET.Element(raiz.tag, dict(raiz.attrib))
            nova.text = raiz.text
            for f in grupo:
                nova.append(copy.deepcopy(f))
            arq = f"{base}.xml" if len(partes) == 1 else f"{base}.p{i:02d}.xml"
            salvar(nova, os.path.join(ORIGINAL, arq))
            alvo = os.path.join(TRABALHO, arq)
            if not os.path.exists(alvo):
                salvar(nova, alvo)
            print(f"{arq}: {len(grupo)} elementos")


if __name__ == "__main__":
    main()
