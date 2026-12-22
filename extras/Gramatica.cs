// API presumida: GameObject.HasProperName/IsPlural/BaseDisplayName (compilou).
// QudPTBR: gramática PT-BR (protótipo mínimo, Etapa 1).
// Define replacers NOVOS (não sobrescreve nada do jogo): =ptTest=, =obj.ptDef=, =obj.ptIndef=, =palavra.ptPlural=
// Só carregam com o idioma pt-BR ativo e com "Allow scripting mods" ligado.
using System;
using System.Text;
using System.Text.RegularExpressions;
using XRL.World;
using XRL.World.Text.Attributes;
using XRL.World.Text.Delegates;

namespace QudPTBR
{
    internal static class Cap
    {
        // Capitaliza a 1ª letra (ignorando {{shader| e &x) quando a variante maiúscula foi usada (Context.Capitalize).
        internal static string Do(VariableContext c, string s)
        {
            try
            {
                if (c == null || !c.Capitalize || string.IsNullOrEmpty(s)) return s;
                int i = 0;
                while (i < s.Length)
                {
                    if (s[i] == '{' && i + 1 < s.Length && s[i + 1] == '{') { int p = s.IndexOf('|', i); if (p < 0) break; i = p + 1; }
                    else if ((s[i] == '&' || s[i] == '^') && i + 1 < s.Length) i += 2;
                    else break;
                }
                if (i >= s.Length) return s;
                return s.Substring(0, i) + char.ToUpperInvariant(s[i]) + s.Substring(i + 1);
            }
            catch (System.Exception) { return s; }
        }
    }

    [HasVariableReplacer(Lang = "pt-BR")]
    public static class Gramatica
    {
        // ---- teste de vida: =ptTest= -> "PTBR-OK"
        [VariableReplacer("ptTest")]
        public static string PtTest(VariableContext Context)
        {
            return "PTBR-OK";
        }

        // ---- artigo definido concordando com o objeto: o / a / os / as ("" se nome próprio)
        [VariableReplacer("ptDef", Capitalization = true)]
        public static string PtDef(VariableContext Context, GameObject Object) { return Cap.Do(Context, PtDef_Raw(Context, Object)); }
        static string PtDef_Raw(VariableContext Context, GameObject Object)
        {
            if (Object == null) return "o";
            if (Object.HasProperName) return "";
            return Artigo(Feminino(NomeLimpo(Object)), Object.IsPlural, false);
        }

        // ---- artigo indefinido: um / uma / uns / umas
        [VariableReplacer("ptIndef", Capitalization = true)]
        public static string PtIndef(VariableContext Context, GameObject Object) { return Cap.Do(Context, PtIndef_Raw(Context, Object)); }
        static string PtIndef_Raw(VariableContext Context, GameObject Object)
        {
            if (Object == null) return "um";
            if (Object.HasProperName) return "";
            return Artigo(Feminino(NomeLimpo(Object)), Object.IsPlural, true);
        }

        // ---- plural de uma palavra em PT: =palavra.ptPlural=  (ex.: dram.ptPlural nao se aplica; use texto "espada")
        [VariableReplacer("ptPlural")]
        public static string PtPlural(VariableContext Context, string Palavra)
        {
            return Plural(Palavra);
        }

        // ================= auxiliares =================
        internal static string Artigo(bool fem, bool plural, bool indef)
        {
            if (indef) return plural ? (fem ? "umas" : "uns") : (fem ? "uma" : "um");
            return plural ? (fem ? "as" : "os") : (fem ? "a" : "o");
        }

        static readonly Regex CodigosCor = new Regex(@"\{\{[^|{}]*\||\}\}|&[A-Za-z]|\^[A-Za-z]");

        // Texto sem códigos de cor, minúsculo, sem artigo inicial (para strings soltas).
        internal static string Limpa(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            string n = CodigosCor.Replace(s, "").Trim().ToLowerInvariant();
            n = Regex.Replace(n, @"^(o|a|os|as|um|uma|uns|umas)\s+", "");
            return n;
        }

