<p align="center"><img src="docs/capa.png" width="320" alt="Caves of Qud em português"></p>

# Caves of Qud em português (pt-BR)

Tradução **não oficial** de [Caves of Qud](https://store.steampowered.com/app/333640/Caves_of_Qud/) para o português do Brasil, com um motor de gramática próprio em C# (contrações, gênero, número, verbos) para os textos gerados pelo jogo.

> Unofficial Brazilian Portuguese translation of Caves of Qud, with its own C# grammar engine for generated text.

**Instalar:** [mod no Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3858477626). Bugs e sugestões: aba *Discussões* do Workshop ou *Issues* aqui.

## Requisitos
- Caves of Qud na beta **`lang-experimental`** (build 2.0.212 ou mais novo).
- Opção **Allow scripting mods** ligada (a gramática é código C#).
- Escolha **português (Brasil)** no botão de idioma do menu principal e comece o jogo já em português.

## O que há aqui
| Pasta | Conteúdo |
|---|---|
| `trabalho/` | XML traduzidos (interface, criaturas, itens, missões, diálogos, livros) |
| `trabalho-spice/` | Textos procedurais (HistorySpice): culinária, lendas, vilas, lápides |
| `extras/` | Código C# (Harmony): gramática, contrações, verbos, pós-texto, hover do nome original |
| `ferramentas/` | Scripts Python: gerar o mod, validar placeholders, medir cobertura, achar inglês residual |
| `nomes/` | Tabelas dos nomes inventados traduzidos de forma criativa |
| `GLOSSARIO*.md`, `GUIA*.md` | Glossário e guias de estilo/tradução |
| `propostas/` | Pesquisas e decisões técnicas (IL do jogo, replacers, idiomas) |
| `VERSOES.md` | Histórico de versões |

## Como gerar o mod
```powershell
$env:PYTHONIOENCODING = "utf-8"
python -I -X utf8 ferramentas/validar.py   # confere placeholders e mostra a cobertura
python -I -X utf8 ferramentas/gerar.py     # gera Mods\QudPTBR ao lado desta pasta
```
Os arquivos originais do jogo (`original/`) **não** estão no repositório: copie-os da sua instalação do jogo (veja `GUIA.md`).

## Destaques técnicos
- Idioma extra **"português + original (comparar)"** com o texto original ao lado.
- Nomes inventados traduzidos de forma criativa, com sublinhado e bloco flutuante "Original: …" no hover.
- Substituição de `HistorySpice` por idioma, replacers de variáveis (`[HasVariableReplacer]`) e patches Harmony, descobertos lendo o IL do jogo.

## Contribuir
Abra uma *issue* com o texto em inglês, a tradução atual e a sua sugestão (com print, se puder). Pull requests em `trabalho/` são bem-vindos; rode `validar.py` antes (0 erros).

## Licença e aviso
Código e ferramentas: MIT (veja `LICENSE`). Caves of Qud e seus textos originais pertencem à **Freehold Games**; este projeto não é afiliado nem endossado por ela e distribui apenas texto traduzido, para uso com uma cópia legítima do jogo.
