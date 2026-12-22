# Lote 1: `the.name` / `a.name` (+ contrações) — teste

Arquivo novo: `extras/GramaticaNomes.cs` (o `gerar.py` copia para o mod). `Gramatica.cs` só teve os auxiliares tornados `internal`.

## O que muda
- Sobrescreve (`Override = true`, só em pt-BR) `the.name`, `The.name`, `a.name`, `A.name`.
- Novos: `de.the.name`, `em.the.name`, `a.the.name`, `por.the.name` (e versões com maiúscula) → "da espada", "na espada", "à espada", "pela espada".
- Jogador: `Object == The.Player` → "você" (sem artigo; com preposição: "de você").
- Nome próprio, ou pilha com número ("3 espadas"): sem artigo.
- Gênero/plural: `Object.IsPlural` + gênero pela **1ª palavra** do nome (terminações + lista de exceções em `Gramatica.cs`); incerto → masculino. Tag `Gender` do blueprint ainda não é consultada (a classe `Gender` não tem API conhecida).
- Qualquer exceção → devolve o nome sem artigo (nunca vazio).
- Parâmetros tratados: `long`, `single`; os demais (`withTitles`, `asIfKnown`...) são ignorados nesta versão.

## Teste (um só)
1. `gerar.py`, abrir o jogo com pt-BR, conferir no build_log "Success :)". **Se der erro de compilação, cole as linhas `error CS` aqui.**
2. Num diálogo (que processa templates, como o do Tam), edite no mod gerado `Mods/QudPTBR/Strings.Conversations.pNN.xml` ou onde estiver a fala do Tam: troque o texto de uma fala já traduzida por:

   `Teste: =player.the.name= viu =subject.a.name= e falou com =subject.the.name=; saiu de =subject.de.the.name= e entrou em =subject.em.the.name=.`

   (em diálogos, `=subject=` costuma ser o NPC falante e `=player=` o jogador; se `subject` não existir, troque por `=speaker=`/`=listener=`.)
3. Resultado esperado com o Tam (criatura, nome próprio): "Teste: você viu Tam e falou com Tam; saiu de Tam e entrou em Tam." — os nomes próprios não levam artigo.
4. Para testar artigo + gênero, use uma fala onde o sujeito seja um objeto/animal comum (ex.: um porco, "porco" → "o porco", "um porco", "do porco", "no porco"; um item feminino "espada" → "a espada", "uma espada", "da espada", "na espada").
5. Se aparecer o texto literal `=subject.a.name=`, aquele campo não resolve `subject`: diga qual fala usou.

Reporte o que apareceu (copie a frase exibida). Se `the.name` ficar errado (artigo em inglês "the"/"a"), o `Override` não pegou: aí precisamos trocar a chave/atributo.
