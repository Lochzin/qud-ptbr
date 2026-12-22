# Plano da gramática PT-BR

Princípio: **a frase fica em PT-BR no XML, e os replacers pt-BR (C#) montam artigo, concordância e conjugação.** Meta é reutilizar os mesmos `=subject.The.name=`, `=subject.verb:hit=` etc., sem mudar o texto-fonte, trocando só o que está em volta. Onde o replacer não bastar, reescrevemos a frase inteira com variáveis simples.

## 1. Artigos e contrações
Replacers novos/sobrescritos (todos em `extras/Gramatica.cs`):
- `ptDef` → o / a / os / as (ou "" se nome próprio ou jogador).
- `ptIndef` → um / uma / uns / umas.
- `the.name` / `The.name` / `a.name` / `A.name` (sobrescritos): artigo + nome, **concordando em gênero e número com o objeto**.
- Contrações, sem pós-processador: replacers com a preposição embutida, parametrizados pela preposição: `=object.de.name=` (do/da/dos/das), `em` (no/na/nos/nas), `a` (ao/à/aos/às), `por` (pelo/pela/pelos/pelas), `para` (para o...: sem contração). Chaves: `de.the.name`, `em.the.name`, `a.the.name`, `por.the.name`. Evitam o problema "de =object.the.name=" → "de o espada". Também `ptDe`, `ptEm`, `ptA`, `ptPor` (só artigo contraído).
- `the.name's` (inglês "João's sword") → em PT vira "de" + nome: replacer `the.name's` retorna "do/da X" e o texto-fonte deve ficar "=possessor.the.name's= =item.name=" → "a espada do Barathrum"? Ordem muda (possuído antes). Decisão: nas frases com `'s`, reescrever a frase com `=possessor.de.the.name=` depois do possuído. O `'s` isolado é só ~100 casos.
- Nomes próprios (`HasProperName`) e jogador: sem artigo. Para o jogador, sujeito = "você" (cap. "Você").
- "A/The" no início de frase: replacers com `Capitalization = true` capitalizam automaticamente (`The.name`, `A.name`).

## 2. Gênero de objetos/criaturas (o inglês não tem)
Ordem de decisão, do mais para o menos confiável:
1. **Tag `Gender` do blueprint** (`GetGender()` já respeita): criaturas com gênero (aldeões, "Mehmet") continuam via `Genders.xml`.
2. **Tabela por blueprint** (`extras/GenerosPT.xml`, a criar na etapa 2): `blueprint → m|f|mp|fp`. Gerada por script a partir das traduções de `trabalho/` (o nome PT-BR já dá a pista): extrai a 1ª palavra/ substantivo núcleo de cada `DisplayName` traduzido e classifica.
3. **Heurística por palavra núcleo** (já no protótipo): o núcleo do nome PT é geralmente a **primeira** palavra ("espada longa", "caçador de tesouros"; adjetivos vêm depois). Terminações: `-a`, `-ção/-são`, `-gem`, `-dade`, `-ez`, `-ice`, `-tude` → feminino; demais → masculino; dicionário de exceções (mão, tribo, dia, mapa, problema, planeta, clima, sistema, tema, cometa, poema, programa → ajusta).
4. **Incerto** (palavra desconhecida): masculino (padrão do PT para genérico) — nunca "um(a)". Registrar nos logs (`Player.log`: "[QudPTBR] gênero incerto: X") para fechar a tabela com dados reais.
5. Plural: `Object.IsPlural` (também stacks). Para pilhas ("3 espadas"), o `DisplayName` já traz número; usar `ifPluralOrStack`.

Isso requer manter **nomes em PT começando pelo substantivo** (já é a convenção do glossário). Itens com prefixo de qualidade (`{{w|cobre}}`) ficam depois do substantivo: "espada de cobre".

## 3. Plural
- `pluralize` com string (`=x.pluralize:dram=` etc.): **PT-BR**: parâmetro já em PT; regras: vogal → `-s`; `-m` → `-ns`; `-ão` → `-ões` (exceções: mão→mãos, irmão→irmãos, cidadão→cidadãos via dicionário curto); `-r`/`-z` → `-es`; `-al/-el/-ol/-ul` → `-ais/-éis/-óis/-uis`; `-il` → `-is`; `-s` (oxítona) → `-es`, paroxítona inalterada. Parâmetro 2 sobrescreve (forma irregular fornecida na frase).
- `ifPlural:a:b`, `ifplayerplural`, `isplural`, `things:item` (`=n.things:item=` → "3 itens"): reusar nativos, trocando pluralizador (`things` chama `Grammar.Pluralize` inglês → sobrescrever em C#).
- Números por extenso: sobrescrever `Translator.Provider.Cardinal/Ordinal` (etapa posterior).

## 4. Conjugação (`verb`, `Does`)
O XML-fonte tem `=subject.verb:hit=` com o verbo em **inglês, forma 2ª pessoa/plural** (`hit`). O motor decide: sujeito = jogador → "você hit", terceiros → "hits". Em PT escrevemos o **infinitivo** como parâmetro e C# conjuga:
- `=subject.verb:acertar=` → jogador: "você acerta" (3ª sing. pelo uso de "você"), 3ª pessoa singular: "acerta", 3ª plural: "acertam" (plural do sujeito via `IsPlural`).
- Duas formas, ambas **presente do indicativo**: forma-sing = 3ª sing (você e ele iguais: grande vantagem do PT-BR) e forma-pl = 3ª pl (`-m`). Conjugador regular por terminação (`-ar/-er/-ir`), mais **tabela de irregulares** (ser/estar/ter/ir/vir/pôr/dar/ver/poder/fazer/dizer/haver/ler/crer/rir, e ditongados em -ear/-iar com acento: "passeia", "odeia", "arqueia").
- Verbos pronominais ("encolhe-se"): usar parâmetro `:refl` para pospor "-se".
- `Does:verb`: = `The.name verb`. Mesmas regras.
- Pós-pronome (`:afterpronoun`) não se aplica ao PT; ignorar.
- Tempo passado (`pastTense`, ~6 ocorrências): particípio por regra (-ar→-ado, -er/-ir→-ido) + dicionário (feito, dito, visto, posto, aberto, escrito).
- Texto-fonte: **o tradutor escreve o infinitivo no parâmetro**. Isso é mudança no texto (não no código), em 600+ casos: aceitável porque o parâmetro de `verb:` é texto livre traduzível.
- Os 66 atributos `*Verb=` (PassByVerb, etc.) guardam verbo solto em inglês: traduzir como infinitivo e conjugar pelo mesmo conjugador (precisa saber em qual replacer o motor os usa; verificar na prática).

## 5. Possessivos e pronomes
- `possessive`/`Possessive`/`its`/`their` → **dele/dela/deles/delas** (via `Genders.xml`, já pronto) ou **seu/sua/seus/suas** para o jogador. Em PT o pronome possessivo concorda com a **coisa possuída**, não com o possuidor ("sua espada" vs "seu escudo"); como `=subject.possessive= =item.name=` conhece só o possuidor, usamos "dele/dela" (invariável quanto ao possuído) para terceiros. Para o jogador, **reescrever a frase** com "sua/seu" concordando com o substantivo que vem depois (a maioria das frases tem substantivo fixo). Onde o possuído varia, usar `=item.ptPoss=`, replacer que dá "seu/sua" conforme o gênero do item.
- `subjective`/`objective`/`reflexive`: `Genders.xml` (ele/ela/eles/elas; "se"/"si mesmo"). Objetivas clíticas (o/a/lhe) → sempre forma tônica "ele/ela", ou reescrever.
- `it.is` / `Itis` / `ItDoes`: "ele é" + gênero: `=subject.subjective= =subject.verb:ser=`.

## 6. Ordem das palavras / casos em que reescrever é melhor
- `=object.a.name=` após verbo transitivo: "um(a) X" funciona bem com `ptIndef`.
- `=x.to.its.direction#y=` ("to its north") → "ao norte dele": tratar com string replacers próprios: `to.the.direction` → "ao norte", `from.the.direction` → "do norte", `to.its.direction` → "ao norte dele(a)".
- Listas (`andList`): sobrescrever `Provider.MakeAndList` (usar "e", sem vírgula serial).

## 7. Etapas
1. (Esta) API + protótipo com replacers novos de baixo risco (`ptTest`, `ptDef`, `ptIndef`, `ptPlural`). Sem sobrescrever nada do jogo.
2. Teste do usuário (ver abaixo). Se compilar: ligar `Override=true` num replacer só (ex. `the.name`) com fallback ao comportamento original em caso de dúvida.
3. Conjugador (`verb`, `Does`) + tabela de gêneros + contrações.
4. Provider (números por extenso, listas, `ExtractArticle`) quando tivermos decompilador/assinaturas.
5. Traduzir os ~2.400 trechos FASE2 por grupo de replacer (ordem do inventário: `Does`, `the.name`, `possessive`, `verb`...).

## 8. Tamanho do problema (do inventário)
~2.413 linhas FASE2. Mais frequentes: `Does` (999), `the.name` (777), `possessive` (660), `verb` (607), `entity` (210 — histórico/spice, não gramática), `a.name` (196), `pluralize` (192), `them` (192), `subjective` (157+141)... Os 8 primeiros cobrem a grande maioria das linhas.
