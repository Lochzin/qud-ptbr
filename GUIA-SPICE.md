# Guia SPICE: traduzir o `HistorySpice.jsonc` (conteúdo procedural)

Para sessões tradutoras. Leia antes `GUIA.md` e `GLOSSARIO.md`. O `HistorySpice` é o banco de palavras e frases que o jogo sorteia para montar histórias de vilas, lápides, receitas, cultos, missões etc. O jogo o lê do mod (formato descoberto na etapa 0, ver `propostas/procedural-etapa0.md`). Aqui só se traduz **texto**; a estrutura não muda.

## Fluxo
1. Seu lote lista pedaços em `trabalho-spice/` (ex.: `cooking.recipeNames.1.json`). `trabalho-spice/_indice.txt` mostra tamanho e conteúdo de cada um. **Cada pedaço começa em inglês**: o que ainda é idêntico ao original conta como pendente.
2. Edite os valores de texto com a ferramenta Edit, em blocos de ~20 a 40 strings.
3. `python -I -X utf8 ferramentas/spice_validar.py PEDACO.json` depois de cada bloco (`--pendentes` lista o que falta; `--avisos` mostra avisos de inglês sobrando, espaços e maiúsculas).
4. Termos novos para o glossário: `propostas/<sessão>.md`. Ninguém roda `spice_gerar.py` exceto a sessão gerente (junta tudo em `extras/HistorySpice.pt-BR.jsonc`, o `gerar.py` copia para o mod). **Não edite `extras/HistorySpice.pt-BR.jsonc`.**

## Como o pedaço é montado (não mexa)
Cada pedaço repete o caminho de chaves do original. A chave do nó que o jogo vai **substituir inteiro** termina em `=`:
```json
{ "basicColors=": ["red", "blue", ...] }                                     // topo
{ "cooking": { "recipeNames": { "ingredients=": { ... } } } }               // aninhado
```
Sem `=`, o jogo **soma** a lista à inglesa e o inglês continua no sorteio. Por isso: **nunca tire nem coloque `=` em chave**; o validador acusa. (Pedaços de uma mesma chave pai têm as chaves-filhas com `=`; o pai não.)

## O que NUNCA traduzir
- **Chaves** de objeto, todas: `glass`, `glassblower`, `@professions`, `@siteModifiers1`, `!random`, `ingredients`, `Limb`, `Vinewafer Sheaf`, `FireBreatherGlandPaste`, `HEB`, `Axe`, `angry`, `Angry`... O código do jogo busca pela chave em inglês.
- **Listas de IDs** (o validador exige igualdade): `elements.*.@professions` (são chaves de `professions`), `tombstones.*._failureredirect`, `extradimensional.cultSymbols` (códigos CP437), `digits`, `bigNumbers` (só referências). Se aparecer outra string que é obviamente um ID/caminho, deixe igual e avise.
- **Fichas dentro do texto** (o validador compara cada uma): `=spice:...=`, `=^:...=`, `=var=`, `=f1=`, `=item.a=`, `=pronouns...=`, `=spice.entity:...=`, `=text|initLower=`; `{{W|...}}`/`{{emote|...}}` (só o texto depois do `|` pode mudar, e `*sons*` como `*blub*`, `*CAAW*` se mantêm); `&y`/`^k`; `[x3]` no início (peso do sorteio); `~`; `\n`.
  **Exceção do validador:** o sufixo `|article` (e `|a`/`|A`) pode **mudar de ficha** (ex.: sair do adjetivo e ir para o substantivo); o nó, os demais modificadores (`|pluralize`, `|capitalize`...) e o nº de fichas continuam estritos.
  Dentro de uma ficha `=...=` nada muda (nem pós-processador `|article`, `|pluralize`, `|title`, `|capitalize`, `|initLower`...). Pode **mudar a ficha de lugar** na frase.
- Referências a nós: o texto `spice:instancesOf.disparaged` etc. dentro de `=...=`.

## O que traduzir
Todo o resto: os valores de texto das listas e dos campos. Mantenha: **mesmo nº de elementos** em cada lista (dá para repetir sinônimos para manter a conta), mesma ordem, mesmas quebras `\n`, espaços nas pontas e a capitalização inicial (o texto é fragmento de frase; "he" → "ele", não "Ele"; começo de frase continua maiúsculo).
Strings que ficam iguais de propósito (ex.: `Ok`): uma por linha em `trabalho-spice/_iguais-ok.txt` (a sessão gerente cria o arquivo).

## Gramática: o texto é montado pelo jogo, pense no encaixe
Os fragmentos são concatenados em frases com `=^:chave.!random=`. **Antes de traduzir uma lista, procure onde ela é usada** (`grep -rn "nounsPlural" trabalho-spice/` ou o nome da chave) e veja o encaixe.

0. **Marcadores `o(a)`, `um(a)`, `do(a)`, `no(a)`, `ao(à)`, `pelo(a)`, `este(a)`...** (0.3.4): o jogo resolve em tempo de execução pelo **gênero e número da PRÓXIMA palavra** do texto final ("um(a) relíquia" -> "uma relíquia"; "do(a) Taverna do Salobro" -> "da Taverna do Salobro"). Escreva sempre o marcador colado ao sorteio que vem depois; não escreva "um(a)" no fim de uma string cujo próximo texto não vem logo a seguir. O gênero é adivinhado pela terminação (-a, -ção, -dade, -gem... feminino; o resto masculino, com exceções conhecidas); nomes próprios usam a 1ª palavra ("Taverna" -> feminino). Plural: palavra terminada em -s.
   **Contrações:** não precisa escrever "da/na/pelo": escreva "de a", "em o", "por o", "a a" e o jogo contrai ("de a prática" -> "da prática"; "a a" -> "à"). "para o" fica como está.
