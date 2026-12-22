// QudPTBR 0.3.4 - pós-processamento do TEXTO FINAL (Harmony): contrações, marcadores de gênero "o(a)"/"um(a)", textos fixos do C# em inglês e Title Case em PT.
// API PRESUMIDA (só o jogo decide): XRL.GameText.VariableReplace/Process (métodos que devolvem string, qualquer sobrecarga), HistoryKit.HistoricStringExpander.ExpandString/Expand,
//   XRL.Language.Grammar.MakeTitleCase(string)/MakeTitleCaseWithArticle(string), Qud.UI.RTF.FormatToRTF e XRL.UI.Sidebar.FormatToRTF(string,string) (os dois últimos já patchados por TextoOriginais.cs).
// Tudo em try/catch e só com LanguageLoader.ActiveLanguage == "pt-BR". Alvos ausentes: Prepare devolve false e o patch é ignorado (log em QudPTBR-diag.txt).
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using HarmonyLib;
using XRL;
using XRL.Language;

namespace QudPTBR
{
    public static class PosTexto
    {
        internal static bool Pt()
        {
            try { string l = LanguageLoader.ActiveLanguage; return l != null && l.StartsWith("pt-BR", StringComparison.Ordinal); } catch (Exception) { return false; }
        }

        // ---------------- marcadores de gênero: o(a), um(a), do(a), no(a), ao(à), pelo(a)... ----------------
        // forma: { masc sing, fem sing, masc plural, fem plural }
        static readonly Dictionary<string, string[]> Formas = Monta();
        static Dictionary<string, string[]> Monta()
        {
            string[][] t = {
                new[] { "um", "uma", "uns", "umas" }, new[] { "o", "a", "os", "as" }, new[] { "do", "da", "dos", "das" },
                new[] { "no", "na", "nos", "nas" }, new[] { "ao", "à", "aos", "às" }, new[] { "pelo", "pela", "pelos", "pelas" },
                new[] { "dum", "duma", "duns", "dumas" }, new[] { "num", "numa", "nuns", "numas" },
                new[] { "este", "esta", "estes", "estas" }, new[] { "esse", "essa", "esses", "essas" },
                new[] { "aquele", "aquela", "aqueles", "aquelas" }, new[] { "daquele", "daquela", "daqueles", "daquelas" },
                new[] { "todo", "toda", "todos", "todas" }, new[] { "outro", "outra", "outros", "outras" },
                new[] { "algum", "alguma", "alguns", "algumas" }, new[] { "nenhum", "nenhuma", "nenhuns", "nenhumas" },
                new[] { "mesmo", "mesma", "mesmos", "mesmas" }, new[] { "próprio", "própria", "próprios", "próprias" }
            };
            Dictionary<string, string[]> d = new Dictionary<string, string[]>();
            foreach (string[] f in t) { d[f[0]] = f; d[f[1]] = f; d[f[2]] = f; d[f[3]] = f; }
            return d;
        }

        static readonly Regex RxMarc = new Regex(@"(?<![\p{L}\p{N}])(?<m>[\p{L}]{1,8})\((?<f>[\p{L}]{1,8})\)", RegexOptions.Compiled);
        static readonly Regex RxProx = new Regex(@"\G\s*(?:\{\{[^|{}]*\||&[A-Za-z]|\^[A-Za-z]|\uE000\d+\uE001|[""'“‘«\[(])*(?<w>\p{L}[\p{L}'’-]*)", RegexOptions.Compiled);
        static readonly Regex RxContr = new Regex(@"(?<![\p{L}\p{N}])(?<p>[Dd]e|[Ee]m|[Pp]or|[Aa])(?<sp>\s+)(?<cod>(?:\{\{[^|{}]*\||&[A-Za-z]|\^[A-Za-z]|\uE000\d+\uE001)*)(?<art>os|as|o|a)(?![\p{L}\p{N}])", RegexOptions.Compiled);

