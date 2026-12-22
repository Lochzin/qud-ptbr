// API PRESUMIDA (não documentada no XML; compilou no lote 2): GameObject.GetGender(true) -> IPronounProvider, GetApparentSpecies(), IsPlural, HasProperName, Count, The.Player.
// QudPTBR Lote 2: verb / Does / possessive / pluralize / things, termos de tratamento (personTerm...) e apparentSpecies.
// Só ativo em pt-BR. Tudo com try/catch: em dúvida devolve o texto do parâmetro, nunca vazio.
using System;
using System.Collections.Generic;
using XRL;
using XRL.World;
using XRL.World.Text.Attributes;
using XRL.World.Text.Delegates;

namespace QudPTBR
{
    [HasVariableReplacer(Lang = "pt-BR", Override = true)]
    public static class GramaticaVerbos
    {
        // =obj.verb:acertar=  -> "acerta" (singular, inclui você) / "acertam" (plural)
        [VariableReplacer("verb")]
        public static string Verb(VariableContext Context, GameObject Object)
        {
            string v = "";
            try
            {
                v = Context.GetParameter(0, "");
                if (string.IsNullOrEmpty(v)) return "";
                return Conjugador.Conjugar(v, Object != null && Object.IsPlural);
            }
            catch (Exception) { return v ?? ""; }
        }


        // ---- verb SEM sujeito explícito: =verb:andar=  (sujeito implícito = Context.Target / Context.Pronouns)
        [VariableReplacer("verb")]
        public static string VerbBare(VariableContext Context)
        {
            string v = "";
            try
            {
                v = Context.GetParameter(0, "");
                if (string.IsNullOrEmpty(v)) return "";
                // VariableContext NÃO expõe o alvo (só Value, Parameters, Type, Default, Capitalize, Flags, State, Invocation):
                // sujeito implícito indisponível -> 3ª pessoa do singular.
                string pe = Pessoa.DoContexto(Context, v);   // =verb:descobrir:1p= (1s 1p 3s 3p)
                if (pe != null) return pe;
                bool pl = false;
                return Conjugador.Conjugar(v, pl);
            }
            catch (Exception) { return v ?? ""; }
        }

        [VariableReplacer("verb")]
        public static string VerbNoun(VariableContext Context, XRL.World.Text.GenderedNoun Noun)
        {
            return VerbBare(Context);
        }

        // =obj.Does:acertar=  -> "O guarda acerta" ; :adverb:rapidamente => "O guarda acerta rapidamente"
        [VariableReplacer("does", Capitalization = true)]
        public static string Does(VariableContext Context, GameObject Object) { return Cap.Do(Context, Does_Raw(Context, Object)); }
        static string Does_Raw(VariableContext Context, GameObject Object)
        {
            string v = "";
            try
            {
                v = Context.GetParameter(0, "");
                string nome = GramaticaNomes.Montar(Context, Object, false, null);
                if (string.IsNullOrEmpty(v)) return nome;
                string adv = "";
                int i = Context.FindParameter("adverb");
                if (i >= 0) adv = Context.GetParameter(i + 1, "");
                string r = nome + " " + Conjugador.Conjugar(v, Object != null && Object.IsPlural);
                if (!string.IsNullOrEmpty(adv)) r += " " + adv;
                return r;
            }
            catch (Exception) { return v ?? ""; }
        }

        // ---- possessivo de GameObject: jogador -> seu/sua/seus/suas (params f, p); outros -> dele/dela/deles/delas
        [VariableReplacer("possessive", Capitalization = true)]
        public static string Possessive(VariableContext Context, GameObject Object) { return Cap.Do(Context, Possessive_Raw(Context, Object)); }
        static string Possessive_Raw(VariableContext Context, GameObject Object) { return Poss(Context, Object); }

        [VariableReplacer("possessiveAfter", Capitalization = true)]
        public static string PossessiveAfter(VariableContext Context, GameObject Object) { return Cap.Do(Context, PossessiveAfter_Raw(Context, Object)); }
        static string PossessiveAfter_Raw(VariableContext Context, GameObject Object) { return Poss(Context, Object); }

        static string Poss(VariableContext Context, GameObject Object)
        {
            try
            {
                bool f = Context.HasParameter("f"), p = Context.HasParameter("p");
                if (Object == The.Player)
                    return (f ? "sua" : "seu") + (p ? "s" : "");
                char g = Genero.De(Object);
                string b = g == 'F' ? "dela" : "dele";
                if (g == 'P') b = Genero.PluralFem(Object) ? "delas" : "deles";
                return b;
            }
            catch (Exception) { return "seu"; }
        }

        // ---- números: =n.pluralize:item= / =n.pluralize:item:itens= / =n.things:item= (n item(ns))
        [VariableReplacer("pluralize")]
        public static string PluralizeInt(VariableContext Context, int Number) { return Plur(Context, Number); }

        [VariableReplacer("pluralize")]
        public static string PluralizeLong(VariableContext Context, long Number) { return Plur(Context, Number); }

