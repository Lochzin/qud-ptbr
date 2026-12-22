# Propostas da sessão qud-itens (Items.p01–p04)

## Tabela de componentes (usada sempre igual)

Ordem em português: substantivo + "de" + material, com o shader envolvendo só o material:
`{{Y|steel}} dagger` → `adaga de {{Y|aço}}`; `{{K|{{crysteel|crysteel}} dagger}}` → `{{K|adaga de {{crysteel|crysteel}}}}`.
`two-handed X` → `X de duas mãos`. `flawless` → `impecável` (depois do material: "adaga de crysteel impecável").

### Materiais

| Inglês | PT-BR | Nota |
|---|---|---|
| bronze / bell bronze | bronze / bronze de sino | real |
| iron / wrought iron / cast iron | ferro / ferro forjado / ferro fundido | real |
| steel / carbon steel | aço / aço-carbono | real |
| carbide | carbeto | real (carbeto é a forma corrente no Brasil; PT-PT "carboneto") |
| folded carbide | carbeto dobrado | técnica real de forja (dobrar o metal) |
| fullerite | fulerita | real: forma sólida do fulereno (C60). PT "fulerita" |
| fullerene | fulereno | real |
| crysteel | **[EN] crysteel** | inventado (crystal + steel) |
| zetachrome | **[EN] zetachrome** | inventado |
| obsidian | obsidiana | real |
| plastifer | **[EN] plastifer** | inventado (plastic + ferrum) |
| chrome (metal) | cromo / cromado | metal real. Obs.: o GLOSSÁRIO lista "chrome" como [EN]; aqui uso o metal comum ("revólver cromado"). Gerente decide |
| leather / wooden / wool / flax | couro / de madeira / lã / linho | |
| azzurum, brinestalk, witchwood, nutwood, kingswood | **[EN]** | inventados |
| gaslight | **[EN] gaslight** | tecnologia inventada (nome-shader) |

### Tipos de arma

| Inglês | PT-BR |
|---|---|
| dagger / kris / kukri / flyssa / khopesh | adaga / kris / kukri / flyssa / khopesh (armas reais de nome estrangeiro, mantidas) |
| long sword / great sword / two-handed sword | espada longa / montante / espada de duas mãos |
| vibro dagger / vibro blade / vibrokhopesh | vibroadaga / vibrolâmina / vibrokhopesh |
| wristblade / cleaver / chisel | lâmina de pulso / cutelo / cinzel |
| utility knife / potter's knife / butcher knife | canivete / faca de oleiro / faca de açougueiro |
| battle axe / hand axe / throwing axe / halberd | machado de batalha / machadinha / machado de arremesso / alabarda |
| vinereaper | ceifa-vinhas (vine + reaper, palavras comuns) |
| club / cudgel / mace / hammer / war hammer / maul | clava / porrete / maça / martelo / martelo de guerra / malho |
| staff / walking stick / rod / baton / whip | cajado / bengala / bastão / cassetete / chicote |
| stun / prayer / syphon | atordoante / de oração / sifão |
| maghammer, turbow, eigenrifle, eigenpistol, spaser, hypertractor | **[EN]** (palavras-valise inventadas, nome de marca) |
| rifle / carbine / sniper rifle / musket | rifle / carabina / rifle de precisão / mosquete |
| pistol / revolver / semi-automatic pistol | pistola / revólver / pistola semiautomática |
| shotgun / pump shotgun / combat shotgun / shotgun shell | espingarda / espingarda de bomba / espingarda de combate / cartucho de espingarda |
| chain X / chaingun | X em cadeia / metralhadora em cadeia |
| bow / short bow / compound bow / arrow | arco / arco curto / arco composto / flecha |
| grenade mk I | granada ... mk I (mk mantido) |
| launcher / pump / cannon / beam / ray | lança- / bomba / canhão / feixe / raio |
| grappling gun / grapnel | lança-gancho / arpéu |
| light rail / hand rail | trilho de luz / trilho de mão |

### Armaduras e roupas (ver também p02)