        static readonly string[] SingularComS = { "lápis", "pires", "cais", "atlas", "país", "gás", "mês", "oásis", "tênis", "vírus", "bônus", "ônibus", "ás", "tórax", "ciclope", "pólis", "análise", "crise", "tese", "paralisia" };

        static bool EhPlural(string w)
        {
            string l = w.ToLowerInvariant();
            if (l.Length < 4 || !l.EndsWith("s", StringComparison.Ordinal)) return false;
            return Array.IndexOf(SingularComS, l) < 0;
        }

        static string Singular(string l)
        {
            if (l.EndsWith("ões", StringComparison.Ordinal) || l.EndsWith("ães", StringComparison.Ordinal)) return l.Substring(0, l.Length - 3) + "ão";
            if (l.EndsWith("ais", StringComparison.Ordinal)) return l.Substring(0, l.Length - 3) + "al";
            if (l.EndsWith("éis", StringComparison.Ordinal)) return l.Substring(0, l.Length - 3) + "el";
            if (l.EndsWith("óis", StringComparison.Ordinal)) return l.Substring(0, l.Length - 3) + "ol";
            if (l.EndsWith("uis", StringComparison.Ordinal)) return l.Substring(0, l.Length - 3) + "ul";
            if (l.EndsWith("ns", StringComparison.Ordinal)) return l.Substring(0, l.Length - 2) + "m";
            if (l.EndsWith("res", StringComparison.Ordinal) || l.EndsWith("zes", StringComparison.Ordinal)) return l.Substring(0, l.Length - 2);
            return l.Substring(0, l.Length - 1);
        }

        static string Cap1(string s, bool maiuscula)
        {
            if (!maiuscula || string.IsNullOrEmpty(s)) return s;
            return char.ToUpperInvariant(s[0]) + s.Substring(1);
        }

        internal static string Marcadores(string s)
        {
            if (s.IndexOf('(') < 0) return s;
            return RxMarc.Replace(s, delegate(Match mm)
            {
                try
                {
                    string m = mm.Groups["m"].Value, f = mm.Groups["f"].Value;
                    string[] forma;
                    if (!Formas.TryGetValue(m.ToLowerInvariant(), out forma)) return mm.Value;
                    string fl = f.ToLowerInvariant();
                    if (Array.IndexOf(forma, fl) < 0 && fl != "a" && fl != "o" && fl != "as" && fl != "os") return mm.Value;
                    Match pr = RxProx.Match(s, mm.Index + mm.Length);
                    if (!pr.Success) return mm.Value; // sem palavra seguinte neste trecho: deixa para o texto completo
                    string w = pr.Groups["w"].Value;
                    string lw = w.ToLowerInvariant();
                    bool pl = EhPlural(w);
                    bool fem = Gramatica.Feminino(pl ? Singular(lw) : lw);
                    string r = forma[(pl ? 2 : 0) + (fem ? 1 : 0)];
                    return Cap1(r, char.IsUpper(m[0]));
                }
                catch (Exception) { return mm.Value; }
            });
        }

        // ---------------- contrações: de a -> da, em o -> no, a a -> à, por o -> pelo ----------------
        internal static string Contracoes(string s)
        {
            if (s.Length < 4) return s;
            return RxContr.Replace(s, delegate(Match mm)
            {
                try
                {
                    string p = mm.Groups["p"].Value;
                    string art = mm.Groups["art"].Value;
                    string c = GramaticaNomes.Contrair(p.ToLowerInvariant(), art);
                    if (c.IndexOf(' ') >= 0) return mm.Value;
                    if (char.IsUpper(p[0])) c = char.ToUpperInvariant(c[0]) + c.Substring(1);
                    return mm.Groups["cod"].Value + c;
                }
                catch (Exception) { return mm.Value; }
            });
        }

