// QudPTBR Lote 4: replacers e pós-processadores que faltavam (histórias, regras, criaturas).
// API PRESUMIDA (assinaturas confirmadas por reflexão na DLL e no XML do jogo, mas NUNCA executadas aqui):
//   - o argumento "#x" do template chega como 3º parâmetro do método: (Context, GameObject, GameObject | string | bool). Mesmas assinaturas das versões inglesas.
//   - [VariablePostProcessor("chave", ...)] static void X(VariableContext Context) altera Context.Value (StringBuilder). Mesmo construtor (params string[]) do VariableReplacer.
//   - chaves múltiplas no mesmo atributo: [VariableReplacer("a","b")] (construtor params string[], confirmado por reflexão).
// Compilou localmente com csc contra Assembly-CSharp.dll (ferramentas/checar_cs.ps1). Tudo com try/catch.
using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using XRL;
using XRL.World;
using XRL.World.Text.Attributes;
using XRL.World.Text.Delegates;

namespace QudPTBR
{
    [HasVariableReplacer(Lang = "pt-BR", Override = true)]
    public static class GramaticaExtra
    {
        static string Ctr(string prep, string art) { return prep == null ? art : GramaticaNomes.Contrair(prep, art); }

        // ---------------- Doesly / ternaryVerb / verbo vindo de variável ----------------
        // =obj.Doesly:gentilmente:sacudir=  ->  "O guarda sacode gentilmente"
        [VariableReplacer("doesly", "didly", Capitalization = true)]
        public static string Doesly(VariableContext Context, GameObject Object) { return Cap.Do(Context, DeslyRaw(Context, Object, true)); }

        // =obj.Doesly.if:adv:verbo#bool=  (bool falso: sem advérbio, o verbo é o 2º parâmetro)
        [VariableReplacer("doesly.if", "didly.if", Capitalization = true)]
        public static string DeslyIf(VariableContext Context, GameObject Object, bool Condition) { return Cap.Do(Context, DeslyRaw(Context, Object, Condition)); }

        static string DeslyRaw(VariableContext Context, GameObject Object, bool adv)
        {
            string v = "";
            try
            {
                string a = Context.GetParameter(0, "");
                v = Context.GetParameter(1, "");
                string nome = GramaticaNomes.Montar(Context, Object, false, null);
                if (string.IsNullOrEmpty(v)) return nome;
                string r = nome + " " + Conjugador.Conjugar(v, Object != null && Object.IsPlural);
                if (adv && !string.IsNullOrEmpty(a)) r += " " + a;
                return r;
            }
            catch (Exception) { return v ?? ""; }
        }

        // =obj.ternaryVerb#positivo:ganhar:perder=  -> verbo conjugado, 1º parâmetro se verdadeiro, 2º se falso
        [VariableReplacer("ternaryVerb")]
        public static string TernaryVerb(VariableContext Context, GameObject Object, bool Positive)
        {
            string v = "";
            try
            {
                v = Context.GetParameter(Positive ? 0 : 1, "");
                if (string.IsNullOrEmpty(v)) return "";
                return Conjugador.Conjugar(v, Object != null && Object.IsPlural);
            }
            catch (Exception) { return v ?? ""; }
        }

        // =obj.verb#variavel=  (verbo em infinitivo guardado numa variável de texto)
        [VariableReplacer("verb")]
        public static string VerbFromString(VariableContext Context, GameObject Object, string Verb)
        {
            try
            {
                if (string.IsNullOrEmpty(Verb)) return "";
                return Conjugador.Conjugar(Verb, Object != null && Object.IsPlural);
            }
            catch (Exception) { return Verb ?? ""; }
        }

        // =obj.Does#variavel=  -> "O guarda acerta"
        [VariableReplacer("does", "did", Capitalization = true)]
        public static string DoesFromString(VariableContext Context, GameObject Object, string Verb) { return Cap.Do(Context, DoesFromString_Raw(Context, Object, Verb)); }
        static string DoesFromString_Raw(VariableContext Context, GameObject Object, string Verb)
        {
            string nome = "";
            try
            {
                nome = GramaticaNomes.Montar(Context, Object, false, null);
                if (string.IsNullOrEmpty(Verb)) return nome;
                return nome + " " + Conjugador.Conjugar(Verb, Object != null && Object.IsPlural);
            }
            catch (Exception) { return nome; }
        }

