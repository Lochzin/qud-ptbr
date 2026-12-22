# Propostas da sessão qud-criaturas (Creatures.p01–p04)

## Regras de formação usadas

- Ordem: nome inventado (EN) + componente traduzido: "snapjaw scavenger" → "snapjaw catador"; "goatfolk shaman" → "goatfolk xamã".
- Cadáver: "X corpse" → "cadáver de X" (shader acompanha o nome: "cadáver de {{m|girshling}}").
- Palavras-valise inventadas de uma palavra só ficam em inglês, mesmo transparentes (como glowfish/salthopper no glossário): knollworm, slugsnout, beetlebum, mirthworm, girshworm, dawnglider, barkbiter, woodsprog, glowcrow, glowmoth, quillipede, rustacean, voider, yonderbrush, breathbeard/flamebeard/sleetbeard/tartbeard/nullbeard/gallbeard/dreambeard/stillbeard/mazebeard, snailmother, pearlfrog, kaleidoslug, cragmensch, glittermensch, chromeling, cloneling, waydroid, drillbot, boosterbot, scorpiock, electrofuge, equimax, rhinox, madpole, vantabud/vantabloom, lagroot, hoarshroom, saltback, starshell, dreamcrungle, liquidlichen, goldpuff/azurepuff/rosepuff/jadepuff etc.
- Nomes próprios de personagens ficam como estão (Crowsong, Rainwater, Many Eyes, Tau-No-Longer, Agate Severance Star...). Títulos/epítetos são traduzidos ("the Old" → "o Velho").
- `xtagTextFragments`: Activity/VillageActivity no gerúndio ("vagando à toa"); NeedsItemFor com "para..."; SacredThing com artigo ("o ato de procriar"); PoeticFeatures substantivo + adjetivo; mesma quantidade de vírgulas.
- `StaticLikeReason`/`StaticHateReason` e motivo de `staticFactionN`: infinitivo ("iluminar seus manuscritos"). Em `staticFactionN` só o 3º campo foi traduzido; facção e `friend/hate/dislike` intocados.
- `PassByVerb`/`FabricateVerb`: infinitivo ("zunir", "escavar"), para a gramática PT da fase 2 conjugar. **Gerente: confirmar como o motor usa.**
- `NameForStatus` (MunitionsFab etc.): traduzido em CamelCase (FabMunições, RepulsãoParticulada, VibroDentes, ProcessadorDeRastreio, UplinkDeEnergia, LenteGama). Se for chave interna, reverter.
- `xtagGrammar Proper="true"`: mantido "true" (booleano), só tirei o ▶.

## Tabela de componentes (sempre igual)

| Inglês | PT-BR |
|---|---|
| scavenger | catador |
| hunter | caçador |
| warrior | guerreiro |
| warlord | senhor da guerra |
| brute | brutamontes |
| shotgunner | espingardeiro (shotgun = espingarda, como em qud-itens) |
| trapper / howler / feeder | armadilheiro / uivador / devorador |
| spearfiend | lanceiro demoníaco |
| shaman | xamã |
| elder (adj./título) | ancião (fem. anciã) |
| mother (snailmother) | [EN] palavra-valise |
| bully / hornblower / sower / thrall / yurtwarden | valentão / corneteiro / semeador / servo / guardião da yurta |
| brainer / boulderer / luminary | esmaga-crânios / pedregulheiro / luminar |
| pilgrim / zealot / catechist / priest / preacher | peregrino / zelote / catequista / sacerdote / pregador |
| paladin / warden / squire / knight | paladino / guardião / escudeiro / cavaleiro |
| dervish / arch dervish / high dervish / novice / disciple | dervixe / arquidervixe / alto dervixe / noviço / discípulo |
| tinker (profissão) / X turret tinker | funileiro / funileiro de torreta de X |
| turret / microturret | torreta / microtorreta |
| villager / trader / merchant / scout / pariah | aldeão / mercador / mercador / batedor / pária |
| farmer (plantas) / farmer (animais) / herder | fazendeiro / criador / pastor |
| giant X | X gigante |
| two-headed X | X de duas cabeças |
| X nest | ninho de X |
| eyeless | sem olhos |
| plated | blindado |
| greater | maior |
| sated | saciado |
| mechanical X cherub | querubim X mecânico |
| X golem | golem de X |
| jell | geleia ({{K|geleia negra}}) |
| pseudopod | pseudópode |
| sap (inseto: strength sap, life sap) | sugador (sugador de força, sugador de vida) |
| weep (líquen: honey weep) | gotejo (gotejo de {{w|mel}}) |
| corpse | cadáver de X |
| fangs / tusks / claw (caranguejo) / claw (garra) | presas / colmilhos / pinça / garra |
| metachrome X | X de {{metachrome|metachrome}} |
| mayor / elder (títulos de herói) | prefeito / ancião |
| croc | crocodilo (sultan croc → crocodilo-sultão) |
| ape | símio |

