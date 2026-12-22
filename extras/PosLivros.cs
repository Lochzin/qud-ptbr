// QudPTBR 0.3.9: livros procedurais (MarkovBook) em português.
// 1) Idioma comparar (pt-BR-cmp): o texto do livro é gerado proceduralmente (cadeia de Markov do LibraryCorpus.pt-BR-cmp.json), não há original
//    para comparar. Postfix em MarkovBook.GeneratePages insere um aviso cinza no topo da primeira página.
// 2) Títulos: Grammar.RemoveBadTitleStartingWords/RemoveBadTitleEndingWords usam listas em inglês (the, of, and...). Postfix que tira de
//    início/fim do título as palavras portuguesas equivalentes (e, de, que, o, ...), mantendo ao menos uma palavra.
// Tudo em try/catch; alvos ausentes: Prepare devolve false e o patch é ignorado (log em QudPTBR-diag.txt via OriginaisUtil.Log).
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using XRL.Language;
using XRL.UI;
using XRL.World.Parts;

namespace QudPTBR
{
    public static class PosLivrosDados
    {
        public const string Aviso = "<#8a8a8a>[Texto gerado proceduralmente: não há original para comparar.]</color>";

        // palavras ruins no começo ou no fim de um título (artigos, preposições, conjunções, pronomes relativos, clíticos)
        public static readonly HashSet<string> Ruins = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
            "o", "a", "os", "as", "um", "uma", "uns", "umas", "de", "do", "da", "dos", "das", "dum", "duma", "duns", "dumas",
            "em", "no", "na", "nos", "nas", "num", "numa", "por", "pelo", "pela", "pelos", "pelas", "para", "pra", "com", "sem", "sob", "sobre",
            "entre", "até", "ao", "aos", "à", "às", "e", "ou", "mas", "nem", "que", "se", "como", "quando", "onde", "cujo", "cuja", "cujos", "cujas",
            "qual", "quais", "porque", "pois", "então", "ca", "per", "pera", "ho", "ha", "hũa", "hũu", "me", "te", "lhe", "lhes", "vos", "nos", "não", "nom",
            "mais", "já", "foi", "era", "é", "são", "há", "ser", "seu", "sua", "seus", "suas", "meu", "minha", "nosso", "nossa"
        };

        public static string Limpa(string s, bool inicio)
        {
            if (string.IsNullOrEmpty(s)) return s;
            try
            {
                string[] p = s.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                int a = 0, b = p.Length;
                while (b - a > 1)
                {
                    string w = (inicio ? p[a] : p[b - 1]).Trim(',', '.', ';', ':', '!', '?', '"', '\'', '(', ')');
                    if (!Ruins.Contains(w)) break;
                    if (inicio) a++; else b--;
                }
                if (a == 0 && b == p.Length) return s;
                return string.Join(" ", p, a, b - a);
            }
            catch (Exception) { return s; }
        }
    }

    [HarmonyPatch]
    public static class PosLivrosAviso
    {
        [HarmonyTargetMethod]
        public static MethodBase Target() { return AccessTools.Method(typeof(MarkovBook), "GeneratePages"); }

        [HarmonyPrepare]
        public static bool Prepare()
        {
            bool ok = false;
            try { ok = Target() != null; } catch (Exception) { }
            OriginaisUtil.Log("prepare PosLivrosAviso alvo=" + (ok ? "ok" : "ausente"));
            return ok;
        }

        [HarmonyPostfix]
        public static void Postfix(MarkovBook __instance)
        {
            try
            {
                if (!OriginaisUtil.Cmp() || __instance == null || __instance.Pages == null || __instance.Pages.Count == 0) return;
                BookPage p = __instance.Pages[0];
                if (p == null || p.Lines == null) return;
                if (p.Lines.Count > 0 && p.Lines[0] != null && p.Lines[0].IndexOf("não há original para comparar", StringComparison.Ordinal) >= 0) return;
                p.Lines.Insert(0, "");
                p.Lines.Insert(0, PosLivrosDados.Aviso);
            }
            catch (Exception e) { OriginaisUtil.Log("ERRO PosLivrosAviso: " + e.Message); }
        }
    }

    [HarmonyPatch]
    public static class PosLivrosTitulos
    {
        [HarmonyTargetMethods]
        public static IEnumerable<MethodBase> TargetMethods()
        {
            List<MethodBase> r = new List<MethodBase>();
            try
            {
                MethodBase a = AccessTools.Method(typeof(Grammar), "RemoveBadTitleStartingWords", new Type[] { typeof(string) });
                MethodBase b = AccessTools.Method(typeof(Grammar), "RemoveBadTitleEndingWords", new Type[] { typeof(string) });
                if (a != null) r.Add(a);
                if (b != null) r.Add(b);
            }
            catch (Exception e) { OriginaisUtil.Log("ERRO PosLivrosTitulos alvos: " + e.Message); }
            OriginaisUtil.Log("PosLivrosTitulos: " + r.Count + " alvos");
            return r;
        }

        [HarmonyPostfix]
        public static void Postfix(MethodBase __originalMethod, ref string __result)
        {
            try
            {
                if (!OriginaisUtil.PtBR()) return;
                bool inicio = __originalMethod != null && __originalMethod.Name.IndexOf("Starting", StringComparison.Ordinal) >= 0;
                __result = PosLivrosDados.Limpa(__result, inicio);
            }
            catch (Exception) { }
        }
    }
}
