# Lote 3: verb sem sujeito, pronomes, é/são, it.does, ifPlural, isplural

Novos: `extras/GramaticaPronomes.cs`; `extras/GramaticaVerbos.cs` ganhou `verb` sem objeto (**corrigido**: `VariableContext` não tem `Target`/`Pronouns`; o `verb` sem objeto agora conjuga sempre na 3ª pessoa do singular) e uma sobrecarga `GenderedNoun`.

## Chaves novas (todas só pt-BR)
`subjective`/`it`/`they`/`objective`/`them` → ele/ela/eles/elas (jogador: você); `reflexive`/`itself`/`themselves` → si mesmo/mesma/mesmos/mesmas (jogador: você mesmo); `its`/`their`/`possessiveAdjective`/`substantivePossessive` → seu... (jogador) / dele, dela...; `is` → é/são; `it.is` → "ele é"; `it.does:verbo` → "ele corre"; `t`/`T` → nome com artigo definido; `ifPlural:pl:sing`, `ifPluralOrStack`; `n.isplural:pl:sing`. Gênero de objeto sem gênero próprio: pela palavra do nome (heurística do lote 1).
`=pronouns.xxx=`/`=objpronouns.xxx=` são variáveis especiais que apontam para o sujeito/objeto, então devem cair nestes mesmos replacers.

## Teste (um só, no diálogo do Tam; 9 campos)
`Teste3: [=verb:andar=] (sempre singular: "anda") [=pronouns.subjective=] [=player.reflexive=] [=player.Subjective=] [=subject.it.is=] [=subject.It.does:correr=] [=subject.t=] [=3.isplural:itens:item=] [=subject.ifPlural:eles:ele=]`

Esperado (Tam masculino singular): `[anda] [ele] [você mesmo] [Você] [ele é] [Ele corre] [Tam, mercador dromad] [itens] [ele]`.
(`=3.isplural` pode não funcionar com literal; se aparecer o texto cru, ignore esse campo.)

## Se algo falhar
- `=verb:andar=` ainda "andars": a forma sem objeto não passa por `(VariableContext)` nem `GenderedNoun`. Diga; o fallback é achar o método pelo nome via decompilador.
- `=pronouns.subjective=` em inglês ("he/it"): `pronouns` não é um GameObject; precisaremos do overload `IPronounProvider`.
- Erro de compilação: cole as linhas `error CS` (único suspeito restante: a sobrecarga `GenderedNoun`; se for ela, é só remover).

## Cobertura
`propostas/gramatica-cobertura.md`: lista dos padrões FASE2 ainda sem replacer pt-BR.
