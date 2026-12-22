# Propostas — sessão regras (Skills, Mutations, Statistics, Options etc.)
Tabela completa de nomes: `propostas/qud-regras-nomes.md`.

## PronounSets (aguarda decisão da gerente; neopronomes deixados com ▶)
- player: você/você/seu/seu/você mesmo; plural/player: vocês/vocês/seu/seu/vocês mesmos (aplicado).
- Proposta para sie/hir, xe/xem, ze/zir: equivalente neutro brasileiro **elu / elu / delu / delu / elu mesme** (os três conjuntos viram o mesmo). Alternativa: manter os originais em inglês.

## Termos e escolhas
- Abreviações de atributos: FOR/For, AGI/Agi, VIG/Vig, INT/Int, VON/Von, EGO; nível = NV/Nv. Siglas AV, DV, MA, QN, MS, HP, AP, MP, SP, XP, AR/CR/ER/HR mantidas.
- Berserk! → **Fúria!** (berserkr, nórdico "camisa de urso"; "fúria" é o sentido corrente em PT).
- Butchery → **Carneação** (de "carnear", termo rural brasileiro para abater/esquartejar).
- Nostrums → **Mezinhas** (latim *nostrum*, "o nosso [remédio]", remédio de charlatão; "mezinha" = remédio caseiro).
- Physic → **Medicina** (arcaico "physic" = arte de curar). Apothecary → Boticário.
- Snake Oiler → **Banha de Cobra** (equivalente idiomático do "snake oil" no Brasil).
- Fastest Gun in the Rust → **Gatilho Mais Rápido da Ferrugem** (trocadilho com "Fastest Gun in the West").
- Convalessence → **convalessência** (trocadilho convalescence + essence; funciona igual em PT).
- Syzygyrior → **Siziguerreiro** (sizígia + guerreiro). Spinnerets → Fiandeiras (termo de aracnologia). Mass Mind → Mente Coletiva. Black ooze → chorume negro.
- Conatus → mantido (Spinoza, latim "esforço").
- Modo de jogo Roleplay → Interpretação; Wander → Andança.

## Observações para a gerente
- Unidades (`Unit=` "rank", "day", "serving"...): escolhi palavras que fazem plural com +s (posto, dia, dose, quadrado, rodada, grau, movimento, impacto, HP), caso o motor pluralize em inglês. Conferir no jogo.
- `<key>` de InventoryActions: mantive as mesmas teclas do original para evitar conflitos.
- Verbos de congelamento de Liquids (sublimate/solidify/congeal) ficaram com ▶: o motor provavelmente conjuga em inglês.
- DamageTypes: todo FASE2. Pendentes que ficaram em inglês: "You place [An] [X] mine" e "You tinker [An] [X]" (artigo inglês via stat).

## 2ª leva (Factions, Quests, Relics, Worlds, Strings.p10–p13, appendix)
- Mantidos em [EN]: kendren, faundren, kippers, vinewafer, yuckwheat, witchwood, Hindriarch, Eskhind/Kesehind etc., Hydropon, Exodus→"Êxodo" (traduzido), Chavvah, Tomb of the Eaters (nome próprio, mantido), Spindle, Putus Templar.
- Traduzidos: Grand-Doe→Grã-Corça; Warden→Guardião; Seekers of the Sightless Way→Buscadores do Caminho Cego; Children of Mamon→Filhos de Mamon; Daughters of Exile→Filhas do Exílio; Merchants'/Farmers' Guild→Guilda dos Mercadores/Agricultores; wights→wights (mantido, glossário); glotrot→glotopodridão.
- Mods: nomes de status "Techscanning NameForStatus" (HeatingElement etc.) traduzidos em PascalCase PT (ElementoAquecedor…). Se o motor os usar como chave, reverter para EN.
- Strings com variáveis que contêm texto inglês dentro do próprio `=var:texto=` (ex.: `=bonus.sign:decreased by::increased by=`, `=twoSlots.if:four:two=`, `=sameDirection.if:also ::=`, `=analgesic.if::, painful=`, `=object.Doesly:already:have=`) ficaram com ▶ (FASE2): o validador proíbe alterar variáveis.
- Vento (Strings.p13): descrições como substantivos sem artigo ("brisa suave", "intensidade de vendaval") para encaixar em "com =newWindDesc=".
- Calendário: "=year= AR" → "=year= DR"; "Ides" → "Idos".

