# API de tooltip / Olhar / título de diálogo (Caves of Qud 2.0.212)

Fonte: `Assembly-CSharp.xml` (docs) + **assinaturas lidas dos metadados de `Assembly-CSharp.dll`** (System.Reflection.Metadata, script `scratchpad/sig.ps1`; sem decompilar IL). Tudo abaixo "assinatura" = **confirmado**. Quem chama quem = **não verificado** (não li IL).

## Candidatos
| Função | Assinatura | Patcheável? | Certeza |
|---|---|---|---|
| (a) tooltip do mapa/objeto e Olhar: `XRL.UI.Look.GenerateTooltipInformation` | `public static Look.TooltipInformation (GameObject)` — **struct** (não aceita `== null`; compilado e conferido) com campos públicos `DisplayName, FeelingText, DifficultyText, WoundLevel, LongDescription` (string) e `IconRenderable`; propriedade `SubHeader` | Sim, Postfix com `ref Look.TooltipInformation __result`, alterando `LongDescription` | assinatura 100%; uso real pelo tooltip ~85% (XML: "Generates a list of text fields and a renderable to use for the looker tooltip") |
| (b) `XRL.UI.Look.GenerateTooltipContent` | `public static string (GameObject)` — "bloco só texto usado pela UI de texto e outros lookers" | Sim, Postfix `ref string __result` | assinatura 100%; uso ~75% |
| Outros do `Look` | `QueueItemTooltip(Vector3, GameObject, bool, UnityEngine.GameObject)`, `ShowItemTooltipAsync(...)`, `SetupItemTooltipAsync(GameObject, ModelShark.TooltipTrigger) -> Task` (tooltip de itens/inventário), `QueueLookerTooltip(int,int,string,int)`, `ShowLooker(int,int,int) -> Cell`, `GetTargetAt(...)`, `HideTooltips()`; estado `Look.Looker : Look.LookerState` (campos `CurrentDescriptionObject`, `UpdateTooltip`, `Block`...) | públicos, mas assíncronos/UI Unity: **não patchear** | só para referência |
| (c) título do diálogo: `XRL.UI.ConversationUI.GetTitle` | `public static string ()`; `ConversationUI.Speaker/Listener` são `public static GameObject` | Sim, Postfix `ref string __result`, usando `ConversationUI.Speaker` | assinatura 100%; que o painel use `GetTitle()` ~80% (`Popup.ShowConversation(string Title, GameObject, ...)` é o caminho legado) |
| Idioma ativo | `XRL.Language.LanguageLoader.ActiveLanguage` `public static string` (getter) — citado no XML (`ModDirectory.Lang`: "códigos de idioma que devem incluir ActiveLanguage") | leitura | existe 100%; valor exato "pt-BR" ~90% |
| Blueprint do objeto | `GameObject.Blueprint` campo público `string`; `GameObjectBlueprint.Inherits` (string), `Name` | leitura | 100% |
| Plugin de UI do Olhar | `ILookerUIPlugin` (`Init()`, `ResetState(Look.LookerState)`) + `[LookerUIPlugin]`: "mod support class to augment the looker UI" | alternativa oficial, mas só tem Init/ResetState conhecidos; não vi método de desenho | não usado |

## Não é o ponto de patch
`DescriptionBuilder` (monta o **nome** do objeto, não a dica), `GetLongDescription` (não achei assinatura pública no XML; a descrição vem de `Description.Short`), `Translator.Provider.CreateDescriptionBuilder`. Mexer neles mudaria o nome exibido em todo lugar.

## Decisões / riscos
- Harmony: mods carregam `[HarmonyPatch]` em .cs automaticamente (wiki Modding:Harmony; exemplo com Prefix em `MessageQueue.Add`). Três classes de patch separadas: se uma falhar ao aplicar, as outras sobrevivem.
- Tabela blueprint→inglês cobre só blueprints com `Render DisplayName` **próprio** (os XML de `original/` são só `Load="Merge"`, sem `Inherits`). Criaturas/itens que herdam o nome do pai sem redefini-lo não aparecem (limitação conhecida; futuro: subir `GameObjectBlueprint.Inherits` em runtime).
- Objetos que mudam de nome em jogo (heróis nomeados, itens com modificadores) mostram o inglês do blueprint-base (ex.: "Snapjaw Hero 0" → "snapjaw warlord").
- Não confirmado se o tooltip flutuante de itens (inventário) passa por `GenerateTooltipInformation`; se não, falta patchear o caminho `SetupItemTooltipAsync`.

