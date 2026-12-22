# Lote 2 de nomes: resumo e dúvidas

Arquivos: `nomes/lote2.tsv` (62 nomes, ordenados por frequência no `original/`), este resumo e `nomes/revisar-lote2.md` (pendências do dry-run). `trabalho/` não foi tocado.

## Por que 62 e não 150–300

Varri todo vocabulário de `DisplayName`/`Name` do `original/` (4.777 palavras) e cruzei com a frequência no texto. O que é **inventado e ainda não decidido** é pouco: acima de 62 teria de traduzir palavras inglesas comuns (que os tradutores já resolveram) ou nomes próprios de gente e povos (que ficam em inglês). Mais ~30 termos inventados estão no bloco "Conflitos" abaixo, porque o glossário os fixou como [EN]; não entraram no `.tsv` para o jogo não aplicá-los sem decisão do dono.

## Dry-run (`aplicar_nomes.py --tabela lote2.tsv`, nada gravado)

132 trocas e 39 pendências em `nomes/revisar-lote2.md`.
- Mais frequentes: sunderlies 23, recoiler 8, wight 7, as 8 "-beard" 5 cada, puff 5, godhed 4.
- Por arquivo: Creatures.p02 30, Foods 29, Books.p01 27, Items.p02 9, Items.p03 7.
- Termos como cherub (138 no original), weep (108), arconaut, urchin ainda não têm trocas porque ficam em trechos com ▶ (não traduzidos). O recurso do jogo cobre isso quando traduzirem.
- Exemplos: "os wights do Gyre" → "os espectros do Gyre"; "glândula de tartbeard" → "glândula de barba-azeda"; "árvore swarmshade" → "árvore sombra-enxame"; "injetor {{blaze|blaze}}" → "injetor {{blaze|labareda}}".

## Os 25 mais interessantes

| Inglês | PT | Frequência (orig/trab) | Por quê |
|---|---|---|---|
| cherub | querubim | 138/0 | palavra consagrada (hebraico *kerub*); "querubim mecânico" |
| weep | chorão | 108/0 | massa líquida que "chora"; também o salgueiro-chorão |
| puff | bolofofo | 49/5 | "bolofofo" (bolo+fofo) soa a cogumelo-bola; família por cor (bolofofo-dourado/azul/rosa/jade) |
| recoiler | retornador | 47/10 | aparelho que leva de volta a Joppa |
| wight | espectro | 44/7 | morto-vivo arcaico |
| arconaut | arconauta | 33/0 | arcologia + argonauta |
| sunderlies | Fendilhas | 21/23 | *sunder* (fender); "fendilha" = rachadura; é nome de região |
| godhed | deidade | 20/5 | "godhead" sem "a" |
| newfather | novo-pai | 20/0 | pai dos "newchildren" |
| dreadroot | raiz-pavor | 18/3 | |
| godling | deusinho | 17/0 | mesmo molde de girshinho |
| decarbonizer | descarbonizador | 16/0 | calco exato |
| blaze | labareda | 11/7 | |
| phial | fiala | 11/0 | arcaísmo igual ao inglês |
| ubernostrum | uberpanaceia | 8/5 | uber + nostrum (remédio charlatão) → panaceia |
| flamebeard…mazebeard | barba-de-chama, barba-de-granizo, barba-azeda, barba-nula, barba-de-fel, barba-de-sonho, barba-quieta, barba-de-labirinto | 8 cada | família de 8 "barbas" com sentido (*tart* = azedo, *gall* = fel) |
| rubbergum | gomaborracha | 7/6 | fusão goma+borracha |
| saltwurm | serpe-de-sal | 1+/0 | *wurm/wyrm* → "serpe", arcaísmo PT de dragão-serpente |
| boomrose | rosa-estampido | 3/2 | |
| mirthworm | minhoca-risonha | 3/2 | |
| rustacean | ferrustáceo | 5/2 | ferrugem + crustáceo |
| icosahedar | icosacedro | 2/1 | icosaedro + cedro |
| diacalyptus | diacalipto | 3/2 | dia- + eucalipto |
| lightlock | trancaluz | 2/1 | tranca + luz |
| chairbear | urso-cadeira | 4/1 | |
| pearlfrog | rã-pérola | 4/2 | |

## Conflitos com `GLOSSARIO.md` (NÃO estão no `.tsv`; o dono decide)

O glossário fixa estes como [EN] (nomes inventados de uma palavra). Com a nova política, sugestões:

