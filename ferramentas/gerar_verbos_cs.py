"""Gera extras/VerbosData.cs: verbos em infinitivo PT usados em campos que o C# do jogo conjuga com regras do inglês
(PassByVerb, ActivationVerb, FabricateVerb, HarvestVerb, VerbOnBoot*, Verb, QuestableVerb) em trabalho/*.xml.
O patch PosVerbos só conjuga verbos desta lista (verbos ingleses do código passam intactos). O gerar.py chama gerar()."""
import glob
import os
import re

RAIZ = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SAIDA = os.path.join(RAIZ, "extras", "VerbosData.cs")


def coletar():
    vs = set()
    for f in glob.glob(os.path.join(RAIZ, "trabalho", "*.xml")):
        t = open(f, encoding="utf-8").read().replace("▶", "")
        pares = re.findall(r'\b[A-Za-z_]*[Vv]erb[A-Za-z_]*="([^"]*)"', t)
        pares += re.findall(r'Name="[A-Za-z_]*Verb[A-Za-z_]*" Value="([^"]*)"', t)
        for v in pares:
            for p in v.split(","):
                p = p.strip().lower()
                if p and re.fullmatch(r"[a-zà-úç-]+( [a-zà-úç ]+)?", p):
                    vs.add(p.split(" ")[0] if False else p)
    return sorted(vs)


def adjuntos():
    ad = set()
    for f in glob.glob(os.path.join(RAIZ, "trabalho", "*.xml")):
        t = open(f, encoding="utf-8").read().replace("▶", "")
        for v in re.findall(r'adjunctNoun="([^"]+)"', t):
            v = v.strip().lower()
            if re.fullmatch(r"[a-zà-úç]+", v):
                ad.add(v)
    return sorted(ad)


def gerar():
    vs = coletar()
    ad = ",\n".join('            "' + a + '"' for a in adjuntos())
    corpo = ",\n".join('            "' + v + '"' for v in vs)
    with open(SAIDA, "w", encoding="utf-8") as f:
        f.write("// GERADO por ferramentas/gerar_verbos_cs.py - não editar à mão. C# 5.\n"
                "using System.Collections.Generic;\n\nnamespace QudPTBR\n{\n"
                "    internal static class VerbosData\n    {\n"
                "        internal static readonly HashSet<string> Infinitivos = new HashSet<string>\n        {\n"
                + corpo + "\n        };\n"
                "        internal static readonly HashSet<string> Adjuntos = new HashSet<string>\n        {\n" + ad + "\n        };\n    }\n}\n")
    return len(vs)


if __name__ == "__main__":
    print(gerar(), "verbos")
