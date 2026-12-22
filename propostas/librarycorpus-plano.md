# LibraryCorpus em português: pesquisa e plano (FASE 1, nada baixado, mod intacto)

Método: IL de `Assembly-CSharp.dll` lida com Cecil (`Trivial.Mono.Cecil.dll`, que já está em `Managed/`) e análise dos arquivos em `StreamingAssets\Base`. **Nada foi executado no jogo.** O que é lido do código está marcado como (IL). O que é dedução minha está marcado como (inferido) e precisa de teste.

## (a) Como o jogo carrega e o formato exato

**Carga (IL).** `MarkovBook.EnsureCorpusLoaded(nome)` tem um cache estático `CorpusData` (nome → dados). Na primeira vez chama `DataManager.FilePathFromBasePreferModFile(nome)`, depois `MarkovChainData.LoadFromFile`, que registra no log `Loading corpus from <caminho>`. Em seguida lê o arquivo com `File.ReadAllText` e `UnityEngine.JsonUtility.FromJson<MarkovChainData>`. Por fim `OnAfterDeserialize` monta o dicionário `Chain`, e `PostprocessLoadedCorpus` faz as substituições.

**Nome usado.** O blueprint `MarkovBook` declara `BookCorpus="LibraryCorpus.json"` e `StandaloneMarkovBook` declara `Chain="LibraryCorpus.json"`. `GameText.GenerateMarkovMessage*`, `Tattooed`, `VariableReplacers.MarkovTattoo/MarkovSeed/ShortMarkov` usam a mesma string fixa no código. **Só existe este corpus no jogo.** Uma única troca cobre livros, frases do `=markov=`, tatuagens, anotações em pergaminhos e as prateleiras `MarkovBookshelf` (que só passam `StiltCorpus` como tabela de população).

**Formato do JSON (medido):**
```
{"order":2, "OpeningWords":[5658 strings de 2 palavras], "keys":[84006], "values":[84006]}
```
- `keys[i]` = duas palavras separadas por espaço (`"Whilom, when"`). O primeiro é `" Whilom,"`, porque o texto começa com um token vazio.
- `values[i]` = opções para a palavra seguinte, separadas por `\x01` (caractere de controle 1). Há repetição para pesar a probabilidade. `OnAfterDeserialize` faz `Split('\x01')`.
- `keys` e `values` precisam ter o **mesmo tamanho**, senão o jogo lança exceção ("there are N keys and M values").
- As palavras mantêm pontuação, maiúsculas e acentos colados. Não há tokenização. `*` e `~` aparecem apenas como caracteres dos textos (`*The ink`, `~Finally, interface`).
- Estatística do corpus inglês: média de 1,54 sucessores por chave. **82,6% das chaves têm um só sucessor**, então a maior parte do texto gerado copia o original por trechos. O máximo é 1.043 sucessores (chave comum).
- `OpeningWords` é o conjunto de pares que começam uma frase. Entra um par quando o token anterior termina em `.`. O JSON tem 5.658 pares e a minha reconstrução deu 8.830, então a lista foi filtrada ou deduplicada. O formato dela é só uma lista de strings com duas palavras.

**Algoritmo de construção (IL de `MarkovChain.BuildChain/AppendCorpus`).** Divide o texto por **espaço ' ' apenas** (quebra de linha fica dentro do token, então o gerador normaliza as quebras para espaço antes). Para cada posição i: `TrimStart/TrimEnd(' ')` nos tokens, `chave = tok[i] + " " + tok[i+1]`, `sucessor = tok[i+2]`. Se o token anterior termina em `.`, a chave entra em `OpeningWords`. Reproduzi isso em Python a partir de `LibraryCorpus.json.raw.txt` trocando `\n` por espaço: dá 84.029 chaves contra 84.006 no JSON, e 79.831 são idênticas. **O formato é reproduzível por script**, sem diferença material.

