# Lote 4, correção do teste (0.3.1a): o `#x` NÃO é texto literal

**Diagnóstico.** O campo 5 do Teste4 (`=subject.poss#back=`) saiu cru porque `#back` não é texto: é o **nome de um argumento** que o código do jogo passa ao montar a frase (wiki: "se existir argumento com esse nome é argumento"; XML: "`#Subject`... argumento implícito de `Context.Invocation`"). No diálogo do Tam não existe argumento `back`, então o motor **inglês** também deixaria cru. Não é falha do replacer. Nada no C# mudou por isso.
Os argumentos disponíveis num diálogo são só os objetos (`subject`, `player`...). Os `#x` de verdade (`#back`, `#verb`, `#weapon`, `#positive`) só existem nas mensagens do jogo (Budding, Disarm, nível...).

## Teste (um só, no diálogo do Tam; 7 campos) — só objetos como argumento
`Teste5: [=subject.its.item#player=] [=player.its.item#subject=] [=subject.the.name's.item#player=] [=subject.a.name's.item#subject=] [=subject.poss#player=] [=subject.poss#back=] [=subject.name's=]`

Esperado (nomes próprios não levam possessivo, então só aparece o nome):
1. `[<nome do jogador>]`
2. `[Tam, mercador camelita]`
3. `[<nome do jogador>]`
4. `[Tam, mercador camelita]`
5. `[<nome do jogador>]`
6. `[=subject.poss#back=]` **cru de propósito** (controle: argumento inexistente; igual ao inglês)
7. `[de Tam, mercador camelita]`

O que prova: 1–5 provam que as sobrecargas `(Context, GameObject, GameObject)` são encontradas pelo `#x`. Se vier **cru ou em inglês** em algum de 1–5, a chave da sobrecarga de 3 parâmetros não casa (diga qual). O formato "a lança do guarda"/"sua lança" só aparece com um item comum (sem nome próprio): olhe numa mensagem real (desarmar alguém: `=object.its.item#weapon=`).

## Não testáveis em diálogo (sem argumento string/bool disponível)
`Does#verb`, `verb#verb`, `ternaryVerb#positive`, `poss#back`, `pluralize#n` (string): conferir em jogo real (levantar nível, desarmar, "brotar" do Budding).
