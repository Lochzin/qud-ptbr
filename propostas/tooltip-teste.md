# Teste (v0.3.0e)
Após `gerar.py`: em pt-BR, no jogo:
1. Passe o mouse sobre um Watervine, uma lagoa (Pond) e um estalaqueixo/Tam; aperte `L` e mire neles.
2. Esperado: no fim da descrição, linha cinza escura `Original: watervine` (Pond → `pool`; Tam → `Tam, dromad merchant`; dialogar com Tam → título termina com `(Tam, dromad merchant)`).
3. Feche o jogo e mande `QudPTBR-diag.txt` (pasta `...\LocalLow\Freehold Games\CavesOfQud\`; recriado a cada partida, sem duplicação). Linhas `... +linha fim=...` e `long.fim=...` mostram o texto final enviado à UI; `ERRO ...` indica exceção. Se `long.fim` termina em `Original: ...` mas a tela não mostra, o problema é de renderização (então testar sem `{{K|`).
