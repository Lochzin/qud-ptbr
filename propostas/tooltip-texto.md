# Viabilidade: palavra criativa sublinhada + bloco flutuante com o original (v0.3.0f)

Fonte: metadados + varredura de IL de `Assembly-CSharp.dll` e strings de `Unity.TextMeshPro.dll` (nada executado no jogo). **Confirmado** = existe no DLL com a assinatura dada; **presumido** = depende de teste.

## 1. Como o jogo desenha texto corrido (confirmado)
- UI moderna usa **TextMeshPro** (`TMPro.TextMeshProUGUI`). Wrapper do jogo: `XRL.UI.UITextSkin` (campo `_tmp : TextMeshProUGUI`, `text`, `formattedText`, `StripFormatting`; `SetText(string)->bool` público; `SetTheText(ReadOnlySpan<char>)` não público; `Apply()`, `Awake()`, `Start()`, `get_tmp()` não público).
- Conversor do markup do jogo (`{{W|..}}`, `&y`, `^k`) para rich text do TMP: **`XRL.UI.Sidebar.FormatToRTF`** — 3 sobrecargas públicas estáticas: `(string,string)->string`, `(TextBuilder dst, TextBuilder src, string)`, `(string, TextBuilder, string)`; e `Qud.UI.RTF.FormatToRTF(string,string,int,bool)->string`, `Extensions.ToRTFCached(string,int,bool)`.
  Quem chama (IL): `UITextSkin.SetTheText` → `Sidebar.FormatToRTF`; `Qud.UI.RTF.FormatToRTF` ← `MessageLogWindow._AddMessage`, `SelectableTextMenuItem`, `OptionsRow`, `UIHotkeySkin.Apply`, `TextBlock.GetRTFBlock`, tooltips (`Look.ShowItemTooltipAsync/SetupItemTooltipAsync`), `QudItemListElement.InitFrom`. Ou seja: **todo texto da UI Unity (diálogo, popup do Olhar, mensagens, livros via TextBlock) passa por `Sidebar.FormatToRTF`/`RTF.FormatToRTF`** — é o ponto único para transformar uma marca nossa em tags TMP. (Há ainda a UI "console/classic" `ConversationUI.RenderClassic` por tiles de caracteres — não aceita tags; fora de escopo.)
- O jogo **não usa** `<link>`, `<u>`, `<mark>`, `<sprite>`, `FindIntersectingLink` em nenhuma string de `Assembly-CSharp.dll`; só `<color=...>` e `<i>` aparecem. Logo, o suporte do TMP existe (`Unity.TextMeshPro.dll` tem `TMP_TextUtilities.FindIntersectingLink/Word/Character/Line`, `TMP_LinkInfo`), mas **nunca foi exercitado pelo jogo**: o teste do gerente (u/link/color/b/i/mark) decide se `FormatToRTF` deixa passar tags cruas ou as escapa/remove.
- Hover/pointer: o jogo tem `IPointerEnter/Exit/Click/Down/UpHandler`, `FrameworkHoverable` (`OnHoverIn/Move/Out`), e `ModelShark.TooltipTrigger/TooltipManager` (tooltips por componente; `SetText(string,string)`, `ShowManually(bool, Vector3, bool, bool)`, `Popup(float, GameObject)`, `TooltipManager.SetTextAndSize`). Posição do mouse: `Input.mousePosition` aparece 1× (get_mousePosition); `RaycastAll` 1×; `AddComponent` 2×.

## 2. Desenho proposto
**(a) Marcar no texto.** Marca própria que sobrevive ao pipeline de strings (replacers, `=...=`, contrações): ex. `{{ptn|estalaqueixo|snapjaw}}`? Problemas: nosso texto é traduzido por humanos/IA em `trabalho/*.xml`; inserir marcas em milhares de frases é caro e frágil (plural, gênero, contrações "do estalaqueixo"). Alternativa **automática, sem tocar nos XML**: no Postfix de `FormatToRTF` (string de saída já em RTF), procurar as palavras criativas (pt_singular/pt_plural de `nomes/*.tsv`, palavra inteira) e envolver: `<u><link="snapjaw">estalaqueixo</link></u>` (ou `<color=#...>` se `<u>` falhar). O mapeamento pt→inglês vem de um dicionário gerado (como `OriginaisData`). Custo: regex por texto exibido (cache por string; `Extensions.ToRTFCached` já faz cache). Risco de falso positivo ("girshinho" sempre é a criatura; ok).
 Se o gerente preferir marca explícita: `{{ptn|pt|en}}` → o mesmo Postfix a expande (e os outros caminhos de texto, ex. log de mensagens, devem remover a marca se não passarem por FormatToRTF).

