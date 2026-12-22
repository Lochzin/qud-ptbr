# Propostas da sessão qud-strings-a (Strings.p01–p04: menus, interface, tutorial, história gerada)

Nomes de perícias/mutações seguem `propostas/qud-regras-nomes.md` (Raio Congelante, Saber dos Ermos, Funilaria, Perícias...).

## Interface (convenções usadas)

| Inglês | PT-BR | Nota |
|---|---|---|
| tooltip | dica | "comparar dicas" |
| bump attack | ataque de esbarrão | tutorial: "Ataque o urso esbarrando nele" |
| Look (modo) | Olhar / modo Olhar | |
| keybind / bind / unbind | atalho / atribuir / desatribuir | |
| gamepad / controller | controle | |
| build (montagem de personagem) / build code / pregens | montagem / código de montagem / Prontos | |
| world seed | semente do mundo | |
| equipment set / paperdoll | conjunto de equipamento / boneco | |
| schematic | esquema | Funilaria |
| Bit Locker | Armário de bits | |
| owned by you / owned by someone else | seu / de outra pessoa | |
| Ended Runs / Daily / leaderboard | Partidas encerradas / Diário / ranking | |
| tombstone file | arquivo da lápide | |
| checkpoint | checkpoint | mantido (termo de jogo) |
| Sort / Sort Mode | Ordem / Ordenação | |
| Toggled on/off | Ligada / Desligada | |
| astrally tethered | presa ao astral | habilidade desativada por distorção de realidade |
| lbs. | lbs. | mantido; o jogo usa libras e o glifo `#` |
| drams (moeda) | dracmas | glossário |
| Compute Power (CP) | Poder de Computação (CP) | sigla mantida |
| License Tier | Nível de Licença | cibernética |
| Morphotype | Morfotipo | |
| Physical/Mental Defect | Defeito físico/mental | |
| RANK n/10 (mutação) | GRAU n/10 | |
| Wound levels: Badly Wounded / Wounded / Injured / Fine / Perfect | Gravemente ferido / Ferido / Machucado / Bem / Perfeito | |
| (não orgânico) Badly Damaged / Damaged / Lightly Damaged / Undamaged | Muito danificado / Danificado / Levemente danificado / Intacto | |
| QUIT / ABANDON / RETIRE / END GAME (texto digitado para confirmar) | SAIR / ABANDONAR / APOSENTAR / FIM DE JOGO | O popup mostra `=abandonConfirm=`/`=prompt=` com o mesmo valor traduzido. "Core Abandon Confirm" tem 'ABANDON' fixo no texto: traduzi para 'ABANDONAR' para casar. **Testar no jogo** se a comparação usa a string traduzida. |

## Direções (Strings.p03)

| Inglês | PT-BR |
|---|---|
| north/south/east/west, NW... | norte/sul/leste/oeste, noroeste, nordeste, sudoeste, sudeste |
| up / down / here / somewhere | cima / baixo / aqui / algum lugar |
| northward... upward | para o norte... para cima |
| below / above / from below / from the X | abaixo / acima / de baixo / do X |
| short: N S E W NW NE SW SE U D | N S L O NO NE SO SE C B |

## Calendário e história

| Inglês | PT-BR | Nota |
|---|---|---|
| BR / AR (Before/After Resheph) | **AR / DR** (antes/depois de Resheph) | Strings.p02 #113–114. Livros e outras strings que citem "1000 BR" devem seguir. Gerente decide |
| Kesil / Shemesh / Earth / Levant / Olive / Nil Face (máscaras) | Face de Kesil / Face de Shemesh / Face da Terra / Face do Levante / Face da Oliveira / Face Nula | Kesil = Órion (heb. *kesil*); Shemesh = sol (heb.). Nomes hebraicos mantidos |
| Fossilized Saads | Saads Fossilizados | |
| the Above (Resheph) | o Altíssimo | |
| Ghost-in-Cerulean | Fantasma-em-Cerúleo | |
| Coiled Lamb (of Baetyls) | Cordeiro Enroscado (dos Baetyls) | |
| Cult of the Coiled Lamb | Culto do Cordeiro Enroscado | |
| Mark of Death | Marca da Morte | |
| kith and kin | parentes e aderentes | expressão idiomática; categoria do diário "Parentes e Aderentes" |
| Starfarer's Quay, Moon Stair, Girsh Nephilim, Rust Wells, svardym, galgal, shomer, Yd Freehold | **[EN]** | nomes próprios/inventados |
| Jeweled Dusk / Beetle Moon | Crepúsculo Joiado / Lua do Besouro | nomes de dia/mês do calendário; alinhar com quem traduzir o calendário |
| Ut yara Ux | **[EN]** | festival |
| apple matz | matz de maçã | |
| Ape Saad Oboroqoru | Saad Símio Oboroqoru | |
| Many Eyes (galgal) | Muitos Olhos | |
| Becoming Nook | Nicho do Devir | "becoming" no sentido filosófico (devir). Categoria "Ruínas com Nichos do Devir". Alinhar com itens |
| recoiler | **recoiler** | mantido; alinhar com qud-itens |
| Ospreys/harriers/owls/condors/strixes/eagles/rukhs (caçadores psíquicos de Ptoh) | águias-pescadoras / gaviões / corujas / condores / estriges / águias / rocs | *strix* (lat., ave noturna agourenta) → "estrige" (dicionarizado); *rukh* (persa) → "roc" (forma corrente em PT) |
| psychic glimmer | brilho psíquico | |

