// QudPTBR 0.3.11a: conjuntos de pronomes em PT. O motor monta o PronounSet a partir do NOME ("she/her", "xe/xem/xyr"...) quando a chave não existe;
// o nome é também o texto exibido. Aqui, em PT, o nome inglês é reescrito para uma especificação completa PT (11 campos) ANTES do PronounSet.Get,
// então a chave existe/é criada normalmente no dicionário do motor. Chaves do próprio motor (player, plural/player) não são tocadas.
// API PRESUMIDA (confirmada por IL + compilação): static PronounSet XRL.Language.PronounSet.Get(string). C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using XRL.Language;
using XRL.World;

namespace QudPTBR
{
    public static class PronomesPt
    {
        const string Fem = "ela/ela/dela/dela/ela mesma/mulher/menina/amiga/filha/irmã/mãe";
        const string Masc = "ele/ele/dele/dele/ele mesmo/homem/menino/amigo/filho/irmão/pai";
        const string Elu = "elu/elu/delu/delu/elu mesme/pessoa/criança/amigue/filhe/irmane/genitor";
        const string Eles = "eles/eles/deles/deles/eles mesmos/pessoas/crianças/amigos/crianças/irmãos/genitores";

        static readonly Dictionary<string, string> Termos = new Dictionary<string, string>
        {
            { "god", "deus" }, { "goddess", "deusa" }, { "godling", "deusinho" }, { "lord", "senhor" }, { "lady", "senhora" },
            { "son", "filho" }, { "daughter", "filha" }, { "brother", "irmão" }, { "sister", "irmã" }, { "father", "pai" }, { "mother", "mãe" },
            { "man", "homem" }, { "woman", "mulher" }, { "boy", "menino" }, { "girl", "menina" }, { "friend", "amigo" }, { "human", "pessoa" }, { "child", "criança" },
            { "sib", "irmane" }, { "progenitor", "genitor" }, { "sibling", "irmane" }, { "parent", "genitor" }
        };

        // devolve a especificação PT, ou null se o nome não for um conjunto inglês conhecido
        public static string Traduz(string nome)
        {
            if (string.IsNullOrEmpty(nome)) return null;
            string[] p = nome.Split('/');
            int i = 0; string flags = "";
            while (i < p.Length && (p[i] == "plural" || p[i] == "pseudo-plural" || p[i] == "nonperson")) { flags += p[i] + "/"; i++; }
            if (i >= p.Length) return null;
            string s0 = p[i].ToLowerInvariant();
            string basePt; bool pl = false;
            if (s0 == "she") basePt = Fem;
            else if (s0 == "he") basePt = Masc;
            else if (s0 == "they") { basePt = Eles; pl = true; }
            else if (s0 == "it") { basePt = Masc; if (flags.IndexOf("nonperson", StringComparison.Ordinal) < 0) flags += "nonperson/"; }
            else if (s0 == "xe" || s0 == "qe" || s0 == "ze" || s0 == "sie" || s0 == "ey" || s0 == "e" || s0 == "ve" || s0 == "per" || s0 == "fae") basePt = Elu;
            else return null;
            if (pl && flags.IndexOf("plural", StringComparison.Ordinal) < 0) flags = "plural/" + flags;
            string[] campos = basePt.Split('/');
            // termos explícitos (campos 6..11 do nome inglês) substituem os padrões quando houver tradução conhecida
            int k = 0;
            for (int j = i + 5; j < p.Length && k < 6; j++, k++)
            {
                string t; if (Termos.TryGetValue(p[j].ToLowerInvariant(), out t)) campos[5 + k] = t;
            }
            return flags + string.Join("/", campos);
        }
    }

    [HarmonyPatch]
    public static class PosPronounSetGet
    {
        [HarmonyTargetMethod]
        public static MethodBase Target() { return AccessTools.Method(typeof(PronounSet), "Get", new Type[] { typeof(string) }); }
        [HarmonyPrepare]
        public static bool Prepare() { bool ok = Target() != null; OriginaisUtil.Log("prepare PosPronounSetGet alvo=" + (ok ? "ok" : "ausente")); return ok; }

        [HarmonyPriority(Priority.First)]
        [HarmonyPrefix]
        public static void Prefix(ref string __0)
        {
            try
            {
                if (!PosTexto.Pt() || string.IsNullOrEmpty(__0)) return;
                string r = PronomesPt.Traduz(__0);
                if (r != null) __0 = r;
            }
            catch (Exception) { }
        }
    }
}