| Inglês | PT-BR |
|---|---|
| robe(s) / tunic / toga / kilt / apron / cloak / vest | manto(s) / túnica / toga / kilt / avental / capa / colete |
| armor / mail / chain mail / ring mail / plate | armadura / malha / cota de malha / cota de anéis / placas |
| helmet / gloves / boots / gauntlets / buckler / shield | elmo / luvas / botas / manoplas / broquel / escudo |
| power armor | armadura motorizada |

## Atributos que **não** traduzi (deixados com ▶, dependem de gramática)

- `PassByVerb`, `ActivationVerb`, `VerbOnBootInitialized/Done/Aborted`, `HarvestVerb`, `Verb`: verbos soltos que o motor conjuga em inglês ("whizzes past you"). Traduzir agora daria "zunirs". Tratar na FASE 2.

## Atributos mantidos iguais (só tirei o ▶)

- `xtagGrammar` `Proper`/`massNoun` = `true`/`false`: são booleanos.
- `NameForStatus` (`ServoAssist`, `DriveTrain`...): identificadores técnicos em CamelCase; mantidos em inglês.
- `MakersMark.CrafterName` (Sparafucile): nome próprio.

## Termos para o glossário

## unaccrete
- Origem: "accrete" (lat. *accrescere*, crescer por agregação) + "un-".
- Proposta: "desagregar-se". Ocorrência: MineShell.

## Quill Fling (habilidade)
- Proposta: "Arremesso de Espinhos". quills = espinhos, quill = espinho.

## Stinger (variantes)
- Proposta: "Ferrão (Veneno Envenenante)", "Ferrão (Veneno Paralisante)", "Ferrão (Veneno Confusional)". Conferir com a sessão de mutações.

## Rodada 2 — objetos do mundo (Furniture, HiddenObjects, Walls, Foods, Data, Widgets, PhysicalPhenomena, WorldTerrain, ZoneTerrain)

### Decisão a validar: `NameForStatus`
Na rodada 2 traduzi `NameForStatus` e nomes de status parecidos para CamelCase em português (ex.: `Intercom` → `Interfone`, `PilotLight` → `Chama-piloto`, `ServoMotors` → `Servomotores`, `HyperbioticSystems` → `SistemasHiperbióticos`, `OrbitalStabilization` → `EstabilizaçãoOrbital`). Em Items (rodada 1) ficaram em inglês. **Precisa de decisão do gerente**: uniformizar para um dos dois.

### Termos novos
| Inglês | PT-BR |
|---|---|
| plank / strip / fiber / mass / cord / thatch / rope / vine / bundle / twine / frond | tábua / tira / fibra / massa / cordão / palha / corda / vinha / feixe / barbante / fronde |
| flesh / colony / polyp / finger / clump / ball / sponge / tunnel / ring / cheek / prism / shard / crystal / leaf / grass / rind / limestone | carne / colônia / pólipo / dedo / aglomerado / bola / esponja / túnel / anel / bochecha / prisma / caco / cristal / folha / capim / casca / calcário |
| shale / sandstone / marl / rock salt / gypsum / oolite / serpentinite / slate / quartzite / granite / basalt | xisto / arenito / marga / sal-gema / gipsita / oólito / serpentinito / ardósia / quartzito / granito / basalto |
| raw X meat / X jerky / X gland | carne crua de X / charque de X / glândula de X |
| mover / palanquin | mover (mantido) / palanquim |
| slynth + ofício | slynth irrigador, monge-chave, batedor, boca-de-sidra, exilado, flautista, cantor, amigo, aldeão |
| `=creatureRegionAdjective=` / `=creatureRegionNoun=` | reordenados: substantivo antes (“urso =creatureRegionAdjective=”, “=creatureRegionNoun= urshiib”) |
| figurine of X | estatueta de {{B|safira}} de X |

### Pendentes de propósito (FASE 2)
`DefiniteArticle`/`IndefiniteArticle`/`iArticle`/`adjunctNoun` (the, some, clump), `PassByVerb`, `VerbOnBoot*`, e `Interactable.Message` com `=object.Does:are=` ficaram com ▶.