        // =verbo.thirdPerson=  (string em infinitivo -> 3ª pessoa do singular)
        [VariableReplacer("thirdPerson", Capitalization = true)]
        public static string ThirdPerson(VariableContext Context, string Verb)
        {
            try { return Cap.Do(Context, string.IsNullOrEmpty(Verb) ? "" : Conjugador.Conjugar(Verb, false)); }
            catch (Exception) { return Verb ?? ""; }
        }

        // =verbo.pastTense=  (infinitivo -> pretérito perfeito, 3ª pessoa do singular)
        [VariableReplacer("pastTense")]
        public static string PastTense(VariableContext Context, string Verb)
        {
            try { return Preterito(Verb); }
            catch (Exception) { return Verb ?? ""; }
        }

        static readonly Dictionary<string, string> PretIrreg = new Dictionary<string, string>
        {
            { "ser", "foi" }, { "ir", "foi" }, { "ter", "teve" }, { "estar", "esteve" }, { "fazer", "fez" }, { "ver", "viu" },
            { "vir", "veio" }, { "pôr", "pôs" }, { "por", "pôs" }, { "poder", "pôde" }, { "dizer", "disse" }, { "dar", "deu" },
            { "querer", "quis" }, { "saber", "soube" }, { "trazer", "trouxe" }, { "haver", "houve" }, { "ler", "leu" }
        };

        static string Preterito(string v)
        {
            if (string.IsNullOrEmpty(v)) return "";
            string f = v.Trim();
            int sp = f.IndexOf(' ');
            string w = sp < 0 ? f : f.Substring(0, sp);
            string resto = sp < 0 ? "" : f.Substring(sp);
            string l = w.ToLowerInvariant();
            string r;
            if (PretIrreg.TryGetValue(l, out r)) return r + resto;
            if (l.EndsWith("ar", StringComparison.Ordinal)) r = w.Substring(0, w.Length - 2) + "ou";
            else if (l.EndsWith("er", StringComparison.Ordinal)) r = w.Substring(0, w.Length - 2) + "eu";
            else if (l.EndsWith("ir", StringComparison.Ordinal)) r = w.Substring(0, w.Length - 2) + "iu";
            else r = w;
            return r + resto;
        }

        // ---------------- "esta criatura", este/aquele ----------------
        [VariableReplacer("thisCreature", "this.creature", Capitalization = true)]
        public static string ThisCreature(VariableContext Context, GameObject Object) { return Cap.Do(Context, ThisCreature_Raw(Object)); }
        static string ThisCreature_Raw(GameObject o)
        {
            try
            {
                if (o == The.Player) return "você";
                return o != null && o.IsPlural ? "estas criaturas" : "esta criatura";
            }
            catch (Exception) { return "esta criatura"; }
        }

        [VariableReplacer("this", "indicativeProximal", Capitalization = true)]
        public static string This(VariableContext Context, GameObject Object) { return Cap.Do(Context, Dem(Object, "est")); }

        [VariableReplacer("that", "indicativeDistal", Capitalization = true)]
        public static string That(VariableContext Context, GameObject Object) { return Cap.Do(Context, Dem(Object, "aquel")); }

        static string Dem(GameObject o, string raiz)
        {
            try
            {
                string p = GramaticaPronomes.Pron(o);
                if (p == "você") return "você";
                string suf = p == "ela" ? "a" : p == "eles" ? "es" : p == "elas" ? "as" : "e";
                return raiz + suf;
            }
            catch (Exception) { return raiz + "e"; }
        }

        // ---------------- possessivo de nome: "do guarda", "de Mehmet", "de você" ----------------
        // Escreva DEPOIS do substantivo: "a mente =subject.the.name's=". (Em português: de + artigo + nome.)
        [VariableReplacer("the.name's", "name's", "t's", Capitalization = true)]
        public static string NamePoss(VariableContext Context, GameObject Object) { return Cap.Do(Context, GramaticaNomes.Montar(Context, Object, false, "de")); }

        [VariableReplacer("a.name's", "an's", Capitalization = true)]
        public static string NamePossIndef(VariableContext Context, GameObject Object) { return Cap.Do(Context, GramaticaNomes.Montar(Context, Object, true, "de")); }

        // ---------------- possessivo + item ----------------
        // =dono.the.name's.item#item=  ->  "a lança do guarda" / "sua lança" (dono = jogador)
        [VariableReplacer("the.name's.item", "possessive.item", Capitalization = true)]
        public static string NameItem(VariableContext Context, GameObject Object, GameObject Item) { return Cap.Do(Context, ItemPoss(Context, Object, Item, null, 0)); }

