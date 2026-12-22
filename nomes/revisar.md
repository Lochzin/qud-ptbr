# Revisão manual dos nomes criativos

Estado em 2026-12-19 (0.3.1b): todas as pendências de `aplicar_nomes.py` foram resolvidas à mão (piloto, lote 2 e lote 3).

Fica de propósito em inglês:
- `Creatures.p04.xml` `staticFaction2 Value="Goatfolk,hate,..."`: "Goatfolk" é a chave da facção (não é texto de exibição).

Rodar de novo depois que novos trechos forem traduzidos (trechos com ▶ ainda não foram tocados):

    python -I -X utf8 ferramentas/aplicar_nomes.py --tabela piloto.tsv lote2.tsv lote3-glossario.tsv --revisar revisar-novas.md

Lembrete: `Name` / `ID` / `Context` / `Command` só entram quando o original tem ▶ (texto a traduzir, como Name em Worlds/Quests/Naming).
