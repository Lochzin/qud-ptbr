// QudPTBR 0.3.4 - verbo com pessoa/número explícitos e fichas =spice.entity:...= em PT.
// API PRESUMIDA: XRL.World.Text.Delegates.SpiceContextDelegates.Entity(VariableContext, SpiceContext) (chamado por reflexão; devolve o texto em inglês da propriedade da entidade),
//   VariableContext.GetParameter/HasParameter/Value (StringBuilder), [VariablePostProcessor] como em GramaticaExtra.cs.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using XRL.World.Text.Attributes;
using XRL.World.Text.Delegates;

namespace QudPTBR
{
    // Conjuga um infinitivo PT em pessoa/número: "1s" eu, "1p" nós, "3s" ele/você, "3p" eles/vocês (presente do indicativo).
    internal static class Pessoa
    {
        static readonly Dictionary<string, string[]> Irreg = new Dictionary<string, string[]>
        {   // { 1s, 1p }
            { "ser", new[] { "sou", "somos" } }, { "estar", new[] { "estou", "estamos" } }, { "ter", new[] { "tenho", "temos" } },
            { "ir", new[] { "vou", "vamos" } }, { "ver", new[] { "vejo", "vemos" } }, { "vir", new[] { "venho", "vimos" } },
            { "dar", new[] { "dou", "damos" } }, { "haver", new[] { "hei", "havemos" } }, { "fazer", new[] { "faço", "fazemos" } },
            { "dizer", new[] { "digo", "dizemos" } }, { "pôr", new[] { "ponho", "pomos" } }, { "por", new[] { "ponho", "pomos" } },
            { "poder", new[] { "posso", "podemos" } }, { "saber", new[] { "sei", "sabemos" } }, { "querer", new[] { "quero", "queremos" } },
            { "ler", new[] { "leio", "lemos" } }, { "crer", new[] { "creio", "cremos" } }, { "rir", new[] { "rio", "rimos" } },
            { "sair", new[] { "saio", "saímos" } }, { "cair", new[] { "caio", "caímos" } }, { "trazer", new[] { "trago", "trazemos" } },
            { "caber", new[] { "caibo", "cabemos" } }, { "valer", new[] { "valho", "valemos" } }, { "ouvir", new[] { "ouço", "ouvimos" } },
            { "pedir", new[] { "peço", "pedimos" } }, { "medir", new[] { "meço", "medimos" } }, { "seguir", new[] { "sigo", "seguimos" } },
            { "dormir", new[] { "durmo", "dormimos" } }, { "vestir", new[] { "visto", "vestimos" } }, { "sentir", new[] { "sinto", "sentimos" } },
            { "ferir", new[] { "firo", "ferimos" } }, { "repetir", new[] { "repito", "repetimos" } }, { "fugir", new[] { "fujo", "fugimos" } },
            { "cobrir", new[] { "cubro", "cobrimos" } }, { "descobrir", new[] { "descubro", "descobrimos" } }, { "agredir", new[] { "agrido", "agredimos" } },
            { "preferir", new[] { "prefiro", "preferimos" } }, { "servir", new[] { "sirvo", "servimos" } }, { "mentir", new[] { "minto", "mentimos" } },
            { "construir", new[] { "construo", "construímos" } }, { "destruir", new[] { "destruo", "destruímos" } }, { "perder", new[] { "perco", "perdemos" } }
        };

        internal static string Conj(string frase, string pessoa)
        {
            if (string.IsNullOrEmpty(frase)) return frase;
            string f = frase.Trim();
            int sp = f.IndexOf(' ');
            string v = sp < 0 ? f : f.Substring(0, sp);
            string resto = sp < 0 ? "" : f.Substring(sp);
            return Um(v, pessoa) + resto;
        }