        // Nome sem códigos de cor, sem número de pilha e sem artigo inicial.
        internal static string NomeLimpo(GameObject Object)
        {
            string n = Object.BaseDisplayName ?? "";
            n = CodigosCor.Replace(n, "").Trim().ToLowerInvariant();
            n = Regex.Replace(n, @"^[\d\s]+", "");
            n = Regex.Replace(n, @"^(o|a|os|as|um|uma|uns|umas)\s+", "");
            return n;
        }

        static readonly string[] ExcecoesFem = {
            "mão", "foto", "moto", "tribo", "libido", "dinamo", "rádio", "pele", "noite", "ponte", "fonte",
            "chave", "carne", "gente", "mente", "serpente", "lente", "torre", "flor", "cor", "luz", "cruz",
            "voz", "paz", "raiz", "nuvem", "origem", "vertigem", "fuligem", "ordem", "espécie", "série", "tarde",
            "árvore", "neve", "ave", "lâmina", "lança", "tenaz", "foz", "cidade", "armadura", "arma", "bomba"
        };
        static readonly string[] ExcecoesMasc = {
            "dia", "mapa", "problema", "planeta", "clima", "sistema", "tema", "cometa", "poema", "programa",
            "diagrama", "idioma", "drama", "enigma", "lema", "trauma", "fantasma", "monstro", "dínamo", "guarda",
            "cinturão", "grama", "estigma", "pijama", "telefonema", "sofá", "café", "anel", "papel", "couro"
        };

        // Heurística: palavra núcleo = primeira palavra do nome PT (substantivo vem antes dos adjetivos).
        internal static bool Feminino(string nome)
        {
            if (string.IsNullOrEmpty(nome)) return false;
            string w = nome.Split(' ')[0];
            if (Array.IndexOf(ExcecoesFem, w) >= 0) return true;
            if (Array.IndexOf(ExcecoesMasc, w) >= 0) return false;
            string[] sufixos = { "ção", "ções", "são", "sões", "gem", "gens", "dade", "dades", "ez", "ice", "tude", "ude", "ie", "ses" };
            foreach (string s in sufixos) if (w.EndsWith(s, StringComparison.Ordinal)) return true;
            if (w.EndsWith("as", StringComparison.Ordinal)) return true;
            if (w.EndsWith("a", StringComparison.Ordinal) || w.EndsWith("ã", StringComparison.Ordinal)) return true;
            return false;
        }

        static readonly string[] PluralIrregular = { "mão:mãos", "irmão:irmãos", "cidadão:cidadãos", "cristão:cristãos", "pão:pães", "cão:cães", "alemão:alemães", "capitão:capitães", "mal:males", "cônsul:cônsules" };

        internal static string Plural(string w)
        {
            if (string.IsNullOrEmpty(w)) return w;
            string l = w.ToLowerInvariant();
            foreach (string par in PluralIrregular)
            {
                string[] p = par.Split(':');
                if (l == p[0]) return p[1];
            }
            if (l.EndsWith("ão", StringComparison.Ordinal)) return w.Substring(0, w.Length - 2) + "ões";
            if (l.EndsWith("m", StringComparison.Ordinal)) return w.Substring(0, w.Length - 1) + "ns";
            if (l.EndsWith("il", StringComparison.Ordinal)) return w.Substring(0, w.Length - 2) + "is";
            if (l.EndsWith("ol", StringComparison.Ordinal)) return w.Substring(0, w.Length - 2) + "óis";
            if (l.EndsWith("ul", StringComparison.Ordinal)) return w.Substring(0, w.Length - 2) + "uis";
            if (l.EndsWith("al", StringComparison.Ordinal)) return w.Substring(0, w.Length - 2) + "ais";
            if (l.EndsWith("el", StringComparison.Ordinal)) return w.Substring(0, w.Length - 2) + "éis";
            if (l.EndsWith("r", StringComparison.Ordinal) || l.EndsWith("z", StringComparison.Ordinal)) return w + "es";
            if (l.EndsWith("s", StringComparison.Ordinal)) return w; // paroxítona (lápis, pires); oxítonas ficam p/ dicionário
            return w + "s";
        }
    }
}