| Inglês | Sugestão PT | Obs. |
|---|---|---|
| crysteel (106 no orig) | cristaço | crystal + aço |
| metachrome (102) | metacromo | |
| zetachrome (43) | zetacromo | |
| gaslight (27) | luz-de-gás | |
| plastifer (20) | plastiferro | |
| fulcrete (14) | fulcreto | fulcro + concreto |
| elastyne (11) | elastino | |
| foamcrete | espumacreto | |
| crysfoil | cristafólio | |
| shardmail | cota-de-cacos | molde "cota-de-malha" |
| ironweave / rainboweave | ferrotrama / arcotrama | |
| flexivest | flexicolete | |
| croccasins | crocomocassins | croco + mocassins |
| maghammer / turbow | magomartelo / turboarco | |
| eigenrifle / eigenpistol / eigenturret | autorrifle / autopistola / autotorre | *eigen-* = "próprio" (alemão) |
| baetyl (46) | betilo | palavra real PT (pedra sagrada) |
| Spindle (231) | o Fuso | o GUIA já usa "o Fuso" como exemplo de gênero |
| Six Day Stilt (76) | a Palafita dos Seis Dias | *stilt* = palafita, a imagem exata |
| Red Rock / Rust Wells | Pedra Vermelha / Poços de Ferrugem | |
| True Kin | Verdadeira Parentela | hoje [EN] |
| the Eaters (193) | os Devoradores | a Tumba dos Devoradores |
| Mechanimist | Mecanimista | |
| Consortium of Phyta | Consórcio de Phyta | só "Consortium" traduz |

## Mantidos em inglês (nomes próprios; lista para o dono)

- **Pessoas e NPCs:** Barathrum, Mehmet, Tam, Otho, Argyve, Iseppa, Neek, Jacobo, Mafeo, Aloysius, Sparafucile, Rebekah, Mamon, Tammuz, Dardi, Nacham, Irudad, Hortensa, Oboroqoru, Lebah, Thah, Dyvvrach, Herododicus, Krka, Miryam, Indrix, Tikva e demais nomes de `Creatures`.
- **Povos e castas:** Hindren/Hindriarch, Svardym, Urshiib, Naphtaali, Issachari, Kesehind, Neelahind, Eskhind, Kindrish, Faundren, Mopango, Cragmensch, Glittermensch, Starshiib, Barathrumites, Putus Templar, Esper.
- **Cidades/lugares:** Joppa, Qud, Kyakukya, Grit Gate, Bethesda Susa, Golgotha, Omonporch, Moghra'yi, Ezra, Chavvah, Brightsheol, Tzimtzlum, Lake Hinnom, Rainbow Wood, Moon Stair, Palladium Reef (já "Recife de Paládio" em parte), River Opal/Svy/Yonth, Eyn Roj/Rogel, Yd Freehold.
- **Entidades divinas:** Resheph, Ptoh, Shekhinah, Girsh, Agolgot, Bethsaida, Qas, Qon, Rermadon, Shug'ruith.
- **Valises latinas/hebraicas:** equimax, unimax, arsplice, qudzu (trocadilho com kudzu), nachash, yempuris, hyrkhound, ixlthyxl, qlippoth, goninon.

## Dúvidas

1. **slynth** (223 ocorrências): é o povo/criatura mais frequente sem tradução. Não achei raiz clara; pode ser "slime + lynx", ou "slink". Sugiro manter em inglês até alguém conferir o lore, ou "deslizeiro" se a ideia for "o que desliza".
2. **Gyre** (213): "o Gyre" é movimento ideológico (entropia). "giro/vórtice" perde o nome próprio. Sugiro manter.
3. **kipper** (NPC), **perplexcis**, **rimewyk**, **hyrkhound**, **shimscale**: etimologia incerta; deixei de fora.
4. **chime** (212): "chime" tem uso técnico (cristal que toca). "carrilhão" pode servir, mas só confirme com o item real.
5. **Naming.xml / heróis** (Skitterhoof, Quickskipper, Firesnarler, Gutspiller etc.): vêm de listas de nomes aleatórios, não do `DisplayName`; pedem decisão própria (nome composto em português?).
6. Plurais dos compostos com "-de-": "barbas-de-chama" etc. seguem a regra do hífen (plural só no 1º elemento). Confirme se o motor de plural do jogo usa a coluna `pt_plural` do `.tsv`.
7. Palavras reais como "cherub" e "wight" entraram porque sem tradução ficam em inglês e são frequentes. Se preferirem deixar só os inventados, removo essas linhas.
