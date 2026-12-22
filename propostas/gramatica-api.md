# API de gramática/localização de Caves of Qud (o que se sabe e o que não)

Fontes: wiki Localization:Replacers / Dynamic_Text / Strings; repo gnarf/caves-of-qud-example-language (só XML, **nenhum .cs, nenhuma doc de replacers**); `Assembly-CSharp.xml` (docs XML); nomes de tipo/strings extraídos de `Assembly-CSharp.dll`. Sem decompilador: assinaturas só onde o XML as mostra.

## 1. Como o texto dinâmico é processado (confirmado, wiki)
`=variavel.replacer#argumento:parametro|posprocessador=`
- Sem ponto: se existir argumento com esse nome é argumento, senão é replacer (ex. `=num=` usa `toString` implícito).
- Com ponto: o que vem antes do **primeiro** ponto é a variável (se existir); **todo o resto, pontos inclusos, é o nome do replacer**. Por isso `the.name`, `to.its.direction`, `it.is`, `a.or.cardinal.names` são nomes únicos.
- `:` = parâmetros literais. `#` = argumento extra (outra variável do contexto). `|` = pós-processador (roda sobre a string pronta).
- Nomes de variável/replacer/pós-processador **não se traduzem**. Alguns parâmetros são identificadores (`commandKey:CmdReload`, `color:C`), outros são palavras (`pluralize:dram`, `things:item`, `verb:hit`, `Does:flush`).

## 2. Registro de replacers por idioma (confirmado, wiki + XML + DLL)
```csharp
using XRL.World.Text.Attributes;
using XRL.World.Text.Delegates;
[HasVariableReplacer(Lang = "pt-BR")]          // só carrega com o idioma pt-BR ativo
public static class Gramatica {
    [VariableReplacer("nome")]                  // chaves (string[]) ; sem nome = nome do método com 1ª minúscula
    public static string X(VariableContext Context) { return "..."; }   // ou void + Context.Value.Append(..)
}
```
- A classe precisa ser `static`, método `static`, e **sempre** aceitar `VariableContext Context` como 1º parâmetro.
- Replacers de objeto têm a assinatura `(VariableContext Context, GameObject Object)`. É assim que o jogo declara os embutidos (XML: `GameObjectReplacers.Does(VariableContext, GameObject)`). Idem para `string`, `int`/`long` (NumberReplacers), `IReadOnlyList<...>` (ListReplacers), `Faction`, `BodyPart`... O tipo do 1º parâmetro depois do contexto define sobre que tipo de variável o replacer vale.
- **`Override`** (XML): `HasVariableReplacerAttribute.Override` = "todos os delegates da classe sobrescrevem os anteriores"; `VariableReplacerAttribute.Override` = "sobrescreve delegate anterior de mesma chave" (nota do jogo: "Modding utility, unused in base game"). **É isto que permite o pt-BR redefinir `the.name`, `verb`, etc.** Uso provável: `[HasVariableReplacer(Lang = "pt-BR", Override = true)]`.
- Outros campos do `VariableReplacerAttribute` (XML): `Keys`, `Default` (string padrão), `Capitalization` (gera automaticamente uma variante com chave capitalizada, ex. `the.name` → `The.name`, e capitaliza a saída), `Flags`.
- Pós-processadores: o nome do tipo na DLL é **`VariablePostProcessorAttribute`** (P maiúsculo), a wiki escreve `Postprocessor`. Em C# diferença de caixa quebra a compilação: use `[VariablePostProcessor]`. Neles `Context.Value` já contém a string a processar (StringBuilder).
- `VariableContext` expõe (XML): `Value` (StringBuilder; vazio em replacer, texto atual em pós-processador; se o método retorna null/void vale o que estiver em `Value`), `Parameters` + `GetParameter(i, padrao)`, `FetchParameter`, `TakeParameter`, `TryGetParameter`, `HasParameter(texto|índice)`, `FindParameter`, `RemoveParameter`, `Type` ("tipo especial de alvo: sujeito/objeto"), `Capitalize` (bool), `Default`, `Flags`, `Invocation` (argumentos brutos, uso excepcional), `State` com `SetState/GetState<T>`.
- Existe um tipo `VariableObjectReplacerAttribute` na DLL (provável legado/atalho para GameObject). Não usado por nós.

