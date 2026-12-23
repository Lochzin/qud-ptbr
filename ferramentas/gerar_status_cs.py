"""Gera extras/StatusData.cs (nomes de status do Techscan, EN -> PT) a partir de nomes/lote4-tecnologia.tsv
(linhas cuja coluna exemplos_de_uso termina em ': pronto'). Uso: python -I -X utf8 ferramentas/gerar_status_cs.py
"""
import os

RAIZ = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
linhas = []
with open(os.path.join(RAIZ, "nomes", "lote4-tecnologia.tsv"), encoding="utf-8-sig") as f:
    for ln in f:
        c = ln.rstrip("\r\n").split("\t")
        if len(c) >= 6 and c[5].endswith(": pronto"):
            linhas.append('            { "%s", "%s" },' % (c[0], c[1]))
cs = ("// GERADO por ferramentas/gerar_status_cs.py - não editar à mão.\n"
      "using System.Collections.Generic;\n\nnamespace QudPTBR\n{\n    public static class StatusData\n    {\n"
      "        public static readonly Dictionary<string, string> EnParaPt = new Dictionary<string, string>\n        {\n"
      + "\n".join(linhas) + "\n        };\n    }\n}\n")
with open(os.path.join(RAIZ, "extras", "StatusData.cs"), "w", encoding="utf-8", newline="\n") as f:
    f.write(cs)
print("status:", len(linhas))