        // ---------------- textos fixos em inglês que vivem no C# do jogo ----------------
        static readonly Regex RxRitual1 = new Regex(@"begin water ritual", RegexOptions.Compiled);
        static readonly Regex RxDram = new Regex(@"(?<n>\d+)(?<fecha>(?:\}\}|\uE000\d+\uE001)*)\s+dram(?<s>s?) of ", RegexOptions.Compiled);
        static readonly Regex RxShare = new Regex(@"You share your (?<l>.+?)(?: with (?<c>.+?))? and begin the water ritual\.", RegexOptions.Compiled);
        static readonly Regex RxAlso = new Regex(@"(?<=, )also (?=(?:a|ao|à|para|em)\s)", RegexOptions.Compiled);

        // 0.3.8d: textos escritos direto no C# do jogo (tabela FixosData, gerada de propostas/fixos-codigo.tsv): substituição literal, mais longo primeiro
        static Regex _rxFixos;
        static Dictionary<string, string> _mapFixos;
        static void IniciaFixos()
        {
            var mapa = new Dictionary<string, string>();
            var partes = new List<string>();
            foreach (string[] par in FixosData.Pares)
            {
                if (mapa.ContainsKey(par[0])) continue;
                mapa[par[0]] = par[1];
                partes.Add(Regex.Escape(par[0]));
            }
            _mapFixos = mapa;
            _rxFixos = new Regex(string.Join("|", partes.ToArray()), RegexOptions.CultureInvariant);
        }
        // categorias de item exibidas cruas (barra de filtro, tooltips): só quando o texto inteiro é o nome (códigos/tags à volta permitidos)
        static readonly Regex RxCat = new Regex("^(?<a>(?:\uE000\\d+\uE001|\\s|\\{\\{[^|}]*\\||\\}\\}|&.)*)(?<c>[A-Z][A-Za-z ]{2,28})(?<b>(?:\uE000\\d+\uE001|\\s|\\}\\}|\\(\\d+\\))*)$", RegexOptions.CultureInvariant);
        static Dictionary<string, string> _cats;
        static string CategoriaCrua(string s)
        {
            if (_cats == null)
            {
                var d = new Dictionary<string, string>();
                foreach (string[] p in FixosData.Categorias) d[p[0]] = p[1];
                _cats = d;
            }
            if (s.Length > 60) return s;
            return RxCat.Replace(s, delegate(Match m) { string r; return _cats.TryGetValue(m.Groups["c"].Value, out r) ? m.Groups["a"].Value + r + m.Groups["b"].Value : m.Value; });
        }

        static Regex[] _regras;
        static string FixosCodigo(string s)
        {
            try
            {
                if (_rxFixos == null) IniciaFixos();
                s = CategoriaCrua(s);
                s = _rxFixos.Replace(s, delegate(Match m) { string r; return _mapFixos.TryGetValue(m.Value, out r) ? r : m.Value; });
                if (_regras == null)
                {
                    var l = new List<Regex>();
                    foreach (string[] r in FixosData.Regras) { try { l.Add(new Regex(r[0], RegexOptions.CultureInvariant)); } catch (Exception) { l.Add(null); } }
                    _regras = l.ToArray();
                }
                for (int i = 0; i < _regras.Length; i++)
                    if (_regras[i] != null) s = _regras[i].Replace(s, FixosData.Regras[i][1]);
                return s;
            }
            catch (Exception) { return s; }
        }

