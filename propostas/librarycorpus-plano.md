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

---

# ATUALIZAÇÃO 2 (decisões do usuário + lore + tabela de download)

## Decisões do usuário (via manager)
- **Opção A**: texto do jogo já traduzido + obras de domínio público em português.
- **Ortografia de época mantida, de forma consistente por obra** (sem modernizar). Consequência técnica: cada obra mantém a sua grafia; a cadeia de ordem 2 só mistura obras quando duas palavras coincidem na grafia, então o texto gerado tende a "saltar" entre obras em palavras como `a`, `de`, `que`. Pior risco: grafias diferentes da mesma palavra (`elle`/`ele`, `phantasia`/`fantasia`) não se encadeiam entre obras. Aceito pela decisão. O construtor **não** normaliza ortografia, só aspas, espaços, NFC e fim de frase.
- **Sem comparativo no `pt-BR-cmp`**: o corpus PT é usado também no cmp (basta um arquivo `LibraryCorpus.pt-BR-cmp.json` idêntico, **ou nenhum**: ver abaixo) e aparece um aviso curto.

### Corpus no `pt-BR-cmp`
O jogo procura `librarycorpus.<idioma>.json` (IL). No cmp o idioma ativo é `pt-br-cmp`, então um arquivo `LibraryCorpus.pt-BR.json` **não** é achado. Duas formas:
1. **Cópia** `LibraryCorpus.pt-BR-cmp.json` (idêntica; +3 a 5 MB no pacote).
2. **Uma só cópia sem sufixo** `LibraryCorpus.json` na raiz do mod: o passo 2 do loader a acha em qualquer idioma, **inclusive no inglês**, o que quebraria o idioma inglês. **Não usar.** Preferir a opção 1 (ou um patch Harmony de uma linha em `FilePathFromBasePreferModFile` que remova o sufixo `-cmp`, sem duplicar arquivo; a decidir com a gramática).

### Onde mostrar o aviso (cmp)
Proposta: **Harmony postfix em `MarkovBook.GeneratePages`** (IL: método sem argumentos que preenche `Pages`, uma `List<BookPage>`). Cada `BookPage` tem `Lines` (`List<string>`) e `Title`. No postfix, só se `Originais.Cmp()` (já existe em `extras/Originais.cs`): inserir **na primeira página**, na posição 0 de `Lines`, a linha
`{{K|[Texto gerado proceduralmente: não há original para comparar.]}}`
e uma linha em branco. Vantagens: só afeta livros procedurais (`MarkovBook`), aparece uma vez por livro, não depende de UI. Para o "trecho legível" (`GenerateFormattedSentence`, popup `MarkovBook Popup Legible Excerpt`) não precisa de aviso. Alternativas descartadas: rodapé de todas as páginas (poluição), mudar o `Title`. **Checar antes de implementar:** o formato de `Lines` (se a linha vira quebra de página) e se `GeneratePages` roda ao abrir (reseed `"Pages"`) ou ao criar o livro. Isso é tarefa para a sessão que cuida do `TextoOriginais`/`Originais`, **não escrevi código**.

