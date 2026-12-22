// QudPTBR 0.3.8a: verbos PT em campos do C# que usam regras do inglês (GameObject.GetVerb / Grammar.ThirdPerson acrescentam "s" ao infinitivo).
// API PRESUMIDA (validada por compilação/IL): GameObject.GetVerb(string Verb, bool PrependSpace, ...) [obsoleto, 6 parâmetros], GameObject.IsPlayer(), GameObject.IsPlural,
// Grammar.ThirdPerson(string word, bool PrependSpace). Só conjuga verbos da lista VerbosData (gerada do trabalho/); resto passa intacto. C# 5, tudo em try/catch.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using XRL.Language;
using XRL.World;

namespace QudPTBR
{
    // 0.3.8f: verbos de ataque/estado que o código do jogo passa em inglês (base) -> infinitivo PT; o Conjugador conjuga
    internal static class EnVerbos
    {
        internal static readonly Dictionary<string, string> Mapa = new Dictionary<string, string>
        {
            { "are", "ser" },
            { "have", "ter" },
            { "hit", "acertar" },
            { "fail", "falhar" },
            { "begin", "começar" },
            { "explode", "explodir" },
            { "disappear", "desaparecer" },
            { "start", "começar" },
            { "appear", "aparecer" },
            { "try", "tentar" },
            { "drop", "largar" },
            { "take", "pegar" },
            { "share", "compartilhar" },
            { "resist", "resistir" },
            { "pass", "passar" },
            { "fall", "cair" },
            { "seem", "parecer" },
            { "teach", "ensinar" },
            { "realize", "perceber" },
            { "emit", "emitir" },
            { "emerge", "emergir" },
            { "stop", "parar" },
            { "miss", "errar" },
            { "need", "precisar" },
            { "destroy", "destruir" },
            { "say", "dizer" },
            { "harvest", "colher" },
            { "lock", "trancar" },
            { "lose", "perder" },
            { "gain", "ganhar" },
            { "roll", "rolar" },
            { "dodge", "esquivar" },
            { "return", "voltar" },
            { "toss", "jogar" },
            { "press", "pressionar" },
            { "shake", "sacudir" },
            { "burrow", "escavar" },
            { "look", "olhar" },
            { "release", "soltar" },
            { "push", "empurrar" },
            { "wander", "vagar" },
            { "assume", "assumir" },
            { "vibrate", "vibrar" },
            { "charge", "carregar" },
            { "teleport", "teletransportar" },
            { "grasp", "agarrar" },
            { "project", "projetar" },
            { "implode", "implodir" },
            { "detonate", "detonar" },
            { "activate", "ativar" },
            { "crumble", "desmoronar" },
            { "wound", "ferir" },
            { "disorient", "desorientar" },
            { "reflect", "refletir" },
            { "swipe", "golpear" },
            { "overheat", "superaquecer" },
            { "heal", "curar" },
            { "cure", "curar" },
            { "die", "morrer" },
            { "detach", "soltar" },
            { "chirp", "piar" },
            { "exit", "sair" },
            { "wake", "acordar" },
            { "snore", "roncar" },
            { "flush", "corar" },
            { "deal", "causar" },
            { "feel", "sentir" },
            { "spark", "faiscar" },
            { "buzz", "zumbir" },
            { "shift", "mudar" },
            { "waver", "vacilar" },
            { "rust", "enferrujar" },
            { "submerge", "submergir" },
            { "enter", "entrar" },
            { "lack", "faltar" },
            { "reappear", "reaparecer" },
            { "enable", "ativar" },
            { "disable", "desativar" },
            { "collect", "coletar" },
            { "collide", "colidir" },
            { "metabolize", "metabolizar" },
            { "apply", "aplicar" },
            { "ignore", "ignorar" },
            { "refuse", "recusar" },
            { "blink", "piscar" },
            { "swoop", "mergulhar" },
            { "filch", "surrupiar" },
            { "strike", "atingir" },
            { "yell", "gritar" },
            { "snag", "fisgar" },
            { "descend", "descer" },
            { "step", "pisar" },
            { "vomit", "vomitar" },
            { "get", "obter" },
            { "grant", "conceder" },
            { "receive", "receber" },
            { "consume", "consumir" },
            { "butcher", "esquartejar" },
            { "rip", "rasgar" },
            { "shear", "tosquiar" },
            { "inject", "injetar" },
            { "cost", "custar" },
            { "read", "ler" },
            { "collapse", "desabar" },
            { "reclaim", "recuperar" },
            { "open", "abrir" },
            { "blow", "soprar" },
            { "spew", "cuspir" },
            { "determine", "determinar" },
            { "arrive", "chegar" },
            { "leak", "vazar" },
            { "beep", "apitar" },
            { "flash", "piscar" },
            { "weigh", "pesar" },
            { "disintegrate", "desintegrar" },
            { "dematerialize", "desmaterializar" },
            { "swap", "trocar" },
            { "bandage", "enfaixar" },
            { "eat", "comer" },
            { "destabilize", "desestabilizar" },
            { "cool", "esfriar" },
            { "click", "estalar" },
            { "shatter", "estilhaçar" },
            { "manage", "conseguir" },
            { "remove", "remover" },
            { "match", "combinar" },
            { "add", "adicionar" },
            { "penetrate", "penetrar" },
            { "flinch", "recuar" },
            { "beat", "bater" },
            { "dim", "escurecer" },
            { "brighten", "clarear" },
            { "atomize", "atomizar" },
            { "recombine", "recombinar" },
            { "materialize", "materializar" },
            { "infiltrate", "infiltrar" },
            { "flicker", "tremeluzir" },
            { "cleave", "fender" },
            { "attempt", "tentar" },
            { "make", "fazer" },
            { "camp", "acampar" },
            { "dive", "mergulhar" },
            { "swim", "nadar" },
            { "invoke", "invocar" },
            { "sunder", "rachar" },
            { "blur", "borrar" },
            { "multiply", "multiplicar" },
            { "discharge", "descarregar" },
            { "evade", "evadir" },
            { "flip", "virar" },
            { "ask", "perguntar" },
            { "identify", "identificar" },
            { "slash", "cortar" },
            { "pierce", "perfurar" },
            { "block", "bloquear" },
            { "kill", "matar" },
            { "stab", "esfaquear" },
            { "bite", "morder" },
            { "punch", "socar" },
            { "kick", "chutar" },
            { "claw", "arranhar" },
            { "smash", "esmagar" },
            { "crush", "esmagar" },
            { "bash", "golpear" },
            { "chop", "talhar" },
            { "cut", "cortar" },
            { "slice", "fatiar" }
        };
    }

