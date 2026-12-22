// Etapa 0 do procedural: diagnóstico do HistorySpice por mod. =ptSpiceTest= devolve o estado e grava no log do jogo (MetricsManager.LogInfo).
// API PRESUMIDA: HistoryKit.HistoricSpice.root (propriedade estática pública, lida por reflexão para não depender de Newtonsoft), LanguageLoader.ActiveLanguage, MetricsManager.LogInfo(string).
using System;
using System.Reflection;
using XRL;
using XRL.Language;
using XRL.World.Text.Attributes;
using XRL.World.Text.Delegates;

namespace QudPTBR
{
    [HasVariableReplacer(Lang = "pt-BR")]
    public static class SpiceDiag
    {
        // =ptSpiceTest= -> "idioma=pt-BR; marcador=SIM; vermelho=SIM; eternamente=SIM; rosa-choque=SIM"
        [VariableReplacer("ptSpiceTest")]
        public static string PtSpiceTest(VariableContext Context)
        {
            string r;
            try
            {
                string lang = LanguageLoader.ActiveLanguage;
                PropertyInfo p = typeof(HistoryKit.HistoricSpice).GetProperty("root", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                object raiz = p == null ? null : p.GetValue(null, null);
                string json = raiz == null ? "" : raiz.ToString();
                r = "idioma=" + lang + "; marcador=" + Sn(json, "ptbr_marker") + "; vermelho=" + Sn(json, "\"vermelho\"")
                    + "; eternamente=" + Sn(json, "\"eternamente\"") + "; rosa-choque=" + Sn(json, "\"rosa-choque\"")
                    + "; ingles(basicColors)=" + (System.Text.RegularExpressions.Regex.IsMatch(json, "\"red\",\\s*\"blue\"") ? "SIM" : "NAO") + "; tamanho=" + json.Length;
            }
            catch (Exception e) { r = "erro: " + e.GetType().Name + " " + e.Message; }
            try { MetricsManager.LogInfo("[QudPTBR] HistorySpice: " + r); } catch (Exception) { }
            return r;
        }

        static string Sn(string s, string t) { return s.IndexOf(t, StringComparison.Ordinal) >= 0 ? "SIM" : "NAO"; }
    }
}
