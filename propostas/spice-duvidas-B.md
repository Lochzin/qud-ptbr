# Dúvidas de gramática — lote B (HistorySpice)

1. **Artigo definido colado a ficha**: não existe `|artigo definido`. Reformulei com "em/de + `|article`" (um/uma). Se o jogo ganhar uma opção de definido, vale rever proverbs/proverbsCoda.
2. **`|article` adicionado a fichas** (`personNouns`, `placeNouns`, `nouns`, `hearth`): o validador aceitou. Confirmar no jogo que `|article` em listas só de referência funciona.
3. **Gênero de adjetivos sorteados** (`=adjectives=`, `=personNouns=`): "quem é um(a) X Y" — adjetivos ficam invariáveis só quando a lista de origem (lote A/C) assim os fizer; `adjectives` ficou como referência e não foi tocada.
4. **`=spice.entity:name|'s=`**: reordenado com o substantivo na frente ("a vida =spice.entity:name|'s= foi salva"). Como fica o `'s` em PT precisa ser decidido pelo integrador (provavelmente "de X").
5. **`instancesOf.thank`**: usei verbos transitivos diretos ("agradeço", "abençoo") porque o XML já tem "o(a) =nouns= =adjectives=" depois; as formas "sou grato a / me curvo diante de / sorrio para" ficam com preposição e podem dar "a o(a)". Sugiro tirar essas 3 se o XML não for reformulado. (Avisos de maiúscula do validador são só por "I" original.)
6. **`someone`** (commonPhrases.1): lista com "alguém / uma pessoa misteriosa / uma criança..." — repetições de "alguém" de propósito para manter a ordem/contagem.
7. **`desire`/`wouldLikeTo`/`have`**: XML usa "eu =desire= =item.them=" — usei verbos transitivos diretos; "preciso ter" etc. ok.
8. **Iguais ao inglês** (candidatos a `_iguais-ok.txt`): lava, festival, musical, tutor, mentor, cerebral, moral, imperial, valor, Gjaus, ankh, chevron, kris, magenta, cobalto, platina, prata, ordinal.
