// QudPTBR 0.3.8g: ordinais em dígitos (13th -> 13º) vindos de Translator/TranslatorBase.OrdinalWithDigits (CalendarReplacers.DisplayDate, intro do jogo, replacer ordinalWithDigits).
// API PRESUMIDA (confirmada por IL/compilação): XRL.Language.Translator.OrdinalWithDigits(int/long) estático e TranslatorBase.OrdinalWithDigits(long) de instância. C# 5, tudo em try/catch.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using XRL.Language;

namespace QudPTBR
{
    [HarmonyPatch]
    public static class PosOrdinal
    {
        [HarmonyTargetMethods]
        public static IEnumerable<MethodBase> Alvos()
        {
            foreach (Type t in new Type[] { typeof(Translator), typeof(TranslatorBase) })
                foreach (MethodInfo m in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly))
                    if (m.Name == "OrdinalWithDigits" && m.GetParameters().Length == 1 && m.ReturnType == typeof(string) && !m.IsAbstract) yield return m;
        }
        [HarmonyPrepare]
        public static bool Prepare() { int n = 0; foreach (MethodBase m in Alvos()) n++; OriginaisUtil.Log("prepare PosOrdinal alvos=" + n); return n > 0; }

        [HarmonyPriority(Priority.First)]
        [HarmonyPrefix]
        public static bool Prefix(object[] __args, ref string __result)
        {
            try
            {
                if (!PosTexto.Pt() || __args == null || __args.Length < 1) return true;
                long n = Convert.ToInt64(__args[0]);
                __result = n.ToString() + "º";
                return false;
            }
            catch (Exception) { return true; }
        }
    }
}