## Termos com pesquisa etimológica

## gyre wight
- Origem: "gyre" do latim *gyrus* / grego *gyros* (giro, volta; ecoa "The Second Coming" de Yeats). "wight" do inglês antigo *wiht* (criatura, ser), hoje arcaico para ser sobrenatural/morto-vivo (os "barrow-wights" de Tolkien).
- Proposta: "espectro do giro" ("giro" é o mesmo radical latino; "espectro" cobre o sentido de ser sobrenatural). "gyre wight of Agolgot" → "espectro do giro de Agolgot"; "gyre wight apotheote" → "espectro do giro apoteota".
- Alternativa: "aparição do giro".

## Sightless Way
- Proposta: "Caminho Cego" (noviço/discípulo/dervixe/caçador do Caminho Cego). Nome descritivo de uma via espiritual, traduzido como "Great Salt Desert". Outras sessões (diálogos) devem usar o mesmo.

## Beetle Moon
- Proposta: "Lua-Besouro" (nome descritivo da lua de Qud).

## qudzu
- Origem: trocadilho com *kudzu* (do japonês *kuzu*, trepadeira invasora) + Qud.
- Proposta: manter "qudzu" (nome inventado).

## rustacean
- Origem: trocadilho rust + crustacean. Em PT daria "ferrustáceo", mas pela regra de nome inventado ficou "rustacean". Gerente pode preferir "ferrustáceo".

## newfather
- Clérigo Mechanimist ("new" + "father", padre). Proposta: "neopadre" (grand newfather → "grão-neopadre"). Alternativa: manter "newfather".

## nimrod
- Origem: Nimrod/Nemrod, "poderoso caçador" (Gênesis 10:9). Em PT dicionarizado "nemrode" (grande caçador). "Naphtaali nimrod" → "nemrode Naphtaali".

## ray cat
- "ray" no sentido de radiação. Proposta: "gato-raio".

## chrome
- Glossário lista "chrome" como [EN]; usei **"cromo"** (metal comum: "pirâmide de cromo", "bugigangas de cromo"), igual à qud-itens. Gerente decide.

## Outros
- Templar: "Knight Templar" → "Cavaleiro Templar"; "Banner-Knight" → "Cavaleiro-Porta-Estandarte"; "Gunner-Knight" → "Cavaleiro-Artilheiro"; "Wraith-Knight Templar of the Binary Honorum" → "Cavaleiro-Espectro Templar do Honorum Binário".
- svardym jut / svardym eld: "eld" (inglês arcaico, velhice) → "svardym ancião"; "jut" mantido (sentido de estágio incerto).
- Stilt (Six Day Stilt) mantido [EN]: "protetor do Stilt", "Sumo Sacerdote do Stilt", "{{c|stilt de cromo}}".

## Pendentes que deixei com ▶ (são gramática; tratar na fase 2)
- `PronounSet` (she/her, He/Him/..., xe/xem/xyr): conjuntos de pronomes analisados pelo motor. Creatures.p04 (6 linhas).
- `IndefiniteArticle` "a" do Unimax (Creatures.p03:125): artigo inglês; em PT seria "um".
- Goatfolk `VillageActivity` "ramming things with @their@ horns" (Creatures.p02:30): pronome `@their@`.
- `HumanApothecary` (Creatures.p02): traduzi com `=pronouns.personTerm=` como "deste velho =pronouns.personTerm=" (masculino); revisar na fase 2.