**Geração (IL).**
- `GenerateSentence`: sorteia uma abertura, anda pela cadeia e termina quando o token contém `.` (limite de segurança de 100 passos).
- `GenerateParagraph`: 3 a 6 frases.
- `GenerateTitle`: sorteia **uma chave qualquer** (não uma abertura), gera um fragmento de 1 a 5 palavras (`GenerateFragment` remove `, . " ( )`), depois `Grammar.RemoveBadTitleEndingWords`, `RemoveBadTitleStartingWords` e `MakeTitleCase`. Repete até a string ter mais de 1 caractere distinto e não ser vazia. Por isso "Those Whom" é um fragmento de 2 palavras do meio de qualquer frase, com a primeira letra de cada palavra em maiúscula.
- O título depois ganha "Vol. N", ": Unabridged" ou "N-ª Edição" (strings `MarkovBook Decorate Title ...` do `Strings.xml`, que o nosso mod já cobre).
- Páginas: `GeneratePages` reseeda o gerador de números aleatórios com o hash `"Pages"` + a semente do livro, então o conteúdo é **determinístico por livro**: o mesmo livro mostra sempre o mesmo texto.

**Substituições no carregamento (IL, `PostprocessLoadedCorpus`).** Troca no corpus os marcadores `*Sultan1Name*`...`*Sultan5Name*` pelos nomes dos 5 sultões da partida (`GetStringGameState`) e `*sultan*` pela lista de nomes (`Resheph` como 6º). Se existir a ruína da Casa Isner, acrescenta 46 "segredos" gerados por `LoreGenerator.RuinOfHouseIsnerLore` com `AppendSecret`. **Esses 46 segredos serão em inglês** (vêm do código, não do corpus) enquanto a `LoreGenerator` não for traduzida. Fica como item à parte (afeta só a ruína Isner).

## (b) O mod consegue substituir o corpus por idioma? (IL: sim, sem Harmony)

`FilePathFromBasePreferModFile("LibraryCorpus.json")` faz, em ordem:
1. `ModManager.ForEachFile(nome_em_minúsculas.replace(".json", "." + ActiveLanguage.ToLower() + ".json"), ..., ativos, comparando RelativeName)`. Para `pt-BR` procura `librarycorpus.pt-br.json`.
2. Se não achou, repete com o nome simples `librarycorpus.json` em qualquer mod ativo.
3. Se não achou, usa o `Base`.