---
## Atualização 0.3.0d — por que a linha "Original:" não apareceu (hipóteses) e novos candidatos
Fato: `build_log` mostra "Applying Harmony patches... Success" e nenhuma linha `[QudPTBR]` no Player.log. Hipóteses: (1) `Debug.Log` não chega ao Player.log do jogo (que usa `MetricsManager.LogInfo(string)`, global, confirmado no DLL); (2) a dica/Olhar não passam por `Look.GenerateTooltip*` nesta build.
Candidatos novos (assinaturas confirmadas nos metadados), todos com diagnóstico em `extras/Originais.cs`:
- `XRL.World.Parts.Description`: `GetShortDescription(bool,bool,string)->string`, `GetLongDescription()->string`, `GetLongDescription(TextBuilder)`, `GetFeelingDescription(GameObject)`, `GetDifficultyDescription(GameObject)` (públicos; objeto via `ParentObject`). **É o candidato da alternativa (3):** Postfix em `GetShortDescription`/`GetLongDescription` acrescentando "{{K|Original: x}}" ao `__result` mudaria a descrição em todo lugar que a mostra (Olhar, descrição do inventário). Risco: aparece também em outras telas, e em texto de diálogo se algum usar. Só implementar depois que o diag provar quem é chamado.
- `GameManager.ShowTooltipForTile(int,int,string)` (instância, pública) — dica do mouse sobre tile.
- `ModelShark.TooltipTrigger.SetText(string,string)` e `ModelShark.TooltipManager.SetTextAndSize(TooltipTrigger)` — o widget real da dica (preenche campos de texto por nome). Patch por reflexão (`AccessTools.TypeByName`) para não exigir referência a UnityEngine.UI na compilação do mod.
- `Look.SetupItemTooltipAsync/QueueItemTooltip/ShowItemTooltipAsync/QueueLookerTooltip/ShowLooker` e `Qud.UI.NearbyItemsWindow.ShowTooltip(ObjectFinderLine.Data)`, `Qud.UI.BaseLineWithTooltip.StartTooltip(GameObject,GameObject,bool,RectTransform)`.
- Fallback por dados (pior caso): nenhum campo de blueprint serve; seria acrescentar a linha em `Description Short` de cada objeto (2772 entradas em `trabalho/`), o que polui a descrição e foge ao escopo.

---
## Atualização 0.3.0e — fatos novos
- Varredura de IL (opcodes ldfld/call com token): `Look.TooltipInformation` é **lido** por `Look.QueueLookerTooltip` (lambda do hover), `Description.HandleEvent` (popup do Olhar), `BaseLineWithTooltip.StartTooltip` e `GenerateTooltipContent`; campos usados: `DisplayName`, `SubHeader`, `IconRenderable`, `LongDescription`, `WoundLevel`. Logo `LongDescription` **é** exibido; `FeelingText`/`DifficultyText` alimentam `SubHeader`.
- `Description.HandleEvent` e `BaseLineWithTooltip.StartTooltip` chamam `Look.GenerateTooltipInformation`; `GameManager.ShowTooltipForTile` (lambda) chama `QueueLookerTooltip`. `SetupItemTooltipAsync`/`ShowItemTooltipAsync` chamam `GenerateTooltipContent` (tooltip de itens).
- Falta explicar por que a linha de `LongDescription` não apareceu para TamSign em 0.3.0d. Em 0.3.0e há segunda via (Postfix em `Description.GetShortDescription`, que o próprio `GenerateTooltipInformation` consome) e diag `long.fim=` mostra o final do texto de `LongDescription` depois do patch.
- Dados: `gerar_originais.py` lê `StreamingAssets\Base\ObjectBlueprints\*.xml` (remove refs `&#0;` inválidas), resolve `Inherits` e inclui `Titles Ordinary` ("Tam, dromad merchant"). 3996 entradas, em C#.
