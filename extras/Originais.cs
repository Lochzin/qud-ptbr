// QudPTBR - mostra o nome original em inglês (para pesquisar na wiki) na dica flutuante, no modo Olhar e no título do diálogo.
// Só ativo quando LanguageLoader.ActiveLanguage == "pt-BR". Tudo em try/catch: em caso de erro o texto original do jogo é mantido.
//
// API CONFIRMADA (assinaturas lidas dos metadados de Assembly-CSharp.dll; ver propostas/tooltip-api.md):
//   XRL.UI.Look.GenerateTooltipInformation(GameObject) -> Look.TooltipInformation   (public static; campo público LongDescription:string)
//   XRL.UI.Look.GenerateTooltipContent(GameObject)     -> string                    (public static)
//   XRL.UI.ConversationUI.GetTitle()                   -> string                    (public static); ConversationUI.Speaker (public static GameObject)
//   XRL.Language.LanguageLoader.ActiveLanguage         -> string                    (public static getter)
//   GameObject.Blueprint (public string, campo de instância)
// v0.3.0e: dados via Inherits resolvido (OriginaisData); linha "Original:" é acrescentada em Description.GetShortDescription (a descrição curta que o
//   Olhar/dica usam), em Look.GenerateTooltipInformation.LongDescription (hover, lido por QueueLookerTooltip e Description.HandleEvent - confirmado por varredura de IL),
//   em Look.GenerateTooltipContent e no título do diálogo. Há deduplicação ("Original:" já presente). Diag mínimo em QudPTBR-diag.txt (escrito uma vez só).
// PRESUMIDO: valor de ActiveLanguage começa com "pt"; {{y|..}} = cinza escuro; GetShortDescription não é usado em contextos onde a linha atrapalhe.
using System;
using System.IO;
using HarmonyLib;
using XRL;
using XRL.Language;
using XRL.UI;
using XRL.World;

namespace QudPTBR
{
    public static class OriginaisUtil
    {
        static readonly object _lock = new object();
        static bool _init;
        static string _arq;
        static System.Collections.Generic.Dictionary<string, int> _cont = new System.Collections.Generic.Dictionary<string, int>();
        public const string Marca = "Original: ";

        // arquivo (uma vez só) + logger do jogo. Nunca lança exceção.
        public static void Log(string msg)
        {
            try
            {
                lock (_lock)
                {
                    if (!_init)
                    {
                        _init = true;
                        try { _arq = Path.Combine(UnityEngine.Application.persistentDataPath, "QudPTBR-diag.txt"); File.WriteAllText(_arq, ""); } catch { _arq = null; }
                    }
                    if (_arq != null) { try { File.AppendAllText(_arq, DateTime.Now.ToString("HH:mm:ss.fff") + " " + msg + "\n"); } catch { } }
                }
            }
            catch { }
            try { MetricsManager.LogInfo("[QudPTBR] " + msg); } catch { }
        }

        // 'chamado: onde ...' (no máximo 'max' vezes por 'onde')
        public static void Diag(string onde, GameObject o, string extra = null, int max = 6)
        {
            try
            {
                int n; _cont.TryGetValue(onde, out n);
                if (n >= max) return;
                _cont[onde] = n + 1;
                Log("chamado: " + onde + " bp=" + (o == null ? "null" : o.Blueprint) + " en=" + Ingles(o) + (extra == null ? "" : " " + extra));
            }
            catch { }
        }

        public static string Cut(string s) { return s == null ? "null" : (s.Length > 40 ? s.Substring(s.Length - 40) : s).Replace("\n", "\\n"); }

        public static bool PtBR()
        {
            try { string l = LanguageLoader.ActiveLanguage; return l != null && l.StartsWith("pt", StringComparison.OrdinalIgnoreCase); }
            catch { return false; }
        }

        public static bool Cmp()
        {
            try { string l = LanguageLoader.ActiveLanguage; return l != null && l.EndsWith("-cmp", StringComparison.OrdinalIgnoreCase); }
            catch { return false; }
        }

        // 0.3.8h: no idioma comparar, descrição em inglês do blueprint (Description.Short) em cinza, abaixo da tradução
        public static string AcrescentarDescricao(string texto, GameObject Object)
        {
            try
            {
                if (!Cmp() || Object == null || texto == null) return texto;
                if (texto.IndexOf("<#8a8a8a>", StringComparison.Ordinal) >= 0) return texto;
                string bp = Object.Blueprint, en;
                if (bp == null || !DescricoesData.Curtas.TryGetValue(bp, out en)) return texto;
                return texto + "\n\n<#8a8a8a>" + en + "</color>";
            }
            catch { return texto; }
        }

        // nome inglês do blueprint do objeto, ou null
        public static string Ingles(GameObject Object)
        {
            try
            {
                if (Object == null) return null;
                string bp = Object.Blueprint;
                if (bp == null) return null;
                string en;
                return OriginaisData.Nomes.TryGetValue(bp, out en) ? en : null;
            }
            catch { return null; }
        }