1. **Artigos.** `|article` sai **um/uma** pelo gênero da 1ª palavra do texto sorteado (regra de `GUIA-FASE2.md`). Em português o adjetivo vem depois do substantivo, então ponha o `|article` na ficha do **substantivo** e reordene: `=^:adjectives.!random|article= =^:nouns.!random=` vira `=^:nouns.!random|article= =^:adjectives.!random=`. Um "a/an" escrito fora de ficha, colado a um sorteio (`a =var=`), vira `um(a)`: reformule para frase sem artigo ("com =^:nouns.!random= em cada mão") ou ponha `|article` na ficha. "o/a/the" definido colado a sorteio: reformule (plural, "de", sem artigo); não há `|artigo definido` por enquanto.
2. **Gênero e número do adjetivo.** Adjetivo sorteado com substantivo qualquer não concorda. **Convenção:** em listas de adjetivos que o jogo combina com substantivos variados, use **adjetivos invariáveis em gênero** (-e, -ante/-ente, -al, -ar, -vel: "brilhante", "antigo" não) ou o complemento "de + material/qualidade" ("de vidro", "de cristal"). Em listas onde o substantivo e o adjetivo moram **na mesma string** (ex.: "transparent visage") concorde normalmente.
3. **Plural.** Mantenha `|pluralize` e escreva o **singular** em português; o jogo pluraliza. `nounsPlural` é lista própria: escreva o plural de cada um, na **mesma ordem** do `nouns` irmão; palavras que não variam repetem.
4. **Pronomes sorteados** (`pronouns.subject/object/possessive`): `ele/ela`; `him/her` → `ele/ela` (use preposição antes: "com ele/ela"); possessivo "dele/dela", e não "seu". Reformule a frase para o pronome funcionar nos dois gêneros.
5. **Pronomes e nome da entidade** (0.3.4: agora funcionam em PT): `=spice.entity:subjectPronoun=` sai **ele/ela/eles**, `objectPronoun` **ele/ela/eles** (forma tônica, use depois de preposição: "com =spice.entity:objectPronoun="), `possessivePronoun` **dele/dela/deles** (vai **depois** do substantivo: "o reflexo =spice.entity:possessivePronoun=", não "seu reflexo"), `reflexivePronoun` "ele mesmo/ela mesma". `=spice.entity:name=` é o nome; `=spice.entity:name|'s=` sai "de Fulano" (já traz o "de": escreva "a vida =spice.entity:name|'s=", sem "de" antes). Não mude as fichas; reescreva a frase em volta (sujeito oculto: o verbo concorda com ele/ela).
6. **Verbos que o jogo concorda (0.3.4).** Quando o sujeito é sorteado e o verbo vem de uma lista (`commonPhrases.love`, `abhor`, `reverence`...), escreva a lista no **infinitivo** ("prezar", "desprezar") e, na frase, aplique o pós-processador de pessoa: `=spice:commonPhrases.love.!random|v3s=` ("preza"), `|v3p` ("prezam"), `|v1s` ("prezo"), `|v1p` ("prezamos"). Só a 1ª palavra é conjugada ("prestar homenagem a" -> "presta homenagem a"). Para `=verb:descobrir=` solto numa frase com "nós", use o parâmetro de pessoa: `=verb:descobrir:1p=` ("descobrimos"); valores `1s 1p 3s 3p`. Sem parâmetro continua 3ª pessoa do singular. Irregulares comuns são tratados (ser, ter, ir, vir, fazer, dizer, poder...).
7. **Tempo verbal:** narrativa em passado simples (pretérito perfeito), como o inglês. Imperativos e diálogos de quests: "você".
8. **`|title`** capitaliza cada palavra; em PT (0.3.4) preposições e artigos no meio (de, da, do, e, o, a...) ficam minúsculos: "Pequenino de Espelho". **`|capitalize`/`|initLower`** continuam.
9. **Termos do jogo** (Qud, facções, itens, criaturas): use o `GLOSSARIO.md` e os nomes já traduzidos em `trabalho/`.
10. Estilo: tom do original (arcaico, poético, às vezes jocoso). Não explique, não encurte, não some informações. Piadas: adapte, preservando o sentido.

## Chaves que o código procura em inglês (ficam, só os valores mudam)
`elements` (`glass`, `jewels`...), `professions.*`, `itemTypes.*` (`Axe`, `ShortBlade`...), `friendOrFoe.*` (siglas de facção), `textFilters.*`, `temperaments.*`, `tombstones.*`, `villages.*`, `quests.*`, `history.*`, `cooking.terrain.*`, `cooking.recipeNames.ingredients.*` (nomes de blueprint do ingrediente, como `Vinewafer Sheaf`; ver `propostas/spice-plano.md`, risco 2).

## Pendências conhecidas
- `=item.a=` e similares dependem dos replacers de item do GUIA-FASE2; mantenha a ficha.
- Comentários `//` do original ficam em `trabalho-spice/_comentarios.txt` e não vão para o mod.

**Verbo traduzível:** o parâmetro do verbo em `.verb:x`, `.does:x` e `=verb:x=` pode ser traduzido (`=item.verb:were=` → `=item.verb:ser=`). O resto da ficha (sujeito, prefixo, pessoa `:1p`, `|pós-processadores`) continua estrito.
