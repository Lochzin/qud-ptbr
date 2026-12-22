# Plano da tradução do HistorySpice (etapa 1)

Total: **5856 strings** em 63 pedaços (`trabalho-spice/`, 16 delas são os dígitos hexadecimais que não se traduzem: ~5840 úteis). Dividido por `ferramentas/spice_dividir.py` (nó > 400 strings desce aos filhos). Guia: `GUIA-SPICE.md`. Validar: `spice_validar.py`. Juntar: `spice_gerar.py` (gerente) -> `extras/HistorySpice.pt-BR.jsonc` (tem `"lang": "pt-BR"`, `ptbr_marker` e só os pedaços que já mudaram; os que ainda estão em inglês ficam de fora e o jogo usa o inglês).

## Etapa 0: o "red" que sobrou
Não é falha de mescla. `instancesOf.starapplefarmyPrefixes[2]` é a string `"red"`. O diag procurava `"red"` em qualquer lugar; agora procura o par `"red","blue"` (começo do `basicColors` inglês) e o campo se chama `ingles(basicColors)`; esperado **NAO** com o arquivo de teste.

## Tamanho por chave de topo, e o que depende de gramática
(as colunas article/pluralize contam fichas `|article`/`|pluralize`; "a/an/the literal" conta strings com artigo inglês escrito no texto, a maioria em frases inteiras que se traduzem normalmente; só importa quando colado a um sorteio `=...=`.)

| Lote | Chave de topo | Strings | article | pluralize | com "a/an/the" literal | com `=refs=` |
|---|---|---:|---:|---:|---:|---:|
| A | `cooking` | 1785 | 6 | 4 | 35 | 324 |
| B | `commonPhrases` | 996 | 1 | 0 | 47 | 28 |
| B | `instancesOf` | 519 | 0 | 0 | 44 | 63 |
| B | `items` | 80 | 0 | 0 | 0 | 3 |
| B | `itemTypes` | 73 | 0 | 0 | 0 | 0 |
| B | `2Dshapes` | 44 | 0 | 0 | 0 | 0 |
| B | `nouns` | 40 | 0 | 0 | 0 | 40 |
| B | `textFilters` | 37 | 0 | 0 | 0 | 5 |
| B | `colors` | 34 | 0 | 0 | 0 | 0 |
| B | `ordinal` | 32 | 0 | 0 | 0 | 0 |
| B | `adjectives` | 30 | 0 | 0 | 0 | 30 |
| B | `typeOfVillage` | 29 | 0 | 0 | 0 | 0 |
| B | `anatomicalLocation` | 26 | 0 | 0 | 0 | 0 |
| B | `geometricPatterns` | 24 | 0 | 0 | 0 | 0 |
| B | `metals` | 23 | 0 | 0 | 0 | 0 |
| B | `proverbs` | 23 | 0 | 0 | 14 | 23 |
| B | `3Dshapes` | 18 | 0 | 0 | 0 | 0 |
| B | `objectNouns` | 16 | 0 | 0 | 0 | 16 |
| B | `proverbsCoda` | 15 | 0 | 0 | 8 | 15 |
| B | `basicColors` | 13 | 0 | 0 | 0 | 0 |
| B | `numbers` | 12 | 0 | 0 | 0 | 0 |
| B | `myth` | 11 | 0 | 0 | 5 | 0 |
| B | `personNouns` | 10 | 0 | 0 | 0 | 10 |
| B | `egregorePrefix` | 9 | 0 | 0 | 0 | 9 |
| B | `anatomicalPrefixes` | 8 | 0 | 0 | 0 | 0 |
| B | `randomGerund` | 8 | 0 | 0 | 0 | 0 |
| B | `placeNouns` | 7 | 0 | 0 | 0 | 7 |
| B | `actornouns` | 7 | 0 | 0 | 0 | 0 |
| B | `jewelry` | 6 | 0 | 0 | 0 | 0 |
| B | `time` | 6 | 0 | 0 | 0 | 0 |
| B | `@siteModifiers1` | 6 | 0 | 0 | 0 | 0 |
| B | `@siteModifiers2` | 6 | 0 | 0 | 0 | 0 |
| B | `pronouns` | 6 | 0 | 0 | 0 | 0 |
| B | `lovesick` | 6 | 0 | 0 | 2 | 6 |
| B | `construction` | 6 | 0 | 0 | 0 | 0 |
| B | `satellitePower` | 6 | 0 | 0 | 3 | 0 |
| B | `bigNumbers` | 5 | 0 | 0 | 0 | 5 |
| B | `adjectivesJudgement` | 4 | 0 | 0 | 0 | 4 |
| B | `temperaments` | 3 | 0 | 0 | 0 | 1 |
| B | `siteNameForms` | 1 | 0 | 0 | 1 | 1 |
| B | `digits` | 0 | 0 | 0 | 0 | 0 |
| C | `elements` | 577 | 21 | 0 | 141 | 190 |
| C | `history` | 431 | 4 | 2 | 128 | 111 |
| C | `professions` | 212 | 1 | 0 | 29 | 28 |
| C | `tombstones` | 186 | 0 | 16 | 53 | 146 |
| C | `extradimensional` | 134 | 0 | 0 | 11 | 64 |
| C | `quests` | 106 | 0 | 2 | 20 | 87 |
| C | `villages` | 92 | 0 | 0 | 26 | 72 |
| C | `friendOrFoe` | 62 | 0 | 2 | 32 | 12 |
| C | `gossip` | 32 | 0 | 0 | 20 | 27 |
| C | `seekers` | 15 | 0 | 0 | 5 | 15 |
| C | `advertisements` | 3 | 0 | 0 | 2 | 3 |

