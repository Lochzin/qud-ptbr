# Pendentes bloqueados (qud-strings-a): todos liberados e traduzidos na 0.3.8b

Fora do escopo desta limpeza e ainda com `▶`: Creatures.p02 (1), p03 (1), p04 (3).

Mantidos iguais de propósito (sem `▶`): ver `trabalho/_iguais-ok-xml.txt`.

## qud-itens (limpeza final) — restaurado por qud-strings-a

| Arquivo | Linha | Texto | Causa |
|---|---|---|---|
| Creatures.p02.xml | 30 | `VillageActivity="▶ramming things with @their@ horns"` | contém `@their@` (pronome inglês do motor); precisa de API de pronomes. |
| Creatures.p03.xml | 884 | `Description Short` do Chiliad... "Magnetized clay is knit together..." | variáveis geradas (`=body.features=`, `=catalyst=`, `=atzmus.creature.an=`, `=hamsa.an=`, `=armament.skill.snippet=`, `=pronouns.possessive=`) produzem texto sem gramática PT. |
| Creatures.p04.xml | 9, 264 | `PronounSet "▶she/her"` | conjunto de pronomes lido pelo motor; precisa da API de PronounSet. |
| Creatures.p04.xml | 180 | `PronounSet "▶He/Him/His/His/Himself/god/godling/lord/Son/Brother/Father"` | idem; inclui substantivos de tratamento. |
