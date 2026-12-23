// QudPTBR 0.3.10d - nomes de status do Techscan que vêm do C# (NameForStatus padrão ou nome da classe da peça).
// Todos passam por StyledStatus.Format(Name, Value, Style). Só em pt-BR; no idioma comparar, acrescenta o inglês.
using System;
using System.Collections.Generic;
using HarmonyLib;

namespace QudPTBR
{
    [HarmonyPatch(typeof(XRL.World.Capabilities.StyledStatus), "Format", new Type[] { typeof(string), typeof(string), typeof(string) })]
    public static class PosStatusNome
    {
        static Dictionary<string, string> _ptParaEn;

        [HarmonyPrepare] public static bool Prepare() { OriginaisUtil.Log("prepare PosStatusNome"); return true; }

        [HarmonyPrefix]
        public static void Prefix(ref string __0)
        {
            try
            {
                if (__0 == null || !OriginaisUtil.PtBR()) return;
                if (_ptParaEn == null)
                {
                    _ptParaEn = new Dictionary<string, string>();
                    foreach (KeyValuePair<string, string> p in StatusData.EnParaPt) _ptParaEn[p.Value] = p.Key;
                }
                string en = null, pt;
                if (StatusData.EnParaPt.TryGetValue(__0, out pt)) { en = __0; __0 = pt; }
                if (!OriginaisUtil.Cmp()) return;
                if (en == null && !_ptParaEn.TryGetValue(__0, out en)) return;
                __0 = __0 + " (" + en + ")";
            }
            catch (Exception e) { OriginaisUtil.Log("ERRO status: " + e.Message); }
        }
    }
}