## (1) O corpus inglês usa palavras do universo do jogo?
Medido em `LibraryCorpus.json.raw.txt` (129.598 palavras) e no JSON, com lista de ~75 termos de lore (Qud, Joppa, Salt, Spindle, Barathrum, Mechanimist, glowcrow, watervine, Freehold, sultan, Ptoh, Resheph, Argent, Eaters, Hindriarch, baetyl, Putus, Kasaphescence, Moghra'yi, Gyre, Templar, Warden, etc.).

| Parte | Palavras | Termos de lore | Proporção |
|---|---|---|---|
| 3 excertos externos | 20.284 | **0** | 0% |
| texto do jogo | ~109 mil | 1.097 ocorrências | **~1,0%** das palavras |
| corpus todo | 129.598 | 1.097 | **~0,85%** |
| no JSON (chaves de 2 palavras com algum termo de lore) | 84.006 chaves | 1.307 | **1,6%** das chaves |
| aberturas com lore | 5.658 | 132 | 2,3% |

Mais frequentes no texto do jogo: Moon (157, "Moon Stair" e "Beetle Moon"), chrome (128), Qud (64), Spindle (58), Eaters (38), Resheph (33), Barathrum (31), sultan (31), Gate (29), watervine (28), Moghra'yi (28), Grit (27), Kasaphescence (26), Gyre (25), Joppa (24), Templar (24), Argent (23), Warden (22), Tau (22), Hindriarch (22), Shekhinah (20). Das 17.968 palavras distintas do jogo, 13.955 **não existem** nos 3 excertos (vocabulário próprio: nomes inventados, termos de lore, palavras arcaicas).

**Conclusão:** o lore **aparece, mas é minoria**: ~1 palavra em 100. Um livro de 3 a 6 frases por página mostra um nome de lore em média a cada 1 a 2 páginas. O que dá o "sabor Qud" não são os nomes, e sim o **registro** (pseudo-arcaico, religioso, estranho, científico-ocultista) e a **mistura** de vocabulário técnico dos excertos com frases do jogo.

**Fontes que injetam o lore (IL do `MarkovCorpusGenerator`, flags da UI):** `Books` (livros do `Books.xml`: histórias de Joppa, Barathrum, etc.), `Conversations` (diálogos de NPCs: Mehmet, Yurl, Argyve, os "Praise Dagon/Bel...", o nicho de cibernética), `Manual`, `Quests`, `Skills`, `Text` (arquivos extras da lista), `ObjectShortDescriptions` (descrições de objetos), `SultanGospels` (gospels e histórias de sultões, com `*Sultan1Name*`...). O gerador remove `=fichas=`, `<tags>` e `[[...]]`. Os 3 excertos entram pela `URLList`/`TextList`. Não consegui distinguir por contagem o quanto de cada flag foi ligado na geração do corpus oficial: o raw não rotula a origem de cada parágrafo.

### Como fazer o mesmo em PT
Reproduzir o `MarkovCorpusGenerator` num script (`ferramentas/corpus_gerar.py`), lendo **os nossos arquivos `trabalho/` e `trabalho-spice/`** em vez dos dados do jogo:

| Flag do jogo | Fonte PT | Tamanho PT (prosa; contagem bruta) |
|---|---|---|
| Books | `Books.p01/p02.xml` | ~23,8 mil palavras |
| Conversations | `Strings.Conversations.p01..p14.xml` | ~63,6 mil palavras |
| Manual | `Manual.xml` | ~3,0 mil |
| Quests | `Quests.xml` | ~0,9 mil |
| Skills / Descrições curtas | `Skills.xml`, descrições de itens (`Items.*`, `DescricoesData`) | a medir |
| SultanGospels | `trabalho-spice/*.json` (gospels, histórias) | a medir |

Total do jogo em PT na ordem de **90 a 110 mil palavras**, comparável ao inglês (~109 mil). Nossos nomes criativos e termos do glossário entram sozinhos, porque o texto de origem já está traduzido (nada de lista separada). **Cuidados do extrator:**
1. Conversas têm muita fala curta de interface, `{{cor|...}}`, `=fichas=` e gancho de lógica. Filtrar para frases com pelo menos ~6 palavras, como o gerador do jogo faz com o regex `=[^\s]*?[=:]`.
2. As fichas `=player.name=`, `=pronouns.*=` etc. **não** entram no corpus (removidas). Resolver `|article` e `o(a)` não é possível: descartar frases que dependam deles, senão o livro mostra "o(a)". Idem placeholders `{0}`.
3. Descartar frases de UI ("Pressione...", opções de menu).
4. Manter `*Sultan1Name*`..`*Sultan5Name*`/`*sultan*` nos trechos de gospel.

**Ponderar/repetir o lore?** Não repetir. No inglês o lore já é só ~1% e o charme vem do registro, não da frequência. Se o usuário quiser mais lore (por exemplo "dobrar"), a forma segura é **incluir o texto do jogo duas vezes** (os ~100 mil palavras duplicados): isso dobra a participação do jogo (de ~45% para ~65% do corpus se os PD ficarem em 120 mil) e dobra a chance de chaves com um único sucessor virarem 2, mas **também aumenta a cópia literal**. Recomendo: **uma vez** (~45% jogo / ~55% domínio público), medir a taxa de lore e só repetir se ficar abaixo de 1% das palavras. O script já imprime essa métrica (lista de termos tirada do glossário).

## (2) TABELA DE DOWNLOAD PARA APROVAÇÃO (nada foi baixado)

**Importante:** **não consegui confirmar as URLs exatas sem acessar a internet**, e não vou inventar endereços. Cada linha abaixo indica o **site e o que abrir** para pegar a URL do arquivo texto; assim que o usuário aprovar, eu abro a página (sem baixar) para registrar a URL exata e o tamanho real e peço o "sim" final por arquivo. Palavras e tamanhos são **estimativas minhas**, não medidas. "PD-BR" = autor morto há mais de 70 anos (Brasil: vida + 70 anos, contados a partir de 1º de janeiro do ano seguinte à morte); morte pela minha memória, a conferir na página da obra.

| # | Obra (registro) | Autor (morte) | PD-BR | Fonte provável | O que abrir para a URL exata | Arquivo .txt (nome sugerido) | Palavras (est.) | Tamanho (est.) | Direitos da edição |
|---|---|---|---|---|---|---|---|---|---|
| 1 | *Os Sertões* (científico-literário; clima, terra, guerra) | Euclides da Cunha (1909) | sim | Wikisource pt (`pt.wikisource.org`, página "Os Sertões") ou Domínio Público/MEC (`dominiopublico.gov.br`, busca por título) | a página do livro; os capítulos são subpáginas (precisa juntar) | `os-sertoes.txt` | ~190 mil (usar só ~60 mil: partes "A Terra" e "O Homem") | ~1,1 MB (parte usada: ~350 KB) | Edição digitalizada de domínio público; **conferir se a edição escolhida é cópia de uma edição moderna com prefácio ou notas protegidas** (usar só o texto da obra). |
| 2 | *Eu* (científico-poético, tom sombrio) | Augusto dos Anjos (1914) | sim | Wikisource pt, Domínio Público/MEC | "Eu" ou "Eu e outras poesias" | `eu-augusto-dos-anjos.txt` | ~10 a 12 mil | ~70 KB | PD; usar a edição original, sem apresentação moderna. |
| 3 | *Sermões* (prosa retórica barroca, solene) | Padre Antônio Vieira (1697) | sim | Domínio Público/MEC, Wikisource pt | alguns sermões (p.ex. "Sermão da Sexagésima", "Sermão do Bom Ladrão"), **não** a obra completa | `vieira-sermoes-selecao.txt` | ~20 a 40 mil por seleção | ~120 a 250 KB | PD; **cuidado com edições modernas anotadas** (têm direitos próprios). |
| 4 | *Rimas* e/ou *Os Lusíadas* (lírico/épico arcaico) | Luís de Camões (1580) | sim | Wikisource pt, Projeto Gutenberg (verificar se há versão em português), Domínio Público/MEC | "Os Lusíadas" (10 cantos) e "Rimas" | `camoes-lusiadas.txt`, `camoes-rimas.txt` | ~55 mil (Lusíadas), ~30 a 40 mil (Rimas) | ~330 KB e ~220 KB | Texto PD; **grafia varia muito entre edições** (quinhentista, ou atualizada); escolher UMA e ficar com ela (decisão: ortografia de época). |
| 5 | *Mensagem* (e *Cancioneiro*) (esotérico/simbolista) | Fernando Pessoa (1935) | sim (PD-BR desde 2006; em Portugal também) | Wikisource pt, Domínio Público/MEC | "Mensagem" (1934); *Cancioneiro* só se a edição for de domínio público | `pessoa-mensagem.txt` | ~8 mil (Mensagem); *Cancioneiro* maior | ~50 KB | **Atenção**: muitas edições (Ática, Pizarro, Cleonice Berardinelli) têm **direitos editoriais próprios** sobre a fixação do texto; só usar edições explicitamente PD (a Wikisource indica). |
| 6 | *Broquéis*, *Faróis*, *Últimos Sonetos* (simbolista, abstrato) | Cruz e Sousa (1898) | sim | Wikisource pt, Domínio Público/MEC | cada livro de poemas | `cruz-e-sousa-poesia.txt` | ~20 a 30 mil | ~150 KB | PD; edições modernas com notas têm direitos próprios. |
| 7 | *Espumas Flutuantes*, *Os Escravos* (épico-romântico) | Castro Alves (1871) | sim | Wikisource pt, Domínio Público/MEC | cada livro | `castro-alves-poesia.txt` | ~25 mil | ~150 KB | PD. |
| 8 | *Poesias* (barroco/satírico) | Gregório de Matos (1695) | sim | Wikisource pt, Domínio Público/MEC | "Poesias" | `gregorio-de-matos.txt` | ~30 mil | ~180 KB | PD; **filtrar vocabulário chulo** (sátira obscena). Edição de James Amado (1968) tem direitos: **evitar**. |
| 9 | Poesia (*Crisálidas*, *Falenas*, *Americanas*) (irônico-filosófico, mais leve) | Machado de Assis (1908) | sim | Wikisource pt, Domínio Público/MEC | cada livro | `machado-poesia.txt` | ~15 mil | ~90 KB | PD. (A prosa de Machado, como *Brás Cubas*, também é PD e dá registro irônico-filosófico: sugestão extra.) |
| 10 | *Lira dos Vinte Anos* (romântico/gótico) | Álvares de Azevedo (1852) | sim | Wikisource pt, Domínio Público/MEC | "Lira dos Vinte Anos" | `alvares-de-azevedo.txt` | ~25 mil | ~150 KB | PD. |

**Recomendação (4 a 6 obras, ~150 mil palavras PD):** 1 (Os Sertões, ~60 mil), 2 (Augusto dos Anjos, ~12 mil), 3 (Vieira, uma seleção de ~40 mil), 4 (Camões: Rimas + Lusíadas, ~50 mil), 6 (Cruz e Sousa, ~25 mil) ± 5 (Mensagem, ~8 mil). Somando ~195 mil de PD + ~100 mil do jogo = ~300 mil palavras: **maior que o ideal** (limite de ~300 mil). Se o usuário preferir menos, cortar Camões-Lusíadas e metade de Vieira → ~140 mil de PD.

**O que o usuário deve fazer/decidir agora:**
1. Aprovar (ou cortar) as obras da tabela. Marque quais.
2. Dizer se posso **abrir as páginas das fontes (só leitura, sem baixar)** para registrar a URL exata e o tamanho real, e devolver a tabela final com `fonte | URL | arquivo | tamanho` para o "sim" definitivo do download.
3. Confirmar `LibraryCorpus.pt-BR-cmp.json` como cópia (opção 1) ou o patch Harmony do sufixo.
4. Confirmar a linha de aviso do cmp e o texto exato: `{{K|[Texto gerado proceduralmente: não há original para comparar.]}}`.

---

# ATUALIZAÇÃO 3: fontes lidas (só leitura, nada baixado) + TABELA FINAL por arquivo + script

## Decisões fechadas
- Opção A; ortografia de época por obra (sem modernizar); cmp = **cópia** `LibraryCorpus.pt-BR-cmp.json` (o script grava com `--cmp`); aviso do cmp: `[Texto gerado proceduralmente: não há original para comparar.]`; as 6 obras aprovadas + autores mais antigos permitidos (domínio público, original em português).

## Como as fontes foram checadas
Abri `gutenberg.org` e `pt.wikisource.org` no navegador do app (só leitura): busca, páginas das obras, e **HEAD** (cabeçalho, sem corpo) de cada `.txt` do Gutenberg para o tamanho. Na Wikisource, contei palavras por `action=parse` em memória do navegador, **sem gravar nada**. **Domínio Público/MEC não abriu**: o site responde com uma verificação anti-bot da Cloudflare ("Executando verificação de segurança", HTTP 403). Não contornei. Por isso **Os Sertões, Eu, Vieira e Mensagem vêm da Wikisource**, e Camões, Gil Vicente, Bernardim, Fernão Lopes, Gregório e Machado vêm do Gutenberg. **Cruz e Sousa foi retirado**: na Wikisource há só sonetos soltos (Broquéis tem uma página-índice de 358 bytes) e o Gutenberg não o tem; só voltaria pelo Domínio Público, que não consigo abrir.

Nota sobre baixar da Wikisource: não há um `.txt` único. O texto vem pelo MediaWiki (`action=parse`/`raw`) página por página; o script de download (a escrever **depois** do "sim") junta numa só `.txt` por obra (`ws-*.txt`). Licença: as obras são domínio público; as páginas da Wikisource ficam sob CC BY-SA 4.0 só na parte da transcrição/formatação feita pelos voluntários. Como usamos o texto só como matéria-prima de uma cadeia de Markov (palavras soltas recombinadas), o risco é baixo, mas **registro a fonte no `LEIAME` do mod** (atribuição). Gutenberg: "Public domain in the USA"; o aviso de marca do Projeto Gutenberg não vale para texto sem o cabeçalho (o script o remove).

## TABELA FINAL: aprove arquivo por arquivo
Tamanhos do Gutenberg = `Content-Length` real (HEAD). Palavras do Gutenberg = bytes ÷ 6,2 (estimativa minha). Palavras da Wikisource = **medidas** (texto renderizado). "PD-BR" = autor morto há mais de 70 anos.

| # | Arquivo a criar | Obra / registro | Autor (morte) | Fonte e URL exata | Tamanho | Palavras | Ortografia da edição | Licença / direitos | Recom. |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `ws-sertoes-a-terra.txt` | *Os Sertões*, "A Terra" (clima, geologia) | Euclides da Cunha (1909) | https://pt.wikisource.org/wiki/Os_Sertões/A_Terra/I … `/V` (5 páginas; edição escaneada: 1902) | ~104 KB (texto) | **15.576** | 1902, de época | PD-BR; transcrição CC BY-SA | **sim** |
| 2 | `ws-sertoes-o-homem.txt` | *Os Sertões*, "O Homem" | idem | https://pt.wikisource.org/wiki/Os_Sertões/O_Homem/I … `/V` (5 páginas) | ~254 KB | **39.198** | 1902 | idem | **sim** |
| 3 | `ws-eu-augusto-dos-anjos.txt` | *Eu* (1912) | Augusto dos Anjos (1914) | https://pt.wikisource.org/wiki/Eu_(Augusto_dos_Anjos,_1912) e 92 subpáginas `/<poema>` | ~109 KB | **17.668** | 1912 ("Philosopho", "Phantastico") | PD-BR; CC BY-SA na transcrição | **sim** |
| 4 | `ws-vieira-sermoes.txt` | 5 sermões: Dominga XIX depois do Pentecoste; Mandato (1655); Quinta Dominga da Quaresma; Sexagésima; Santo António (1654) | Pe. Antônio Vieira (1697) | https://pt.wikisource.org/wiki/Sermão_da_Dominga_XIX_depois_do_Pentecoste ; …/Sermão_do_Mandato_(1655) ; …/Sermão_da_Quinta_Dominga_da_Quaresma ; …/Sermões_do_padre_Antonio_Vieira/Sermão_da_Sexagesima ; …/Sermão_de_Santo_António_(1654) | ~297 KB | **53.647** (os 5) | variável por sermão (o arquivo reúne edições diferentes) | PD-BR; **grafias misturadas dentro do arquivo**: aprovar sermão por sermão | **sim, 3 sermões** (~32 mil) |
| 5 | `ws-pessoa-mensagem.txt` | *Mensagem* (1934; 44 poemas) | Fernando Pessoa (1935) | https://pt.wikisource.org/wiki/Mensagem_(Fernando_Pessoa) e 44 subpáginas (ex. `/O_dos_Castellos`, `/Mar_Portuguez`) | ~50 KB | ~8 mil (estimativa; não medi) | 1934, de época ("Affonso") | PD-BR e PT desde 2006; Wikisource usa a edição de 1934 (djvu); **sem direitos editoriais modernos** | **sim** |
| 6 | `pg-camoes-lusiadas.txt` | *Os Lusíadas* | Luís de Camões (1580) | https://www.gutenberg.org/cache/epub/3333/pg3333.txt (página: /ebooks/3333) | **355.976 B** | ~57 mil | a conferir na leitura (transcrição Maria H. Moreira Rodrigues) | PD-BR; "Public domain in the USA" | **sim** |
| 7 | `pg-camoes-lusiadas-b.txt` | *Os Lusíadas* (outra transcrição) | idem | https://www.gutenberg.org/cache/epub/27236/pg27236.txt | 360.071 B | ~58 mil | a conferir | idem | **não** (duplica o #6; escolher só uma) |
| 8 | `pg-camoes-obras-t2.txt` / `-t3.txt` | *Obras Completas de Luís de Camões*, Tomos II e III (poesia clássica, séc. XVI) | idem | https://www.gutenberg.org/cache/epub/31509/pg31509.txt ; …/37192/pg37192.txt | 615.313 B e 501.425 B | ~99 mil e ~81 mil | de época | PD; **o conteúdo exato não está no catálogo (só "poesia 1500-1700"): confirmar antes de aprovar**; pode ter notas editoriais longas | **a confirmar** (Rimas/líricas, se for o caso) |
| 9 | `pg-gil-vicente-vaqueiro.txt` | *Monólogo do Vaqueiro* (auto pastoril, 1502) | Gil Vicente (1536?) | https://www.gutenberg.org/cache/epub/24129/pg24129.txt | 30.058 B | ~5 mil | início do séc. XX ("beginning of the 20th century spelling" segundo o catálogo) | PD | **sim** |
| 10 | `pg-gil-vicente-maria-parda.txt` | *Pranto de Maria Parda* | idem | https://www.gutenberg.org/cache/epub/21287/pg21287.txt | 34.537 B | ~5,5 mil | início do séc. XX | PD | **sim** |
| 11 | `pg-gil-vicente-four-plays.txt` | *Four Plays of Gil Vicente* (edição de A. F. G. Bell, bilíngue) | idem | https://www.gutenberg.org/cache/epub/28399/pg28399.txt | 476.596 B | misto inglês/português | — | **não: tem introdução em inglês** | **não** |
| 12 | `pg-bernardim-menina-e-moca.txt` | *Saudades: História de Menina e Moça* (prosa sentimental, séc. XVI) | Bernardim Ribeiro (1552) | https://www.gutenberg.org/cache/epub/27725/pg27725.txt | 167.092 B | ~27 mil | de época (a conferir) | PD | **sim** |
| 13 | `pg-fernao-lopes-d-pedro-i.txt` | *Chronica de el-rei D. Pedro I* | Fernão Lopes (1459?) | https://www.gutenberg.org/cache/epub/16633/pg16633.txt | 238.159 B | ~38 mil | de época (a conferir) | PD | **sim** (registro arcaico forte) |
| 14 | `pg-gregorio-de-matos-t1.txt` | *Obras poéticas de Gregório de Matos Guerra*, Tomo I (1882) | Gregório de Matos (1696?) | https://www.gutenberg.org/cache/epub/71724/pg71724.txt | 357.790 B | ~58 mil (inclui biografia e notas de 1882) | 1882 | PD; **vocabulário obsceno (sátira)** e prefácio de 1882 a descartar | **opcional** |
| 15 | `pg-machado-poesias-completas.txt` | *Poesias Completas* | Machado de Assis (1908) | https://www.gutenberg.org/cache/epub/61653/pg61653.txt | 289.376 B | ~47 mil | de época (a conferir) | PD-BR | **opcional** (tom mais leve) |
| — | (Cruz e Sousa, Castro Alves, Álvares de Azevedo, Sá de Miranda, Frei Luís de Sousa, Pe. Manuel Bernardes, cantigas medievais) | | | **não achei texto utilizável**: Gutenberg não tem (Sá de Miranda só traz um estudo de Camilo, `25845`, não a obra); a Wikisource tem só trechos soltos (Cruz e Sousa) ou nada de útil; "Cantigas" na Wikisource são 455 páginas (~1,26 MB de wikitext) mas **não verifiquei o conteúdo**; Domínio Público bloqueado | | | | | **a abrir pelo usuário** no Domínio Público se quiser (ver abaixo) |

**Garantia de "só português":** conferir os `.txt` do Gutenberg depois do download (títulos de seção em inglês, nota do transcritor). O script remove `[Nota...]`/`[Illustration]` e o cabeçalho/rodapé do Gutenberg.

### Soma por cenário (PD + ~84 mil do jogo)
| Cenário | Arquivos | PD (mil palavras) | + jogo | Observação |
|---|---|---|---|---|
| **Enxuto (recomendado)** | 1, 2, 3, 4 (3 sermões ~32 mil), 5, 6, 9, 10, 12 | ~56+18+32+8+57+10,5+27 = **~210 mil** | ~294 mil | no teto de ~300 mil; o jogo fica em ~28% |
| Menor | 1, 2, 3, 4 (3 sermões), 5, 6 | ~172 mil | ~256 mil | jogo ~33% |
| Máximo | tudo exceto 7, 11 e 8 | ~370 mil | ~454 mil | passa do teto: medir tempo de carga antes |

Se o jogo (~84 mil, 0,86% de termos de lore, igual ao inglês: 0,85%) ficar com menos de ~25% do corpus, o lore some em proporção; nesse caso `--peso-jogo 2`.

## Script: `ferramentas/corpus_gerar.py` (pronto, testado só com o texto do jogo)
- **Entrada do jogo**: livros (`Books.p*.xml`), conversas (`Strings.Conversations.p*.xml`), manual, missões, habilidades e strings longas do `trabalho-spice/`. Remove `=fichas=`, `{{cor|x}}`→x, `<tags>`, `[[...]]`; só linhas com ≥ 6 palavras e sem marcas restantes. **Medido: 81.558 palavras, 0,89% de lore** (inglês: 0,85%).
- **Entrada PD**: `.txt` em `corpus-pt/fontes/` (a pasta não existe ainda), com limpeza por prefixo (`pg-` corta o cabeçalho/rodapé do Gutenberg).
- **Saída**: `extras/LibraryCorpus.pt-BR.json` (`--cmp` grava também `…pt-BR-cmp.json`), UTF-8 sem BOM, NFC, `\x01` como separador, validação (`len(keys)==len(values)`, 2 palavras por chave, toda abertura é chave).
- **Algoritmo = `BuildChain` do jogo**. Com o texto do jogo apenas: 55.665 chaves, 81,9% de sucessor único (inglês: 82,6%).
- `--amostras N` imprime parágrafos e títulos gerados pelo mesmo algoritmo, para revisão humana antes de testar no jogo. `--so-metricas` não grava nada.
- Não usa rede e não modifica nada fora de `extras/`.
- Filtros já aplicados após o primeiro teste: linhas com mais de 40% de maiúsculas e `*` soltos saem. Medido agora: **81.558 palavras, 0,89% de lore**, 54.242 chaves, 82,0% de sucessor único.

## O que o usuário precisa decidir agora
1. Aprovar o download **arquivo por arquivo** (coluna "Recom."): os `ws-*` (#1 a #5) e os `pg-*` (#6, #9, #10, #12, #13) são os que recomendo. #8 só depois de eu abrir o conteúdo na página (posso olhar o sumário sem baixar). #14 e #15 opcionais.
2. Se quer **Cruz e Sousa/Castro Alves/Sá de Miranda/cantigas**: eu não consigo abrir o Domínio Público (verificação anti-bot que não contorno). O usuário teria de **abrir ele mesmo** `dominiopublico.gov.br`, achar a obra em texto (`.txt`) e passar o link e o tamanho; ou aceitar ficar sem.
3. Aviso do cmp: texto fixado em "[Texto gerado proceduralmente: não há original para comparar.]" (cor `{{K|...}}` proposta).
4. Cenário de tamanho: enxuto (recomendado) ou menor.

---

# ATUALIZAÇÃO 4: português mais antigo (só leitura; nada baixado) e TABELA ÚNICA

Lido em `gutenberg.org` (catálogo completo em português: 658 títulos, tamanhos por HEAD) e `pt.wikisource.org` (API; palavras medidas por `action=parse` quando indicado). **Domínio Público/MEC segue bloqueado** pela verificação anti-bot (não contornei). Datas = época do português da obra e, entre parênteses, da edição.

## Achados sobre os textos pedidos
| Pedido | Achado | Utilizável? |
|---|---|---|
| Cantigas de Santa Maria (séc. XIII, galego-português) | Wikisource: **431 páginas**, ~1,21 MB de wikitext; `textQuality 25%` e **a edição não é citada** | **a confirmar** (qualidade baixa e edição desconhecida: pode vir de edição crítica moderna com direitos) |
| Cancioneiro da Ajuda / da Vaticana (séc. XIII-XIV) | Ajuda: só página-índice com títulos (~11 KB; os poemas são páginas avulsas, não medi). Vaticana: Gutenberg `11299`, Teófilo Braga, 1877, 98.414 B | Braga: **verificar** (artigo acadêmico, parte pode ser comentário) |
| Cancioneiro d'El-Rei D. Dinis (séc. XIII-XIV) | Wikisource, **edição de 1847 de Caetano Lopes de Moura** (PD), poemas em páginas avulsas, ~55 KB com prefácio e notas | **sim** (pequeno, ~8-10 mil palavras estimadas) |
| A Demanda do Santo Graal; Livro de Linhagens do Conde D. Pedro; Orto do Esposo; Vita Christi; Zurara (Crónica da Guiné); Crónica do Condestabre; Cancioneiro Geral (Resende) | Gutenberg: nenhum. Wikisource: só página de autor, ou páginas-esboço (Cancioneiro Geral: 10 palavras; "Os Livros de Linhagens": 7.744 palavras, que é a **introdução de Herculano (1860)**, não o livro) | **não achei texto** (ver "o que o usuário pode fornecer") |
| Leal Conselheiro (D. Duarte) | Wikisource: página de 50 palavras (esboço) | não |
| Livro da Ensinança de Bem Cavalgar (D. Duarte) | Wikisource, **edição de 1843**, escaneada, 88 páginas, ~45 KB, grafia diplomática ("aprimeira", "uőotade") | só como tempero (grafia irregular) |
| Peregrinação (Fernão Mendes Pinto, 1614) | Wikisource `Peregrinaçam`, **69 páginas**, marcada `{{Modernização}}` (grafia da edição original); ~45,7 mil palavras nas 40 primeiras (**estimo ~79 mil no total**) | **sim** (P2) |
| Carta de Caminha (1500) | Wikisource: transcrição do original da Torre do Tombo (**ortografia original**, 8.003 palavras) e versão atualizada (8.087) | **sim**, a de ortografia original, curta (P2) |
| Garcia de Resende, *Vida e Feitos d'El-Rey D. João II* (1545) | Wikisource, 219 páginas, ~120 mil palavras (extrapolado de 40 capítulos medidos) | **sim, só uma parte** (P3) |
| *O Livro de Esopo* (fábulas, **português do séc. XV**, transcrição de Leite de Vasconcelos, 1906) | Wikisource, 75 páginas, ~64 mil palavras com introdução e vocabulário (~14 mil de comentário a retirar) | **sim**, tempero medieval (P2); Leite de Vasconcelos morreu em 1941 (PD desde 2012) |
| Auto da Barca do Inferno e outros autos de Gil Vicente | Wikisource: Barca (11 páginas, ~40 KB), Auto da Alma (~3,4 mil palavras), Farsa de Inês Pereira; **a edição não é citada**, a grafia é parcialmente atualizada ("pera", "per força"). Gutenberg: *Monólogo do Vaqueiro* e *Pranto de Maria Parda* (grafia do início do séc. XX) | Gutenberg: **sim**; Wikisource: edição desconhecida, **confirmar** antes |
| Fernão Lopes (outras crônicas) | Gutenberg só tem **D. Pedro I**; D. Fernando, D. João I e outras: nenhuma | ver Rui de Pina e Galvão, abaixo |
| O que mais achei (Gutenberg, todos domínio público) | **Rui de Pina**: D. Dinis I e II, D. Afonso II, III, V (3 vol.), D. Sancho II; **Duarte Galvão**, *Crónica de D. Afonso Henriques*; **Trovas do Bandarra** (2 livros); **Romanceiro de Garrett** I e III; **Gandavo** (1576), **Tratado das Ilhas Novas**, **Anchieta**, **Itinerário de Jerusalém** (Guerrero); **Floresta de vários romances** | ver tabela |

**Edições críticas modernas com direitos próprios:** as crônicas de Rui de Pina, Fernão Lopes e Duarte Galvão do Gutenberg são **edições da Biblioteca de Clássicos Portugueses (1895-1906)**, de domínio público; **não** são as edições críticas modernas (Lindley Cintra, etc.), que têm direitos e que **não usamos**. A Wikisource não declara edição em Cantigas de Santa Maria e Gil Vicente: por isso ficam "a confirmar".

## Legibilidade para a cadeia de Markov (quanto a grafia irregular fragmenta)
Cada variante gráfica da mesma palavra vira chave diferente; o texto dessas obras só "encadeia" com ele mesmo. Escala que uso (A = ótima, D = ruim):
| Nota | Descrição | Obras |
|---|---|---|
| **A** | grafia regular de época, edições "Clássicos" 1895-1906 ou semelhantes; vocabulário arcaico, ortografia estável | Rui de Pina, Fernão Lopes, Duarte Galvão, Gil Vicente (Gutenberg), Bernardim, Camões (*Lusíadas*), Sertões, Eu, Mensagem, Vieira, Garrett (Romanceiro) |
| **B** | grafia quinhentista/seiscentista com variação moderada | Peregrinaçam (1614), Bandarra, Gandavo, Ilhas Novas, Garcia de Resende |
| **C** | medieval com variação alta de grafia entre cantigas, ou transcrição de manuscrito | Cantigas de Santa Maria, Cancioneiro de D. Dinis (1847: boa), *Livro de Esopo* (séc. XV) |
| **D** | diplomática, com abreviaturas e palavras coladas | Ensinança (1843), Carta de Caminha (original, curta) |
Não achei **edições normalizadas** (semi-diplomáticas) de C e D na Wikisource ou no Gutenberg; a Wikisource tem a Carta de Caminha em **versão atualizada** (D → pode usar a atualizada se a grafia original fragmentar demais; a decisão do usuário é manter a de época). **Regra do script**: obras C e D somam, no máximo, ~8% do corpus.

## Fração ideal do português mais antigo
Sugestão: **~25% do corpus total** é português **até c. 1550** (medieval, Gil Vicente, Fernão Lopes, Rui de Pina, Caminha, Bernardim, Cancioneiros), mais ~25% de **séc. XVI-XVII** (Camões, Mendes Pinto, Vieira, Bandarra), ~25% do **jogo** (já traduzido com recursos arcaizantes) e ~25% de **séc. XIX-XX** (Sertões, Eu, Mensagem). Com total de ~300 mil palavras isso dá ~75 mil de português ≤1550. Dentro desses 75 mil, só ~25 mil de grafia C/D (ver regra acima).

## TABELA ÚNICA (substitui a da Atualização 3). Prioridade: **P1** recomendado, **P2** recomendado se a fração do antigo pedir, **P3** opcional, **✗** não usar
Gutenberg: URL = `https://www.gutenberg.org/cache/epub/<id>/pg<id>.txt`; tamanho = `Content-Length` real. Palavras: Gutenberg = bytes ÷ 6,2 (estimativa minha); Wikisource = medido onde indicado.

### Português até c. 1550
| Pri | Arquivo | Obra (século) | Fonte e URL | Tamanho | Palavras | Grafia/Markov | Direitos |
|---|---|---|---|---|---|---|---|
| **P1** | `pg-fernao-lopes-d-pedro-i.txt` | Crónica de D. Pedro I (séc. XV, ed. 1895) | gutenberg.org/cache/epub/16633/pg16633.txt | 238.159 B | ~38 mil | A | PD (Clássicos) |
| **P1** | `pg-rui-pina-d-dinis-1.txt` | Crónica de D. Dinis, vol. I (séc. XVI, ed. 1900s) | …/cache/epub/16571/pg16571.txt | 145.026 B | ~23 mil | A | PD |
| P2 | `pg-rui-pina-d-dinis-2.txt` | idem, vol. II | …/cache/epub/18167/pg18167.txt | 171.796 B | ~28 mil | A | PD |
| P2 | `pg-rui-pina-d-afonso-3.txt` | Crónica de D. Afonso III | …/cache/epub/15674/pg15674.txt | 132.133 B | ~21 mil | A | PD |
| P3 | `pg-rui-pina-d-afonso-2.txt` / `-d-sancho-2.txt` | D. Afonso II (113.518 B, id 22826) e D. Sancho II (94.546 B, id 27311) | …/cache/epub/22826/… e /27311/… | ver col. | ~18 mil e ~15 mil | A | PD |
| P3 | `pg-rui-pina-d-afonso-5-v1.txt` (v2, v3) | D. Afonso V (266.865 / 277.869 / 286.012 B; ids 25987, 21911, 24508) | …/cache/epub/<id>/pg<id>.txt | ver col. | ~43 / 45 / 46 mil | A | PD |
| P2 | `pg-duarte-galvao-afonso-henriques.txt` | Crónica de D. Afonso Henriques (séc. XVI) | …/cache/epub/18026/pg18026.txt | 311.117 B | ~50 mil | A | PD |
| **P1** | `pg-gil-vicente-vaqueiro.txt`, `pg-gil-vicente-maria-parda.txt` | Monólogo do Vaqueiro (1502), Pranto de Maria Parda (1522) | …/cache/epub/24129/… e /21287/… | 30.058 B e 34.537 B | ~5 mil + ~5,5 mil | A | PD |
| P2 | `ws-gil-vicente-barca.txt`, `ws-gil-vicente-alma.txt` | Auto da Barca do Inferno (1517), Auto da Alma | pt.wikisource.org/wiki/Auto_da_Barca_do_Inferno (+ 10 subpáginas) e /Auto_da_Alma | ~40 KB e ~20 KB de wikitext | ~5 mil e 3.373 | A (grafia parcialmente atualizada) | **edição não citada: confirmar** |
| **P1** | `pg-bernardim-menina-e-moca.txt` | Menina e Moça (1554) | …/cache/epub/27725/pg27725.txt | 167.092 B | ~27 mil | A | PD |
| P2 | `ws-caminha-carta-original.txt` | Carta de Caminha (1500), transcrição do original | pt.wikisource.org/wiki/Carta_a_El_Rei_D._Manuel_(ortografia_original) | ~47 KB (as 3 versões) | **8.003 (medido)** | D | PD (transcrição de documento) |
| P2 | `ws-cancioneiro-dinis.txt` | Cancioneiro d'El-Rei D. Dinis (séc. XIII-XIV, ed. 1847) | pt.wikisource.org/wiki/Cancioneiro_d'elrei_D._Diniz e poemas avulsos | ~55 KB com notas | ~8-10 mil (estimativa) | C | PD (Moura, 1847); só os poemas, sem prefácio |
| P2 | `ws-livro-de-esopo.txt` | O Livro de Esopo (séc. XV, ms. transcrito em 1906) | pt.wikisource.org/wiki/O_Livro_de_Esopo (75 páginas; só as fábulas) | — | ~64 mil com comentário; **fábulas ~35-40 mil (estimativa)** | C | PD (Leite de Vasconcelos †1941) |
| P3 | `ws-cantigas-santa-maria.txt` | Cantigas de Santa Maria (séc. XIII) | pt.wikisource.org/wiki/Cantigas_de_Santa_Maria (431 páginas) | ~1,21 MB de wikitext | **a medir** | C (qualidade 25%) | **edição não citada: confirmar** |
| P3 | `pg-cancioneiro-vaticana-braga.txt` | Cancioneiro da Vaticana (Braga, 1877) | …/cache/epub/11299/pg11299.txt | 98.414 B | ~16 mil (parte comentário) | C | PD; **verificar conteúdo** |
| P3 | `ws-ensinanca-bem-cavalgar.txt` | Livro da Ensinança (D. Duarte, ed. 1843) | pt.wikisource.org/wiki/Livro_da_ensinança_de_bem_cavalgar_toda_sella (88 páginas) | ~45 KB | ~7 mil (estimativa) | D | PD |

### Séculos XVI-XVII
| Pri | Arquivo | Obra | Fonte e URL | Tamanho | Palavras | Grafia | Direitos |
|---|---|---|---|---|---|---|---|
| **P1** | `pg-camoes-lusiadas.txt` | Os Lusíadas (1572) | …/cache/epub/3333/pg3333.txt | 355.976 B | ~57 mil | A | PD |
| P2 | `ws-peregrinacao.txt` | Peregrinação, Fernão Mendes Pinto (1614) | pt.wikisource.org/wiki/Peregrinaçam (69 páginas, `/I` a `/LXIX`) | — | ~79 mil (estimado); **usar só ~30 mil** | B | PD |
| **P1** | `ws-vieira-sermoes.txt` | 3 dos 5 sermões de Vieira (séc. XVII) | ver Atualização 3 | — | ~32 mil (de 53.647 medidas nos 5) | A/B (edições misturadas) | PD |
| P2 | `pg-bandarra-trovas.txt` | Trovas do Bandarra (séc. XVI, ed. 1809) e Trovas Inéditas (ed. 1815) | …/cache/epub/20581/… e /21545/… | 74.735 B e 46.024 B | ~12 mil + ~7,4 mil | B | PD |
| P3 | `pg-garrett-romanceiro-1.txt`, `-3.txt` | Romanceiro I (Renascença) e III (Romances Cavalheirescos Antigos), ed. Garrett 1851-1853 | …/cache/epub/63438/… e /63439/… | 258.211 B e 212.776 B | ~42 mil e ~34 mil | A/B (grafia de 1850) | PD; **conteúdo = baladas populares coletadas por Garrett** |
| P3 | `pg-gandavo-terra-brasil.txt` | Tratado da Terra do Brasil (1576) | …/cache/epub/28122/pg28122.txt | 77.216 B | ~12 mil | B | PD |
| P3 | `pg-tratado-ilhas-novas.txt` | Tratado das Ilhas Novas (séc. XVI, ed. séc. XIX) | …/cache/epub/21011/pg21011.txt | 47.302 B | ~7,6 mil | B | PD |
| P3 | `pg-guerrero-itinerario.txt` | Itinerário de Jerusalém (séc. XVI-XVII) | …/cache/epub/30091/pg30091.txt | 125.181 B | ~20 mil | A/B | PD |
| P3 | `pg-floresta-de-varios-romances.txt` | Floresta de vários romances (séc. XVII) | …/cache/epub/34155/pg34155.txt | 330.205 B | ~53 mil | B | PD |
| P3 | `ws-resende-joao-ii.txt` | Garcia de Resende, Vida e Feitos de D. João II (1545) | pt.wikisource.org/wiki/Vida_e_Feitos_D'_El-Rey_Dom_João_Segundo (219 páginas) | — | ~120 mil (extrapolado); **usar só ~20 mil** | B | PD; **edição não citada** |
| P3 | `pg-biblia-almeida-selecao.txt` | Bíblia (Almeida, séc. XVII), **só uma seleção** (p.ex. Salmos, Apocalipse) | …/cache/epub/62383/pg62383.txt | **5.161.686 B (arquivo inteiro)** | ~830 mil o livro; seleção ~30-40 mil | A | PD; **a seleção exigiria baixar o livro inteiro (5 MB)** |
| P3 | `pg-camoes-obras-t2.txt` / `-t3.txt` | Obras Completas de Camões, tomos II e III | …/cache/epub/31509/… e /37192/… | 615.313 B e 501.425 B | ~99 mil e ~81 mil | A | PD; **conteúdo exato desconhecido** |
| ✗ | `pg-camoes-lusiadas-b.txt` (27236) e `pg-gil-vicente-four-plays.txt` (28399) | duplicata e edição bilíngue com introdução inglesa | | | | | |

### Séculos XIX-XX (como na Atualização 3)
| Pri | Arquivo | Obra | Palavras | Grafia |
|---|---|---|---|---|
| **P1** | `ws-sertoes-a-terra.txt` | Os Sertões, "A Terra" (1902) | 15.576 (medido) | A |
| **P1** | `ws-sertoes-o-homem.txt` | Os Sertões, "O Homem" | 39.198 (medido) | A |
| **P1** | `ws-eu-augusto-dos-anjos.txt` | Eu (1912) | 17.668 (medido) | A |
| **P1** | `ws-pessoa-mensagem.txt` | Mensagem (1934) | ~8 mil (estimativa) | A |
| P3 | `pg-gregorio-de-matos-t1.txt`, `pg-machado-poesias-completas.txt` | Gregório de Matos (1882) e Machado (Poesias Completas) | ~58 mil e ~47 mil | A |

### Montagem sugerida para ~300 mil palavras (≈ 25% jogo / 25% até 1550 / 25% XVI-XVII / 25% XIX-XX)
| Faixa | Arquivos | Palavras |
|---|---|---|
| Jogo (já traduzido) | automático | ~82 mil |
| **Até c. 1550** | Fernão Lopes (38) + Rui de Pina D. Dinis I (23) + Gil Vicente ×2 (10,5) + Caminha (8) + Cancioneiro de D. Dinis (~9) = **~88 mil** (grafia C/D: ~17 mil = 6%) | ~88 mil |
| **XVI-XVII** | Lusíadas (57) + Vieira 3 sermões (32). **Bernardim (27 mil, 1554) fica fora desta montagem**; entra como opcional na faixa "até c. 1550" se o usuário quiser mais antigo | ~89 mil |
| **XIX-XX** | Sertões (55) + Eu (18) + Mensagem (8) | ~81 mil |
| **Total** | | **~340 mil** (passa do teto de ~300 mil; cortar Bernardim ou metade dos Sertões, ou testar o tempo de carga) |

## O que o usuário pode fornecer (não consigo abrir)
Para **A Demanda do Santo Graal, Livro de Linhagens (Livro Velho e do Conde D. Pedro), Orto do Esposo, Vita Christi, Zurara (Crónica da Guiné), Crónica do Condestabre, Leal Conselheiro, Cancioneiro Geral e Cantigas de Santa Maria em edição declarada**: o único caminho que conheço é o Domínio Público/MEC (bloqueado para mim), a Biblioteca Nacional Digital (purl.pt) ou arquivo.org. Se o usuário abrir esses sites no próprio navegador e me passar **link + tamanho + edição**, eu avalio a grafia e os direitos. Sem isso, **o português mais antigo da lista fica com Fernão Lopes, Rui de Pina, Gil Vicente, Cancioneiro de D. Dinis, Caminha, Esopo e Bernardim**, que já cobrem a faixa de 25%.

---

# ATUALIZAÇÃO 5: UM único livro de português muito antigo (escopo ajustado pelo usuário)

**Substitui** a seleção medieval da Atualização 4 (Rui de Pina, Duarte Galvão, Cancioneiros, Caminha, Ensinança, Bandarra, Garrett etc. saem das recomendações). Continuam: Sertões, Augusto dos Anjos, Vieira, Mensagem, Lusíadas, Gil Vicente (2 peças), Bernardim, Fernão Lopes.

## Recomendação
| | Obra | Por quê |
|---|---|---|
| **MELHOR** | ***O Livro de Esopo*** (fábulas, manuscrito português do **séc. XV**; transcrição e notas de **Leite de Vasconcelos, 1906**) | Português **bem distante** do de hoje ("hũa", "rribeyro", "nom", "dapno", "emjuria", "homildosamemte"), mas em **prosa corrida com frases completas terminadas em ponto e diálogos com travessão**: exatamente o que a cadeia de ordem 2 e `GenerateSentence` precisam. Direitos limpos. Texto de fábulas com animais e moral cabe no tom do jogo. |
| **Reserva** | ***Cantigas de Santa Maria*** (Afonso X, séc. XIII, galego-português) | O mais distante possível e de tom religioso/milagroso muito "Qud", mas: **edição de procedência incerta** (ver abaixo), verso com refrão repetido (deixa a cadeia circular) e qualidade 25%. |

## Livro de Esopo: dados verificados (só leitura)
- **URL exata:** https://pt.wikisource.org/wiki/O_Livro_de_Esopo (índice; as fábulas são subpáginas `/O gallo e a pedra preciosa`, `/O lobo e o cordeiro`, etc.). Edição escaneada: *O livro de Esopo fabulario português medieval.pdf* (Wikisource, "unidade de texto com digitalização transcluída").
- **Estrutura:** 73 subpáginas: **66 fábulas** + prólogo do autor + dedicatória, advertência, introdução, vocabulário, considerações glotológicas e índice (estes **7 são texto de Leite de Vasconcelos: comentário moderno, a descartar**).
- **Tamanho (medido):** 66 fábulas = **37.965 palavras** renderizadas, **~36 mil sem o cabeçalho repetido** ("Unidade de texto…", "Transcrição e Notas de Leite de Vasconcelos"). Cada fábula tem 250 a 410 palavras. Arquivo final estimado: **~220 KB**.
- **Domínio público:** manuscrito do séc. XV; transcritor **Leite de Vasconcelos (†1941)**, PD em Brasil e Portugal desde 2012. As **notas** dele (também PD) ficam fora.
- **Legibilidade para Markov: nota C+.** Ortografia **medieval irregular** (rr, nn, ll, ç, vogais nasais com til "hũa"), com variação pequena dentro do mesmo escriba e alguns erros do copista (por exemplo "cordeyto"). A fragmentação é **moderada**: o vocabulário é repetitivo (lobo, cordeiro, rei, dizer, responder), então as mesmas palavras reaparecem muitas vezes; isso ajuda a cadeia.
- **Limpeza que o script precisa:** remover marcas editoriais `[Fl. 1-r]`, colchetes de letras (`[C]omta-sse` → `Comta-sse`) e `[PROLOGO DO AUCTOR]`; ficam os travessões (`—`, o script os separa por espaços).
- **Peso sugerido: 12% do corpus**, ou seja, **todas as 66 fábulas (~36 mil)** num total de ~300 mil. Com 10% (~30 mil) usar `--max ws-livro-de-esopo=30000`.

## Cantigas de Santa Maria (reserva): dados verificados
- **URL:** https://pt.wikisource.org/wiki/Cantigas_de_Santa_Maria (índice; `Cantigas de Santa Maria/I` … `/CDXXVII`, **431 páginas**, ~1,21 MB de wikitext). Medidas em 8 amostras: 103 a 1.067 palavras por cantiga (média ~350): **~145 mil palavras no total (estimativa)**.
- **Edição/direitos: não resolvido.** O histórico da Wikisource mostra **importação automática por bot em 2007** e a ficha do texto cita só uma página pessoal arquivada (`brassy.perso.neuf.fr`), com `licença = DP-4`, `progresso 50%`, "ref-tipo: confirmação". **Não sei de qual edição moderna veio**: se for de edição crítica protegida, há risco de direitos. Por isso **não recomendo como principal**.
- **Conteúdo:** cada cantiga tem uma **rubrica em prosa** ("Como Santa Maria fez connoçer ao ome bõo…"), refrão e estrofes com `|` marcando a cesura. Ortografia semi-regularizada do galego-português medieval ("Reynna", "Sennor", "bõo"): nota **C**.
- **Se for a escolhida:** usar só as rubricas e ~100 cantigas (~30 mil palavras), peso **~10%**, removendo `|`, `<poem>` e o refrão repetido (senão a cadeia cai em laço).

## Pesos sugeridos para a versão com um único livro antigo
| Faixa | Arquivos | Palavras | Participação (~300 mil) |
|---|---|---|---|
| Jogo | automático (já traduzido) | ~82 mil | ~27% |
| **Português bem antigo (séc. XV)** | **Livro de Esopo** | **~36 mil** | **~12%** |
| Séc. XV-XVI | Fernão Lopes (38) + Gil Vicente ×2 (10,5) + Bernardim (27) | ~75 mil | ~25% |
| Séc. XVI-XVII | Lusíadas (57) + Vieira 3 sermões (32) | ~89 mil | ~30% |
| Séc. XIX-XX | Sertões (55) + Eu (18) + Mensagem (8) | ~81 mil | ~27% |
| **Total** | | **~363 mil** | acima do teto de ~300 mil |
Para ficar em ~300 mil, cortar com o novo `--max` do script (blocos espalhados, não corta o fim): por exemplo `--max pg-camoes=40000 --max ws-sertoes=40000 --max pg-bernardim=18000` (**-30 mil, -30 mil e -9 mil: ≈ 294 mil**). A decisão fica com o usuário; o corte não altera os arquivos baixados.

## Tabela única final: aprove arquivo por arquivo
| Pri | Arquivo | Obra | Fonte e URL | Palavras | Grafia |
|---|---|---|---|---|---|
| **P1** | **`ws-livro-de-esopo.txt`** | **O Livro de Esopo (séc. XV)**: 66 fábulas + prólogo | pt.wikisource.org/wiki/O_Livro_de_Esopo (+ 67 subpáginas de texto) | **~36 mil** (medido: 37.965 com cabeçalhos) | C+ |
| Reserva | `ws-cantigas-santa-maria.txt` | Cantigas de Santa Maria (séc. XIII) | pt.wikisource.org/wiki/Cantigas_de_Santa_Maria | ~145 mil (usar ~30 mil) | C |
| **P1** | `pg-fernao-lopes-d-pedro-i.txt` | Crónica de D. Pedro I | gutenberg.org/cache/epub/16633/pg16633.txt (238.159 B) | ~38 mil | A |
| **P1** | `pg-gil-vicente-vaqueiro.txt` | Monólogo do Vaqueiro | …/cache/epub/24129/pg24129.txt (30.058 B) | ~5 mil | A |
| **P1** | `pg-gil-vicente-maria-parda.txt` | Pranto de Maria Parda | …/cache/epub/21287/pg21287.txt (34.537 B) | ~5,5 mil | A |
| **P1** | `pg-bernardim-menina-e-moca.txt` | Menina e Moça | …/cache/epub/27725/pg27725.txt (167.092 B) | ~27 mil | A |
| **P1** | `pg-camoes-lusiadas.txt` | Os Lusíadas | …/cache/epub/3333/pg3333.txt (355.976 B) | ~57 mil | A |
| **P1** | `ws-vieira-sermoes.txt` | 3 sermões de Vieira | pt.wikisource.org (Sermão da Dominga XIX…, Mandato (1655), Quinta Dominga da Quaresma) | ~32 mil | A/B |
| **P1** | `ws-sertoes-a-terra.txt` / `ws-sertoes-o-homem.txt` | Os Sertões | pt.wikisource.org/wiki/Os_Sertões/A_Terra/I…V e /O_Homem/I…V | 15.576 / 39.198 (medidos) | A |
| **P1** | `ws-eu-augusto-dos-anjos.txt` | Eu (1912) | pt.wikisource.org/wiki/Eu_(Augusto_dos_Anjos,_1912) (+92 poemas) | 17.668 (medido) | A |
| **P1** | `ws-pessoa-mensagem.txt` | Mensagem (1934) | pt.wikisource.org/wiki/Mensagem_(Fernando_Pessoa) (+44 poemas) | ~8 mil | A |
| ✗ | demais (Rui de Pina, Galvão, Bandarra, Garrett, Cancioneiros, Caminha, Ensinança, Resende, Bíblia, Gregório, Machado, Camões tomos II/III, Camões Lusíadas "b", Four Plays) | fora do escopo ajustado | | | |

## Script
`ferramentas/corpus_gerar.py` ganhou `--max PREFIXO=N` (reduz fontes pelo prefixo do nome a ~N palavras, em blocos de 1.500 palavras espalhados pelo texto; testado com um arquivo sintético). Falta, para o Esopo, apenas o **extrator da Wikisource** (um script separado, a escrever **depois** do "sim" do download) que gera `ws-livro-de-esopo.txt` sem cabeçalhos, sem as 7 páginas de comentário e com `[C]omta-sse` → `Comta-sse`.

## O que o usuário precisa decidir
1. **Livro de Esopo como o livro antigo** (recomendado) ou Cantigas de Santa Maria (reserva, com risco de edição).
2. Peso: 12% (as 66 fábulas) ou 10% (`--max ws-livro-de-esopo=30000`).
3. Se corta para ~300 mil (e como) ou aceita ~363 mil e testa o tempo de carga.
4. Aprovar o download arquivo por arquivo (tabela acima).