## 3. Replacers do inglês que o pt-BR precisa redefinir (lista extraída do XML `GameObjectReplacers`)
Todos recebem `(VariableContext, GameObject)` salvo indicação. Nome da chave no template entre `=...=` quando conhecido (vem do inventário).

| Grupo | Chaves vistas no corpus | O que faz em inglês |
|---|---|---|
| Nome com artigo | `the.name`, `The.name`, `a.name`, `A.name`, `an`, `t`/`T`, `the.basename`, `a.damage.source`, `countable.name`, `a.number`, `a.or.cardinal.names`, `name's`, `the.name's`, `The.name's` | artigo definido/indefinido + `DisplayName`, versão possessiva `'s` |
| Sujeito+verbo | `Does:verb`, `does`, `it.does`, `It.does`, `is`, `it.is`, `verb:x`, `verb:x:afterpronoun`, `Doesly` | `=subject.The.name= =subject.verb:x=`; conjuga 2ª/3ª pessoa conforme sujeito (jogador = "você") |
| Pronomes | `subjective`, `Subjective`, `objective`, `possessive`, `Possessive`, `possessiveAdjective`, `substantivePossessive`, `reflexive`, `their`, `its`, `them`, `it`, `it.item#X` | usam o gênero/pronome do objeto (Genders.xml) |
| Plural | `pluralize` (string e número), `ifPlural`, `ifplural`, `ifplayerplural`, `isplural`, `things`, `cardinal.things`, `ifPluralOrStack`, `forcePlural`, `pluralName` | escolhe forma / adiciona "s" |
| Direção | `to.the.direction`, `to.its.direction#dir`, `from.the.direction`, `from.its.direction#dir`, `direction.short` | "to the north", "to its east" (StringReplacers) |
| Misc | `article`, `IndefiniteArticle`, `semantic`, `pastTense`, `entity` (`spice` histórico), `refname` | |

Há ~200 chaves distintas no corpus FASE2 (ver `gramatica-inventario.md`); as ~25 acima cobrem >95% das ocorrências.

