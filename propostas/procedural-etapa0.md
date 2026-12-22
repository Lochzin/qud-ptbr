# Etapa 0 do procedural: como um mod fornece `HistorySpice` em português (0.3.2)

Descoberto lendo a **IL** de `HistoryKit.HistoricSpice` no `Assembly-CSharp.dll` (leitor próprio com `System.Reflection.Metadata`, sem decompilador: `scratchpad/ilt/Il.cs`, só chamadas e strings). Ainda **não testado no jogo**: é a leitura do código, não uma execução.

## Como o jogo carrega (`HistoricSpice.Init`, roda uma vez, na 1ª vez que `root` é usado)
1. Lê o **base** `StreamingAssets\Base\HistorySpice.jsonc` (inglês, `DataManager.FilePath`) com `JObject.Parse` (aceita comentários `//`). Não há versão por idioma no base.
2. Para cada **mod ativo** (`ModManager.ActiveMods`), para cada arquivo do mod (`ModInfo.Files`, qualquer subpasta) de tipo **JSON** (`.json` ou `.jsonc`) cujo **nome em minúsculas começa com `historyspice.`**:
   - lê e faz `JObject.Parse`;
   - lê o campo **`lang`** na raiz e o compara com `LanguageLoader.ActiveLanguage`: se for diferente, o arquivo é **ignorado** (a ordem das chamadas é `lang` → `ActiveLanguage` → `op_Inequality`);
   - faz `MergeModJson(base["spice"], mod["spice"])`;
   - exceções caem em `MetricsManager.LogModError` (o log traz o erro do arquivo).
3. Depois roda `CheckDeprecatedSpiceFormats` (avisos "Spice Node ... should be replaced with ..." — só `LogWarning`), grava o resultado mesclado em **`DataManager.LocalPath("HistorySpice.jsonc")`** (dump de depuração, útil para validar!) e `FinalizeSpice` (resolve `=^:` relativos e `[xN]valor`).

## Regra de mesclagem (`MergeModJson`, por propriedade do mod)
| No arquivo do mod | Efeito no base |
|---|---|
| chave terminada em **`=`** (`"basicColors=": [...]`) | **substitui** o nó inteiro (a chave perde o `=`) |
| objeto numa chave que já existe | mescla recursivamente (mesma regra nas filhas) |
| **array** numa chave que já existe | **acrescenta** os itens aos do inglês (não substitui!) |
| valor simples numa chave existente | substitui |
| chave nova | cria |
Consequência: para ter **só português** num nó, use `"nó=": ...`. Sem o `=`, o inglês continua no sorteio (`!random`).

## Nome exato do arquivo
Qualquer `historyspice.*.json[c]` na pasta do mod. Usei **`HistorySpice.pt-BR.jsonc`** (o jogo põe em minúsculas), em `extras/` (o `gerar.py` já copia tudo de `extras/` para a raiz do mod; **no `--release` o `extras/` não é copiado** — para publicar precisa tratar o `.jsonc` à parte). **Obrigatório** o campo `"lang": "pt-BR"` (o código do idioma tem de ser igual ao de `Languages.xml`/`ActiveLanguage`).

## Teste 0.3.2
Arquivo `extras/HistorySpice.pt-BR.jsonc` (3 nós + marcador): `basicColors=` (substitui; 13 cores), `commonPhrases.eternally=` (substituição aninhada), `colors` + `"rosa-choque"` (acréscimo), e `ptbr_marker` (nó novo). Mais `extras/HistorySpiceDiag.cs`: `=ptSpiceTest=` lê `HistoricSpice.root` por reflexão, diz se os nós chegaram e grava no log (`MetricsManager.LogInfo`, linha `[QudPTBR] HistorySpice:`). Compila no `checar_cs.ps1`.

**Para pedir ao usuário (no diálogo do Tam, ≤4 linhas):**
```
Teste0: [=ptSpiceTest=]
Cores: [=spice:basicColors.!random=] [=spice:basicColors.!random=] [=spice:basicColors.!random=]
Frases: [=spice:commonPhrases.eternally.!random=] [=spice:commonPhrases.eternally.!random=]
```
Esperado: `idioma=pt-BR; marcador=SIM; vermelho=SIM; eternamente=SIM; rosa-choque=SIM; ingles(red)=NAO`; cores todas em português (vermelho/azul/...); frases só `eternamente/para sempre/sempre`.
**Validação independente:** abrir o dump `HistorySpice.jsonc` em `%USERPROFILE%\AppData\LocalLow\Freehold Games\CavesOfQud\` (ou subpasta; é o `DataManager.LocalPath`) e procurar `"basicColors"`/`ptbr_marker`; e `Player.log` por `[QudPTBR] HistorySpice` e por `LogModError`.

## Riscos
- **Troca de idioma**: `_roots` é carregado uma vez; se o spice for lido antes do idioma pt-BR estar ativo (ou o usuário trocar de idioma sem reiniciar), o arquivo é pulado por causa do `lang`. Teste: iniciar o jogo já em pt-BR; se falhar, reiniciar após trocar.
- O `lang` tem de bater **exatamente** com `ActiveLanguage` (`ptbr_marker=NAO` e `idioma=` mostram o valor real).
- Arrays acrescentam: esquecer o `=` mistura inglês e português. Alvos que o motor trata por posição (`[xN]valor` com pesos, `=^:relativo`) precisam preservar a estrutura.
- Chaves de objeto (ex.: `professions.glassblower`) são **identificadores** usados em lógica (`$profession`), não traduzir a chave, só os valores.
- `FinalizeSpice`/`CheckDeprecatedSpiceFormats` rodam depois da mescla: textos PT com `=spice:...` continuam funcionando; erros de sintaxe aparecem como aviso no log.
- O arquivo base tem 5.856 strings; traduzir tudo em um `.jsonc` só (>1 MB) é aceitável, mas dá para dividir em vários `historyspice.*.jsonc` (todos são lidos).

## Alternativa se NÃO funcionar (Harmony)
Patch prefix em `HistoricSpice.Init` (privado estático, achar por `AccessTools.Method`) ou postfix que, se `LanguageLoader.ActiveLanguage` começar com `pt`, leia `HistorySpice.pt-BR.jsonc` do mod (`ModManager.ActiveMods` → arquivo) e chame `HistoricSpice.MergeModJson(root["spice"], mod["spice"])` (público estático). Mesmo efeito, sem depender do `lang`/nome. Exige `Init` ter terminado (postfix) e o `_root` já montado; o `FinalizeSpice` precisa rodar de novo sobre os nós novos (é privado: chamar por reflexão).