        static string Um(string v, string pessoa)
        {
            if (pessoa == "3s") return Conjugador.Conjugar(v, false);
            if (pessoa == "3p") return Conjugador.Conjugar(v, true);
            bool p1 = pessoa == "1p";
            if (!p1 && pessoa != "1s") return v;
            string l = v.ToLowerInvariant();
            string[] ir;
            if (Irreg.TryGetValue(l, out ir)) return p1 ? ir[1] : ir[0];
            // derivados de ter/vir/pôr/ver/fazer/dizer/trazer/ler
            string[] raizes = { "ter", "vir", "por", "ver", "fazer", "dizer", "trazer" };
            foreach (string r in raizes)
                if (l.Length > r.Length + 1 && l.EndsWith(r, StringComparison.Ordinal) && Irreg.TryGetValue(r, out ir))
                {
                    string pre = l.Substring(0, l.Length - r.Length);
                    if (r == "ter" || r == "vir") return pre + (p1 ? (r == "ter" ? "temos" : "vimos") : (r == "ter" ? "tenho" : "venho"));
                    return pre + ir[p1 ? 1 : 0];
                }
            if (!(l.EndsWith("ar") || l.EndsWith("er") || l.EndsWith("ir")) || l.Length < 4) return v;
            string rad = l.Substring(0, l.Length - 2);
            char tipo = l[l.Length - 2];
            if (p1) return rad + (tipo == 'a' ? "amos" : tipo == 'e' ? "emos" : "imos");
            if (l.EndsWith("ear")) return rad + "io";                       // passear -> passeio
            if (l.EndsWith("ger") || l.EndsWith("gir")) return rad.Substring(0, rad.Length - 1) + "jo"; // proteger -> protejo
            if (l.EndsWith("guir")) return rad.Substring(0, rad.Length - 1) + "o";                       // distinguir -> distingo
            if (l.EndsWith("cer") || l.EndsWith("cir")) return rad.Substring(0, rad.Length - 1) + "ço";  // conhecer -> conheço
            return rad + "o";
        }

        // =verb:descobrir:1p=  (parâmetros 1s 1p 3s 3p depois do verbo); devolve null se não houver
        internal static string DoContexto(VariableContext c, string verbo)
        {
            string[] ps = { "1s", "1p", "3s", "3p" };
            foreach (string p in ps) if (c.HasParameter(p)) return Conj(verbo, p);
            return null;
        }
    }

    [HasVariableReplacer(Lang = "pt-BR", Override = true)]
    public static class GramaticaSpice
    {
        // |v1s |v1p |v3s |v3p: conjuga a 1ª palavra (infinitivo) do valor sorteado. Ex.: =spice:commonPhrases.love.!random|v3s=  ("prezar" -> "preza")
        static void Pos(VariableContext Context, string pessoa)
        {
            try
            {
                string s = Context.Value.ToString();
                if (string.IsNullOrWhiteSpace(s)) return;
                string novo = Pessoa.Conj(s, pessoa);
                Context.Value.Length = 0;
                Context.Value.Append(novo);
            }
            catch (Exception) { }
        }
        [VariablePostProcessor("v1s")] public static void V1s(VariableContext Context) { Pos(Context, "1s"); }
        [VariablePostProcessor("v1p")] public static void V1p(VariableContext Context) { Pos(Context, "1p"); }
        [VariablePostProcessor("v3s")] public static void V3s(VariableContext Context) { Pos(Context, "3s"); }
        [VariablePostProcessor("v3p")] public static void V3p(VariableContext Context) { Pos(Context, "3p"); }

        // =spice.entity:subjectPronoun= etc.: pega o resultado do jogo (inglês) e converte os pronomes
        static MethodInfo _orig;
        [VariableReplacer("entity")]
        public static string Entity(VariableContext Context, SpiceContext Spice)
        {
            string r = "";
            try
            {
                if (_orig == null)
                    _orig = typeof(SpiceContextDelegates).GetMethod("Entity", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static, null,
                        new Type[] { typeof(VariableContext), typeof(SpiceContext) }, null);
                if (_orig != null) r = (string)_orig.Invoke(null, new object[] { Context, Spice });
                string prop = Context.GetParameter(0, "");
                return Pronome(prop, r);
            }
            catch (Exception) { return r ?? ""; }
        }

        internal static string Pronome(string prop, string r)
        {
            if (string.IsNullOrEmpty(r) || string.IsNullOrEmpty(prop)) return r;
            string p = prop.ToLowerInvariant();
            if (p.IndexOf("pronoun", StringComparison.Ordinal) < 0) return r;
            string w = r.Trim().ToLowerInvariant();
            if (p.StartsWith("subject", StringComparison.Ordinal))
            {
                switch (w) { case "he": return "ele"; case "she": return "ela"; case "they": return "eles"; case "it": return "ele"; }
            }
            else if (p.StartsWith("object", StringComparison.Ordinal))
            {
                switch (w) { case "him": return "ele"; case "her": return "ela"; case "them": return "eles"; case "it": return "ele"; }
            }
            else if (p.StartsWith("possessive", StringComparison.Ordinal))
            {
                switch (w) { case "his": return "dele"; case "her": case "hers": return "dela"; case "their": case "theirs": return "deles"; case "its": return "dele"; }
            }
            else if (p.StartsWith("reflexive", StringComparison.Ordinal))
            {
                switch (w) { case "himself": return "ele mesmo"; case "herself": return "ela mesma"; case "themselves": return "eles mesmos"; case "itself": return "ele mesmo"; }
            }
            return r;
        }
    }
}
