// API PRESUMIDA: só reaproveita Genero/Gramatica/GramaticaVerbos/GramaticaNomes (compilaram) e GameObject.IsPlural/Count, The.Player. Nenhum membro novo de VariableContext.
// QudPTBR Lote 3: pronomes, "é/são", it.does, .t/.T, ifPlural, isplural. Só pt-BR; try/catch em tudo.
using System;
using XRL;
using XRL.World;
using XRL.World.Text.Attributes;
using XRL.World.Text.Delegates;

namespace QudPTBR
{
    [HasVariableReplacer(Lang = "pt-BR", Override = true)]
    public static class GramaticaPronomes
    {
        // ele / ela / eles / elas / você
        internal static string Pron(GameObject o)
        {
            if (o == null) return "ele";
            if (o == The.Player) return "você";
            char g = Genero.De(o);
            bool fem = g == 'F';
            if (g == 'N') { try { fem = Gramatica.Feminino(Gramatica.NomeLimpo(o)); } catch (Exception) { fem = false; } }
            if (o.IsPlural || g == 'P') return fem ? "elas" : "eles";
            return fem ? "ela" : "ele";
        }

        [VariableReplacer("subjective", Capitalization = true)]
        public static string Subjective(VariableContext Context, GameObject Object) { return Cap.Do(Context, Subjective_Raw(Context, Object)); }
        static string Subjective_Raw(VariableContext Context, GameObject Object) { try { return Pron(Object); } catch (Exception) { return "ele"; } }

        [VariableReplacer("it", Capitalization = true)]
        public static string It(VariableContext Context, GameObject Object) { return Cap.Do(Context, It_Raw(Context, Object)); }
        static string It_Raw(VariableContext Context, GameObject Object) { try { return Pron(Object); } catch (Exception) { return "ele"; } }

        [VariableReplacer("they", Capitalization = true)]
        public static string They(VariableContext Context, GameObject Object) { return Cap.Do(Context, They_Raw(Context, Object)); }
        static string They_Raw(VariableContext Context, GameObject Object) { try { return Pron(Object); } catch (Exception) { return "ele"; } }

        [VariableReplacer("objective", Capitalization = true)]
        public static string Objective(VariableContext Context, GameObject Object) { return Cap.Do(Context, Objective_Raw(Context, Object)); }
        static string Objective_Raw(VariableContext Context, GameObject Object) { try { return Pron(Object); } catch (Exception) { return "ele"; } }

        [VariableReplacer("them", Capitalization = true)]
        public static string Them(VariableContext Context, GameObject Object) { return Cap.Do(Context, Them_Raw(Context, Object)); }
        static string Them_Raw(VariableContext Context, GameObject Object) { try { return Pron(Object); } catch (Exception) { return "ele"; } }

        [VariableReplacer("reflexive", Capitalization = true)]
        public static string Reflexive(VariableContext Context, GameObject Object) { return Cap.Do(Context, Reflexive_Raw(Context, Object)); }
        static string Reflexive_Raw(VariableContext Context, GameObject Object) { return Refl(Object); }

        [VariableReplacer("itself", Capitalization = true)]
        public static string Itself(VariableContext Context, GameObject Object) { return Cap.Do(Context, Itself_Raw(Context, Object)); }
        static string Itself_Raw(VariableContext Context, GameObject Object) { return Refl(Object); }

        [VariableReplacer("themselves", Capitalization = true)]
        public static string Themselves(VariableContext Context, GameObject Object) { return Cap.Do(Context, Themselves_Raw(Context, Object)); }
        static string Themselves_Raw(VariableContext Context, GameObject Object) { return Refl(Object); }

        static string Refl(GameObject o)
        {
            try
            {
                if (o == The.Player) return "você mesmo";
                string p = Pron(o);
                if (p == "ela") return "si mesma";
                if (p == "elas") return "si mesmas";
                if (p == "eles") return "si mesmos";
                return "si mesmo";
            }
            catch (Exception) { return "si mesmo"; }
        }

        // possessivos: reaproveita GramaticaVerbos (seu/sua para o jogador, dele/dela para os demais)
        [VariableReplacer("its", Capitalization = true)]
        public static string Its(VariableContext Context, GameObject Object) { return Cap.Do(Context, Its_Raw(Context, Object)); }
        static string Its_Raw(VariableContext Context, GameObject Object) { return GramaticaVerbos.Possessive(Context, Object); }