        [VariableReplacer("the.name's.item", "possessive.item", Capitalization = true)]
        public static string NameItemStr(VariableContext Context, GameObject Object, string Item) { return Cap.Do(Context, ItemPoss(Context, Object, null, Item, 0)); }

        [VariableReplacer("a.name's.item", Capitalization = true)]
        public static string NameItemIndef(VariableContext Context, GameObject Object, GameObject Item) { return Cap.Do(Context, ItemPoss(Context, Object, Item, null, 1)); }

        [VariableReplacer("a.name's.item", Capitalization = true)]
        public static string NameItemIndefStr(VariableContext Context, GameObject Object, string Item) { return Cap.Do(Context, ItemPoss(Context, Object, null, Item, 1)); }

        // =dono.its.item#item=  ->  "a lança dele" / "sua lança"
        [VariableReplacer("its.item", "its", "its_", Capitalization = true)]
        public static string ItsItem(VariableContext Context, GameObject Object, GameObject Item) { return Cap.Do(Context, ItemPoss(Context, Object, Item, null, 2)); }

        [VariableReplacer("possessive", "poss", Capitalization = true)]
        public static string PossItem(VariableContext Context, GameObject Object, GameObject Item) { return Cap.Do(Context, ItemPoss(Context, Object, Item, null, 2)); }

        [VariableReplacer("possessive", "poss", Capitalization = true)]
        public static string PossItemStr(VariableContext Context, GameObject Object, string Item) { return Cap.Do(Context, ItemPoss(Context, Object, null, Item, 2)); }

        // partes do corpo/palavras soltas que o jogo passa em inglês: noun|fem|plural
        static readonly Dictionary<string, string> Partes = new Dictionary<string, string>
        {
            { "back", "costas|1|1" }, { "head", "cabeça|1|0" }, { "hand", "mão|1|0" }, { "hands", "mãos|1|1" }, { "arm", "braço|0|0" },
            { "arms", "braços|0|1" }, { "leg", "perna|1|0" }, { "legs", "pernas|1|1" }, { "foot", "pé|0|0" }, { "feet", "pés|0|1" },
            { "face", "rosto|0|0" }, { "body", "corpo|0|0" }, { "weapon", "arma|1|0" }, { "object", "objeto|0|0" }, { "item", "item|0|0" }
        };

        // modo 0 = "o X do dono"; 1 = "um X do dono"; 2 = "o X dele/dela" (pronome). Parâmetros opcionais de/em/a/por contraem o artigo.
        static string ItemPoss(VariableContext C, GameObject owner, GameObject item, string itemStr, int mode)
        {
            string noun = "";
            try
            {
                string prep = null;
                foreach (string p in new string[] { "de", "em", "a", "por" }) { if (C.HasParameter(p)) { prep = p; break; } }
                bool fem, pl, proper = false;
                if (item != null)
                {
                    noun = GramaticaNomes.NomeExibicao(C, item);
                    fem = Gramatica.Feminino(Gramatica.NomeLimpo(item));
                    pl = item.IsPlural;
                    proper = item.HasProperName || (item.Count > 1 && !pl);
                }
                else
                {
                    string s = itemStr ?? "";
                    string e;
                    if (Partes.TryGetValue(s.ToLowerInvariant(), out e))
                    {
                        string[] q = e.Split('|'); noun = q[0]; fem = q[1] == "1"; pl = q[2] == "1";
                    }
                    else { noun = s; fem = Gramatica.Feminino(Gramatica.Limpa(s)); pl = false; }
                }
                if (string.IsNullOrEmpty(noun)) return "";
                if (proper || owner == null) return prep == null ? noun : prep + " " + noun;
                if (owner == The.Player)
                {
                    string sp = (fem ? "sua" : "seu") + (pl ? "s" : "");
                    return prep == null ? sp + " " + noun : prep + " " + sp + " " + noun;
                }
                string art = Gramatica.Artigo(fem, pl, mode == 1);
                string head = Ctr(prep, art) + " " + noun;
                if (mode == 2) return head + " " + GramaticaVerbos.Possessive(C, owner);
                return head + " " + GramaticaNomes.Montar(C, owner, false, "de");
            }
            catch (Exception) { return noun; }
        }

        // ---------------- números / artigos / plural de strings ----------------
        // =n.a.number= -> "8" (o inglês põe "a/an" antes do número; em PT fica só o número)
        [VariableReplacer("a.number")]
        public static string ANumber(VariableContext Context, int Number) { return Number.ToString(); }

