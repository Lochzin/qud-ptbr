// API presumida (compilou no lote 1): GameObject.IsPlural/HasProperName/Count/DisplayName*/ShortDisplayName*, The.Player.
// QudPTBR Lote 1: sobrescreve the.name / The.name / a.name / A.name e cria contrações (de/em/a/por + artigo).
// Só ativo com idioma pt-BR. Qualquer exceção cai num fallback seguro (nome sem artigo), nunca vazio.
using System;
using XRL;
using XRL.World;
using XRL.World.Text.Attributes;
using XRL.World.Text.Delegates;

namespace QudPTBR
{
    [HasVariableReplacer(Lang = "pt-BR", Override = true)]
    public static class GramaticaNomes
    {
        // =obj.the.name=  ->  "a espada longa" / "Mehmet" / "você"
        [VariableReplacer("the.name", Capitalization = true)]
        public static string TheName(VariableContext Context, GameObject Object) { return Cap.Do(Context, TheName_Raw(Context, Object)); }
        static string TheName_Raw(VariableContext Context, GameObject Object)
        {
            return Montar(Context, Object, false, null);
        }

        // =obj.a.name=  ->  "uma espada longa"
        [VariableReplacer("a.name", Capitalization = true)]
        public static string AName(VariableContext Context, GameObject Object) { return Cap.Do(Context, AName_Raw(Context, Object)); }
        static string AName_Raw(VariableContext Context, GameObject Object)
        {
            return Montar(Context, Object, true, null);
        }

        // Contrações: =obj.de.the.name= "da espada", =obj.em.the.name= "na espada",
        // =obj.a.the.name= "à espada", =obj.por.the.name= "pela espada"
        [VariableReplacer("de.the.name", Capitalization = true)]
        public static string DeTheName(VariableContext Context, GameObject Object) { return Cap.Do(Context, DeTheName_Raw(Context, Object)); }
        static string DeTheName_Raw(VariableContext Context, GameObject Object) { return Montar(Context, Object, false, "de"); }

        [VariableReplacer("em.the.name", Capitalization = true)]
        public static string EmTheName(VariableContext Context, GameObject Object) { return Cap.Do(Context, EmTheName_Raw(Context, Object)); }
        static string EmTheName_Raw(VariableContext Context, GameObject Object) { return Montar(Context, Object, false, "em"); }

        [VariableReplacer("a.the.name", Capitalization = true)]
        public static string ATheName(VariableContext Context, GameObject Object) { return Cap.Do(Context, ATheName_Raw(Context, Object)); }
        static string ATheName_Raw(VariableContext Context, GameObject Object) { return Montar(Context, Object, false, "a"); }

        [VariableReplacer("por.the.name", Capitalization = true)]
        public static string PorTheName(VariableContext Context, GameObject Object) { return Cap.Do(Context, PorTheName_Raw(Context, Object)); }
        static string PorTheName_Raw(VariableContext Context, GameObject Object) { return Montar(Context, Object, false, "por"); }

        // ---------------------------------------------------------------
        internal static string Montar(VariableContext Context, GameObject Object, bool indef, string prep)
        {
            string nome = "";
            try
            {
                if (Object == null) return "";
                nome = NomeExibicao(Context, Object);
                if (Object == The.Player)
                {
                    // jogador: "você" (sem artigo); preposição + você: "de você", "em você", "a você", "por você"
                    return prep == null ? "você" : prep + " você";
                }
                if (Object.HasProperName || string.IsNullOrEmpty(nome))
                    return prep == null ? nome : prep + " " + nome;

                bool plural = Object.IsPlural;
                // pilha ("3 espadas"): o próprio nome já traz o número; sem artigo
                if (Object.Count > 1 && !plural)
                    return prep == null ? nome : prep + " " + nome;

                bool fem = Gramatica.Feminino(Gramatica.NomeLimpo(Object));
                string art = Gramatica.Artigo(fem, plural, indef);
                if (prep != null) art = Contrair(prep, art);
                return art + " " + nome;
            }
            catch (Exception)
            {
                return string.IsNullOrEmpty(nome) ? "" : nome;
            }
        }

        internal static string NomeExibicao(VariableContext Context, GameObject Object)
        {
            bool longo = Context != null && Context.HasParameter("long");
            bool unico = Context != null && Context.HasParameter("single");
            if (longo) return unico ? Object.DisplayNameSingle : Object.DisplayName;
            return unico ? Object.ShortDisplayNameSingle : Object.ShortDisplayName;
        }

        // de+o=do, em+o=no, a+o=ao, por+o=pelo (e femininos/plurais); art = o/a/os/as/um/uma/uns/umas
        internal static string Contrair(string prep, string art)
        {
            switch (prep)
            {
                case "de":
                    switch (art) { case "o": return "do"; case "a": return "da"; case "os": return "dos"; case "as": return "das";
                        case "um": return "dum"; case "uma": return "duma"; case "uns": return "duns"; case "umas": return "dumas"; }
                    break;
                case "em":
                    switch (art) { case "o": return "no"; case "a": return "na"; case "os": return "nos"; case "as": return "nas";
                        case "um": return "num"; case "uma": return "numa"; case "uns": return "nuns"; case "umas": return "numas"; }
                    break;
                case "a":
                    switch (art) { case "o": return "ao"; case "a": return "à"; case "os": return "aos"; case "as": return "às"; }
                    break;
                case "por":
                    switch (art) { case "o": return "pelo"; case "a": return "pela"; case "os": return "pelos"; case "as": return "pelas"; }
                    break;
            }
            return prep + " " + art;
        }
    }
}
