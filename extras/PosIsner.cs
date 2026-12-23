// QudPTBR 0.3.10c: os 46 "segredos" da Casa Isner que o MarkovBook anexa ao corpus (XRL.LoreGenerator.RuinOfHouseIsnerLore) vinham em inglês.
// A frase sai montada no C# (conector + "{prefixo, " + sufixo com número, direção e marco); o postfix traduz o RESULTADO inteiro, só em pt.
// Forma do original (IL): <conector>{<prefixo>, <sufixo>}  ex.: "in the {masterwork pistol Ruin of House Isner, located somewhere near Joppa some 5 parasangs.}"
// Qualquer frase fora do padrão fica como está (nada quebra). C# 5, sem dependência do jogo na parte de dados (testável fora do jogo).
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using HarmonyLib;
using XRL;

namespace QudPTBR
{
    public static class PosIsnerDados
    {
        // conector "of the/to the/in the/with the" + gênero do prefixo -> contração em PT
        static readonly string[][] Conectores = new string[][] {
            new[] { "of the ", "da ", "do " }, new[] { "to the ", "à ", "ao " },
            new[] { "in the ", "na ", "no " }, new[] { "with the ", "com a ", "com o " } };

        // prefixo em inglês -> { português, gênero (f/m) }
        static readonly string[][] Prefixos = new string[][] {
            new[] { "{Ruin of House Isner, ", "{Ruína da Casa Isner, ", "f" },
            new[] { "{masterwork pistol Ruin of House Isner, ", "{pistola de mestre Ruína da Casa Isner, ", "f" },
            new[] { "{chest containing the Ruin of House Isner, ", "{arca que contém a Ruína da Casa Isner, ", "f" },
            new[] { "{chest holding the Ruin of House Isner, ", "{arca que guarda a Ruína da Casa Isner, ", "f" },
            new[] { "{famous revolver Ruin of House Isner, ", "{famoso revólver Ruína da Casa Isner, ", "m" },
            new[] { "{lost masterwork pistol, ", "{pistola de mestre perdida, ", "f" },
            new[] { "{hiding place of the Ruin of House Isner, ", "{esconderijo da Ruína da Casa Isner, ", "m" } };

        // marco -> { "de <marco>", "<marco>" } (glossário do projeto: Palafita dos Seis Dias, Pedra Vermelha; Freehold feminino; demais nomes mantidos)
        static readonly Dictionary<string, string[]> Marcos = new Dictionary<string, string[]> {
            { "Joppa", new[] { "de Joppa", "Joppa" } },
            { "Red Rock", new[] { "da Pedra Vermelha", "a Pedra Vermelha" } },
            { "Grit Gate", new[] { "de Grit Gate", "Grit Gate" } },
            { "the Six Day Stilt", new[] { "da Palafita dos Seis Dias", "a Palafita dos Seis Dias" } },
            { "Golgotha", new[] { "de Golgotha", "Golgotha" } },
            { "Bethesda Susa", new[] { "de Bethesda Susa", "Bethesda Susa" } },
            { "Kyakukya", new[] { "de Kyakukya", "Kyakukya" } },
            { "Omonporch", new[] { "de Omonporch", "Omonporch" } },
            { "the Yd Freehold", new[] { "da Yd Freehold", "a Yd Freehold" } },
            { "the ruins of Joppa", new[] { "das ruínas de Joppa", "as ruínas de Joppa" } } };

        static readonly Dictionary<string, string> Direcoes = new Dictionary<string, string> {
            { "north", "ao norte" }, { "south", "ao sul" }, { "east", "a leste" }, { "west", "a oeste" } };

        const RegexOptions Op = RegexOptions.CultureInvariant;
        static readonly Regex RxArmazenado = new Regex(@"^(?<v>said to be stored|rumored to be stored) somewhere (?:(?<n>\d+) parasangs (?<d>\w+)|under one parasangs? (?<d2>\w+)) of (?<l>.+)\.\}$", Op);
        static readonly Regex RxLocalizado = new Regex(@"^located somewhere (?:(?<n>\d+) parasangs (?<d>\w+)|under one parasangs? (?<d2>\w+)) of (?<l>.+), as the story goes\.\}$", Op);
        static readonly Regex RxPerto = new Regex(@"^located somewhere near (?<l>.+?)(?: some (?<n>\d+) parasangs| less than one parasang)\.\}$", Op);
        static readonly Regex RxEscondi = new Regex(@"^which I hid somewhere (?<d>\w+) of (?<l>.+?), (?:about (?<n>\d+) parasangs|less than one parasang)\.\}$", Op);
        static readonly Regex RxGuardei = new Regex(@"^where I stored it somewhere (?:(?<n>\d+) parasangs (?<d>\w+)|under one parasangs? (?<d2>\w+)) of (?<l>.+)\.\}$", Op);