        // =n.cardinal.things:dracma= -> "10 dracmas" (algarismos; o jogo escreveria o número por extenso)
        [VariableReplacer("cardinal.things", Capitalization = true)]
        public static string CardinalThingsInt(VariableContext Context, int Number) { return Cap.Do(Context, CardThings(Context, Number)); }

        [VariableReplacer("cardinal.things", Capitalization = true)]
        public static string CardinalThingsLong(VariableContext Context, long Number) { return Cap.Do(Context, CardThings(Context, Number)); }

        static string CardThings(VariableContext Context, long n)
        {
            string a = "";
            try
            {
                a = Context.GetParameter(0, "");
                string b = Context.GetParameter(1, null);
                return n + " " + (n == 1 ? a : (b ?? Gramatica.Plural(a)));
            }
            catch (Exception) { return n.ToString(); }
        }

        // =obj.an= / =obj.an:withTitles=  -> "um guarda" (mesmo que a.name)
        [VariableReplacer("an", Capitalization = true)]
        public static string An(VariableContext Context, GameObject Object) { return Cap.Do(Context, GramaticaNomes.Montar(Context, Object, true, null)); }

        [VariableReplacer("an", Capitalization = true)]
        public static string AnStr(VariableContext Context, string Text)
        {
            try
            {
                if (string.IsNullOrEmpty(Text)) return "";
                return Cap.Do(Context, Gramatica.Artigo(Gramatica.Feminino(Gramatica.Limpa(Text)), false, true) + " " + Text);
            }
            catch (Exception) { return Text ?? ""; }
        }

        // =obj.the.basename= -> artigo + nome-base ("a espada")
        [VariableReplacer("the.basename", Capitalization = true)]
        public static string TheBaseName(VariableContext Context, GameObject Object)
        {
            string nome = "";
            try
            {
                if (Object == null) return "";
                if (Object == The.Player) return Cap.Do(Context, "você");
                nome = Object.BaseDisplayName ?? "";
                if (Object.HasProperName) return Cap.Do(Context, nome);
                string art = Gramatica.Artigo(Gramatica.Feminino(Gramatica.NomeLimpo(Object)), Object.IsPlural, false);
                return Cap.Do(Context, art + " " + nome);
            }
            catch (Exception) { return nome; }
        }

        // =obj.a.damage.source= -> "um guarda" / "você"
        [VariableReplacer("a.damage.source")]
        public static string ADamageSource(VariableContext Context, GameObject Object) { return GramaticaNomes.Montar(Context, Object, true, null); }

        // =obj.refname:withIndefiniteArticle= -> nome de referência (com artigo, se pedido)
        [VariableReplacer("refname", Capitalization = true)]
        public static string RefName(VariableContext Context, GameObject Object) { return Cap.Do(Context, Ref(Context, Object, null)); }

        [VariableReplacer("refname's", Capitalization = true)]
        public static string RefNamePoss(VariableContext Context, GameObject Object) { return Cap.Do(Context, Ref(Context, Object, "de")); }

        static string Ref(VariableContext Context, GameObject Object, string prep)
        {
            try
            {
                if (Object == null) return "";
                if (Context.HasParameter("withIndefiniteArticle")) return GramaticaNomes.Montar(Context, Object, true, prep);
                if (Context.HasParameter("withDefiniteArticle")) return GramaticaNomes.Montar(Context, Object, false, prep);
                string n = Object.ShortDisplayName;
                return prep == null ? n : prep + " " + n;
            }
            catch (Exception) { return ""; }
        }

        // =sujeito.pluralize.word:palavra= -> palavra no plural PT se o sujeito for plural (o motor usava Grammar.Pluralize inglês)
        [VariableReplacer("pluralize.word", Capitalization = true)]
        public static string PluralizeWord(VariableContext Context, GameObject Object)
        {
            string w = "";
            try
            {
                w = Context.GetParameter(0, "");
                return Cap.Do(Context, Object != null && Object.IsPlural ? Gramatica.Plural(w) : w);
            }
            catch (Exception) { return w ?? ""; }
        }

        // =palavra.pluralize= / =palavra.pluralize#n= (string)
        [VariableReplacer("pluralize", "plural", Capitalization = true)]
        public static string PluralizeStr(VariableContext Context, string Root)
        {
            try { return Cap.Do(Context, Gramatica.Plural(Root)); }
            catch (Exception) { return Root ?? ""; }
        }

        [VariableReplacer("pluralize", "plural")]
        public static string PluralizeStrN(VariableContext Context, string Root, int N)
        {
            try { return N == 1 ? Root : Gramatica.Plural(Root); }
            catch (Exception) { return Root ?? ""; }
        }

