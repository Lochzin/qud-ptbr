# Lote 4 (0.3.0n): Doesly, thisCreature, This, the.name's, poss#x, isPlural, |article, |'s, direção

Novo: `extras/GramaticaExtra.cs` (replacers e pós-processadores). `GramaticaNomes.cs` e `Gramatica.cs` só ganharam `internal` em 2 métodos e o helper `Limpa`.
**Compilação verificada localmente** com `csc` contra `Assembly-CSharp.dll` (`ferramentas/checar_cs.ps1`): zero erros. As assinaturas vêm de reflexão na DLL e do XML do jogo (ver o topo do `.cs` para o que continua presumido: o `#x` chegando como 3º parâmetro, e `[VariablePostProcessor("chave")]` com `void X(VariableContext)`).

## Teste (um só, no diálogo do Tam; 9 campos)
`Teste4: [=subject.Doesly:rapidamente:andar=] [=subject.ThisCreature=] [=subject.This=] [=subject.the.name's=] [=subject.poss#back=] [=subject.isPlural:eles:ele=] [=player.formalAddressTerm|article=] [=subject.name|'s=] [=subject.to.the.direction=]`

Esperado (Tam masculino, singular; jogador masculino):
1. `[Tam, mercador dromad anda rapidamente]`
2. `[Esta criatura]`
3. `[Este]`
4. `[de Tam, mercador dromad]`
5. `[as costas dele]`
6. `[ele]`
7. `[um amigo]` (`uma amiga` se o jogador for feminino)
8. `[de Tam, mercador dromad]`
9. `[aqui]` ou outro texto **em português** (se vier "here"/"to the north", as direções não passam pelas strings traduzidas).

## Se algo falhar
- Erro de compilação (`error CS` no `build_log`): cole as linhas. Se for só `GramaticaExtra.cs`, basta remover o arquivo (os lotes 1–3 continuam).
- Campo cru (`=subject.x=` aparece escrito): o replacer não registrou; diga qual. Suspeitos: 5 (`#back` como 3º parâmetro string), 7 e 8 (pós-processadores).
- Campo em inglês: o jogo usou o replacer inglês (a sobrecarga não casou).
- Campos 1–4 e 6 só usam padrões que já funcionaram nos lotes 1–3 (mesma assinatura `(Context, GameObject)`); 5, 7 e 8 são os realmente novos.

## Não testável neste diálogo
`ternaryVerb#positive` (precisa de variável booleana), `the.name's.item#x`/`its.item#x` (precisam de dois objetos), `cardinal.things`, `a.number`, `pastTense`, `thirdPerson`: ficam para o jogo real (mensagens de combate/nível).