        // acrescenta "\n\n{{y|Original: x}}" a um texto, sem duplicar
        public static string Acrescentar(string texto, GameObject Object)
        {
            if (texto != null && texto.IndexOf(Marca, StringComparison.Ordinal) >= 0) return texto;
            string en = Ingles(Object);
            if (en == null) return texto;
            string linha = "{{y|" + Marca + en + "}}";
            return string.IsNullOrEmpty(texto) ? linha : texto + "\n\n" + linha;
        }
    }

    // Descrição curta: base do Olhar e da dica (GenerateTooltipInformation chama-a antes de montar LongDescription)
    [HarmonyPatch(typeof(XRL.World.Parts.Description), "GetShortDescription", new Type[] { typeof(bool), typeof(bool), typeof(string) })]
    public static class OriginaisShortDescription
    {
        [HarmonyPrepare] public static bool Prepare() { OriginaisUtil.Log("prepare OriginaisShortDescription"); return true; }
        [HarmonyPostfix]
        public static void Postfix(XRL.World.Parts.Description __instance, ref string __result)
        {
            try
            {
                if (!OriginaisUtil.PtBR()) return;
                string antes = __result;
                __result = OriginaisUtil.AcrescentarDescricao(__result, __instance.ParentObject);
                __result = OriginaisUtil.Acrescentar(__result, __instance.ParentObject);
                if (!object.ReferenceEquals(antes, __result)) OriginaisUtil.Diag("Description.GetShortDescription +linha", __instance.ParentObject, "fim=" + OriginaisUtil.Cut(__result));
            }
            catch (Exception e) { OriginaisUtil.Log("ERRO short: " + e.Message); }
        }
    }

    [HarmonyPatch(typeof(Look), "GenerateTooltipInformation", new Type[] { typeof(GameObject) })]
    public static class OriginaisTooltipInfo
    {
        [HarmonyPrepare] public static bool Prepare() { OriginaisUtil.Log("prepare OriginaisTooltipInfo"); return true; }
        [HarmonyPostfix]
        public static void Postfix(GameObject __0, ref Look.TooltipInformation __result)
        {
            try
            {
                if (!OriginaisUtil.PtBR()) return;
                string antes = __result.LongDescription;
                __result.LongDescription = OriginaisUtil.Acrescentar(antes, __0);
                OriginaisUtil.Diag("Look.GenerateTooltipInformation", __0, "long.fim=" + OriginaisUtil.Cut(__result.LongDescription));
            }
            catch (Exception e) { OriginaisUtil.Log("ERRO tooltip info: " + e.Message); }
        }
    }

    [HarmonyPatch(typeof(Look), "GenerateTooltipContent", new Type[] { typeof(GameObject) })]
    public static class OriginaisTooltipContent
    {
        [HarmonyPrepare] public static bool Prepare() { OriginaisUtil.Log("prepare OriginaisTooltipContent"); return true; }
        [HarmonyPostfix]
        public static void Postfix(GameObject __0, ref string __result)
        {
            try
            {
                if (!OriginaisUtil.PtBR()) return;
                __result = OriginaisUtil.Acrescentar(__result, __0);
                OriginaisUtil.Diag("Look.GenerateTooltipContent", __0);
            }
            catch (Exception e) { OriginaisUtil.Log("ERRO tooltip content: " + e.Message); }
        }
    }

    [HarmonyPatch(typeof(ConversationUI), "GetTitle", new Type[0])]
    public static class OriginaisTituloDialogo
    {
        [HarmonyPrepare] public static bool Prepare() { OriginaisUtil.Log("prepare OriginaisTituloDialogo"); return true; }
        [HarmonyPostfix]
        public static void Postfix(ref string __result)
        {
            try
            {
                if (!OriginaisUtil.PtBR()) return;
                string en = OriginaisUtil.Ingles(ConversationUI.Speaker);
                if (en == null || (__result != null && __result.IndexOf("(" + en + ")", StringComparison.Ordinal) >= 0)) return;
                __result = (__result ?? "") + " {{y|(" + en + ")}}";
                OriginaisUtil.Diag("ConversationUI.GetTitle", ConversationUI.Speaker, "titulo=" + OriginaisUtil.Cut(__result));
            }
            catch (Exception e) { OriginaisUtil.Log("ERRO titulo: " + e.Message); }
        }
    }

    // Só diagnóstico: o popup do Olhar (L) monta por Description.HandleEvent (usa GenerateTooltipInformation) - ShowLooker marca a abertura
    [HarmonyPatch(typeof(Look), "ShowLooker", new Type[] { typeof(int), typeof(int), typeof(int) })]
    public static class DiagShowLooker
    {
        [HarmonyPrepare] public static bool Prepare() { OriginaisUtil.Log("prepare DiagShowLooker"); return true; }
        [HarmonyPostfix] public static void Postfix() { OriginaisUtil.Diag("Look.ShowLooker", null, null, 3); }
    }

    [HarmonyPatch(typeof(XRL.World.Parts.Description), "GetLongDescription", new Type[0])]
    public static class DiagGetLongDescription
    {
        [HarmonyPrepare] public static bool Prepare() { OriginaisUtil.Log("prepare DiagGetLongDescription"); return true; }
        [HarmonyPostfix] public static void Postfix(XRL.World.Parts.Description __instance, string __result) { OriginaisUtil.Diag("Description.GetLongDescription", __instance.ParentObject, "fim=" + OriginaisUtil.Cut(__result)); }
    }
}
