# Troca de idioma pt-BR <-> en (pesquisa e protótipo 0.3.5)

**Veredito: PARCIAL.** Troca instantânea, sem reiniciar, **não dá**. Um atalho que faz o mesmo que o seletor do menu (grava o idioma e reinicia o jogo) **dá** e está no protótipo `extras/TrocaIdioma.cs`.

## O que o jogo faz (confirmado por IL/metadados de Assembly-CSharp.dll)
- `LanguageLoader.ActiveLanguage` (getter estático) lê a opção `Options "Language"` a cada chamada (padrão `"en"`); `LanguageLoader.Languages` é `Dictionary<code, LanguageData{DisplayName, Code, FontFamily}>`, preenchido uma vez em `LoadLanguages()` (arquivos `languages` dos XML; `Translator.SetProvider` escolhe o `[LanguageProvider(Lang)]`).
- O seletor do menu principal (`Qud.UI.MainMenu.ShowLanguagePicker`) mostra "**Changing language requires restart**", faz `Options.SetOption("Language", código)` e chama `GameManager.Restart()`. `Restart()` lança um **novo processo** com a mesma linha de comando e chama `GameManager.Quit()`: é reinício completo.
- Quem consulta o idioma só no início (por isso não dá para trocar a quente): `HistoricSpice.Init` (lê HistorySpice.jsonc uma vez, filtra por `lang`), `DataManager.CacheFile/FilePathFromBasePreferModFile` e `ModInfo.InitializeFiles` (escolhem os arquivos XML por idioma ao carregar), `VariableReplacers` (registra os `[HasVariableReplacer(Lang=...)]` do idioma ativo na inicialização), `Translator` (provider), `FontManager` (fonte do idioma). Os blueprints, `Strings*`, `Genders`, nomes etc. são lidos e mesclados em memória nessa carga: o texto de cada objeto já é a string traduzida.
- Só leitura dinâmica: `Strings.TryGetString` usa `ActiveLanguage` só para log de falhas; `Messaging.HandleMessage` e nossos `OriginaisUtil.PtBR()` leem a opção na hora.

## O que seria possível
1. **Atalho "trocar e reiniciar"** (feito, protótipo): F9 duas vezes em 3 s → `Options.SetOption("Language", alvo)` + `GameManager.Restart()`. Só fora de partida (`GameManager.Playing == false`) para não perder progresso. Esforço: pronto. Para o usuário: leva alguns segundos (reabre o jogo), igual ao seletor.
2. **Flag em tempo real só para nossa camada C#** (sublinhado/"Original:", pós-texto, gramática): trocar `Options "Language"` sem reiniciar faria nosso código tratar o texto como en, mas o texto-base (XML mesclado) continuaria em português: resultado incoerente. Não recomendo.
3. **"Carregar os dois idiomas ao mesmo tempo"**: o jogo guarda uma única versão mesclada de cada blueprint/string; manter duas cópias exigiria carregar tudo duas vezes (dobra memória/tempo de carga, e HistorySpice, replacers e Translator são singletons por idioma). Um dicionário paralelo só cobriria o que traduzimos por patch (nomes criativos: `OriginaisData`, 238 blueprints); estender para os 3996 nomes é possível (~1 dia) e permitiria um atalho "mostrar nomes em inglês nas dicas", mas não os textos corridos.

## O que NÃO dá
- Trocar o texto de tudo (menus, descrições, diálogos) instantaneamente sem reiniciar.
- Redesenhar painéis já abertos / re-gerar nomes e mensagens já criados em outro idioma (assumido: o gerado fica no idioma de origem).
- Trocar no meio de uma partida com segurança: o aviso do próprio jogo diz que jogar um save em outro idioma "resultará em traduções parciais e incompletas"; e `Restart()` fecha o processo (sem salvar).

## Riscos
- F9 pode já estar mapeado em outro comando (presumido que não). Registrar um comando configurável via `CommandBindingManager` não foi pesquisado (fica como melhoria).
- `GameManager.Playing` pode não ser `false` no menu principal (presumido): se for sempre `true`, o atalho recusa e registra "recusado (partida em andamento)" em `QudPTBR-diag.txt`.
- Mods e saves dependem de `Options "Language"`: após trocar para `en` o mod pt-BR fica inativo (o jogo só carrega os XML `Lang="pt-BR"` quando ativo); trocar de volta restaura.

## Teste do protótipo
No menu principal: F9 (log "idioma: F9 apertado...") e F9 de novo em até 3 s → `idioma: pt-BR → en` no `QudPTBR-diag.txt`, o jogo reinicia em inglês; F9 duas vezes de novo volta a `pt-BR`. Dentro de uma partida deve aparecer só `recusado`.