## Títulos de heróis (Naming, Strings.p04 #405–461)

Traduzidos no masculino: Rastejador, Golias, Patriarca, Racha-Crânios, Morde-Corações, Bebe-Almas, Chifre-Fendido, Clã Língua-Branca, Coleciona-Crânios, Rei-das-Cavernas, etc. Clãs goatfolk: "Clã Hotur/Íbex/Sol/Yr/Mnim".

## Pendências e ressalvas para a gerente

1. **Strings.p03 #122 e #127** (`MakeAndList/MakeOrList NoSerialComma Separator`, valor = um espaço " "): deixei com `▶`. A tradução correta é o próprio espaço, mas `validar.py` acusa "tradução vazia" (`trad.strip()`). Sugiro o validador aceitar quando o original também é só espaço; aí basta tirar o `▶`.
2. **Strings.p01 #229** (`=friendsOnly.if:(friends only)=`): o texto "(friends only)" está dentro da variável; ficou em inglês (o validador exige variável idêntica).
3. **Gramática inglesa não marcada como FASE2** pelo `listar.py`, mas que depende dela (traduzi a moldura e mantive a variável; o resultado pode sair misto):
   - `|'s` (possessivo inglês): p02 #96, 126, 133, 135, 164, 195, 196, 202, 204, 265; p03 #30; p04 #374. Saída do tipo "de Resheph's".
   - `|article`, `withIndefiniteArticle`, `withDefiniteArticle`, `titleCaseWithArticle`: artigos ingleses (p02 ForgeItem/BattleItem, p03 BecomesKnownFor, p04 quests).
   - `spice.entity:subjectPronoun` / `objectPronoun`, `=immigrant.they=`: pronomes; sem pronome PT a frase fica "He venceu".
   - `=coinflip.if:the =`, `=liberate.if:liberate:subjugate=`, `=success.if:made:failed=`, `=isHigh.if:high:low=`, `=locked.if:Unlock:Lock=`, `=step.optional.if:Optional...`: palavras inglesas dentro da variável.
   Sugestão: incluir `subjectPronoun|objectPronoun|\|article|'s|WithArticle|IndefiniteArticle|DefiniteArticle|\.they\b` no regex FASE2 e revisar estes trechos junto.
4. Os textos gerados de história (p02/p03) recebem frases do `spice` (outros arquivos). Concordância de gênero ficou com "o(a)/um(a)" onde o substantivo vem do spice.

## 2ª leva (p05–p09)

Termos/escolhas: Glotopodridão, Canela-de-Ferro, Monocromia (reuso de qud-livros); "dica" (tooltip); "posto" (rank); "minadouros" (weeps); Esfíncter de Sentina; calendário mantido (Nivvun Ut etc.); períodos do dia: Zênite da Lua do Besouro, Lua do Besouro Minguante, Os Baixios, Aurora da Colheita, Sol de Sal Crescente/Alto/Minguante, Pós-sol, Crepúsculo Joiado, Hora Zero. Nomes de status do Techscan (ex.: ForceEmitter, GasDispersal) mantidos em inglês (identificadores técnicos sem espaço). Soneto de Eskhind traduzido como fragmentos encadeados após "Quando".

Deixados com ▶ (gramática inglesa/verbo/adjetivo avulso — FASE2):
- p05: 110, 184, 210, 280, 387, 388, 548
- p06: 7, 86, 98, 222, 223, 300, 347, 348, 350, 351, 355, 357, 362
- p07: 74 (ordinal), 116, 172, 201, 202, 218, e Itis/itself/.t (Bed/Chair/portões)
- p08: verbos/adjetivos soltos (flaming, graffitied, icy, harvest, found), `Itis`, `Doesly`, `itself`
- p09: verbos (reflect, power skate, rocket jump, whiz), adjetivos de Mod* (airfoil, beamsplitter, cybrid, drum-loaded…), Liquid smear/stain, `itself`, `Doesly`