        [VariableReplacer("their", Capitalization = true)]
        public static string Their(VariableContext Context, GameObject Object) { return Cap.Do(Context, Their_Raw(Context, Object)); }
        static string Their_Raw(VariableContext Context, GameObject Object) { return GramaticaVerbos.Possessive(Context, Object); }

        [VariableReplacer("possessiveAdjective", Capitalization = true)]
        public static string PossessiveAdjective(VariableContext Context, GameObject Object) { return Cap.Do(Context, PossessiveAdjective_Raw(Context, Object)); }
        static string PossessiveAdjective_Raw(VariableContext Context, GameObject Object) { return GramaticaVerbos.Possessive(Context, Object); }

        [VariableReplacer("substantivePossessive", Capitalization = true)]
        public static string SubstantivePossessive(VariableContext Context, GameObject Object) { return Cap.Do(Context, SubstantivePossessive_Raw(Context, Object)); }
        static string SubstantivePossessive_Raw(VariableContext Context, GameObject Object) { return GramaticaVerbos.Possessive(Context, Object); }

        // =obj.is= -> "é"/"são"
        [VariableReplacer("is", Capitalization = true)]
        public static string Is(VariableContext Context, GameObject Object) { return Cap.Do(Context, Is_Raw(Context, Object)); }
        static string Is_Raw(VariableContext Context, GameObject Object)
        {
            try { return Object != null && Object.IsPlural ? "são" : "é"; } catch (Exception) { return "é"; }
        }

        // =obj.it.is= -> "ele é"
        [VariableReplacer("it.is", Capitalization = true)]
        public static string ItIs(VariableContext Context, GameObject Object) { return Cap.Do(Context, ItIs_Raw(Context, Object)); }
        static string ItIs_Raw(VariableContext Context, GameObject Object)
        {
            try { return Pron(Object) + " " + (Object != null && Object.IsPlural ? "são" : "é"); } catch (Exception) { return "é"; }
        }

        // =obj.it.does:verbo= -> "ele corre"
        [VariableReplacer("it.does", Capitalization = true)]
        public static string ItDoes(VariableContext Context, GameObject Object) { return Cap.Do(Context, ItDoes_Raw(Context, Object)); }
        static string ItDoes_Raw(VariableContext Context, GameObject Object)
        {
            string v = "";
            try
            {
                v = Context.GetParameter(0, "");
                string pr = Pron(Object);
                if (string.IsNullOrEmpty(v)) return pr;
                string adv = "";
                int i = Context.FindParameter("adverb");
                if (i >= 0) adv = Context.GetParameter(i + 1, "");
                string r = pr + " " + Conjugador.Conjugar(v, Object != null && Object.IsPlural);
                return string.IsNullOrEmpty(adv) ? r : r + " " + adv;
            }
            catch (Exception) { return v ?? ""; }
        }

        // =obj.t= "a espada" ; =obj.T= "A espada"
        [VariableReplacer("t", Capitalization = true)]
        public static string T(VariableContext Context, GameObject Object) { return Cap.Do(Context, T_Raw(Context, Object)); }
        static string T_Raw(VariableContext Context, GameObject Object) { return GramaticaNomes.Montar(Context, Object, false, null); }

        // =obj.ifPlural:plural:singular=
        [VariableReplacer("ifPlural")]
        public static string IfPlural(VariableContext Context, GameObject Object)
        {
            try { return Object != null && Object.IsPlural ? Context.GetParameter(0, "") : Context.GetParameter(1, ""); }
            catch (Exception) { return ""; }
        }

        [VariableReplacer("ifPluralOrStack")]
        public static string IfPluralOrStack(VariableContext Context, GameObject Object)
        {
            try { return Object != null && (Object.IsPlural || Object.Count > 1) ? Context.GetParameter(0, "") : Context.GetParameter(1, ""); }
            catch (Exception) { return ""; }
        }

        // =n.isplural:plural:singular=
        [VariableReplacer("isplural")]
        public static string IsPluralInt(VariableContext Context, int Number) { return Number != 1 ? Context.GetParameter(0, "") : Context.GetParameter(1, ""); }

        [VariableReplacer("isplural")]
        public static string IsPluralLong(VariableContext Context, long Number) { return Number != 1 ? Context.GetParameter(0, "") : Context.GetParameter(1, ""); }
    }
}
