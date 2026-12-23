"""Gera o mod final em Mods/QudPTBR a partir de trabalho/.
Trechos ainda marcados com ▶ viram o texto em inglês (a marca é removida).
Arquivos com erro de validação NÃO são copiados (o mod anterior deles é mantido).

Uso: python -I ferramentas/gerar.py
"""
import json
import os
import re
import shutil
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from comum import MOD, TRABALHO, RAIZ, MARCA
from validar import valida

VERSAO = "0.3.11c"  # exibida; o manifest só aceita números: letra a=1, b=2...


def versao_numerica(v):
    import re as _re
    m = _re.fullmatch(r"(\d+)\.(\d+)\.(\d+)([a-z]?)", v)
    base = ".".join(m.group(1, 2, 3))
    return base + "." + str(ord(m.group(4)) - 96) if m.group(4) else base


MANIFESTO = {
    "ID": "QudPTBR",
    "Version": versao_numerica(VERSAO),
    "Title": "Qud em português (pt-BR) " + VERSAO,
    "Author": "Lochzin",
    "Description": "Tradução de Caves of Qud para o português do Brasil. Requer o branch beta lang-experimental.",
}
IDIOMAS = """<?xml version="1.0" encoding="utf-8"?>
<languages Encoding="utf-8">
  <lang Code="pt-BR" DisplayName="português (Brasil)" />
  <lang Code="pt-BR-cmp" DisplayName="português + original (comparar)" />
</languages>
"""


def main():
    os.makedirs(MOD, exist_ok=True)
    with open(os.path.join(MOD, "manifest.json"), "w", encoding="utf-8") as f:
        json.dump(MANIFESTO, f, ensure_ascii=False, indent=2)
    with open(os.path.join(MOD, "Languages.xml"), "w", encoding="utf-8") as f:
        f.write(IDIOMAS)
    extras = os.path.join(RAIZ, "extras")  # .cs de gramática etc. (fase 2)
    import gerar_verbos_cs
    import gerar_fixos_cs
    gerar_fixos_cs.gerar()  # extras/FixosData.cs (textos fixos do C#, de propostas/fixos-codigo.tsv)
    gerar_verbos_cs.gerar()  # extras/VerbosData.cs (infinitivos PT dos campos *Verb)
    release = "--release" in sys.argv  # versão para a Steam: sem código C# em teste
    for velho in os.listdir(MOD):
        if velho.endswith(".cs") and release:
            os.remove(os.path.join(MOD, velho))
    if os.path.isdir(extras) and not release:
        for n in os.listdir(extras):
            shutil.copy2(os.path.join(extras, n), os.path.join(MOD, n))
        # idioma pt-BR-cmp: replacers C# duplicados (Lang="pt-BR-cmp") e HistorySpice com "lang" cmp
        for velho in os.listdir(MOD):
            if velho.startswith("Cmp") and velho.endswith(".cs"):
                os.remove(os.path.join(MOD, velho))
        import cmp_cs
        cmp_cs.gerar(extras, MOD)
        sp = os.path.join(extras, "HistorySpice.pt-BR.jsonc")
        if os.path.isfile(sp):
            with open(sp, encoding="utf-8") as f:
                j = f.read()
            with open(os.path.join(MOD, "HistorySpice.pt-BR-cmp.jsonc"), "w", encoding="utf-8") as f:
                f.write(j.replace('"lang": "pt-BR"', '"lang": "pt-BR-cmp"', 1))
    ok = pulados = 0
    for n in sorted(os.listdir(TRABALHO)):
        if not n.endswith(".xml"):
            continue
        erros, _, _ = valida(n)
        if erros:
            print(f"PULADO (erros de validação): {n}")
            pulados += 1
            continue
        with open(os.path.join(TRABALHO, n), encoding="utf-8") as f:
            txt = f.read().replace(MARCA, "")
        with open(os.path.join(MOD, n), "w", encoding="utf-8") as f:
            f.write(txt)
        ok += 1
    print(f"Mod gerado em {MOD}: {ok} arquivos, {pulados} pulados")


CINZA_A, CINZA_F = "<#8a8a8a>", "</color>"  # original no modo cmp: cinza apagado mas legível


def _tira_cor(t):
    """Remove {{x|...}} (e só isso) do texto original usado em linha, para não aninhar sombreadores."""
    import re
    ant = None
    while ant != t:
        ant = t
        t = re.sub(r"\{\{[^{}|]*\|([^{}]*)\}\}", r"\1", t)
    return t