## FASE2 (p01–p07) — construções que o guia não cobre / decisões
Traduzidos todos os trechos de `--fase2-coberta`, exceto os que o validador recusou (ficaram com ▶):
- p05: "Your reputation with ... =amount.sign:decreased:increased=..." (parâmetros em inglês dentro de variável comum); `=subject.Doesly:gently:shake=` (Doesly não aceito; guia pede `Does:...:adverb:...`).
- p06: `=subject.Their= =part.name= =part.isPlural:bear:bears=` (2 trechos: `Their` capitalizado não é aceito; só `.their`); `=isNew.if:new :=` (p06 #98, parâmetro em inglês).
- p07: `=subject.ternaryVerb#positive:gain:lose:afterpronoun=` (4 trechos de ganho de nível: ternaryVerb não está na tabela).
Pedidos ao C#:
1. Aceitar `Their`/`Doesly` (ou documentar equivalente) e `ternaryVerb`.
2. `=x.sign:decreased:increased=`/`=x.if:new :=` com parâmetros traduzíveis.
3. `=object.poss#back=` mantido (saída incerta em PT); `=subject.it.is=` não flexiona gênero ("é quebrado" vs "quebrada"): evitei adjetivos de gênero com reescritas ("sem reação", "em pedaços", "vítima de").
4. Possessivos antes de substantivo de gênero variável (`=subject.Possessive= =part.name=`): sem solução; usei `possessiveAfter` e, para o jogador, `possessive:f/:p`.
5. Verbos pronominais: "se =subject.verb:libertar=" (partícula fora do replacer, como pede o guia).
6. Contrações com `=x.de.the.name=`/`=x.em.the.name=`/`=x.por.the.name=` usadas também após substantivo ("embaixo do guarda", "vindo de baixo do guarda") em direções (p03 #367–381).
Unidades: dracma (`pluralize:dracma`), covil/covis explícito, grau/graus (rank).

## FASE2 segunda rodada (p01–p13 + Conversations) — pendências e decisões

**Ainda com ▶ e coberto pelo `listar`:** p08 #314 (`=min.range: to #max=%`): o parâmetro ` to #max` é inglês e o validador exige igualdade nele. Pedido ao C#: aceitar parâmetro traduzível em `.range:` (ex.: ` a #max`).

**Parâmetros inglês em seletores que o validador NÃO deixa traduzir (mantidos em inglês):** `semantic:Plank:plank`, `semantic:Fiber:strip`, `semantic:FiberMaterial:bark`, `semantic:HardMaterial:bone`, `fragment:Skin:skin` (p13 #98–106). Se o jogo usar o valor padrão (sem semântica da planta/animal), sai inglês.

**Para conferir no jogo (palpites):**
- `=object.tag:FallPreposition:down=` (p12 #92) – o valor `down` é inglês; só dá para ver o resultado no jogo.
- `=subject.Does:aproveitar= ... =subject.their=` (p12 #21): original tinha 2x `their`; usei 1x após o substantivo ("ao ataque dele/seu").
- Gerúndio de `=autoActDescription=` em "então você se contém (…)" (p06 #358–361).
- `=verb.pastTense=` no pretérito de 3ª pessoa em falas do jogador (p04 #378: "Está feito: tocou o X"); `=verb.pastParticiple=` em "Eu ainda não tenho …" (p04 #379) – depende da saída real.
- `=subject.Their= =part.name= =part.isPlural:ostentam:ostenta=` (p06 #438/439): para jogador sai "Seu braço", para terceiros não sei onde ficam "dele/dela".
- p05 #121 virou "O item =object.name= =subject.the.name's= cai no chão." (o original começa com `The.name's` e `object.name` não aceita `The`).
- p08 #109/p12: usei "membro (=part.ordinalName=)" para evitar gênero; p09 #282 `=subject.does:estar=` (era `does:are`).
- Livro de receitas (p12 #337): perdi o "Chef" ("=genericName= =chefName|'s=" → "Livro de Receitas de Fulano").
- `=subject.poss:em#back=` (p05 #387: "em suas costas / nas costas dele").
- Conversas mopango: usei "tu/ti" (singular) e "vós" (plural) em `=ifplayerplural:vós…:tu…=` (plural primeiro); falas fixas na 3ª pessoa ("Viva e beba", "Compreenda", "Aprenda bem") como as linhas já traduzidas.
- p11 #337/346 (`|'s` em "Chef =chefName|'s=" ) e p02 `|'s` com ordem PT: substantivo antes ("o túmulo =x|'s=").

**Arquivos em LF (não CRLF) no `trabalho/`:** `Strings.p11.xml`, `Strings.p12.xml`, `Strings.p13.xml` (0 `\r\n`; os originais têm CRLF). Não mudei a quebra de linha; confira se algum passo anterior (outra sessão/ferramenta) a perdeu.