        static string Dist(string n)
        {
            if (string.IsNullOrEmpty(n)) return "a menos de uma parasanga";
            return n == "1" ? "a uma parasanga" : "a " + n + " parasangas";
        }

        static string Dir(Match m)
        {
            string d = m.Groups["d"].Success ? m.Groups["d"].Value : m.Groups["d2"].Value, r;
            return Direcoes.TryGetValue(d, out r) ? r : null;
        }

        static string[] Marco(Match m)
        {
            string[] r;
            return Marcos.TryGetValue(m.Groups["l"].Value, out r) ? r : null;
        }

        // traduz um sufixo; g = gênero do prefixo ("f"/"m"); devolve null se não reconhecer
        static string Sufixo(string s, string g)
        {
            Match m = RxArmazenado.Match(s);
            if (m.Success)
            {
                string d = Dir(m); string[] l = Marco(m); if (d == null || l == null) return null;
                string n = m.Groups["n"].Success ? m.Groups["n"].Value : "";
                string v = m.Groups["v"].Value.StartsWith("said") ? "conta-se que repousa" : "corre o boato de que repousa";
                return v + " em algum lugar " + Dist(n) + " " + d + " " + l[0] + ".}";
            }
            m = RxLocalizado.Match(s);
            if (m.Success)
            {
                string d = Dir(m); string[] l = Marco(m); if (d == null || l == null) return null;
                string n = m.Groups["n"].Success ? m.Groups["n"].Value : "";
                return "fica em algum lugar " + Dist(n) + " " + d + " " + l[0] + ", segundo conta a história.}";
            }
            m = RxPerto.Match(s);
            if (m.Success)
            {
                string[] l = Marco(m); if (l == null) return null;
                string n = m.Groups["n"].Success ? m.Groups["n"].Value : "";
                return "fica em algum lugar perto " + l[0] + ", " + (n == "" ? "a menos de uma parasanga" : n == "1" ? "a cerca de uma parasanga" : "a uns " + n + " parasangas") + ".}";
            }
            m = RxEscondi.Match(s);
            if (m.Success)
            {
                string d = Dir(m); string[] l = Marco(m); if (d == null || l == null) return null;
                string n = m.Groups["n"].Success ? m.Groups["n"].Value : "";
                return "que escondi em algum lugar " + d + " " + l[0] + ", " + (n == "" ? "a menos de uma parasanga" : n == "1" ? "a cerca de uma parasanga" : "a cerca de " + n + " parasangas") + ".}";
            }
            m = RxGuardei.Match(s);
            if (m.Success)
            {
                string d = Dir(m); string[] l = Marco(m); if (d == null || l == null) return null;
                string n = m.Groups["n"].Success ? m.Groups["n"].Value : "";
                return "onde " + (g == "m" ? "o" : "a") + " guardei, em algum lugar " + Dist(n) + " " + d + " " + l[0] + ".}";
            }
            return null;
        }

        public static string Traduz(string s)
        {
            try
            {
                if (string.IsNullOrEmpty(s)) return s;
                foreach (string[] c in Conectores)
                {
                    if (!s.StartsWith(c[0], StringComparison.Ordinal)) continue;
                    string resto = s.Substring(c[0].Length);
                    foreach (string[] p in Prefixos)
                    {
                        if (!resto.StartsWith(p[0], StringComparison.Ordinal)) continue;
                        string suf = Sufixo(resto.Substring(p[0].Length), p[2]);
                        if (suf == null) return s;
                        return (p[2] == "m" ? c[2] : c[1]) + p[1] + suf;
                    }
                }
            }
            catch (Exception) { }
            return s;
        }
    }

    [HarmonyPatch]
    public static class PosIsner
    {
        [HarmonyTargetMethod]
        public static MethodBase Target() { return AccessTools.Method(typeof(LoreGenerator), "RuinOfHouseIsnerLore"); }

        [HarmonyPrepare]
        public static bool Prepare()
        {
            bool ok = false;
            try { ok = Target() != null; } catch (Exception) { }
            OriginaisUtil.Log("prepare PosIsner alvo=" + (ok ? "ok" : "ausente"));
            return ok;
        }

        [HarmonyPostfix]
        public static void Postfix(ref string __result)
        {
            try { if (OriginaisUtil.PtBR()) __result = PosIsnerDados.Traduz(__result); }
            catch (Exception) { }
        }
    }
}