        internal static string Fixos(string s)
        {
            s = FixosCodigo(s);
            if (s.IndexOf("ritual", StringComparison.Ordinal) >= 0)
            {
                s = RxRitual1.Replace(s, "iniciar o ritual da água");
                s = RxDram.Replace(s, delegate(Match mm) { return mm.Groups["n"].Value + mm.Groups["fecha"].Value + (mm.Groups["s"].Value.Length > 0 || mm.Groups["n"].Value != "1" ? " dracmas de " : " dracma de "); });
                s = RxShare.Replace(s, delegate(Match mm)
                {
                    string l = mm.Groups["l"].Value;
                    string limpo = Regex.Replace(l, @"\{\{[^|{}]*\||\}\}|&[A-Za-z]|\^[A-Za-z]", "").ToLowerInvariant();
                    string pos = Gramatica.Feminino(limpo) ? "sua" : "seu";
                    string r = "Você compartilha " + pos + " " + l;
                    if (mm.Groups["c"].Success) r += " com " + mm.Groups["c"].Value;
                    return r + " e inicia o ritual da água.";
                });
            }
            if (s.IndexOf("No active effects.", StringComparison.Ordinal) >= 0) s = s.Replace("No active effects.", "Nenhum efeito ativo.");
            if (s.IndexOf("Active Effects", StringComparison.Ordinal) >= 0) s = s.Replace("Active Effects", "Efeitos ativos");
            if (s.IndexOf("also ", StringComparison.Ordinal) >= 0) s = RxAlso.Replace(s, "também ");
            return s;
        }

        // ---------------- chamada única ----------------
        public static string Corrige(string s)
        {
            try
            {
                if (string.IsNullOrEmpty(s) || s.Length < 3 || !Pt()) return s;
                s = Fixos(s);
                s = Marcadores(s);
                s = Contracoes(s);
                return s;
            }
            catch (Exception) { return s; }
        }

        // ---- texto que chega à UI (TMP): tags <...> viram códigos transparentes; cache por texto; log das 15 primeiras mudanças ----
        static readonly Regex RxTag = new Regex("<[^>]*>", RegexOptions.Compiled);
        static readonly Regex RxMask = new Regex("\uE000(\\d+)\uE001", RegexOptions.Compiled);
        static readonly Dictionary<string, string> Cache = new Dictionary<string, string>();
        static int _nlog;
        static string Trunca(string x) { return (x.Length > 160 ? x.Substring(0, 160) : x).Replace("\n", "\\n"); }

        public static string CorrigeUI(string s, string via)
        {
            try
            {
                if (string.IsNullOrEmpty(s) || s.Length < 4 || !Pt()) return s;
                string c;
                if (Cache.TryGetValue(s, out c)) return c;
                List<string> tags = null;
                string m = s;
                if (s.IndexOf('<') >= 0)
                {
                    List<string> tg = new List<string>();
                    tags = tg;
                    m = RxTag.Replace(s, delegate(Match t) { tg.Add(t.Value); return "\uE000" + (tg.Count - 1) + "\uE001"; });
                }
                string r = Corrige(m);
                if (r == m) r = s;
                else if (tags != null)
                {
                    List<string> tg2 = tags;
                    r = RxMask.Replace(r, delegate(Match t) { int i = int.Parse(t.Groups[1].Value); return i < tg2.Count ? tg2[i] : t.Value; });
                }
                if (Cache.Count > 4000) Cache.Clear();
                Cache[s] = r;
                if (r != s && _nlog < 15)
                {
                    _nlog++;
                    OriginaisUtil.Log("PosTexto: aplicado via=" + via + " antes='" + Trunca(s) + "' depois='" + Trunca(r) + "'");
                }
                return r;
            }
            catch (Exception) { return s; }
        }

        public static string CorrigeFixos(string s)
        {
            try
            {
                if (string.IsNullOrEmpty(s) || s.Length < 8 || !Pt()) return s;
                return Fixos(s);
            }
            catch (Exception) { return s; }
        }

        // ---------------- Title Case em PT: preposições e artigos minúsculos no meio ----------------
        static readonly HashSet<string> Pequenas = new HashSet<string>(new[] {
            "de", "da", "do", "das", "dos", "e", "o", "a", "os", "as", "em", "na", "no", "nas", "nos", "com", "para", "por", "pelo", "pela",
            "pelos", "pelas", "ao", "à", "aos", "às", "um", "uma", "uns", "umas", "ou", "sem", "sob", "sobre", "entre", "até", "dum", "duma", "num", "numa", "que", "per" });
        static readonly Regex RxPalavra = new Regex(@"(?<![\p{L}\p{N}'’])[\p{L}][\p{L}'’]*", RegexOptions.Compiled);

