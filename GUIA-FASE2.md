# Guia FASE2: traduzir trechos com gramática automática

Para sessões tradutoras (sem C#). Os replacers pt-BR estão em `extras/Gramatica*.cs`; o jogo os usa quando o idioma é pt-BR. Você escreve a frase em português e troca o replacer inglês pelo equivalente da tabela. **Leia `GUIA.md` antes.**

## Fluxo
1. `python -I -X utf8 ferramentas/listar.py ARQUIVO --fase2-coberta` lista só os trechos FASE2 cujos replacers já existem (os outros ficam com ▶).
2. Traduza, apague o `▶`, e rode `python -I ferramentas/validar.py ARQUIVO`. Em trechos FASE2 o validador **aceita trocar** variáveis gramaticais (`.t` → `.the.name`), desde que o novo replacer esteja na lista abaixo. Variáveis comuns (`=name=`, `=amount=`, `=commandKey:...=`), shaders, `~`, cores continuam exigindo igualdade.

## Tabela: inglês → português
O alvo (`subject`, `object`, `target`, `pronouns`, `player`…) fica igual; só o replacer muda.

| Inglês no original | Escreva | Resultado |
|---|---|---|
| `=object.the.name=`, `=object.t=` | igual (`.t` = `.the.name`) | "a espada", "Tam", jogador: "você" |
| `=subject.T=`, `=subject.The.name=` | igual | início de frase capitalizado: "A espada" |
| `=object.a.name=`, `=object.an=` | `=object.a.name=` (troque `.an`) | "uma espada" |
| `of =object.the.name=` | `=object.de.the.name=` (sem escrever "de") | "da espada", "do guarda" |
| `in/at =object.the.name=` | `=object.em.the.name=` | "na espada" |
| `to =object.the.name=` | `=object.a.the.name=` | "à espada", "ao guarda" |
| `by =object.the.name=` | `=object.por.the.name=` | "pela espada" |
| `=subject.T= =verb:hit= =object.t=!` | `=subject.T= =verb:acertar= =object.the.name=!` | "O guarda acerta a espada!" |
| `=subject.verb:turn=` | `=subject.verb:virar=` | **infinitivo** no parâmetro; sai 3ª pessoa: "vira" / plural "viram" |
| `=verb:stare=` (sem sujeito) | `=verb:encarar=` | sempre singular ("encara") |
| `=subject.Does:flush=` | `=subject.Does:corar=` | nome + verbo: "O guarda cora" |
| `=subject.Does:click:adverb:merely=` | `=subject.Does:clicar:adverb:apenas=` | "O guarda clica apenas" (advérbio vai **depois** do verbo) |
| `=subject.it.does:go=` / `It.does` | `=subject.it.does:ir=` | "ele vai" / "Ele vai" |
| `=subject.it.is=` / `=subject.is=` | igual | "ele é"/"eles são" / "é" |
| `=pronouns.subjective=`, `Subjective`, `=subject.it=`, `.they` | igual | ele / ela / eles / elas (jogador: você). Com maiúscula: "Ele" |
| `=pronouns.objective=`, `.them` | igual | ele/ela (forma tônica; evite "o/a/lhe") |
| `=pronouns.reflexive=` | igual | "si mesmo/mesma" (jogador: "você mesmo") |
| `=pronouns.possessive=`, `.their`, `.its`, `possessiveAdjective` | veja nota abaixo | jogador: **seu**; outros: **dele/dela/deles/delas** |
| `=n.pluralize:item=` | `=n.pluralize:item=` com a palavra em PT | 1 → "item"; senão "itens" |
| `=n.pluralize:mouse:mice=` | `=n.pluralize:rato:ratos=` | forma explícita (sing:plural) |
| `=n.things:item=` | `=n.things:item=` | "1 item" / "3 itens" |
| `=x.ifPlural:were:was=` | `=x.ifPlural:eram:era=` | **primeiro o plural, depois o singular** |
| `=x.ifPluralOrStack:...=` | igual (plural:singular) | |
| `=n.isplural:a:b=` | igual (plural:singular) | |
| `=player.formalAddressTerm=`, `personTerm`, `immaturePersonTerm`, `offspringTerm`, `siblingTerm`, `parentTerm` | igual | amigo/amiga, homem/mulher, menino/menina, filho/filha, irmão/irmã, pai/mãe |
| `=player.apparentSpecies=` | igual | "humano", "humano mutante" (outros ficam em inglês) |

### Possessivos (cuidado com a ordem)
- Jogador: `=subject.possessive=` vira "seu"; no feminino/plural use os parâmetros: `=subject.possessive:f=` "sua", `:p` "seus", `:f:p` "suas". Vem **antes** do substantivo: "`=subject.possessive:f=` espada".
- Terceiros: "dele/dela" vai **depois**: "a espada `=subject.possessive=`". Se o mesmo texto serve para jogador e terceiros, use `=subject.possessiveAfter=` depois do substantivo ("os olhos `=subject.possessiveAfter:p=`" → "os olhos seus" / "os olhos dele"); aceite o estilo um pouco formal.
- `'s` em inglês ("=subject.the.name's= sword"): agora coberto (lote 4): `=subject.the.name's=` / `=name's=` / `=t's=` saem **"do guarda" / "de Mehmet"** (de + artigo + nome, jogador: "de você"). Escreva depois do substantivo: "a mente `=subject.the.name's=`". Equivale a `=subject.de.the.name=`.

### Escreva SEMPRE o verbo no infinitivo
`=subject.verb:acertar=`, não "acerta". Verbo pronominal: escreva a partícula fora do replacer (`=subject.verb:encolher= -se`) ou reformule. Locução: só o primeiro verbo é conjugado (`=verb:olhar fixamente=` → "olha fixamente").

## Limites conhecidos
- **Verbo sem sujeito** (`=verb:x=`): sempre 3ª pessoa do singular.
- **Gênero do artigo de objetos é adivinhado** pela 1ª palavra do nome em português (terminações + exceções). Erra em palavras raras. O nome PT deve **começar pelo substantivo** ("espada longa", não "longa espada"). Criaturas usam o gênero do jogo.
- Parâmetros `withTitles`, `asIfKnown`, `single`/`long` parciais: só `long` e `single` são tratados; os outros são ignorados.
- Pilhas ("3 espadas") e nomes próprios saem **sem artigo**.
- Capitalização: use a variante maiúscula do replacer (`T`, `The.name`, `Subjective`, `It.does`, `Possessive`...) para início de frase.


## Lote 4 (novo, ainda NÃO testado no jogo): mais padrões
| Inglês no original | Escreva | Resultado |
|---|---|---|
| `=subject.Doesly:gently:shake=` | `=subject.Doesly:gentilmente:sacudir=` | advérbio **primeiro**, verbo (infinitivo) depois; sai "O guarda sacode gentilmente" |
| `=subject.Doesly.if:adv:verbo#cond=` | igual (adv, verbo) | sem advérbio quando a condição é falsa |
| `=subject.ternaryVerb#positive:gain:lose:afterpronoun=` | `=subject.ternaryVerb#positive:ganhar:perder:afterpronoun=` | 1º verbo se verdadeiro, 2º se falso; conjugado (infinitivo no parâmetro) |
| `=subject.Does#verb=` / `=subject.verb#verb=` | igual | o verbo vem de uma variável (já em infinitivo no texto traduzido): "O guarda acerta" |
| `=verbo.thirdPerson=` | igual | infinitivo → 3ª pessoa do singular |
| `=verbo.pastTense=` | igual | infinitivo → pretérito perfeito 3ª sing. ("acertou"); irregulares só os comuns |
| `=subject.thisCreature=` / `.ThisCreature` | igual | "esta criatura" / "estas criaturas" / jogador: "você"; maiúscula no início |
| `=subject.This=`, `=pronouns.This=`, `=subject.that=` | igual | este/esta/estes/estas e aquele/aquela...; pelo gênero do objeto |
| `=x.the.name's=`, `The.name's`, `name's`, `t's`, `a.name's` | igual (depois do substantivo) | "do guarda", "de Mehmet", "de você"; `a.name's` = "de um guarda" |
| `=dono.the.name's.item#item=` | igual | "a lança do guarda" / dono = jogador: "sua lança" |
| `=dono.its.item#item=` | igual | "a lança dele/dela" / jogador: "sua lança" |
| `=subject.poss#back=` | igual | "as costas dele" / jogador: "suas costas". Parâmetro opcional `:de` `:em` `:a` `:por` contrai: `=subject.poss:de#back=` → "das costas dele" |
| `=n.a.number=` | igual (ou use `=n=`) | só o número ("8"), sem "a/an" |
| `=n.cardinal.things:dracma=` | igual | algarismos + plural: "10 dracmas" (o inglês escreveria por extenso) |
| `=obj.an=`, `=obj.an:withTitles=` | igual ou `.a.name` | "um guarda" |
| `=obj.the.basename=` | igual | artigo + nome-base |
| `=obj.a.damage.source=` | igual | "um guarda" / "você" (escreva "por" antes) |
| `=obj.refname:withIndefiniteArticle=` | igual | nome de referência, com artigo se o parâmetro pedir |
| `=texto.pluralize#n=` (string) | igual | plural em PT se n ≠ 1 |
| `=x.isPlural:a:b=` (objeto) | igual | **plural primeiro**, singular depois |
| `\|article` (pós-processador) | igual | acrescenta "um/uma" na frente (gênero adivinhado pela 1ª palavra) |
| `\|'s` | igual | vira "de X"/"do X": use quando o texto seguinte é o substantivo ("o túmulo =x\|'s=") — **ordem PT: substantivo antes** |
| `\|pluralize` | igual | plural em PT de cada palavra até a 1ª preposição |
| `\|a.to.an` | pode deixar | não faz nada em PT |
| `=mostHatedFaction.t=` | **`=mostHatedFaction=`** (nome sem artigo) | escreva você a preposição/artigo: "dos =mostHatedFaction=". O validador aceita a troca |

### O `#x` é um argumento, não texto
`=subject.poss#back=`: `back` é o **nome de um argumento** que o jogo passa àquela mensagem (nunca o traduza nem o invente). Sem esse argumento a frase fica crua, igual no inglês. Copie o `#x` do original sem alterar. `|'s` e `name's` mostram só o nome, sem o título ("de Tam").

### Parâmetros traduzíveis (já aceitos pelo validador)
Nos seletores o motor só **escolhe um dos parâmetros**; o texto deles pode ser português. O validador só exige o **mesmo número de parâmetros**: `=amount.sign:diminuiu:aumentou=`, `=x.if:novo :=`, `=x.ifPlural:são:é=` (plural, singular), `=ifplayerplural:vocês estão:você está=`, `=x.isPlural:...=`, `ifAny`, `ifnot`, `ternary`. Escreva as formas de PT como texto literal (ex.: `=sameDirection.if:também ::=`).

### Direções (`to.the.direction`, `from.the.direction`, `to.its.direction#x`, `from.its.direction#x`)
Deixe **igual**: o motor monta com as strings traduzidas de `Strings.p03` (norte, "para o norte", "do sul"...). Não testado ainda; veja `propostas/gramatica-teste-4.md`.

### Etiqueta `IndefiniteArticle` e contextos `(verb gerund)`
Não são mais FASE2: `<tag Name="IndefiniteArticle" Value="a">` → `um`/`uma` (conforme o gênero do nome PT); `autoActDescription (verb gerund)` é só texto ("explorando").

## NÃO traduza ainda (≈90 linhas bloqueadas; lista e contagem em `propostas/gramatica-cobertura.md`)
Mantenha o `▶` (o `listar.py --fase2-coberta` já os esconde):
- `entity:` com **pronomes** (`entity:subjectPronoun`, `objectPronoun`, `possessivePronoun`, `reflexivePronoun`) — histórias geradas: o gênero da entidade vem de uma API que não conseguimos ler sem decompilador. (`entity:name`, `region`, `governor`... funcionam; só os pronomes não.) Reescreva sem pronome só se a frase ficar natural.
- `terrain.t`, `the.faction`, `the.location.of`, `a.or.cardinal.names#x`, `a.or.x.things#x`, `a.or.stack.name`, `a.or.the`, `the.or.a.name` com objeto, `pluralize.word`, `descriptiveCategory`, `this.category`, `this.them`, `a.cookingIngredientName`, `article|spaceAfter` (a variável `article` é inglesa), `name|plural|possessive`, `semantic:...`.
- atributos `*Verb=` (PassByVerb etc., verbo solto).

## 0.3.4: pessoa explícita em `=verb:x=` sem sujeito
`=verb:descobrir:1p=` -> "descobrimos"; parâmetros `1s` (eu), `1p` (nós), `3s`, `3p`; sem parâmetro: 3ª do singular. Pós-processadores `|v1s |v1p |v3s |v3p` conjugam a 1ª palavra (infinitivo) de qualquer ficha (`=spice:...!random|v3s=`). Contrações ("de a" -> "da") e marcadores `o(a)`/`um(a)` são resolvidos pelo jogo no texto final: veja GUIA-SPICE.md.