    internal static class PosVerbosUtil
    {
        internal static bool Conhece(string v)
        {
            try
            {
                if (string.IsNullOrEmpty(v) || !PosTexto.Pt()) return false;
                string l = v.Trim().ToLowerInvariant();
                return VerbosData.Infinitivos.Contains(l) || EnVerbos.Mapa.ContainsKey(l);
            }
            catch (Exception) { return false; }
        }
    }

    // 0.3.8f: plural PT só para adjunctNoun conhecidos (lista fechada gerada de trabalho/): "par" -> "pares". Não toca o Grammar.Pluralize para outras palavras.
    [HarmonyPatch]
    public static class PosPluralAdjunto
    {
        [HarmonyTargetMethod]
        public static MethodBase Target() { return AccessTools.Method(typeof(Grammar), "Pluralize", new Type[] { typeof(string) }); }
        [HarmonyPrepare]
        public static bool Prepare() { bool ok = Target() != null; OriginaisUtil.Log("prepare PosPluralAdjunto alvo=" + (ok ? "ok" : "ausente")); return ok; }

        [HarmonyPriority(Priority.First)]
        [HarmonyPrefix]
        public static bool Prefix(string word, ref string __result)
        {
            try
            {
                if (string.IsNullOrEmpty(word) || !PosTexto.Pt()) return true;
                string l = word.Trim().ToLowerInvariant();
                if (!VerbosData.Adjuntos.Contains(l)) return true;
                string p = Gramatica.Plural(l);
                if (char.IsUpper(word.Trim()[0]) && p.Length > 0) p = char.ToUpperInvariant(p[0]) + p.Substring(1);
                __result = p;
                return false;
            }
            catch (Exception) { return true; }
        }
    }

    [HarmonyPatch]
    public static class PosGetVerb
    {
        [HarmonyTargetMethod]
        public static MethodBase Target()
        {
            foreach (MethodInfo m in typeof(GameObject).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                if (m.Name == "GetVerb") return m;
            return null;
        }
        [HarmonyPrepare]
        public static bool Prepare() { bool ok = Target() != null; OriginaisUtil.Log("prepare PosGetVerb alvo=" + (ok ? "ok" : "ausente")); return ok; }

        [HarmonyPriority(Priority.First)]
        [HarmonyPrefix]
        public static bool Prefix(GameObject __instance, string Verb, bool PrependSpace, ref string __result)
        {
            try
            {
                if (!PosVerbosUtil.Conhece(Verb)) return true;
                bool plural = __instance != null && !__instance.IsPlayer() && __instance.IsPlural;
                __result = (PrependSpace ? " " : "") + Conjugador.Conjugar(Verb, plural);
                return false;
            }
            catch (Exception) { return true; }
        }
    }

    [HarmonyPatch]
    public static class PosThirdPerson
    {
        [HarmonyTargetMethod]
        public static MethodBase Target() { return AccessTools.Method(typeof(Grammar), "ThirdPerson", new Type[] { typeof(string), typeof(bool) }); }
        [HarmonyPrepare]
        public static bool Prepare() { bool ok = Target() != null; OriginaisUtil.Log("prepare PosThirdPerson alvo=" + (ok ? "ok" : "ausente")); return ok; }

        [HarmonyPriority(Priority.First)]
        [HarmonyPrefix]
        public static bool Prefix(string word, bool PrependSpace, ref string __result)
        {
            try
            {
                if (!PosVerbosUtil.Conhece(word)) return true;
                __result = (PrependSpace ? " " : "") + Conjugador.Conjugar(word, false);
                return false;
            }
            catch (Exception) { return true; }
        }
    }
}
