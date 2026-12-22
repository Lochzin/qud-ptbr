# Guia da tradução PT-BR de Caves of Qud

Leia inteiro antes de traduzir. O glossário está em `GLOSSARIO.md`.

## Estrutura

- `original/`: modelos oficiais da Freehold (pasta `ExampleLanguage` do beta `lang-experimental`), divididos em partes. **Nunca edite.**
- `trabalho/`: os mesmos arquivos, onde se traduz. Cada trecho a traduzir começa com `▶`.
- `propostas/`: cada sessão escreve ali `<nome-da-sessão>.md` com termos novos que quer ver no glossário.
- `ferramentas/`: scripts (rode da pasta do projeto, sempre com `python -I`):
  - `listar.py ARQUIVO [--max N] [--sem-fase2]`: mostra os trechos pendentes com número de linha.
  - `validar.py [ARQUIVOS...]`: confere estrutura e marcações e mostra o progresso. **Rode depois de cada lote salvo.**
  - Conteúdo procedural (`HistorySpice`): veja `GUIA-SPICE.md` (`spice_validar.py`).
  - `gerar.py`: monta o mod em `../Mods/QudPTBR`. Só a sessão gerente roda.

## Como traduzir um trecho

1. Troque o texto em inglês pelo português e **apague o `▶`**. Trecho sem `▶` conta como traduzido.
2. Em valores com vários `▶` (ex.: `"▶a~▶b"`), traduza todos e apague todos os `▶`.
3. **Não mexa** em `ID`, `Name`, `Context`, `Command`, `Load` nem em nenhum atributo sem `▶`. No `Strings*.xml` o `ID` é a chave (o texto inglês). Se mudar, a tradução some.
4. Não adicione nem remova tags (`<p>`, `<br />`, `<string>`...). O validador compara elemento por elemento.
5. Edite com a ferramenta Edit, em lotes de ~20 a 40 trechos, e rode `validar.py ARQUIVO` depois de cada lote.

## O que NUNCA traduzir dentro do texto

- Variáveis `=...=`: `=name=`, `=subject.name=`, `=commandKey:CmdUse=`. Copie exatamente como estão. Pode mudar a posição na frase.
- Identificador de shader/cor: em `{{W|texto}}` e `{{emote|*texto*}}` o `W`/`emote` fica igual e só o texto depois do `|` é traduzido. Shaders aninham.
- Códigos de cor `&y`, `^k`. Pronomes `@they`. Teclas do manual `~CmdUse`. `$day`, `$month`.
- Separadores: `~` separa variações sorteadas. Mantenha a mesma quantidade de `~`. Listas com vírgula (ex.: `PoeticFeatures`) continuam listas com vírgula.
- Entidades XML: `&amp;`, `&#xA;` (quebra de linha), `&quot;`. Mantenha as quebras de linha onde estão.

## FASE 2: pule estes trechos

`listar.py` marca com `[FASE2]` os trechos com variáveis de gramática inglesa (`=verb:...=`, `.T`, `.t`, `.a`, `.the`, `.Does`, `possessive`, `subjective`, `pluralize`, `things`...). O motor do jogo gera artigo e conjugação **em inglês** para elas, então traduzir agora dá frases quebradas. **Deixe-os com `▶`.** A sessão gerente cria a gramática PT-BR em C# e traduz esses depois.

Variáveis simples (`=name=`, `=commandKey:...=`, `=amount=`, `=year=`, `=sultan=`, `=spice...=`, `=X.name=`, `=X.refname=`) **não** são FASE2: traduza a frase em volta normalmente.

## Estilo

- **Português do Brasil**, culto, mas natural. "Você" para o jogador (o original usa "you").
- O jogo tem **voz literária**: arcaísmos, ficção científica estranha e mística, humor seco. Preserve o registro. Texto arcaico fica arcaico em português (ex.: os livros em pastiche de inglês médio podem usar um português de sabor quinhentista, à Camões/cancioneiro). Texto técnico fica técnico.
- **Nomes inventados ficam em inglês** (decisão do dono do projeto): snapjaw, Spindle, watervine, Six Day Stilt, glowpad, salthopper, True Kin, Barathrumites, Mechanimists, Putus Templar, Joppa, Qud... Na dúvida, veja o glossário.
  - Palavras comuns que fazem parte do nome de algo **são traduzidas**: "snapjaw scavenger" → "snapjaw catador", "bronze dagger" → "adaga de bronze", "Red Rock" → nome próprio de lugar, fica "Red Rock".
  - Concordância com nome inglês: trate pelo gênero do equivalente natural (o snapjaw, a watervine = "a vinha", o Spindle = "o fuso").
- **Nomes de exibição** (`DisplayName`) começam em minúscula, como no original (o jogo capitaliza quando precisa).
- Palavras de **regras** (AV, DV, MA, HP, nomes de atributos, nomes de habilidades e mutações) seguem **exatamente** o glossário, porque aparecem cruzadas em descrições de outros arquivos.
- **Pesquisa etimológica**: para palavras raras, arcaicas ou inventadas com raiz real (meyvn, parasang, imago, baetyl, arcology, unaccrete...), pesquise a origem antes de escolher (wiki do jogo, dicionários etimológicos como Etymonline, Houaiss/Priberam). Registre a escolha e a justificativa curta em `propostas/<sua-sessão>.md`:

  ```
  ## meyvn
  - Origem: iídiche "meyvn" (conhecedor), do hebraico "mevin" (que entende).
  - Proposta: manter "meyvn" (tratamento afetivo de Barathrum). Alternativa: "mestre".
  - Ocorrências: Strings.Conversations.p01.xml (Barathrum)
  ```

  Se um termo assim **ainda não** estiver no glossário, use sua proposta e siga em frente. A gerente unifica depois.

## Ao terminar seus arquivos

Rode `validar.py` nos seus arquivos, confirme `erros=0` e reporte: arquivos, % traduzido, quantos trechos FASE2 ficaram e os termos novos propostos.
