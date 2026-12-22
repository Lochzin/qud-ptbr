# Histórico de versões do mod QudPTBR

Esquema: `A.B.C` + letra opcional.
- A = versão completa (0 = em desenvolvimento, 1 = tradução completa)
- B = atualização grande (novo recurso, lote de gramática, fase nova)
- C = atualização pequena; a letra (a, b, c...) indica variação/correção dentro dela
Toda mudança no mod deve atualizar a versão em `ferramentas/gerar.py` (campo "Version") e registrar aqui.

- 0.1.0 — primeira publicação (XML ~80%)
- 0.2.0 — ~90%, descrição/autor Lochzin (publicada no Workshop)
- 0.3.0 — gramática em C# (lotes 1–3), ~1.690 frases de gramática, piloto de nomes criativos (56), bloco "Original:" (falhou ao carregar)
- 0.3.0a — correção do patch Harmony do bloco "Original:" (parâmetros posicionais)

Nota técnica: o jogo só aceita versão numérica no manifest (letra dá FormatException e o mod inteiro não carrega). Por isso o manifest usa 4 números (0.3.0a → 0.3.0.1; b → .2) e a letra aparece no Title. A fonte é `VERSAO` em `ferramentas/gerar.py`.
- 0.3.0b — manifest corrigido para versão numérica (0.3.0a quebrava o carregamento do mod)
- 0.3.0c — diagnóstico no bloco "Original:" (log das 15 primeiras chamadas) e idioma ativo aceito por prefixo "pt"
- 0.3.0d — diagnóstico em arquivo (QudPTBR-diag.txt em persistentDataPath/SavePath + MetricsManager.LogInfo) e 12 patches Harmony de diagnóstico (Look.*, Description.Get*Description, GameManager.ShowTooltipForTile, TooltipTrigger.SetText) para descobrir qual caminho a dica/Olhar realmente usa
- 0.3.0e — tabela de nomes originais refeita com Inherits resolvido (3996 blueprints, lida dos XML reais do jogo); linha "Original:" também em Description.GetShortDescription (Olhar/dica), sem duplicar; diagnóstico reduzido e arquivo escrito uma vez só
- 0.3.0f — "Original:" só para nomes criativos: tabela filtrada por nomes/*.tsv (coluna ingles, palavra inteira)
- 0.3.0g — build de teste de marcação de texto (sublinhado/link no diálogo do Tam); a linha de teste não vai para o release
- 0.3.0h — palavras criativas sublinhadas (<u><link>) em todo texto UITextSkin e bloco flutuante "Original: x" ao passar o mouse (TextoOriginais.cs, NomesData.cs gerado por gerar_nomes_cs.py)
- 0.3.0i — corrige patch do sublinhado (campo _tmp lido por AccessTools em vez de injeção ___tmp, que falhava); anti-recursão
- 0.3.0j — bloco "Original:" com estética do jogo: fonte/material/tamanho do texto sob o mouse, moldura dos sprites de um ModelShark.TooltipStyle existente (fallback: borda simples), fundo azul-petróleo, cor de texto padrão
- 0.3.0k — bloco "Original:" herda a escala do Canvas (x1,1); nomes compostos (90 formas, ex. "fazendeiro de vinha-d'água") sublinhados inteiros com o original completo; linha "Original:" do Olhar/título em {{y|}} (legível)
- 0.3.0l — bloco 0.85x da escala (constante EscalaBloco); sublinhado cobre mais caminhos: RTF.FormatToRTF, Sidebar.FormatToRTF e TMP_Text.set_text (qualquer TMP com link entra no hover); quebra de linha dentro de nomes compostos; diag de caminho (pilha)
- 0.3.0m — hover: limite 2000 TMPs (recentes por último, mortos removidos), escolhe o TMP de cima, try/catch por item, diag a cada 5 s e de falhas de interseção; hífen com quebra de linha; diag "NAO-marcado" (texto com trecho da palavra criativa sem link)
- 0.3.0n — gramática lote 4 (`extras/GramaticaExtra.cs`): Doesly/ternaryVerb/verbo-de-variável, thisCreature/This/That, the.name's/name's/t's, possessivo+item (the.name's.item, its.item, poss#x), a.number, an, the.basename, a.damage.source, refname, cardinal.things, pastTense/thirdPerson, pluralize de string, isPlural de objeto e pós-processadores |article |'s |pluralize |a.to.an; validador aceita parâmetros traduzidos em .if/.sign/ifPlural/ifplayerplural; compilação checada localmente (ferramentas/checar_cs.ps1)

Pendências do recurso "nome original" (decididas em 2026-12-19, para depois): sublinhar também palavras criativas dentro de descrições e textos longos (corpo do popup do Olhar, livros); hoje funciona em títulos, menus, nomes compostos e log de mensagens.

CORREÇÃO DO ESQUEMA (2026-12-19): o 3º número sobe a cada atualização pequena (0.3.1, 0.3.2...); a letra só marca variação/correção dentro da mesma atualização pequena (0.3.1a, 0.3.1b). As entradas 0.3.0a–0.3.0n acima foram versões de desenvolvimento/teste feitas com o esquema errado (letra a cada mudança). A próxima publicável é 0.3.1.
- 0.3.1 — nomes criativos do lote 2 (62 nomes: querubim, espectro, bolofofo, barbas-de-X...) e lote 3 (termos antes [EN]: Fuso, Palafita dos Seis Dias, Verdadeira Parentela, Devoradores, Mecanimista, betilo, cristaço, metacromo...); ~760 trocas em trabalho/, tabelas nomes/lote2.tsv e lote3-glossario.tsv, OriginaisData.cs/NomesData.cs regenerados; aplicar_nomes.py com chaves de maiúscula exata e --tabela
- 0.3.1a — nenhuma mudança de código C#: o `poss#back` cru no Teste4 era esperado (`#x` é nome de argumento passado pelo jogo, não texto; o inglês também ficaria cru); novo teste só com objetos (gramatica-teste-5.md) e nota no GUIA-FASE2.md
- 0.3.1b — nomes criativos: pendências de concordância resolvidas à mão (~110 trechos: barbas anciãs, goatfolk→homem-bode, brinestalk→salmoureira, watervine→vinha-d'água...) e `Name` com ▶ (Quests, Worlds, Naming) agora também trocado (29 trocas: Fuso, Palafita dos Seis Dias, Pedra Vermelha, Tumba dos Devoradores...); só "Goatfolk" (chave de facção) fica em inglês. Entra no build 0.3.1c.
- 0.3.1c — sublinhado na primeira exibição: varredura por quadro (40 TMPs) re-marca texto que ficou sem link (só se o TMP já analisou o texto); log "marcado TARDIO"; NAO-marcado deduplicado por texto
- 0.3.1d — pré-aquecimento do glifo "_" (sublinhado) nas fontes TMP dinâmicas (TryAddCharacters) antes da 1ª malha; varredura reduzida a 10 TMPs/quadro; log "prewarm"
- 0.3.1e — rastreio por quadro (60 quadros) dos TMPs marcados + regeneração da malha nos quadros +1/+2/+5; removidos prewarm e varredura (sem efeito)
- 0.3.2 — etapa 0 do procedural: `extras/HistorySpice.pt-BR.jsonc` (teste de HistorySpice por mod: 3 nós) e `=ptSpiceTest=` (extras/HistorySpiceDiag.cs, diagnóstico no log); ver propostas/procedural-etapa0.md
- 0.3.2 (complemento): diag `ingles(basicColors)` (critério do 'red' corrigido) e etapa 1 do spice: ferramentas spice_*.py, GUIA-SPICE.md, trabalho-spice/ (63 pedaços), propostas/spice-plano.md; diag ingles(basicColors)
- 0.3.3 — HistorySpice em português integrado (52 de 63 pedaços: cooking, commonPhrases, instancesOf, history, villages, tombstones, quests, etc.; pronomes de entidade e alguns nós ainda em inglês). Requer "Allow scripting mods"; iniciar o jogo já em pt-BR.
- 0.3.4 (parte nomes) — Ordem portuguesa em nomes de NPC: junção de epítetos com vírgula ("Mayushrumir, o Astuto") e adjetivos de bioma Slimy/Tarry sem preposição (palmípede, nadador-viscoso, cospe-gosma, polegar-pavio, polegar-de-fogo), pois vão antes do nome por ordem fixa em C#.
- 0.3.4 (parte pós-texto) — pós-texto (PosTexto.cs, Harmony): contrações (de a→da), marcadores o(a)/um(a) pelo gênero da próxima palavra, textos fixos do C# (ritual da água, Active Effects, 'also'), Title Case PT; verbo com pessoa (`=verb:x:1p=`, `|v1s|v1p|v3s|v3p`) e `=spice.entity:...=` em PT (GramaticaSpice.cs); ver propostas/pos-0.3.3.md
- 0.3.5 — protótipo TrocaIdioma.cs: F9 (duas vezes) alterna pt-BR/en gravando a opção Language e reiniciando o jogo (mesmo caminho do seletor do menu), só fora de partida; pesquisa em propostas/troca-idioma.md
- 0.3.6 — texto estático: contrações/marcadores/fixos aplicados também em TMP_Text.set_text e UITextSkin.SetTheText (tags <...> transparentes, cache, log "PosTexto: aplicado via=..."); conjugação 3s regular corrigida (descobrir→descobre; -er/-ir/-ar singular e plural)
- 0.3.6 (cmp, layout) — idioma pt-BR-cmp: original na MESMA linha (` {{K|· en}}`, sem cores aninhadas) para UI/textos curtos (en≤70, pt≤90, sem \n) e opções de diálogo (Context ...Choice.Text); linha abaixo só para parágrafos/multilinha/fala de NPC; regra em gerar.classe_cmp()
- 0.3.7a (cmp, cor) — cmp: original em {{y|...}} (cinza claro legível) em vez de {{K|}}; atalho =commandKey= removido do original inline (gerar.py apenas)
- 0.3.7b (cmp, código) — pt-BR-cmp passa a ter gramática: PosTexto vale para qualquer pt-BR* e o gerar.py gera CmpGramatica*.cs (cópias X_cmp das classes [HasVariableReplacer], via ferramentas/cmp_cs.py) e HistorySpice.pt-BR-cmp.jsonc (lang cmp)
- 0.3.7d (cmp) — original em <color=#8a8a8a> (mais apagado que {{y}}); remove tecla literal inicial "[L]" do original inline
- 0.3.7c — UITextSkin: o Apply() reaplicava o texto guardado e desfazia contrações/marcadores; agora corrige também os campos text/formattedText do UITextSkin e o TMP após SetTheText e após Apply
- 0.3.7d (cmp, correção) — cor do original via <#8a8a8a> (sem "="): o "=" de <color=#..> era lido como delimitador de replacer =x= e desalinhava os marcadores =player.apparentSpecies= do original (gerar.py apenas; versão não alterada, qud-livros/0.3.8)

- 0.3.8 — HistorySpice: lote C (narrativa) completo e as frases com pronomes de entidade traduzidas (`=spice.entity:...=`, `=item.verb:ter=`...): history.gospels (LostItem/CommittedWrong), professions.scribe, elements dreams/wedding, quests, villages; spice_validar aceita parâmetro de verbo traduzido. Os 11 pedaços fora do mod são só listas de referência (@siteModifiers, adjectives, nouns, digits...) que devem ficar iguais ao original; 52 pedaços incluídos. Pendente: villages.pet.originStorySingle.2 (`=sample.They've=`)
- 0.3.8a — auditoria de campos traduzidos lidos pelo C#: PosVerbos.cs (Harmony em GameObject.GetVerb e Grammar.ThirdPerson: infinitivos PT de PassByVerb/ActivationVerb/etc. deixam de virar 'zunirs'; só verbos da lista gerada VerbosData.cs), replacer pluralize.word PT; validar.py/spice_validar aceitam parâmetros traduzíveis (threshold, Poss, range, pluralize.word)
- 0.3.8b — limpeza de strings: 9 pendentes liberados pelo validar.py traduzidos (Strings.p05 #294/#388, p08 #91-93/#314, p12 #91/#228/#439); Worlds/WorldTerrain/ZoneTerrain com artigos o/a/um; falas dos Mopango e outras em Conversations p10/p11 traduzidas; 99,98% (restam 5 de Creatures)
- 0.3.8c — auditoria de inglês residual: ferramentas/achar_ingles.py; Strings.p13 artigos de zona (the/some/a → o/os/um); varredura de todo trabalho/*.xml sem outros trechos ingleses (só nomes próprios, créditos e identificadores técnicos)
- 0.3.8d — textos escritos direto no C# do jogo: tabela propostas/fixos-codigo.tsv (~290 pares en→pt) → extras/FixosData.cs (gerar_fixos_cs.py) aplicada no PosTexto.Fixos; inventário e o que ficou fora em propostas/fixos-codigo.md
- 0.3.8e — mais fixos do C# (combate por estrutura: 'for N damage'→'causando N de dano', 'with'→'com' em contexto, 'hits you'; descrições de armas/efeitos; lote B): regras re: em propostas/fixos-codigo.tsv, ~370 literais + 5 regras
- 0.3.8f — fixos do C#: mapa en→PT de ~190 verbos de ataque/estado no Conjugador (GetVerb/ThirdPerson/=verb:=), mortes/esquiva, lote 2 (~65: inventário, comércio, perícias, viagem, jornal), plural PT de adjunctNoun por lista fechada (PosPluralAdjunto)
- 0.3.8i — Intro: "pedra de sal" (rock salt) e "salcana" (brinestalk, em todos os usos); fala do Guardião Yrame: "O Ancião está sob meu ombro direito, a química está sob o esquerdo."
- 0.3.8h (cmp/tooltip) — (1) TextoSetTheText também após UITextSkin.Apply (Priority.Last): o Apply corrigido pelo PosTexto regravava o TMP sem passar pelo setter e apagava o sublinhado; (2) cmp não anexa original a strings compostas (Context com Adjective/DisplayName/Naming/Descriptor; originais com =obj.a.name= ou textSelector); (3) DescricoesData.cs (ferramentas/gerar_descricoes.py, 2298 descrições EN) → no cmp o Olhar mostra a Description.Short em inglês em cinza abaixo da tradução; livro gerado "História de Joppa": original inviável (texto sintetizado em PT a partir do spice, sem equivalente EN com mesmos sorteios)
- 0.3.8g — ordinais PT (13th→13º) via PosOrdinal em Translator.OrdinalWithDigits; diário ("You note this piece of information", Village/Sultan Histories); "dram of" com tag/cor; categorias de item cruas traduzidas na exibição (FixosData.Categorias, de trabalho/Strings)
- 0.3.8j — brinestalk = "canossalgue" (masculino; substitui "salcana" da 0.3.8i), com concordância revista ("colmo de canossalgue", "canossalgue amarelado", etc.).