## Fase 2 (gramática PT-BR): decisões e construções não cobertas
- Descrições de criaturas: possessivo de terceiros escrito **depois** do substantivo (`a cabeça cilíndrica =pronouns.possessive=` → "dele/dela"). Sai "seu" depois do substantivo só se o alvo for o jogador (não ocorre nas descrições de criaturas).
- Verbos com `:afterpronoun` mantêm o parâmetro e vão no infinitivo (`=verb:ser:afterpronoun=`, `=verb:ter:afterpronoun= sido`). Tempos compostos ("has devoured", "'ve become") viraram presente ou "ter + particípio" ("tem sido"); revisar no jogo.
- `=pronouns.This=` (Creatures.p01 "This brawny... man" e p03) **ficou como no original**: não consta na tabela; não sei se existe replacer PT. Pede cobertura (talvez "este/esta").
- `=subject.verb:turn=` do Asphodel virou `=subject.verb:voltar=`; verbos sem sujeito (`=verb:avançar=`, `=verb:ser=`) saem sempre no singular.
- Textos de histórias de Items/HiddenObjects com `=player.Subjective=`/`=player.possessive=` ficaram, onde possível, sem pronome ("Pela exibição de astúcia extraordinária"); onde o pronome ficou, o jogador aparece como "você" numa narração em 3ª pessoa. Pede replacer específico de narração.
- `=this.refname=`, `=name=`, `=month=`, `=spice:...=`, `=terrain.t=`, `=mostHatedFaction.t=` mantidos; frases em volta reordenadas. "Of faction.t" ficou `de =x.t=` (o replacer `.t` não conjuga preposição; talvez trocar por `.de.the.name`).
- Descrições com `=pronouns.possessive=` + verbo no singular em grupos plurais (woodsprogs, "=pronouns.Subjective= são claramente...") foram escritas em plural literal quando o original estava em plural literal.

## Fase 2, rodada 2 (lote 4)
- As descrições de criaturas (Mehmet, Tam, fazendeiros, camelitas) já estavam traduzidas com `=pronouns.possessive=` depois do substantivo e `=verb:x:afterpronoun=` no infinitivo; o inglês misto visto no jogo vinha de build anterior. Nada pendente nos 4 Creatures (`--fase2-coberta` = 0).
- Quests (gospels): `player.t's` escrito depois do substantivo ("os olhos em forma de disco `=player.t's=`"); frases com `player.subjective/objective` reformuladas sem pronome ("ali, realizou…", "lhe ensinaram"). `Soft` (lugar sob Chavvah) mantido em inglês ("o brilhante Soft"): precisa de decisão de nome. `.article` do spice mantido ("um céu `=spice:commonPhrases.strange.!random.article=` e campestre") — conferir no jogo se sai "um estranho".
- Items.p03 `LifeSaver`: `=object.name= =subject.name's= =object.verb:explodir= para fora, destruindo-se…` (sem artigo: o validador exige `=object.name=` igual).
- Liquids: "reagir com o líquido `=liquid.name=`" (evita adivinhar gênero); `glitch` → "`=verb:falhar=` e `=verb:virar=` `=object.an=`".
- DamageTypes: mensagens de morte passivas ("foi morto/dissolvido…") reescritas como "`=target.It.does:morrer=` `=accidental.if:acidentalmente=` por dissolução/congelamento/… `=reflected.if:via dano refletido=` por obra de `=responsible…=`" para evitar concordância de particípio. `messageWithOrigin` de item: "de dano ácido com `=origin.the.name's.item#source=`"; de efeito: "de dano da desintegração `=origin.the.name's=`".
- Bloqueado (continua ▶): HiddenObjects.p01 (44 não cobertos), Items.p01/p02 (45/25), ZoneTerrain 6, Creatures `PronounSet`/`@their@` (7), Liquids 7, Foods 2, Items.p04 2.
