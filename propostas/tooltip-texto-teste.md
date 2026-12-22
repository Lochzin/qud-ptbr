# Teste de 1 minuto (v0.3.0h): palavra criativa sublinhada + bloco "Original:"
Rode `python ferramentas/gerar_nomes_cs.py` (já rodado: 112 formas pt) e o `gerar.py`; inicie em pt-BR.
1. Fale com o Tam (ou olhe com `L`/leia uma descrição) onde apareça "camelita(s)", "estalaqueixo(s)", "vinha(s)-d'água" etc. A palavra deve vir **sublinhada**.
2. Passe o mouse sobre a palavra sublinhada: deve surgir um bloco escuro junto ao mouse com `Original: dromad` (ou `snapjaw`, `watervine`...) e sumir ao tirar o mouse.
3. Feche o jogo e envie `...\LocalLow\Freehold Games\CavesOfQud\QudPTBR-diag.txt`. Linhas esperadas: `prepare TextoSetTheText alvo=ok`, `hover: Tick ligado`, `marcado: ...<u><link=...`, `hover: painel criado`, `hover: link=dromad mouse=x,y`.
Leitura de falhas:
- `alvo=NULO` ou sem `marcado:` → SetTheText não é o caminho do texto (ou o texto não contém a palavra); mande o log.
- `marcado:` mas sem sublinhado na tela → o jogo sobrescreveu tmp.text depois (precisa patch em `Sidebar.FormatToRTF`).
- Sublinhado ok, sem `hover: Tick ligado`/`link=` → Canvas.willRenderCanvases não dispara ou o mouse não é lido; `ERRO FindIntersectingLink -> modo B` indica o plano B (lista todos os originais do texto ao passar o mouse sobre ele).
- Bloco aparece em posição errada/fonte estranha → ajuste de posição/escala (diga como).