        public static string TituloPt(string s)
        {
            try
            {
                if (string.IsNullOrEmpty(s) || !Pt()) return s;
                int n = 0;
                MatchCollection todas = RxPalavra.Matches(s);
                int total = todas.Count;
                StringBuilder sb = new StringBuilder();
                int pos = 0;
                foreach (Match m in todas)
                {
                    sb.Append(s, pos, m.Index - pos);
                    pos = m.Index + m.Length;
                    string w = m.Value;
                    bool dentroDeCodigo = m.Index > 0 && (s[m.Index - 1] == '&' || s[m.Index - 1] == '^') && w.Length == 1;
                    if (n > 0 && n < total - 1 && !dentroDeCodigo && Pequenas.Contains(w.ToLowerInvariant())) sb.Append(w.ToLowerInvariant());
                    else sb.Append(w);
                    n++;
                }
                sb.Append(s, pos, s.Length - pos);
                return sb.ToString();
            }
            catch (Exception) { return s; }
        }
    }

    // ---- Texto final dos modelos (GameText) e da expansão do spice ----
    [HarmonyPatch]
    public static class PosGameText
    {
        [HarmonyTargetMethods]
        public static IEnumerable<MethodBase> TargetMethods()
        {
            List<MethodBase> r = new List<MethodBase>();
            try
            {
                foreach (MethodInfo m in typeof(GameText).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                    if ((m.Name == "VariableReplace" || m.Name == "Process") && m.ReturnType == typeof(string) && !m.IsGenericMethodDefinition) r.Add(m);
                foreach (MethodInfo m in typeof(HistoryKit.HistoricStringExpander).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                    if ((m.Name == "ExpandString" || m.Name == "Expand") && m.ReturnType == typeof(string) && !m.IsGenericMethodDefinition) r.Add(m);
            }
            catch (Exception e) { OriginaisUtil.Log("ERRO PosGameText alvos: " + e.Message); }
            OriginaisUtil.Log("PosGameText: " + r.Count + " alvos");
            return r;
        }

        [HarmonyPriority(Priority.High)]
        [HarmonyPostfix]
        public static void Postfix(ref string __result)
        {
            __result = PosTexto.Corrige(__result);
        }
    }

    // ---- Textos fixos do C# que não passam por GameText (só substituições do inglês) ----
    [HarmonyPatch]
    public static class PosRTF
    {
        [HarmonyTargetMethods]
        public static IEnumerable<MethodBase> TargetMethods()
        {
            List<MethodBase> r = new List<MethodBase>();
            try
            {
                MethodBase a = AccessTools.Method(typeof(Qud.UI.RTF), "FormatToRTF");
                if (a != null) r.Add(a);
                MethodBase b = AccessTools.Method(typeof(XRL.UI.Sidebar), "FormatToRTF", new Type[] { typeof(string), typeof(string) });
                if (b != null) r.Add(b);
            }
            catch (Exception e) { OriginaisUtil.Log("ERRO PosRTF alvos: " + e.Message); }
            OriginaisUtil.Log("PosRTF: " + r.Count + " alvos");
            return r;
        }

        [HarmonyPriority(Priority.High)]
        [HarmonyPostfix]
        public static void Postfix(ref string __result)
        {
            __result = PosTexto.CorrigeUI(__result, "RTF");
        }
    }

    // ---- Title Case ----
    [HarmonyPatch]
    public static class PosTitulo
    {
        [HarmonyTargetMethods]
        public static IEnumerable<MethodBase> TargetMethods()
        {
            List<MethodBase> r = new List<MethodBase>();
            try
            {
                MethodBase a = AccessTools.Method(typeof(Grammar), "MakeTitleCase", new Type[] { typeof(string) });
                if (a != null) r.Add(a);
                MethodBase b = AccessTools.Method(typeof(Grammar), "MakeTitleCaseWithArticle", new Type[] { typeof(string) });
                if (b != null) r.Add(b);
            }
            catch (Exception e) { OriginaisUtil.Log("ERRO PosTitulo alvos: " + e.Message); }
            OriginaisUtil.Log("PosTitulo: " + r.Count + " alvos");
            return r;
        }

        [HarmonyPostfix]
        public static void Postfix(ref string __result)
        {
            __result = PosTexto.TituloPt(__result);
        }
    }
}

namespace QudPTBR
{
    // Último elo comum antes do TMP: atribuição direta do texto (popups, menus, listas) e UITextSkin.SetTheText (diálogos, mensagens).
    // Roda ANTES da marcação de palavras criativas de TextoOriginais.cs (prioridade mais alta).
    [HarmonyPatch]
    public static class PosSetText
    {
        [HarmonyTargetMethod] public static MethodBase Target() { return AccessTools.PropertySetter(typeof(TMPro.TMP_Text), "text"); }
        [HarmonyPrepare] public static bool Prepare() { bool ok = false; try { ok = Target() != null; } catch (Exception) { } OriginaisUtil.Log("prepare PosSetText alvo=" + (ok ? "ok" : "ausente")); return ok; }