        static string Plur(VariableContext Context, long n)
        {
            string a = "";
            try
            {
                a = Context.GetParameter(0, "");
                string b = Context.GetParameter(1, null);
                if (n == 1) return a;
                return b ?? Gramatica.Plural(a);
            }
            catch (Exception) { return a ?? ""; }
        }

        [VariableReplacer("things")]
        public static string ThingsInt(VariableContext Context, int Number) { return Number + " " + Plur(Context, Number); }

        [VariableReplacer("things")]
        public static string ThingsLong(VariableContext Context, long Number) { return Number + " " + Plur(Context, Number); }

        // ---- termos de tratamento (dependem do gênero do referido)
        [VariableReplacer("personTerm", Capitalization = true)]
        public static string PersonTerm(VariableContext Context, GameObject Object) { return Cap.Do(Context, PersonTerm_Raw(Context, Object)); }
        static string PersonTerm_Raw(VariableContext Context, GameObject Object) { return Termo(Object, "mulher", "homem", "pessoa", "mulheres", "homens", "pessoas"); }

        [VariableReplacer("immaturePersonTerm", Capitalization = true)]
        public static string ImmaturePersonTerm(VariableContext Context, GameObject Object) { return Cap.Do(Context, ImmaturePersonTerm_Raw(Context, Object)); }
        static string ImmaturePersonTerm_Raw(VariableContext Context, GameObject Object) { return Termo(Object, "menina", "menino", "criança", "meninas", "meninos", "crianças"); }

        [VariableReplacer("formalAddressTerm", Capitalization = true)]
        public static string FormalAddressTerm(VariableContext Context, GameObject Object) { return Cap.Do(Context, FormalAddressTerm_Raw(Context, Object)); }
        static string FormalAddressTerm_Raw(VariableContext Context, GameObject Object) { return Termo(Object, "amiga", "amigo", "amigo", "amigas", "amigos", "amigos"); }

        [VariableReplacer("offspringTerm", Capitalization = true)]
        public static string OffspringTerm(VariableContext Context, GameObject Object) { return Cap.Do(Context, OffspringTerm_Raw(Context, Object)); }
        static string OffspringTerm_Raw(VariableContext Context, GameObject Object) { return Termo(Object, "filha", "filho", "filhote", "filhas", "filhos", "filhotes"); }

        [VariableReplacer("siblingTerm", Capitalization = true)]
        public static string SiblingTerm(VariableContext Context, GameObject Object) { return Cap.Do(Context, SiblingTerm_Raw(Context, Object)); }
        static string SiblingTerm_Raw(VariableContext Context, GameObject Object) { return Termo(Object, "irmã", "irmão", "irmão", "irmãs", "irmãos", "irmãos"); }

        [VariableReplacer("parentTerm", Capitalization = true)]
        public static string ParentTerm(VariableContext Context, GameObject Object) { return Cap.Do(Context, ParentTerm_Raw(Context, Object)); }
        static string ParentTerm_Raw(VariableContext Context, GameObject Object) { return Termo(Object, "mãe", "pai", "genitor", "mães", "pais", "genitores"); }

        static string Termo(GameObject o, string f, string m, string n, string fp, string mp, string np)
        {
            try
            {
                char g = Genero.De(o);
                bool pl = o != null && o.IsPlural;
                if (g == 'F') return pl ? fp : f;
                if (g == 'M') return pl ? mp : m;
                if (g == 'P') return Genero.PluralFem(o) ? fp : mp;
                return pl ? np : n;
            }
            catch (Exception) { return n; }
        }

