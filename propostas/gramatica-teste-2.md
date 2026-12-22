# Lote 2: verb / Does / possessive / pluralize / things / termos de tratamento / apparentSpecies

Arquivo novo: `extras/GramaticaVerbos.cs` (`GramaticaNomes.Montar` passou a `internal`). Tudo com `try/catch`; em dúvida devolve o parâmetro.

## O que muda (só pt-BR, `Override = true`)
| Chave | Alvo | Resultado |
|---|---|---|
| `verb` | `=obj.verb:acertar=` | infinitivo PT → 3ª pessoa do presente: sing. (inclui "você") "acerta", plural "acertam". Irregulares (ser, ter, vir, ver, ir, pôr, fazer...) e derivados (conter, convir, prever, compor). Não-infinitivo passa como veio. |
| `does`/`Does` | `=obj.Does:correr=` | "O guarda corre"; `:adverb:rapidamente` → "O guarda corre rapidamente"; jogador → "Você corre". |
| `possessive`/`Possessive`, `possessiveAfter` | `=obj.possessive=` | jogador: seu (`:f` sua, `:p` seus, `:f:p` suas); demais: dele/dela/deles/delas pelo gênero. |
| `pluralize`, `things` | `=n.pluralize:item=`, `=n.things:item=` | n=1 → "item"; senão plural PT ("itens"). 2 params = singular:plural explícitos. `things` antepõe o número. |
| `personTerm`, `immaturePersonTerm`, `formalAddressTerm`, `offspringTerm`, `siblingTerm`, `parentTerm` | `=player.formalAddressTerm=` | "amigo/amiga", "homem/mulher", etc., pelo gênero do referido (via `GetGender(true)`; neutro → forma masculina/neutra). |
| `apparentSpecies` | `=player.apparentSpecies=` | traduz via dicionário (human→humano, mutated human→humano mutante, ...). Desconhecido: devolve o valor original (inglês). |

## Limites conhecidos
- **`=verb:xxx=` sem variável** (310+263 casos: "=subject.T= =verb:stare=") usa um sujeito implícito; este lote só sobrescreve `=obj.verb:..=`. Se o teste abaixo mostrar que o bare `verb` continua em inglês, o lote 3 trata.
- **`=pronouns.possessive=`, `.subjective` etc.** (1.004 casos) vêm de `pronouns` (IPronounProvider/Genders.xml), não de GameObject: continuam via `extras/Genders.xml`.
- `GetApparentSpecies()` e `GetGender(true)` têm assinatura presumida: se o build_log tiver `error CS`, cole aqui.

## Teste (um só, fala do Tam, onde o lote 1 funcionou)
Edite no mod gerado a mesma fala de teste e use:

`Teste2: =player.formalAddressTerm= / =player.personTerm= / =player.apparentSpecies= / =subject.Does:correr= / =player.Does:acertar= / =subject.verb:ser= / =player.possessive= / =subject.possessive= / =n.things:item=`

Troque `=n.things:item=` por um número real se não houver `n`: `=3.things:item=` não funciona; use apenas se existir um argumento numérico na fala (senão remova).

Esperado (Tam é masculino, jogador qualquer): "amigo/amiga" (conforme o gênero do jogador), "homem/mulher", "humano" (ou a espécie traduzida), "Tam corre", "Você acerta", "é", "seu", "dele". Reporte exatamente o que apareceu, principalmente: (a) termos de tratamento ainda em inglês (então o jogo usa outra chave para eles), (b) `apparentSpecies` ainda em inglês.

# Pergunta do gerente: "[sitting]" no nome do Tam
Não está em nenhum XML (nem `Strings*`, `EffectsDetails`, `Conversations`): a DLL contém o literal `{{C|sitting}}` (e `{{C|sitting on ...}}`) no heap de strings do código. É o nome do efeito "sitting" gerado em C#, sem passar por tradução nem template.
- Traduzir por XML: **não dá** (pelo que se vê).
- Alternativa: patch Harmony no mod (`[HarmonyPatch]` no efeito Sitting para trocar o texto de exibição). Só vale se o jogo expuser o ponto; precisa decompilador para achar o método. Prioridade baixa.