**(b) Hover.** Duas rotas:
1. *Componente*: Postfix em `UITextSkin.Awake`/`Apply` adicionando um `MonoBehaviour` nosso (`IPointerMoveHandler`/`Update`) que chama `TMP_TextUtilities.FindIntersectingLink(tmp, Input.mousePosition, camera)` e mostra um bloco. Precisa que o TMP tenha `raycastTarget` e que o mod possa `AddComponent` de tipo do assembly compilado (Mono costuma aceitar; presumido).
2. *Poller sem componente (preferida p/ risco)*: um Postfix em um método chamado todo quadro (candidato `GameManager.Update`; **não verificado** que exista/seja público — checar) que faz `EventSystem.current.RaycastAll`, pega o `TextMeshProUGUI` sob o mouse e chama `FindIntersectingLink`. Só roda quando algum link está presente (flag global ligada pelo Postfix de FormatToRTF).
 **Bloco flutuante:** (i) reaproveitar `TooltipManager`/`TooltipTrigger.ShowManually(true, posição, ...)` com `SetText(campo, "Original: snapjaw")` — exige um `TooltipTrigger` com `tooltipStyle` válido; o mais simples é clonar o do tooltip do Olhar (campo/estilo desconhecidos: presumido); (ii) painel próprio (GameObject + Canvas overlay + `TextMeshProUGUI` + `Image`) — independente, ~40 linhas, mas precisa referenciar `UnityEngine.UI`/TMP na compilação do mod (o compilador do jogo parece incluir os assemblies carregados; **o que só o teste confirma**).
 **Plano B barato (sem link):** no hover do *bloco de texto inteiro*, listar "Original: snapjaw; girshling" para as palavras criativas presentes naquele texto (detecção por componente `UITextSkin` sob o mouse, sem `FindIntersectingLink`). Perde precisão mas não depende de `<link>`.

## 3. Riscos / só o teste decide
1. `FormatToRTF` aceita tags TMP cruas (`<u>`, `<link>`)? Pode escapar `<` ou remover. Alternativa se não: usar `{{u|..}}`-like do próprio jogo (não existe shader de sublinhado conhecido) ou `<color>` (provado em uso).
2. `<link>` precisa de `TMP_Text.richText = true` (padrão) e `raycastTarget`; texto com `StripFormatting` ou `useBlockWrap` pode reescrever o texto e desalinhar índices.
3. Texto quebrado em blocos (`TextBlock`/`BlockWrap`) pode partir uma tag em duas linhas.
4. Textos não-TMP (modo clássico/console) e `MessageLog` (re-renderiza) ignoram a marca.
5. Desempenho: Postfix em todo `FormatToRTF` (cache obrigatório); poller por quadro precisa de saída rápida.
6. Interferência: nosso patch em `FormatToRTF` roda para o jogo todo; qualquer exceção deve ser engolida e devolver o texto original.
7. Mouse: `Input.mousePosition` (legado) vs `Unity.InputSystem` (também no jogo): o legado pode estar desabilitado; usar `UnityEngine.InputSystem.Mouse.current.position.ReadValue()` (há `ReadValue` no DLL) — **incerto qual**.
8. Posição do tooltip em coordenadas de Canvas (escala/câmera) — só testando.

## 4. Sugestão de sequência (após o teste do gerente)
1. Patch só de log em `Sidebar.FormatToRTF(string,string)` + `UITextSkin.SetTheText` para ver o texto bruto do diálogo do Tam e confirmar o ponto único.
2. Postfix que envolve uma palavra (ex. "estalaqueixo") em `<u>` (ou cor) → ver se renderiza.
3. `<link>` + poller com log de `FindIntersectingLink` (sem UI) → ver se detecta hover.
4. Bloco flutuante (TooltipManager ou painel próprio).