def _sem_atalho(t):
    """Tira [=commandKey:X=] / =commandKeyConsole:X= do original (o PT já mostra o atalho)."""
    import re
    r = re.sub(r"\[?=commandKey\w*:[^=]*=\]?\s*", "", t).strip()
    r = re.sub(r"^\[[^\]]{1,12}\]\s*", "", r)  # tecla literal inicial: "[L] Look" -> "Look"
    return r or t


_RX_CTX_NOME = re.compile(r"adjective|display ?name|\bnaming\b|descriptor|\bGetDisplayName\b", re.I)
_RX_NOME_OBJ = re.compile(r"=[\w.]*\.(?:a\.|an\.|the\.|t\.)?name\b|textSelector")


def _composto(ctx, pt, en):
    """True se o texto é montado pelo jogo dentro de outro (nomes de item/prefixos, adjetivos) ou
    se o original traria nomes/listas já resolvidos em PT (=obj.a.name=, textSelector): não anexa original."""
    return bool(_RX_CTX_NOME.search(ctx) or _RX_NOME_OBJ.search(en) or _RX_NOME_OBJ.search(pt))


def classe_cmp(arq, ctx, pt, en):
    """Decide como o original entra no idioma pt-BR-cmp. Devolve 'igual' (nada a anexar),
    'linha' (original numa linha abaixo: parágrafos, descrições, texto de diálogo) ou
    'inline' (mesma linha, separado por ' · ': menus, botões, títulos, opções de diálogo,
    mensagens curtas; mantém a altura fixa dos layouts)."""
    if not en.strip() or pt.strip() == en.strip():
        return "igual"
    if _composto(ctx, pt, en):
        return "igual"
    if "\n" in pt or "\n" in en:
        return "linha"
    if arq.startswith("Strings.Conversations"):
        # opções do jogador ficam na mesma linha; o texto do nó (fala do NPC) vai abaixo
        return "inline" if ctx.rstrip().endswith("Choice.Text") else "linha"
    if len(en) <= 70 and len(pt) <= 90:
        return "inline"
    return "linha"


def comparar():
    """Gera o idioma pt-BR-cmp: igual ao pt-BR, mas cada <string> traz o inglês original,
    em cinza escuro ({{K|...}}): na mesma linha após ' · ' para textos curtos/UI (ver classe_cmp)
    ou numa linha abaixo para parágrafos. Fica na subpasta cmp/ do mod."""
    import re
    import xml.etree.ElementTree as ET
    pasta = os.path.join(MOD, "cmp")
    shutil.rmtree(pasta, ignore_errors=True)
    os.makedirs(pasta)
    n = 0
    cont = {"inline": 0, "linha": 0, "igual": 0}
    for nome in sorted(os.listdir(MOD)):
        if not nome.endswith(".xml") or nome == "Languages.xml":
            continue
        with open(os.path.join(MOD, nome), encoding="utf-8") as f:
            txt = f.read()
        if 'Lang="pt-BR"' not in txt:
            continue
        raiz = ET.fromstring(txt.lstrip("\ufeff").encode("utf-8"))
        raiz.set("Lang", "pt-BR-cmp")
        if raiz.tag == "strings":
            for s in raiz.iter("string"):
                en = s.get("ID", "")
                tem_valor = "Value" in s.attrib
                atual = s.get("Value", "") if tem_valor else (s.text or "").strip()
                c = classe_cmp(nome, s.get("Context", ""), atual, en)
                cont[c] += 1
                if c == "igual":
                    continue
                if c == "inline":
                    novo = atual + " " + CINZA_A + "\u00b7 " + _sem_atalho(_tira_cor(en.strip())) + CINZA_F
                else:
                    novo = atual + ("\n" + CINZA_A + en + CINZA_F if tem_valor else "\n\n" + CINZA_A + en.strip() + CINZA_F)
                if tem_valor:
                    s.set("Value", novo)
                else:
                    s.text = novo
        ET.ElementTree(raiz).write(os.path.join(pasta, nome), encoding="utf-8", xml_declaration=True)
        n += 1
    print(f"Idioma comparar: {n} arquivos; original na mesma linha: {cont['inline']}, "
          f"linha abaixo: {cont['linha']}, sem anexo (igual/vazio): {cont['igual']}")


if __name__ == "__main__":
    main()
    comparar()