        // ---- espécie aparente: traduz o valor do jogo; desconhecido passa como veio
        static readonly Dictionary<string, string> Especies = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "human", "humano" }, { "mutated human", "humano mutante" }, { "mutant", "mutante" },
            { "true kin", "puro-sangue" }, { "esper", "esper" }, { "chimera", "quimera" }, { "cyborg", "ciborgue" },
            { "robot", "robô" }, { "dromad", "dromad" }, { "snapjaw", "snapjaw" }, { "girsh", "girsh" },
            { "witchwood", "bruxalenho" }, { "hindren", "hindren" }, { "goatfolk", "goatfolk" }
        };

        [VariableReplacer("apparentSpecies", Capitalization = true)]
        public static string ApparentSpecies(VariableContext Context, GameObject Object) { return Cap.Do(Context, ApparentSpecies_Raw(Context, Object)); }
        static string ApparentSpecies_Raw(VariableContext Context, GameObject Object)
        {
            string s = "";
            try
            {
                s = Object.GetApparentSpecies();
                string t;
                if (s != null && Especies.TryGetValue(s.Trim(), out t)) return t;
                return s ?? "";
            }
            catch (Exception) { return s ?? ""; }
        }
    }

    internal static class Genero
    {
        // M / F / N (neutro) / P (plural). Usa o provedor de pronomes do jogo (independe do idioma).
        internal static char De(GameObject o)
        {
            if (o == null) return 'N';
            IPronounProvider p = null;
            try { p = o.GetGender(true); } catch (Exception) { }
            if (p == null) return 'N';
            string s = (p.Subjective ?? "").ToLowerInvariant();
            if (p.Plural) return 'P';
            if (s == "she" || s == "ela") return 'F';
            if (s == "he" || s == "ele") return 'M';
            return 'N';
        }

        internal static bool PluralFem(GameObject o) { return false; }
    }

    internal static class Conjugador
    {
        static readonly Dictionary<string, string[]> Irreg = new Dictionary<string, string[]>
        {
            { "ser", new[] { "é", "são" } }, { "estar", new[] { "está", "estão" } }, { "ter", new[] { "tem", "têm" } },
            { "vir", new[] { "vem", "vêm" } }, { "ir", new[] { "vai", "vão" } }, { "ver", new[] { "vê", "veem" } },
            { "ler", new[] { "lê", "leem" } }, { "dar", new[] { "dá", "dão" } }, { "haver", new[] { "há", "hão" } },
            { "fazer", new[] { "faz", "fazem" } }, { "dizer", new[] { "diz", "dizem" } }, { "pôr", new[] { "põe", "põem" } },
            { "por", new[] { "põe", "põem" } }, { "crer", new[] { "crê", "creem" } }, { "poder", new[] { "pode", "podem" } },
            { "querer", new[] { "quer", "querem" } }, { "saber", new[] { "sabe", "sabem" } }, { "rir", new[] { "ri", "riem" } },
            { "sair", new[] { "sai", "saem" } }, { "cair", new[] { "cai", "caem" } }, { "trazer", new[] { "traz", "trazem" } },
            { "caber", new[] { "cabe", "cabem" } }, { "valer", new[] { "vale", "valem" } }, { "ouvir", new[] { "ouve", "ouvem" } },
            { "pedir", new[] { "pede", "pedem" } }, { "medir", new[] { "mede", "medem" } }, { "seguir", new[] { "segue", "seguem" } },
            { "dormir", new[] { "dorme", "dormem" } }, { "vestir", new[] { "veste", "vestem" } }, { "sentir", new[] { "sente", "sentem" } },
            { "ferir", new[] { "fere", "ferem" } }, { "repetir", new[] { "repete", "repetem" } }, { "fugir", new[] { "foge", "fogem" } },
            { "subir", new[] { "sobe", "sobem" } }, { "cobrir", new[] { "cobre", "cobrem" } }, { "partir", new[] { "parte", "partem" } },
            { "agredir", new[] { "agride", "agridem" } }, { "ir-se", new[] { "vai-se", "vão-se" } }
        };

        // Converte um infinitivo PT para 3ª pessoa (singular/plural) do presente. Não-infinitivo passa sem mudança.
        internal static string Conjugar(string frase, bool plural)
        {
            string f = frase.Trim();
            int sp = f.IndexOf(' ');
            string v = sp < 0 ? f : f.Substring(0, sp);
            string resto = sp < 0 ? "" : f.Substring(sp);
            string pt;
            if (EnVerbos.Mapa.TryGetValue(v.ToLowerInvariant(), out pt)) v = pt; // verbo inglês do código do jogo -> infinitivo PT (0.3.8f)
            string r = Um(v, plural);
            return r + resto;
        }

        static string Um(string v, bool pl)
        {
            string l = v.ToLowerInvariant();
            string[] ir;
            if (Irreg.TryGetValue(l, out ir)) return pl ? ir[1] : ir[0];
            // derivados: conter/obter/manter/reter/deter/abster/suster; convir/intervir/provir; prever/rever; compor/dispor/expor/impor/propor/repor/supor/opor
            if (l.EndsWith("ter") && l.Length > 4) return pl ? l.Substring(0, l.Length - 3) + "têm" : l.Substring(0, l.Length - 3) + "tém";
            if (l.EndsWith("vir") && l.Length > 4) return pl ? l.Substring(0, l.Length - 3) + "vêm" : l.Substring(0, l.Length - 3) + "vém";
            if (l.EndsWith("ver") && l.Length > 4 && (l.EndsWith("prever") || l.EndsWith("rever"))) return pl ? l.Substring(0, l.Length - 1) + "em" : l.Substring(0, l.Length - 1) + "ê";
            if (l.EndsWith("por") && l.Length > 4) return pl ? l.Substring(0, l.Length - 3) + "põem" : l.Substring(0, l.Length - 3) + "põe";
            if (l.EndsWith("ear")) return l.Substring(0, l.Length - 3) + (pl ? "eiam" : "eia");
            if (l.EndsWith("odiar") || l.EndsWith("mediar") || l.EndsWith("ansiar") || l.EndsWith("remediar") || l.EndsWith("incendiar") || l.EndsWith("intermediar"))
                return l.Substring(0, l.Length - 4) + (pl ? "eiam" : "eia");
            if (l.EndsWith("ar")) return l.Substring(0, l.Length - 2) + (pl ? "am" : "a");
            if (l.EndsWith("er") || l.EndsWith("ir")) return l.Substring(0, l.Length - 2) + (pl ? "em" : "e");
            return v; // não parece infinitivo: devolve como veio
        }
    }
}