        // =obj.isPlural:plural:singular= (objeto)
        [VariableReplacer("isplural", "isPlural")]
        public static string IsPluralObj(VariableContext Context, GameObject Object)
        {
            try { return Object != null && Object.IsPlural ? Context.GetParameter(0, "") : Context.GetParameter(1, ""); }
            catch (Exception) { return ""; }
        }

        // =obj.a.shortname= -> "um guarda" (nome curto, com artigo indefinido)
        [VariableReplacer("a.short", "a.shortname", Capitalization = true)]
        public static string AShort(VariableContext Context, GameObject Object) { return Cap.Do(Context, GramaticaNomes.Montar(Context, Object, true, null)); }

        // =obj.the.or.a.name#bool=  (verdadeiro: definido; falso: indefinido)
        [VariableReplacer("the.or.a.name", Capitalization = true)]
        public static string TheOrAName(VariableContext Context, GameObject Object, bool Definite) { return Cap.Do(Context, GramaticaNomes.Montar(Context, Object, !Definite, null)); }

        // =obj.shortsingle's= / =obj.basename's=  -> "do guarda" (de + artigo + nome)
        [VariableReplacer("shortsingle's", "basename's", Capitalization = true)]
        public static string ShortPoss(VariableContext Context, GameObject Object) { return Cap.Do(Context, GramaticaNomes.Montar(Context, Object, false, "de")); }

        // ---------------- pós-processadores ----------------
        static readonly Regex Cores = new Regex(@"\{\{[^|{}]*\||\}\}|&[A-Za-z]|\^[A-Za-z]");

        // |article  ->  "um/uma" na frente do texto
        [VariablePostProcessor("article")]
        public static void ArticlePost(VariableContext Context)
        {
            try
            {
                string s = Context.Value.ToString();
                if (string.IsNullOrWhiteSpace(s)) return;
                string limpo = Gramatica.Limpa(s);
                string art = Gramatica.Artigo(Gramatica.Feminino(limpo), false, true);
                Context.Value.Insert(0, art + " ");
            }
            catch (Exception) { }
        }

        // |'s  ->  "de X" / "do X" (o texto vira complemento de um substantivo anterior)
        [VariablePostProcessor("'s", "makePossessive")]
        public static void PossessivePost(VariableContext Context)
        {
            try
            {
                string s = Context.Value.ToString();
                if (string.IsNullOrWhiteSpace(s)) return;
                int sp = s.IndexOf(' ');
                string w = sp < 0 ? s : s.Substring(0, sp);
                string c = GramaticaNomes.Contrair("de", w.ToLowerInvariant());
                Context.Value.Length = 0;
                if (c != "de " + w.ToLowerInvariant()) Context.Value.Append(c).Append(sp < 0 ? "" : s.Substring(sp));
                else Context.Value.Append("de ").Append(s);
            }
            catch (Exception) { }
        }

        // |pluralize  ->  plural de cada palavra até a primeira preposição
        [VariablePostProcessor("pluralize", "plural")]
        public static void PluralizePost(VariableContext Context)
        {
            try { PluralizeValue(Context); }
            catch (Exception) { }
        }

        [VariablePostProcessor("pluralize", "plural")]
        public static void PluralizePostN(VariableContext Context, int Number)
        {
            try { if (Number != 1) PluralizeValue(Context); }
            catch (Exception) { }
        }

        static void PluralizeValue(VariableContext Context)
        {
            string s = Context.Value.ToString();
            if (string.IsNullOrWhiteSpace(s)) return;
            string[] ws = s.Split(' ');
            for (int i = 0; i < ws.Length; i++)
            {
                string l = ws[i].ToLowerInvariant();
                if (l == "de" || l == "do" || l == "da" || l == "dos" || l == "das" || l == "em" || l == "com" || l == "para" || l == "sem") break;
                if (ws[i].Length > 2 && !l.EndsWith("s", StringComparison.Ordinal) && Cores.Replace(ws[i], "").Length > 2)
                    ws[i] = Gramatica.Plural(ws[i]);
            }
            Context.Value.Length = 0;
            Context.Value.Append(string.Join(" ", ws));
        }

        // |a.to.an  /  |scanForAn  : correção a/an do inglês; em PT não faz nada (evita "a espada" virar "an espada")
        [VariablePostProcessor("a.to.an", "scanForAn")]
        public static void AToAn(VariableContext Context) { }
    }
}