## 4. Provider de idioma (`XRL.Language.Translator`) — descoberto, não usado ainda
O DLL tem `XRL.Language.LanguageProviderAttribute`, `TranslatorBase`, `TranslatorEnglish` e a classe estática `Translator` delegando a um `Translator.Provider` por idioma. Docs XML dos métodos sobrescrevíveis do `Provider`: `Cardinal(long)`, `CardinalNo`, `Ordinal`, `OrdinalWithDigits`, `Multiplicative`, `ProcessMagnitude(s)`, `MakeAndList/MakeOrList/MakeCommaList`, `ExtractArticle(ref string, out string)`, `NextPossibleLineBreakIndex`, `CreateDescriptionBuilder`, `RandomGenderedNoun`, e tipos de parâmetros `AddArticleParams`, `DefiniteArticleParams`, `IndefiniteArticleParams`, `GameObjectDisplayNameParams` (campos: Cutoff, Base, Context, AsIfKnown, Single, NoConfusion, NoColor, Stripped, Short, BaseOnly, WithIndefiniteArticle, WithDefiniteArticle, SecondPerson, Reflexive, AsPossessed, Capitalize...), `StutterizeParams`, `WeirdifyParams`, `MutateZoneNameParams`.
- As docs dos replacers numéricos dizem "preferably override Translator.Cardinal/Ordinal": **números por extenso ("três", "terceiro") devem vir do Provider**, não de replacer.
- `AddArticle`, `DefiniteArticle`, `IndefiniteArticle`, `Pluralize`, `MakePossessive` existem como nomes na DLL mas **sem doc XML e sem assinatura conhecida**. Sobrescrever o Provider exige as assinaturas exatas (compilar errado derruba o mod C# inteiro). **Falta**: lista de métodos virtuais do `Translator.Provider` e como registrar (`[LanguageProvider("pt-BR")]`?). Isso exige decompilador (ilspycmd/dnSpy/ILSpy) ou a docs do jogo `Localization:Setup`/`Specific_Advice` (não lidos). Fase 2b.

## 5. O que o contexto/objeto expõe (útil p/ gramática)
- `GameObject`: `DisplayName`, `BaseDisplayName`, `ShortDisplayName`, `DisplayNameStripped`, `DisplayNameOnly...`, `GetDisplayName(muitos params: Single, Short, WithoutTitles, AsIfKnown, Stripped, NoColor, ...)`, `IsPlural` (propriedade, existe na DLL), `HasProperName`, `Count`, `IsCreature`, `IsMassNoun`, `GetGender(bool)`.
- `GetGender()` (XML): tags do blueprint **`Gender`** (nome exato do Genders.xml) e **`RandomGender`** (lista separada por vírgula) controlam o gênero. Logo **gênero gramatical de objeto pode ser definido por tag de blueprint** (`<tag Name="Gender" Value="female"/>`), mas só se editarmos o blueprint (fora do nosso escopo, os arquivos de `trabalho/` não aceitam novas tags).
- Nossa `extras/Genders.xml` já define neuter/nonspecific/male/female/plural/... com `Plural`, `PseudoPlural`, `Subjective`, `Possessive...`, `PersonTerm` etc. Ou seja, **pronomes e termos de pessoa já são tratados pelo sistema de Gêneros em dados**, sem C#.
- Verbos: `Grammar.ThirdPerson(string, bool)` (inglês, hardcoded) é usado por `verb`. O pt-BR precisa de **tabela própria** (ver plano).

## 6. Incertezas (ordenadas por impacto)
1. **Override realmente cobre `the.name` etc. para `GameObject`?** Doc diz que sobrescreve "delegate precedente de mesma chave"; falta confirmar que a chave dos embutidos de GameObject é a mesma string (`the.name`) e que o tipo do alvo faz parte da identidade. Testar com um replacer de baixo risco.
2. Se `Lang="pt-BR"` é o código exato (usamos o mesmo `Lang` dos XML; wiki usa "tr", "es").
3. Se o campo é `Keys` em `params string[]` (várias chaves por método) ou string única; usamos uma string.
4. `VariablePostProcessor` vs `Postprocessor` (caixa) e sua assinatura exata.
5. Dependência de "Allow scripting mods" e de a compilação dos .cs acontecer ao carregar o mod; erros aparecem no `Player.log` e na lista de mods.
6. Como os replacers de GameObject recebem "você" (jogador): em inglês `=subject.The.name=` vira "you"; precisaremos detectar o jogador (`Object.IsPlayer()` não aparece nos identificadores da DLL; provavelmente `The.Player == Object` ou `Object.IsPlayerControlled()`).
7. Textos que já vêm montados em inglês de C# (nomes de item com "of", "a pair of", `GetDisplayName`) não passam por replacer: dependem do `DescriptionBuilder`/Provider (fase 2b).
8. Os arquivos de wiki lidos são rascunhos curtos ("Replacers" é um stub).

## 7. Membros REAIS de `VariableContext` (XML `Assembly-CSharp.xml`, confirmado; o lote 3 falhou por usar `Target`/`Pronouns`)
Campos: `Invocation`, `Value` (StringBuilder), `Parameters` (lista de strings), `Type`, `Default`, `Capitalize`, `Flags`, `State`.
Métodos: `SetState(string, object)`, `GetState<T>(string)`, `GetParameter(int, string)`, `FetchParameter`, `TakeParameter`, `TryGetParameter(int, out string)`, `TryTakeParameter`, `FindParameter(string)`, `HasParameter(string | int | int,string)`, `RemoveParameter(string | int | int,string)`.
**NÃO existem** em `VariableContext`: `Target`, `Pronouns`, `Explicit` (esses são de `DelegateContext`, outra classe). Sujeito implícito de `=verb:x=` sem variável: não acessível por esta API; fallback = 3ª pessoa do singular. Possível caminho futuro: `Context.Invocation` (argumentos brutos) ou `Context.Type`, não investigados.
Chamadas de API usadas pelos .cs que compilaram (lotes 1-2): `GetParameter`, `FindParameter`, `HasParameter(string)`, `GameObject.IsPlural/HasProperName/Count/ShortDisplayName/ShortDisplayNameSingle/DisplayName/DisplayNameSingle/BaseDisplayName`, `GetGender(true)` (atribuível a `IPronounProvider`), `GetApparentSpecies()`, `The.Player`.
