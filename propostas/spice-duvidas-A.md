# Spice lote A (cooking): decisões e dúvidas

Estado: 7 pedaços `cooking*.json` traduzidos (1785 strings), `spice_validar.py` com **0 erros**. 57 strings seguem iguais de propósito (lista abaixo). Nada testado no jogo.

## Convenção de gramática adotada nas receitas (`recipeNames`)
O jogo monta nomes de pratos sorteando partes independentes; o PT precisa de **substantivo + modificador**, então reescrevi os **moldes** (`oneIngredientMeal`, `twoIngredientMeal`, `threeIngredientMeal`, `ingredientNNounPhrase`) reordenando as fichas, e padronizei os valores para encaixar sem concordância:
- `foodAdj`: só formas **invariáveis** ou locuções que vêm depois do substantivo: "na grelha", "ao forno", "à milanesa", "em fatias", "suave", "de sabor intenso"...
- `adj1` (modificador-substantivo): sempre "de X" ("de sangue", "de seda", "de maçã").
- `adj2` (adjetivo): invariável (-e, -ante/-ente, -al) ou "de/com X" ("com sal", "de textura sedosa", "crocante").
- `noun` / `nounPlural`: substantivo nu (singular / plural), sem artigo; usados depois de "de", "com", "sobre"...
- `suffix` virou "com recheio de / com cura de / com tempero de" (a entrada de `adj2` fica "=suffix= =noun=": "com recheio de seda").
- `adj_Special` em `nounPlural` ("=adj_Special= silk") inverteu: "seda =adj_Special=" (cintilante, etérea, espectral, todas concordam com "seda/fibra", ambas femininas).
- `preposition`: com, dentro de, sobre, em, por cima de. Conjunção "and" → "e".
Exemplos que o molde gera: "ensopado de sangue e de carne", "maçãs na brasa com cogumelos ao molho", "pão de cogumelo, de mel e de ervas".

## `ingredient` (o que o jogador coleta)
- `=pinchOf= =someIngredients= =adjectives=` e `=aIngredients|article= =adjectives=` (adjetivo **depois** do substantivo). Depende do lote B: `adjectives` precisa ser invariável em gênero e número (convenção do guia). Se o lote B usar adjetivos que concordam, vai sair "um pouco de sal brilhante" ok, mas "uma pedrinha brilhante" ok e "um golpe de ..." etc.; vale testar.
- `pinchOf`: uma pitada de, um pouco de, um toque de, um tiquinho de, uma polvilhada de, um golinho de, uma dose de.

## Livros de receitas (`cookbooks`)
- Perdi o "The" inicial (não há artigo definido). `genericName.0/1` e `focalName.1` começam por ficha de minúscula ("=spice:nouns.!random= de ..."): se o jogo não capitaliza o título, sai "tomo de cozimento". **Pergunta:** o jogo põe maiúscula inicial nesses nomes? Se não, ideia: iniciar por `=...|capitalize=` (mas não pode mudar fichas) ou aceitar.
- `commonPhrases.cooking` (lote B) é lista de gerúndios ("cooking, baking..."): em PT precisa funcionar depois de "de" ("tomo de cozimento") e depois de "com" ("assado com X"), ou seja, **substantivos** (cozimento, assado, fervura), não gerúndios.

## Pontos a testar no jogo
1. Chaves de `ingredients` (blueprint vs nome de exibição): ver risco 2 do plano.
2. `=creatureBodyPart= =creaturePossessive=` (aIngredients): invertido para "parte posse"; se `creaturePossessive` sai como "snapjaw's"/"the X's" em inglês, aparece misturado. Sem como saber sem ler a API; tentar uma receita de Fungal/Jungle.
3. `=spice:history.gospels.EarlySultanate.vehicle.!random=` em "restos erodidos de ...": tirei o artigo "a"; depende do lote B (veículos sem artigo).
4. `congealed =tonicName=` → "=tonicName= coagulado" (masculino; segue a tradução dos itens "salve coagulado", "mel de hulk coagulado").
5. Strings com `$LimbDisplayName`/`$JerkyDisplayName` ficam iguais (variáveis internas).

## Termos novos (para `GLOSSARIO-SPICE.md`, que não existia quando fiz o lote)
foods: bread pão, loaf broa (de carne: bolo de carne), slaw salada de repolho, stew ensopado, soup sopa, brisket peito bovino, dip patê, hash refogado, porridge mingau, matz matzá, cookies biscoitos, broth caldo, pancake panqueca, roast assado, flatbread pão sírio, meatballs almôndegas, pastry folhado, casserole caçarola, dumpling bolinho, doughnut rosquinha, couscous cuscuz, fillet filé, hummus homus.
ingredientes: pinch... ver acima; salt sal, mint hortelã, saffron açafrão, sesame gergelim, cardamom cardamomo, cinnamon canela, cumin cominho, fenugreek feno-grego, paprika páprica, vanilla baunilha, rust ferrugem, ash cinza, trash lixo, scrap sucata, chrome cromo, gunpowder pólvora, coolant líquido refrigerante, magnet ímã, shale xisto, silt silte, limestone calcário, clay argila, brineweed erva-de-salmoura, brinestalk salmoureira (nomes/), brineshroom cogumelo-de-salmoura (novo), crysteel cristaço, star palm palma-estrela, junk dollar dólar de sucata, perch perca, coral polyp pólipo de coral, mushroom cap chapéu de cogumelo, toadstool chapéu-de-sapo, fronde de palmeira, tunnel sponge esponja de túnel, goop meleca, smut fuligem, slime gosma, goo grude, sludge lodo, ooze limo, scum lama.
Mantidos em inglês (nomes inventados sem tradução decidida): uuyr, yyrabra, nachash, nimbus→nimbo, shimscale, ziv, dacca, svardym, Mopango, Chavvah, Triangulum, dreamcrunglem, equimax, fractus, lah, vanta, bop, esh (branco), lag.

## Strings que ficam iguais de propósito (57)
`$LimbDisplayName`, `$JerkyDisplayName` (variáveis); empréstimos que se escrevem igual: borscht, baklava, goulash, knish, kugel, latkes, schnitzel, shawarma, tajine, dolma, kebab, Issachari, Naphtaali, facial, herbal, medicinal, algal, plasma, volt, lag, lah, vanta, bop, bananas/banana, elixir, lava, magma, kelp, bulgur, uuyr, yyrabra, musa, dreamcrunglem, bit, byte.
(Sugestão: a sessão gerente pode colar estas em `trabalho-spice/_iguais-ok.txt`; não criei o arquivo para não colidir com o lote B.)
