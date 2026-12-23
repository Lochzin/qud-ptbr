# Pronomes em PT — viabilidade (0.3.11a)

## Como o motor funciona (IL)
- `PronounSet.Get(string nome)`: se a chave existe em `PronounSets`, usa; senão, se o nome contém `/`, `ConstructFromName` monta o conjunto **a partir do próprio nome** (campos separados por `/`: sujeito/objeto/adj.poss./poss.subst./reflexivo/pessoa/jovem/tratamento/filho/irmão/pai; prefixos `plural`, `pseudo-plural`, `nonperson`). Com 2–3 campos ("she/her", "xe/xem/xyr") os demais são derivados (em inglês: "-self", "hers"…). O nome é a chave **e** o texto exibido.
- Gêneros (`Genders.xml`, já em PT na 0.3.x) alimentam `=subject.subjective=`, `their`, `pronouns.possessive` etc. — já saem "ele/dele/ela/dela" via `GramaticaPronomes`.
- `@their@`/`@they@`/`@them@` (VillageActivity) são `string.Replace` em `Village.BuildZone` com o provider da criatura: sai "dele/ela" pelo mesmo Genders.xml. Basta o texto PT conter `@their@` ("…com os chifres @their@").

## Feito
- `PosPronomes.cs`: Prefix em `PronounSet.Get(string)`; em pt/pt-BR-cmp reescreve nomes ingleses conhecidos (she/her, he/him/his…, they, it, xe/qe/ze/sie/ey/e/ve/per/fae + variações longas) para a especificação PT completa de 11 campos (ela/ela/dela/dela/ela mesma/mulher/menina/amiga/filha/irmã/mãe; masculino; elu; eles/elas plural). Termos explícitos conhecidos (god→deus, lord→senhor, Son→filho…) são trocados. Chaves do motor (`player`, `plural/player`) e nomes não reconhecidos não são tocados — o dicionário do motor continua íntegro.

## Os 5 pendentes (trabalho/, não editei)
- p04 linhas 9/264 (`▶she/her`), 180 (`▶He/Him/His/…`): **não precisam de tradução**; são chaves. Remova o `▶` (mantendo o valor inglês); o patch converte para PT na exibição/uso.
- p02 linha 30 (`@their@`): traduzível sem C# novo: `VillageActivity="empurrando coisas com os chifres @their@"` (engine substitui por "dele/dela/deles").
- p03 linha 884: `=pronouns.possessive=` já sai PT ("dele/dela"); o que falta é gramática de `=body.features=`, `=catalyst=`, `=atzmus.creature.an=`, `=hamsa.an=`, `=armament.skill.snippet=` (fragmentos gerados, artigo/gênero em inglês) — impossível sem traduzir os dados que os geram.

## Impossível/limite
- Concordância de adjetivos/particípios com o gênero do referente em texto gerado (ex.: "ele mesmo/ela mesma" já cobre; "cansado/cansada" não): o texto fixo do XML não conhece o gênero.
- Neutro "elu" é convenção; ajustável em `Genders.xml`/`PronomesPt`.