Resultados:
- **Arquivo por idioma.** `LibraryCorpus.pt-BR.json` na **raiz do mod** (`Mods\QudPTBR\`), dentro do pacote `gerar.py` via `extras/` (o `gerar.py` copia `extras/` para a raiz). Só vale quando o idioma ativo é `pt-BR`, e o inglês continua intacto quando outro idioma está ativo. O mesmo mecanismo que o `HistorySpice` usa por `lang`/nome.
- **`pt-BR-cmp`** (comparar): o idioma ativo é outra string (`pt-br-cmp`), então precisa de **uma segunda cópia** `LibraryCorpus.pt-BR-cmp.json`, ou aceitar que o modo "comparar" mostre o corpus inglês nos livros (a rigor, ele existe para comparar, então o inglês até serve). Duplicar custa o tamanho do arquivo no pacote (~2 MB a mais). Decisão do usuário.
- **Nada de Harmony.** O ponto de extensão é nativo e a comparação do nome é pelo caminho relativo em minúsculas: o arquivo tem de estar **na raiz** do mod, não em subpasta (inferido da IL: o parâmetro `ForEachFile(..., útil, relativo=true)`). O teste confirma isso lendo o log: `Loading corpus from ...librarycorpus.pt-br.json`.
- **Risco: `release/` não copia `extras/`** (nota do `procedural-etapa0.md`). O corpus PT precisa de tratamento à parte no `--release`. A manager decide.
- **Cache `CorpusData` estático.** O corpus carrega uma vez por execução do jogo e nunca recarrega. Se o usuário trocar de idioma sem reiniciar, vale o corpus do idioma anterior (mesmo caso do HistorySpice). O `troca-idioma.md` já trata.
- **Os 5 nomes e `*sultan*`**: o corpus PT precisa **manter os marcadores** `*Sultan1Name*`...`*Sultan5Name*`/`*sultan*` em algum trecho, se se quiser sultões citados. O corpus inglês tem esses tokens nos textos gospel gerados pelo próprio jogo. Se faltarem no PT, nada quebra (só deixa de haver nome de sultão nos livros).

## (c) O que são os `Corpus/*.txt` e de onde veio o JSON

- `Corpus/*.txt` são **3 excertos em inglês** de obras antigas de divulgação, entre 5,7 e 7,4 mil palavras cada, **um total de 20 mil de 129,6 mil palavras do corpus**: `Machinery-of-the-Universe`, `Meteorology-Weather-Explained`, `Thought-Forms` (por nome e conteúdo: física mecanicista, meteorologia e ocultismo/teosofia do início do século XX). Estão **dentro** do `LibraryCorpus.json.raw.txt` (confirmei os três por busca de texto). **Procedência/licença: não verifiquei (sem internet).** Eu apenas inferi que são de domínio público, porque o jogo as embute.
- `LibraryCorpus.json.raw.txt` (751 KB, 129.598 palavras) é o texto de entrada: o JSON é a cadeia de ordem 2 dele. O restante do raw (~110 mil palavras) é **texto do próprio jogo**: o poema "Whilom, when Salum was the lond of Qud" (pastiche de inglês arcaico/Chaucer), diálogos de conversas (a "cybernetics learning nook", os "Praise Dagon/Bel...", etc.), livros, manual, descrições.
- **A fábrica está no jogo**: a classe `MarkovCorpusGenerator` (IL) é uma ferramenta de desenvolvimento que gera o JSON a partir de: lista de URLs (`urllist`, baixa com `UnityWebRequest`), lista de arquivos locais (`textlist`), e opções (`Books`, `Conversations`, `Manual`, `Quests`, `Skills`, `Text`, `StripText`, `ObjectShortDescriptions`, `SultanGospels`), com remoção de `=fichas=`, de `<tags>` e de trechos `[[...]]`. Há um atributo `ExcludeFromCorpusGeneration` em blueprints/conversas. O arquivo de saída é um `*.json` escolhido pelo usuário (`markovcorpusgenerator.outputfilename`). Ela roda por wish/UI (`MarkovCorpusGeneratorView`, comando `MarkovCorpusGenerator`). **Esta é a origem dos textos originais.** Não é "poemas arcaicos": é uma mistura de divulgação científica/ocultismo de domínio público com texto do jogo.
- Consequência para o plano: **o corpus em português pode ser construído do mesmo modo**, com os livros, diálogos, manual e descrições **que nós já traduzimos**, mais textos de domínio público em PT. Isso dá coerência de voz e de vocabulário com o resto do mod (nomes próprios, "Sultão", "Argent"...), e custa zero de download para a parte do jogo.

## (d) Título e capas/descrições

- Título: ver (a). Sai de uma chave sorteada da cadeia, em maiúsculas por palavra via `Grammar.MakeTitleCase`. Em PT isso cria dois problemas: (1) `MakeTitleCase` põe em minúscula apenas as palavras curtas inglesas (`prepositions`, `articles`, `conjunctions`, `shortPrepositions` são arrays estáticos em inglês), então "Os Sonhos De O Mar" sairia com "De" e "O" em maiúscula. **O mod já tem `PosTitulo` (extras/PosTexto.cs) que passa o resultado de `MakeTitleCase` por `PosTexto.TituloPt`**, então a parte de caixa está resolvida (a conferir se `TituloPt` cobre `de/da/do/e/o/a/em/para...`). (2) `RemoveBadTitleEndingWords/StartingWords` removem palavras inglesas ruins para começo/fim de título ("the", "of", "and"...), usando as listas `badStartingWords`, `badEndingWords`, `IsSupportingWord`. Em PT elas **não** são removidas, então saem títulos terminados em "de", "e", "que" ("Aqueles Cujo De"). Correção possível: preencher essas listas por reflexão no arranque do mod (são `static string[]` em `Grammar`) com as palavras PT equivalentes. É um item pequeno para a sessão de gramática, e **independe** do corpus.
- Capas/descrições: os livros usam o blueprint `MarkovBook` e a descrição curta com o título (`=title=`); não há segunda geração a partir do corpus, só `Title` e as páginas. As páginas passam por `GenerateFormattedPage`, que escolhe tamanho de parágrafo e inclui por vezes uma "Editor's/Author's note" (`Strings.xml`, já traduzida).
- Frases ao ler "legible excerpt" (`GenerateFormattedSentence`) e `MarkovBookshelf`: só vêm do corpus.

## (e) Proposta de pipeline

### Alternativas de texto-fonte (decidir)
| | Fonte | Prós | Contras |
|---|---|---|---|
| **A (recomendada)** | Texto do próprio mod (livros, diálogos, manual, descrições, gospels já traduzidos em `trabalho/` e `trabalho-spice/`) **mais** ~100 a 150 mil palavras de domínio público em PT | Voz e nomes iguais ao resto do mod; reproduz a proporção do original (~85% jogo + 15% obras externas); zero download para os ~110 mil do jogo | Precisa de um extrator (script) que separe só a prosa legível, sem `=fichas=`, `{{x|...}}`, cores |
| B | Só textos de domínio público em PT | Simples, qualidade literária | Perde nomes/lore do jogo; tom pode destoar; exige 200+ mil palavras baixadas |
| C | Traduzir os **excertos-fonte existentes** (3 × ~7 mil palavras) e o restante do raw | Máxima fidelidade ao inglês (o raw inteiro são 129 mil palavras: traduzir tudo é grande demais) | Os 20 mil das 3 obras seriam tradução do usuário/nossa de texto de terceiros (a tradução é nossa, o original é DP, mas confirmar licença); a parte do jogo (110 mil) já está traduzida no mod, então o gargalo real é só juntar |

Recomendação: **A, com C só se o usuário quiser as 3 obras traduzidas** (≈20 mil palavras: dá para traduzir como um livro, ~3 dias de trabalho de sessão, ou mais barato trocar por obras PD PT).

### Passos do pipeline (script `ferramentas/corpus_gerar.py`, a escrever)
1. **Extrair** do mod gerado (`trabalho/*.xml`, `trabalho-spice/*.json`, descrições) o texto em prosa: remove `=fichas=`, `{{cor|texto}}` → só o texto, `&#10;` → espaço, tags. Seguir a lógica do `MarkovCorpusGenerator`: regex `=[^\s]*?[=:]` e `<[^\s]*?>`, e o marcador `[[ ]]` = ignorar. Selecionar as mesmas categorias que o jogo usa: livros, conversas, manual, quests, skills, descrições, gospels dos sultões.
2. **Adicionar** textos PD em PT (pasta `corpus-pt/fontes/`, **fora** de `release/`), pré-processados: unificar aspas (`«»`, `"" ''` → `"`), `…` → `...`, travessão `—` mantido como token separado por espaço, remover números de página, notas e cabeçalhos de Gutenberg/Wikisource, normalizar ortografia antiga se necessário (ver abaixo).
3. **Normalizar**: `\r\n` → espaço; colapsar espaços; **NFC** nos acentos (importante: NFD quebraria a igualdade de chaves); manter `.` como fim de frase (o motor só reconhece `.` no fim do token; `?` e `!` não encerram, então vale trocar `!`/`?` seguidos de maiúscula por token com `.` no final, **ou** aceitar frases longas. Decisão técnica minha: manter `?` e `!` dentro do texto, mas garantir que a maior parte das frases termine em `.`).
4. **Construir** a cadeia de ordem 2 exatamente como `BuildChain` (ver (a)), escrever `{"order":2,"OpeningWords":[...],"keys":[...],"values":[...]}` com `\x01` como separador (em JSON é `\u0001`), UTF-8 sem BOM. Validar: `len(keys)==len(values)`, nenhuma chave com mais de 2 tokens, cada abertura existe como chave.
5. **Verificar com o próprio algoritmo do jogo** em Python (gera 50 frases/parágrafos e 50 títulos para revisão humana) antes de qualquer teste no jogo. Contar a taxa de cópia literal (o inglês tem 82,6% de chaves de sucessor único; no PT, com mais flexão verbal, o texto tende a ficar ainda mais determinístico, o que dá a sensação de "trecho de verdade").
6. **Empacotar**: `extras/LibraryCorpus.pt-BR.json` (e uma cópia `pt-BR-cmp`, se o usuário quiser). O `gerar.py` já copia `extras/`; o `--release` não, então a manager precisa incluir o arquivo no pacote `release/` (**não toquei**).
7. **Teste no jogo**: ler um livro do jogo (blueprint `MarkovBook`, via wish `wish:ptlivro`, ou ao encontrar um) e conferir no `Player.log` a linha `Loading corpus from ...librarycorpus.pt-br.json`. Se o caminho mostrar o `Base`, o nome/pasta está errado.

### Tamanho necessário (estimativa)
- Inglês: 129,6 mil palavras, 84 mil chaves (~65% de chaves únicas por palavra de entrada), 2,4 MB de JSON.
- Português gera mais formas por palavra (flexão de gênero/número/pessoa), então para a mesma "variedade percebida" precisamos de **uma entrada maior**: alvo **150 a 250 mil palavras** (1 a 1,8 MB de texto, JSON de 3 a 5 MB). Abaixo de ~100 mil palavras, quase toda chave terá sucessor único e o texto vira cópia literal de trechos longos (aceitável para poesia, ruim para "prosa de livro"). Acima de 300 mil palavras o JSON passa de 6 MB e o carregamento (JsonUtility + Split no arranque do 1º livro) pode custar um engasgo de ~1 s. **Teste de tempo no jogo antes de crescer.**

### Tratamento de acentos, pontuação e ortografia
- **Acentos**: UTF-8 normalizado em NFC. A fonte do jogo já exibe `ç ã õ é` (o mod inteiro usa).
- **Pontuação**: aspas retas, `...` em vez de `…`, travessão como ` — ` com espaços; evitar `«»`; evitar parênteses e chavetas (o `GenerateFragment` os remove nos títulos, mas nos parágrafos eles ficam; ok).
- **Ortografia de época**: textos do séc. XVI a XIX trazem grafias pré-1943/1971 (`phantasia`, `elle`, `Sciencia`, `sêr`, `vós` acentuado, hífen antigo) e, em Camões, grafia quinhentista (`Aquelles`, `cavalleiros`). Misturar grafias diferentes dilui a cadeia (palavras iguais viram chaves diferentes) e fica feio. Duas saídas: (i) preferir edições **modernizadas** (Wikisource costuma ter edições com ortografia atualizada para alguns, Gutenberg/domínio público.gov.br trazem a do original); (ii) uma tabela de normalização (`ph→f`, `th→t`, `ll→l`, `ss→s` em casos, "elle→ele", "-ão/-am" etc.) com revisão manual. Registro "arcaico" é desejável pelo tom do jogo (o original usa um pastiche arcaico), então **pode-se manter parte da ortografia antiga** se ela for consistente; **decisão do usuário**.
- **Marcadores de sultão**: manter `*Sultan1Name*`... em alguns trechos de gospel gerados do jogo, se vierem do extrator (ver (b)).

### Candidatos de domínio público (**não baixei nada; tamanhos são estimativas minhas, não verificadas**)
| Autor/obra | Registro | Tamanho aproximado | Observação |
|---|---|---|---|
| Camões, *Os Lusíadas* | épico arcaico | ~55 mil palavras | verso: vira prosa encadeada; ortografia a modernizar |
| Camões, lírica | lírico | ~30 a 40 mil | idem |
| Padre Antônio Vieira, *Sermões* | prosa retórica barroca | **muito grande** (centenas de milhares; usar só alguns sermões) | ótimo para tom solene/"gospel" |
| Gregório de Matos | satírico barroco | ~30 mil | vocabulário forte, filtrar |
| Álvares de Azevedo | romântico | ~25 mil | |
| Castro Alves | romântico | ~25 mil | |
| Cruz e Sousa | simbolista | ~20 a 30 mil | vocabulário abstrato, bom para "livros estranhos" |
| Augusto dos Anjos, *Eu* | científico-poético | ~10 a 12 mil | casa com o tom do corpus inglês (físico-químico, "Machinery of the Universe") |
| Machado de Assis (prosa e poesia) | irônico/filosófico | variável | domínio público no Brasil; a poesia é pequena |
| Euclides da Cunha, *Os Sertões* | científico-literário (geologia, clima) | ~190 mil | **melhor par para os trechos "Meteorology" e "Machinery"**; está em domínio público |
| Fernando Pessoa | modernista/esotérico | variável | domínio público em Portugal e no Brasil (morreu em 1935); *Mensagem* tem ~8 mil palavras |

Cuidados: (1) o domínio público depende do **autor e do tradutor**; obras traduzidas (ex.: Kardec em PT) têm direitos do tradutor, então fiquem com **originais em português**; (2) edições modernas de organização (notas, prefácios) podem ter direitos próprios, então usar o texto da obra, sem apresentação; (3) o tom: o corpus inglês é uma mistura "ciência e ocultismo antigos + lore do jogo". Para o mesmo efeito, o **PT ideal é Os Sertões + Augusto dos Anjos + Vieira + Camões lírico + o texto do próprio jogo**.

## Decisões que o usuário precisa tomar
1. **Fonte do corpus**: A (texto do jogo + domínio público PT, recomendada), B (só PD) ou C (traduzir os 3 excertos). 
2. **Autores/obras PD** da lista (escolher 4 a 6) e a meta de tamanho (~150 mil palavras PD ou menos, se usar o texto do jogo).
3. **Ortografia**: modernizar tudo (limpo, menos "arcaico") ou manter a ortografia de época de forma consistente (tom arcaico, mais trabalho).
4. **`pt-BR-cmp`**: ter corpus próprio (cópia do PT, +~3 MB no pacote) ou deixar inglês nesse modo.
5. **Os 46 "segredos" da Casa Isner** (em inglês, vêm de `LoreGenerator`): deixar em inglês por ora, ou abrir tarefa para tradução do `LoreGenerator`.
6. **Títulos**: autorizar a sessão de gramática a preencher as listas estáticas de `Grammar` (`prepositions`, `articles`, `conjunctions`, `shortPrepositions`, `badStartingWords`, `badEndingWords`) com palavras PT (já há `TituloPt` para a caixa; as listas decidem o corte de começo/fim).

## Permissões necessárias (nada foi feito)
- **Baixar** textos PD (Wikisource, Projeto Gutenberg ou domínio público.gov.br): exige o **OK explícito do usuário**, com fonte, nome e tamanho de cada arquivo. Eu **não baixei nada**. A lista do usuário será uma tabela `fonte | URL | nome do arquivo | tamanho` e eu só baixo após o "sim". Os arquivos entram numa pasta própria (fora de `release/` e fora do mod), e qualquer script que os leia roda com `python -I`.
- **Criar** `ferramentas/corpus_gerar.py` e `extras/LibraryCorpus.pt-BR.json` (arquivo gerado). Se o `--release` precisa incluí-lo, é edição de `gerar.py` ou de `release/` (a manager).
- **Teste no jogo** (leitura do log, abrir um livro): feito pelo usuário ou pela sessão de teste.

## Ordem sugerida
1. Escolha de fonte + lista de obras (usuário).
2. Extrator do texto do jogo + construtor + verificador em Python (sem rede, posso fazer já com o texto traduzido, e com a fonte A só dos ~110 mil palavras do jogo como teste de ponta a ponta).
3. Baixar os PD aprovados e juntar.
4. Teste de um livro no jogo e ajuste de tamanho/ortografia.