## Naming.xml (nomes gerados)
- Epítetos neutros em gênero, compostos com hífen: Quebra-Crânios (Skullsplitter), Devora-Corações (Heart-eater), Devora-Homens, Cata-Crânios, Provoca-Ursos, Rosna-Fogo, Estripa-Tripas, Come-Pirralhos, Rasteja-Fundo, Andarilho-Lateral (skuttler = escarvar de lado), Mira-Estrelas, Morde-Corações, Duas-Línguas (twicetalker), Bebe-Almas (Souldrinker; "Mamon Souldrinker" em Quests ficou em EN), Dedo-Branco, Chifre-Fendido, Rei-das-Cavernas.
- Cognomes mecanimistas: "Escolha de Shekhinah", "Louvor-do-Cromo", "Predileção dos Pais de Prata" (substantivos, servem a ambos os gêneros); "Menino-Baetyl".
- Ordem: adjetivo que vinha antes do substantivo foi movido para depois quando soa melhor ("o =creatureTypeCap= =position= =adjective=", "=creatureType= lendário", "=role= Barathrumite =adjective="). Babuíno: "o Baboon =position= de 7 anéis".
- Prefixos de sítios goatfolk/qlippoth (concatenados): Cinza, Negro, Sangue, Osso, Fendido, Samambaia, Coração, Lua, Musgo, Chuva, Seiva, Crânio, Estrela, Branco, Fantasma, Pó, Espectro, Sonho, Cinzento, Penumbra, Tênue, Crepúsculo, Sempre, Nulo.
- Templates de sítios: "Bananal =name=", "Ruínas Barrocas =name=", "Selva Profunda =name=", "Dunas de Sal =name=" etc.; Moon Stair, Palladium Reef e Spindle ficam EN.
- Sinais ▶ removidos sem tradução: sílabas/grunhidos (O, OO, AH, CAW, baaaaaah, !!!), dígitos hex, [ERROR...], spice.*, =variáveis=, Resheph, thaddeus.
- PENDENTE (palavras reais sem ▶, liberadas por engano?): Crab adjective echoing/massive; Snapjaw hulking/learned/nimble; Troll twisted/hulking/bestial; Bird dour/merry; Barathrumite role tinker/tutor; mayorSyn mayor/elder, king/queen/senator/viceroy; Goatfolk/Qlippoth site `location` e `forest` (bend, bite, bow, cleft, deep, pool, star, void, well, dream, myth, calm; bosk, dale, dell, glade, glen, gorge, grove, meadow, root, vale, weald, weep, wood, hollow); Issachari infixos by/in/near/on/upon; postfix "son". Não editei por não terem ▶ (regra do GUIA); sem tradução, aparecem misturados ao português.
- (Naming.xml, atualização) O PENDENTE acima foi resolvido: traduzidas 157 palavras reais sem ▶ — adjetivos/papéis de heróis (ressonante, massivo, corpulento, letrado, ágil, retorcido, austero, jovial, funileiro, prefeito/ancião, rei/rainha/senador/vice-rei), location/forest de sítios goatfolk e qlippoth (mata, vale, grota, clareira, vargem, garganta, bosque, prado, raiz, várzea, selva, pranto, floresta, oco, curva, mordida, arco, fenda, fundura, lago, estrela, vazio, poço, sonho, mito, calma), plantas (faia, bulbo, moita, samambaia, fronde, reduto, folha, mecha, carvalho, pinheiro, ameixa, arbusto, ramo, abeto, vinha, salgueiro, lenho, erva), fungos (agárico, boleto, chapéu, carpo, colônia, báculo, babado, líquen, bolor, morchela, protista, cogumelo, micélio, esporo, banquinho, bando, hifa, poro, talo, écio), mechas templares (brilho, pérola, honra, fé, vitória, fiel, guerra, … ; filho, criança, parente, dia, noite, queda, primavera, verão, inverno, cacho, comedor, porco, corcel, égua, xá, chefe), cervo/corça (Hindren), infixos Issachari (junto a, em, perto de, sobre, acima de), marisco/caranguejo/verme.
- Deixados como estão por serem fragmentos de nomes gregos/latinos/bíblicos ou sílabas e não palavras: aster, lion, poly, anti, octa, hexa, cubi, pater, dates, hero, solo, moth, shop, bawl, bowl, wow, late, belle, gilde, roof, sad, fan, ghter/ther/ster (termos de parentesco gerados), lisk, trice, cordy, chant, ceps.

## FASE2 (p08–p11, DamageTypes, Liquids, Quests)
- Estados "ser/estar + adjetivo" (`Does:are= empty/sealed/destroyed/jammed/exhausted`) concordam em gênero com o sujeito, que é desconhecido. Reescritos sem adjetivo flexionado: "=subject.Does:ficar= sem munição", "=subject.Does:sofrer= um travamento", "=subject.Does:ter= o reservatório já cheio", "=subject.Does:sucumbir= à destruição", "=subject.Does:estar= sem nada dentro". "Was X'd" (`It.does:were= killed`) virou "=target.It.does:morrer= ... por dano refletido" (a gramática só tem presente).
- `are|aren't|won't|don't` negativos viram verbos positivos: carecer de, recusar, deixar de.
- "Subject.its X" → "X =subject.possessiveAfter=" (depois do substantivo); `object.of/in/to` → `.de.the.name`, `.em.the.name`, `.a.the.name`.
- "drams" → `=n.things:dracma=`; "unit" → `unidade`; "square" → `quadrado`; "turn" → `turno`; "serving" → `=n.pluralize:porção:porções=`; cooldown → "tempo de recarga"; lattice → "treliça"; compute power → "poder de computação"; pours out → "cai/escorre" para evitar concordância.
- Mantidos com ▶ (validador rejeita ou traz inglês dentro de variável): `=x.if:English text=` (`accidental.if:accidentally`, `reflected.if:via reflected damage`, `usesCharge.if:When powered, destroys:Destroys`, `partial.if:partially`, `containers.ifAny:in =`), `already.sign:one:another`, `Doesly:accidentally:destroy`, `=min.range: to #max=`, `head.isPlural`. Totalizam 10 em DamageTypes, 1 em p08, 1 em p08 (314), 5 em p09, 1 em p11. Só liberam quando a gramática aceitar parâmetros traduzidos nesses replacers.
- NameForStatus (nota antiga acima, "PascalCase PT") está OBSOLETA: decisão do gerente = fica em inglês.
- Pontos fracos para revisão: `=subject.ThisCreature=`, `=object.This=`, `IndicativeDistal`, `descriptiveCategory:matchPlurality` foram traduzidos supondo "este/aquele/categoria" no C#; confirmar no jogo.