        [HarmonyPriority(Priority.First)]
        [HarmonyPrefix]
        public static void Prefix(TMPro.TMP_Text __instance, ref string value)
        {
            try
            {
                if (value == null || value.Length < 4 || !PosTexto.Pt()) return;
                if (__instance != null && __instance.GetComponentInParent<TMPro.TMP_InputField>() != null) return; // texto digitado
                value = PosTexto.CorrigeUI(value, "set_text");
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch]
    public static class PosSetTheText
    {
        static FieldInfo _campo, _fText, _fFmt;
        static bool _busy;
        public static MethodBase Target() { return AccessTools.Method(typeof(XRL.UI.UITextSkin), "SetTheText"); }
        // 0.3.7c: Apply() reaplica o texto guardado (campos text/formattedText) e desfazia a correção: corrige os campos e o TMP também após Apply
        [HarmonyTargetMethods]
        public static System.Collections.Generic.IEnumerable<MethodBase> Alvos()
        {
            MethodBase a = Target();
            if (a != null) yield return a;
            MethodBase b = AccessTools.Method(typeof(XRL.UI.UITextSkin), "Apply");
            if (b != null) yield return b;
        }
        [HarmonyPrepare]
        public static bool Prepare()
        {
            try
            {
                _campo = AccessTools.Field(typeof(XRL.UI.UITextSkin), "_tmp");
                _fText = AccessTools.Field(typeof(XRL.UI.UITextSkin), "text");
                _fFmt = AccessTools.Field(typeof(XRL.UI.UITextSkin), "formattedText");
                bool ok = Target() != null && _campo != null;
                OriginaisUtil.Log("prepare PosSetTheText alvo=" + (ok ? "ok" : "ausente"));
                return ok;
            }
            catch (Exception) { return false; }
        }

        static void Fixa(object o, FieldInfo f)
        {
            try
            {
                if (f == null) return;
                string v = f.GetValue(o) as string;
                if (string.IsNullOrEmpty(v)) return;
                string n = PosTexto.CorrigeUI(v, "SetTheText.campo");
                if (n != v) f.SetValue(o, n);
            }
            catch (Exception) { }
        }

        [HarmonyPriority(Priority.First)]
        [HarmonyPostfix]
        public static void Postfix(XRL.UI.UITextSkin __instance)
        {
            if (_busy) return;
            try
            {
                _busy = true;
                if (__instance == null || _campo == null || !PosTexto.Pt()) return;
                Fixa(__instance, _fText);
                Fixa(__instance, _fFmt);
                TMPro.TMP_Text tmp = _campo.GetValue(__instance) as TMPro.TMP_Text;
                if (tmp == null) return;
                string t = tmp.text;
                string n = PosTexto.CorrigeUI(t, "SetTheText");
                if (n != t) tmp.text = n;
            }
            catch (Exception) { }
            finally { _busy = false; }
        }
    }
}