## Corte em 3 lotes (tamanhos parecidos)
| Lote | Strings | Conteúdo | Pedaços |
|---|---:|---|---|
| **A: cooking** | 1785 | `cooking.*` inteiro (receitas, ingredientes, terrenos) | `cooking.1`, `cooking.recipeNames.1`, `cooking.recipeNames.ingredients.1/2/3`, `cooking.terrain.1/2` |
| **B: frases e vocabulário** | 2205 | `commonPhrases` (996), `instancesOf` (519) e todas as listas de palavras: cores, formas, metais, ordinais, adjetivos, substantivos, `itemTypes`, `items`, `proverbs`, `textFilters`, `pronouns`, `myth`, `numbers`... | `commonPhrases.1/2/3`, `instancesOf.1/2` e os 38 pedaços de lista pequena (ver `_indice.txt`) |
| **C: narrativa** | 1850 | `elements` (577), `history` (431), `professions` (212), `tombstones` (186), `extradimensional` (134), `quests` (106), `villages` (92), `friendOrFoe` (62), `gossip`, `seekers`, `advertisements` | `elements.1/2`, `history.1/2`, `professions`, `tombstones`, `extradimensional`, `quests`, `villages`, `friendOrFoe`, `gossip`, `seekers`, `advertisements` |

Ordem recomendada: **B primeiro** (ou em paralelo com A): fixa as palavras (cores, materiais, substantivos) que os outros lotes citam; C depende mais de B (e `elements` usa vocabulário de B). As três sessões leem as mesmas regras do `GUIA-SPICE.md` e escrevem termos novos em `propostas/`.

## Convenção para artigos e gênero (resumo; detalhe no guia)
O inglês monta "a(n) ADJ NOUN" com `|article` e sorteios independentes; o português precisa de gênero. Convenção:
1. `|article` vai na ficha do **substantivo**, e a ordem vira substantivo + adjetivo (nosso `|article` sai "um/uma" pelo gênero da 1ª palavra do texto).
2. Listas de adjetivos sorteados com substantivos quaisquer: **adjetivos invariáveis em gênero** (-e, -ante/-ente, -al, -ar, -vel) ou "de + material".
3. Artigo definido ("the") colado a um sorteio: reformular (plural, "de", sem artigo). Proposta de C# (não feita): pós-processador `|the`/`|o` que dê o artigo definido pelo mesmo critério do `|article`; elimina esse caso.
4. Plural: `|pluralize` com o singular em PT (já existe); listas `nounsPlural` com o plural de cada item, na mesma ordem.
5. Pronomes `ele/ela`; possessivo "dele/dela".

## Riscos
1. **Troca de idioma / ordem de carga:** o spice é lido uma vez na 1ª vez que é usado. O teste da etapa 0 já passou com o jogo iniciado em pt-BR; trocar de idioma na mesma sessão pode manter o spice anterior.
2. **Chaves de `cooking.recipeNames.ingredients`** misturam nomes de blueprint (`Vinewafer Sheaf`, `FireBreatherGlandPaste`) e IDs de líquido (`cider`, `honey`). São provavelmente blueprint IDs, não o nome exibido; confirmar com 1 receita no jogo depois do lote A (se a receita sair em inglês, a chave casa por nome exibido e precisaremos de alternativa).
3. **Fichas de pronome de entidade** (`=spice.entity:subjectPronoun=`, `possessivePronoun`, `name|'s`): a API de `SpiceContext` não é conhecida; hoje saem como o inglês/engine fizer. Candidato a uma etapa 2 de C# (como o lote 4 de gramática).
4. **Qualquer erro de JSON/`lang`** faz o jogo ignorar o arquivo inteiro de um mod (erro no `Player.log`, `MetricsManager.LogModError`). `spice_gerar.py` só gera com 0 erros de validação; teste o `.jsonc` gerado com `=ptSpiceTest=` antes de aceitar.
5. **Tamanho:** o arquivo final tem ~200 KB (o original tem 194 KB); mesclar leva alguns ms na 1ª vez, sem problema.
6. **`--release`** do `gerar.py` ignora `extras/`; antes de publicar a release precisamos de uma regra para copiar o `.jsonc` (e os `.cs`).
