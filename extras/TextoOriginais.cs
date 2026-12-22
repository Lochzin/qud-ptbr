// QudPTBR 0.3.0h - palavras criativas sublinhadas no texto + bloco flutuante "Original: <inglês>" ao passar o mouse.
// Só ativo em pt-BR. Tudo em try/catch; qualquer falha devolve o texto como estava. Log mínimo em QudPTBR-diag.txt.
//
// CONFIRMADO (metadados/IL do DLL + teste do gerente):
//   XRL.UI.UITextSkin: método não público SetTheText(ReadOnlySpan<char>) é por onde o texto vai ao TextMeshProUGUI (chama Sidebar.FormatToRTF);
//   campo privado _tmp : TMPro.TextMeshProUGUI; teste do dono: <u>, <color>, <b>, <i>, <mark> renderizam e <link=..> é consumida sem erro.
//   Unity.TextMeshPro.dll tem TMP_TextUtilities.FindIntersectingLink / IsIntersectingRectTransform e TMP_LinkInfo.GetLinkID().
//   O compilador de mods do jogo referencia os assemblies carregados (strings GetAssemblies/MetadataReference no DLL).
// PRESUMIDO (só o teste decide): que SetTheText deixe tmp.text legível e que reatribuir tmp.text não seja desfeito pelo jogo;
//   que FindIntersectingLink funcione com a malha atual; que Canvas.willRenderCanvases dispare todo quadro; posição do painel em overlay sem CanvasScaler.
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using XRL.UI;

namespace QudPTBR
{
    public static class TextoMarcador
    {
        static Regex _rx;
        static readonly Regex _tag = new Regex("<[^>]*>", RegexOptions.Compiled);
        static readonly Dictionary<string, string> _cache = new Dictionary<string, string>();

        static Regex Rx()
        {
            if (_rx != null) return _rx;
            List<string> ks = new List<string>(NomesData.PtParaEn.Keys);
            ks.Sort((a, b) => b.Length.CompareTo(a.Length));
            for (int i = 0; i < ks.Count; i++) ks[i] = Regex.Escape(ks[i]).Replace("\\ ", @"\s+").Replace("-", @"-\s*");
            _rx = new Regex(@"(?<![\p{L}\p{N}])(" + string.Join("|", ks.ToArray()) + @")(?![\p{L}\p{N}])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            return _rx;
        }

        static string Palavra(Match m)
        {
            string en;
            if (!NomesData.PtParaEn.TryGetValue(Regex.Replace(Regex.Replace(m.Value, @"-\s+", "-"), @"\s+", " ").ToLowerInvariant(), out en)) return m.Value;
            return "<u><link=\"" + en.Replace("\"", "") + "\">" + m.Value + "</link></u>";
        }

        // envolve as palavras criativas fora de tags; não mexe em texto que já tem <link=
        public static string Marcar(string s)
        {
            if (string.IsNullOrEmpty(s) || s.Length < 4 || s.IndexOf("<link=", StringComparison.Ordinal) >= 0) return s;
            string r;
            if (_cache.TryGetValue(s, out r)) return r;
            Regex rx = Rx();
            if (!rx.IsMatch(s)) r = s;
            else
            {
                StringBuilder sb = new StringBuilder();
                int pos = 0;
                foreach (Match t in _tag.Matches(s))
                {
                    if (t.Index > pos) sb.Append(rx.Replace(s.Substring(pos, t.Index - pos), Palavra));
                    sb.Append(t.Value);
                    pos = t.Index + t.Length;
                }
                if (pos < s.Length) sb.Append(rx.Replace(s.Substring(pos), Palavra));
                r = sb.ToString();
            }
            if (_cache.Count > 4000) _cache.Clear();
            _cache[s] = r;
            return r;
        }
    }

    public static class TextoHover
    {
        // Tamanho do bloco = escala do Canvas do texto sob o mouse x esta constante (ajuste aqui)
        public const float EscalaBloco = 0.85f;
        static readonly List<TMP_Text> _rastreados = new List<TMP_Text>();
        static bool _ligado, _modoB, _desligado;
        static int _erros, _eventos;
        static string _ultimo;
        static GameObject _painel; static RectTransform _bg; static TextMeshProUGUI _txt;
        static System.Reflection.PropertyInfo _isMouseCur, _isMousePos; static System.Reflection.MethodInfo _isRead; static bool _isTentado;

        const int Limite = 2000;
        static readonly List<TMP_Text> _vistos = new List<TMP_Text>();
        static readonly HashSet<int> _vistosIds = new HashSet<int>();
        static int _vi, _tardios;
        static readonly Regex _tagsRx = new Regex("<[^>]*>");
        static readonly Regex _espRx = new Regex(@"\s+");

        // ---- Rastreio dos 60 primeiros quadros de cada TMP marcado (0.3.1e) + tentativa de correção (regenerar malha nos quadros +1,+2,+5) ----
        class Traco { public TMP_Text t; public int ini; public string ultimo = ""; }
        static readonly Dictionary<int, Traco> _tracos = new Dictionary<int, Traco>();
        static readonly HashSet<int> _tracadosJa = new HashSet<int>();
        static int _linhasTraco;
        static readonly Dictionary<int, int> _ultimoInicio = new Dictionary<int, int>();

        static void LogTraco(string m) { if (_linhasTraco++ < 200) OriginaisUtil.Log(m); }

        static void IniciarTraco(TMP_Text t)
        {
            int id = t.GetInstanceID();
            if (_tracos.ContainsKey(id) || _linhasTraco >= 200) return;
            int ult;
            if (_ultimoInicio.TryGetValue(id, out ult) && Time.frameCount - ult < 120) return;   // TMP reciclado: novo traço a cada abertura (>120 quadros)
            _ultimoInicio[id] = Time.frameCount; _tracadosJa.Add(id);
            _tracos[id] = new Traco { t = t, ini = Time.frameCount };
            LogTraco("traco: inicio f=" + Time.frameCount + " tmp='" + t.name + "' pai='" + (t.transform.parent == null ? "" : t.transform.parent.name) + "'");
        }

        // escrita de texto em TMP rastreado: registra se veio com/sem <u> e a pilha
        public static void TracoEscrita(TMP_Text t, string via)
        {
            try
            {
                Traco tr;
                if (t == null || !_tracos.TryGetValue(t.GetInstanceID(), out tr)) return;
                string x = t.text ?? "";
                LogTraco("traco: escrita f=" + Time.frameCount + " (+" + (Time.frameCount - tr.ini) + ") via=" + via + " u=" + (x.IndexOf("<u>", StringComparison.Ordinal) >= 0) + " len=" + x.Length + " pilha=" + TextoDiag.Pilha());
            }
            catch { }
        }

        static void Rastrear()
        {
            if (_tracos.Count == 0) return;
            List<int> fim = null;
            foreach (KeyValuePair<int, Traco> kv in _tracos)
            {
                Traco tr = kv.Value; TMP_Text t = tr.t;
                int idade = Time.frameCount - tr.ini;
                if (t == null || idade > 60) { if (fim == null) fim = new List<int>(); fim.Add(kv.Key); continue; }
                try
                {
                    string x = t.text ?? "";
                    TMP_TextInfo ti = t.textInfo;
                    string est = "u=" + (x.IndexOf("<u>", StringComparison.Ordinal) >= 0) + " link=" + (x.IndexOf("<link=", StringComparison.Ordinal) >= 0) + " len=" + x.Length + " ativo=" + t.gameObject.activeInHierarchy + " links=" + (ti == null ? -1 : ti.linkCount) + " chars=" + (ti == null ? -1 : ti.characterCount);
                    if (est != tr.ultimo) { tr.ultimo = est; LogTraco("traco: f=" + Time.frameCount + " (+" + idade + ") " + est); }
                    // correção candidata: regenerar a malha 1, 2 e 5 quadros depois da marcação
                    if (idade == 1 || idade == 2 || idade == 5)
                    {
                        if (x.IndexOf("<link=", StringComparison.Ordinal) < 0) { string n2 = TextoMarcador.Marcar(x); if (n2 != x) { t.text = n2; LogTraco("traco: re-marcado f=" + Time.frameCount); } }
                        t.SetVerticesDirty(); t.SetLayoutDirty(); t.ForceMeshUpdate(true, true);
                    }
                }
                catch (Exception e) { LogTraco("traco: ERRO " + e.Message); }
            }
            if (fim != null) for (int i = 0; i < fim.Count; i++) _tracos.Remove(fim[i]);
        }

        static readonly HashSet<int> _fontesAquecidas = new HashSet<int>();

        // TextMeshPro desenha <u> com o glifo '_' da fonte; em fonte dinâmica ele pode faltar no atlas na 1ª geração da malha.
        // Devolve true se esta chamada ACABOU de aquecer uma fonte nova.
        public static bool PreAquecer(TMP_FontAsset f)
        {
            try
            {
                if (f == null || !_fontesAquecidas.Add(f.GetInstanceID())) return false;
                bool ok = false;
                try { ok = f.TryAddCharacters("_", false); } catch { }
                bool tem = false;
                try { tem = f.HasCharacter('_', true, true); } catch { }
                OriginaisUtil.Log("prewarm '_' fonte=" + f.name + " ok=" + ok + " tem=" + tem + " modo=" + f.atlasPopulationMode);
                return true;
            }
            catch (Exception e) { OriginaisUtil.Log("ERRO prewarm: " + e.Message); return false; }
        }

        public static void PreAquecerTodas()
        {
            try { TMP_FontAsset[] fs = Resources.FindObjectsOfTypeAll<TMP_FontAsset>(); for (int i = 0; i < fs.Length; i++) PreAquecer(fs[i]); }
            catch (Exception e) { OriginaisUtil.Log("ERRO prewarm todas: " + e.Message); }
        }

        static void Ligar()
        {
            if (_ligado || _desligado) return;
            _ligado = true; Canvas.willRenderCanvases += Tick;
            OriginaisUtil.Log("hover: Tick ligado (Canvas.willRenderCanvases)");
        }

        // todo TMP que passa por UITextSkin.SetTheText entra na lista de varredura (limite 600)
        public static void Visto(TMP_Text t)
        {
            try
            {
                if (_desligado || t == null) return;
                if (_vistosIds.Add(t.GetInstanceID())) _vistos.Add(t);
                if (_vistos.Count > 600)
                {
                    for (int i = 0; i < 100; i++) if (_vistos[i] != null) _vistosIds.Remove(_vistos[i].GetInstanceID());
                    _vistos.RemoveRange(0, 100);
                    _vistosIds.Clear(); for (int i = 0; i < _vistos.Count; i++) if (_vistos[i] != null) _vistosIds.Add(_vistos[i].GetInstanceID());
                }
                Ligar();
            }
            catch { }
        }

        static string Norm(string x) { return _espRx.Replace(_tagsRx.Replace(x ?? "", ""), "").ToLowerInvariant(); }

        // 40 TMPs por quadro: se o texto atual casa com a tabela e ainda não tem link, marca (e só se o texto já foi analisado pelo TMP, para não gravar texto velho)
        static void Varrer()
        {
            int n = Math.Min(10, _vistos.Count);
            for (int k = 0; k < n; k++)
            {
                if (_vistos.Count == 0) break;
                if (_vi >= _vistos.Count) _vi = 0;
                TMP_Text t = _vistos[_vi];
                if (t == null) { _vistos.RemoveAt(_vi); continue; }
                _vi++;
                try
                {
                    if (!t.gameObject.activeInHierarchy) continue;
                    string x = t.text;
                    string novo = TextoMarcador.Marcar(x);
                    if (novo == x) continue;
                    if (t.GetComponentInParent<TMP_InputField>() != null) continue;
                    string parsed = t.GetParsedText();
                    if (string.IsNullOrEmpty(parsed) || Norm(parsed) != Norm(x)) continue;   // texto ainda não analisado / velho: tenta no próximo ciclo
                    t.text = novo;
                    Registrar(t);
                    if (_tardios++ < 20) OriginaisUtil.Log("marcado TARDIO (varredura) tmp='" + t.name + "' pai='" + (t.transform.parent == null ? "" : t.transform.parent.name) + "' t=" + Time.unscaledTime.ToString("F2") + " fim=" + OriginaisUtil.Cut(novo));
                }
                catch (Exception e) { if (++_erros <= 5) OriginaisUtil.Log("ERRO varrer: " + e.Message); }
            }
        }
        public static void Registrar(TMP_Text t)
        {
            try
            {
                if (_desligado || t == null) return;
                IniciarTraco(t);
                int ix = _rastreados.LastIndexOf(t);
                if (ix >= 0) { if (ix != _rastreados.Count - 1) { _rastreados.RemoveAt(ix); _rastreados.Add(t); } }
                else
                {
                    _rastreados.Add(t);
                    if (_rastreados.Count > Limite)
                    {
                        _rastreados.RemoveAll(x => x == null);                 // 1º: mortos
                        if (_rastreados.Count > Limite) _rastreados.RemoveRange(0, _rastreados.Count - Limite); // 2º: os mais antigos
                    }
                }
                Ligar();
            }
            catch (Exception e) { OriginaisUtil.Log("ERRO registrar: " + e.Message); }
        }

        static bool Mouse(out Vector2 p)
        {
            p = Vector2.zero;
            try
            {
                if (!_isTentado)
                {
                    _isTentado = true;
                    Type m = Type.GetType("UnityEngine.InputSystem.Mouse, Unity.InputSystem");
                    if (m != null) { _isMouseCur = m.GetProperty("current"); _isMousePos = m.GetProperty("position"); }
                }
                if (_isMouseCur != null)
                {
                    object cur = _isMouseCur.GetValue(null, null);
                    if (cur != null)
                    {
                        object pos = _isMousePos.GetValue(cur, null);
                        if (_isRead == null) _isRead = pos.GetType().GetMethod("ReadValue", Type.EmptyTypes);
                        p = (Vector2)_isRead.Invoke(pos, null);
                        if (p != Vector2.zero) return true;
                    }
                }
            }
            catch { }
            try { Vector3 v = Input.mousePosition; p = new Vector2(v.x, v.y); return true; } catch { }
            return false;
        }

        static void Esconder() { try { if (_painel != null && _painel.activeSelf) _painel.SetActive(false); _ultimo = null; } catch { } }

        static float _proxDiag; static int _linhasDiag, _falhasHit;

        // true se 'a' é desenhado acima de 'b' (sortingOrder do Canvas raiz; depois caminho de irmãos na hierarquia)
        static bool Acima(TMP_Text a, TMP_Text b)
        {
            try
            {
                Canvas ca = a.canvas == null ? null : a.canvas.rootCanvas, cb = b.canvas == null ? null : b.canvas.rootCanvas;
                int oa = ca == null ? 0 : ca.sortingOrder, ob = cb == null ? 0 : cb.sortingOrder;
                if (oa != ob) return oa > ob;
                List<int> pa = Caminho(a.transform), pb = Caminho(b.transform);
                for (int i = 0; i < pa.Count && i < pb.Count; i++) if (pa[i] != pb[i]) return pa[i] > pb[i];
                return pa.Count > pb.Count;
            }
            catch { return false; }
        }
        static List<int> Caminho(Transform t)
        {
            List<int> l = new List<int>();
            while (t != null) { l.Add(t.GetSiblingIndex()); t = t.parent; }
            l.Reverse();
            return l;
        }

        static void DiagPeriodico(Vector2 mouse)
        {
            if (_linhasDiag >= 30 || Time.unscaledTime < _proxDiag) return;
            _proxDiag = Time.unscaledTime + 5f; _linhasDiag++;
            int vivos = 0, ativos = 0, comLink = 0;
            for (int i = 0; i < _rastreados.Count; i++)
            {
                TMP_Text t = _rastreados[i]; if (t == null) continue; vivos++;
                if (!t.gameObject.activeInHierarchy) continue; ativos++;
                TMP_TextInfo ti = t.textInfo; if (ti != null && ti.linkCount > 0) comLink++;
            }
            OriginaisUtil.Log("hover: diag registrados=" + _rastreados.Count + " vivos=" + vivos + " ativos=" + ativos + " comLink=" + comLink + " mouse=" + mouse.x + "," + mouse.y);
        }

        static void Tick()
        {
            try
            {
                if (_desligado) return;
                Rastrear();
                Vector2 mouse;
                if (!Mouse(out mouse)) { Esconder(); return; }
                DiagPeriodico(mouse);
                if (_rastreados.Count == 0) { Esconder(); return; }
                string achado = null; TMP_Text fonte = null;
                for (int i = _rastreados.Count - 1; i >= 0; i--)
                {
                    TMP_Text t = _rastreados[i];
                    if (t == null) { _rastreados.RemoveAt(i); continue; }
                    try
                    {
                        if (!t.gameObject.activeInHierarchy) continue;
                        TMP_TextInfo ti = t.textInfo;
                        if (ti == null || ti.linkCount == 0) continue;
                        Canvas c = t.canvas == null ? null : t.canvas.rootCanvas;
                        Camera cam = (c != null && c.renderMode != RenderMode.ScreenSpaceOverlay) ? c.worldCamera : null;
                        if (!TMP_TextUtilities.IsIntersectingRectTransform(t.rectTransform, mouse, cam)) continue;
                        string id = null;
                        if (!_modoB)
                        {
                            int li = -1;
                            try { li = TMP_TextUtilities.FindIntersectingLink(t, mouse, cam); }
                            catch (Exception e) { _modoB = true; OriginaisUtil.Log("ERRO FindIntersectingLink -> modo B: " + e.Message); }
                            if (li >= 0 && li < ti.linkCount) id = ti.linkInfo[li].GetLinkID();
                            else if (!_modoB && _falhasHit < 10)
                            {
                                _falhasHit++;
                                Rect r = t.rectTransform.rect;
                                OriginaisUtil.Log("hover: dentro do rect sem link '" + t.name + "' rect=" + r.width + "x" + r.height + " escala=" + t.transform.lossyScale.x + " cam=" + (cam == null ? "null" : cam.name) + " render=" + (c == null ? "?" : c.renderMode.ToString()) + " links=" + ti.linkCount + " mouse=" + mouse.x + "," + mouse.y);
                            }
                        }
                        if (_modoB)
                        {
                            List<string> ids = new List<string>();
                            for (int k = 0; k < ti.linkCount; k++) { string lid = ti.linkInfo[k].GetLinkID(); if (!ids.Contains(lid)) ids.Add(lid); }
                            id = string.Join("; ", ids.ToArray());
                        }
                        if (id != null && (fonte == null || Acima(t, fonte))) { achado = id; fonte = t; }   // vários TMPs sobrepostos: fica o de cima
                    }
                    catch (Exception e) { if (++_erros <= 5) OriginaisUtil.Log("ERRO tick item: " + e.Message); }
                }
                if (achado == null) { Esconder(); return; }
                if (achado != _ultimo || _painel == null || !_painel.activeSelf)
                {
                    if (_eventos++ < 20) OriginaisUtil.Log("hover: link=" + achado + " mouse=" + mouse.x + "," + mouse.y + " tmp='" + fonte.name + "'" + (_modoB ? " (modo B)" : ""));
                    Mostrar("Original: " + achado, fonte);
                    _ultimo = achado;
                }
                Posicionar(mouse);
            }
            catch (Exception e)
            {
                if (++_erros <= 5) OriginaisUtil.Log("ERRO tick: " + e.Message);
                if (_erros > 50) { _desligado = true; Canvas.willRenderCanvases -= Tick; }
            }
        }

        static RectTransform _txtRt;
        static float _quadro = 6f;      // espessura da moldura (px)
        static Image _fundo;

        static Image NovaImagem(string nome, Transform pai, Sprite sp, Color cor)
        {
            GameObject g = new GameObject(nome);
            g.transform.SetParent(pai, false);
            Image im = g.AddComponent<Image>();
            im.sprite = sp; im.color = cor; im.raycastTarget = false; im.preserveAspect = false;
            return im;
        }

        // moldura do JOGO: os 8 sprites de um ModelShark.TooltipStyle existente (cantos fixos, lados esticados). Devolve false se não houver.
        static bool MontarMolduraDoJogo(Transform pai)
        {
            try
            {
                ModelShark.TooltipStyle[] estilos = Resources.FindObjectsOfTypeAll<ModelShark.TooltipStyle>();
                ModelShark.TooltipStyle e = null;
                for (int i = 0; i < estilos.Length; i++)
                {
                    ModelShark.TooltipStyle c = estilos[i];
                    OriginaisUtil.Log("hover: estilo '" + c.name + "' tl=" + (c.topLeftCorner == null ? "-" : c.topLeftCorner.name + " " + c.topLeftCorner.rect.size) + " top=" + (c.topMiddle == null ? "-" : c.topMiddle.name + " " + c.topMiddle.rect.size));
                    if (e == null && c.topLeftCorner != null && c.topRightCorner != null && c.bottomLeftCorner != null && c.bottomRightCorner != null
                        && c.topMiddle != null && c.bottomMiddle != null && c.leftMiddle != null && c.rightMiddle != null) e = c;
                }
                if (e == null) return false;
                Color w = Color.white;
                Vector2 tl = e.topLeftCorner.rect.size, tr = e.topRightCorner.rect.size, bl = e.bottomLeftCorner.rect.size, br = e.bottomRightCorner.rect.size;
                Vector2 tm = e.topMiddle.rect.size, bm = e.bottomMiddle.rect.size, lm = e.leftMiddle.rect.size, rm = e.rightMiddle.rect.size;
                RectTransform r;
                r = NovaImagem("top", pai, e.topMiddle, w).rectTransform; r.anchorMin = new Vector2(0, 1); r.anchorMax = new Vector2(1, 1); r.pivot = new Vector2(0.5f, 1); r.offsetMin = new Vector2(tl.x, -tm.y); r.offsetMax = new Vector2(-tr.x, 0);
                r = NovaImagem("bottom", pai, e.bottomMiddle, w).rectTransform; r.anchorMin = new Vector2(0, 0); r.anchorMax = new Vector2(1, 0); r.pivot = new Vector2(0.5f, 0); r.offsetMin = new Vector2(bl.x, 0); r.offsetMax = new Vector2(-br.x, bm.y);
                r = NovaImagem("left", pai, e.leftMiddle, w).rectTransform; r.anchorMin = new Vector2(0, 0); r.anchorMax = new Vector2(0, 1); r.pivot = new Vector2(0, 0.5f); r.offsetMin = new Vector2(0, bl.y); r.offsetMax = new Vector2(lm.x, -tl.y);
                r = NovaImagem("right", pai, e.rightMiddle, w).rectTransform; r.anchorMin = new Vector2(1, 0); r.anchorMax = new Vector2(1, 1); r.pivot = new Vector2(1, 0.5f); r.offsetMin = new Vector2(-rm.x, br.y); r.offsetMax = new Vector2(0, -tr.y);
                r = NovaImagem("tl", pai, e.topLeftCorner, w).rectTransform; r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 1); r.sizeDelta = tl; r.anchoredPosition = Vector2.zero;
                r = NovaImagem("tr", pai, e.topRightCorner, w).rectTransform; r.anchorMin = r.anchorMax = r.pivot = new Vector2(1, 1); r.sizeDelta = tr; r.anchoredPosition = Vector2.zero;
                r = NovaImagem("bl", pai, e.bottomLeftCorner, w).rectTransform; r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 0); r.sizeDelta = bl; r.anchoredPosition = Vector2.zero;
                r = NovaImagem("br", pai, e.bottomRightCorner, w).rectTransform; r.anchorMin = r.anchorMax = r.pivot = new Vector2(1, 0); r.sizeDelta = br; r.anchoredPosition = Vector2.zero;
                _quadro = Mathf.Max(tm.y, bm.y, lm.x, rm.x, Mathf.Max(tl.x, tl.y) * 0.5f);
                OriginaisUtil.Log("hover: moldura do jogo usada (estilo '" + e.name + "') quadro=" + _quadro);
                return true;
            }
            catch (Exception ex) { OriginaisUtil.Log("ERRO moldura do jogo: " + ex.Message); return false; }
        }

        // imitação: borda de 2px com 4 Images + cantos marcados
        static void MontarMolduraSimples(Transform pai)
        {
            Color bc = new Color(0.55f, 0.66f, 0.66f, 1f);
            RectTransform r;
            r = NovaImagem("b_top", pai, null, bc).rectTransform; r.anchorMin = new Vector2(0, 1); r.anchorMax = new Vector2(1, 1); r.pivot = new Vector2(0.5f, 1); r.offsetMin = new Vector2(0, -2); r.offsetMax = Vector2.zero;
            r = NovaImagem("b_bot", pai, null, bc).rectTransform; r.anchorMin = new Vector2(0, 0); r.anchorMax = new Vector2(1, 0); r.pivot = new Vector2(0.5f, 0); r.offsetMin = Vector2.zero; r.offsetMax = new Vector2(0, 2);
            r = NovaImagem("b_l", pai, null, bc).rectTransform; r.anchorMin = new Vector2(0, 0); r.anchorMax = new Vector2(0, 1); r.pivot = new Vector2(0, 0.5f); r.offsetMin = Vector2.zero; r.offsetMax = new Vector2(2, 0);
            r = NovaImagem("b_r", pai, null, bc).rectTransform; r.anchorMin = new Vector2(1, 0); r.anchorMax = new Vector2(1, 1); r.pivot = new Vector2(1, 0.5f); r.offsetMin = new Vector2(-2, 0); r.offsetMax = Vector2.zero;
            Vector2[] ac = { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 0), new Vector2(1, 1) };
            for (int i = 0; i < 4; i++) { r = NovaImagem("b_c" + i, pai, null, bc).rectTransform; r.anchorMin = r.anchorMax = r.pivot = ac[i]; r.sizeDelta = new Vector2(6, 6); r.anchoredPosition = Vector2.zero; }
            _quadro = 6f;
        }

        static void Mostrar(string texto, TMP_Text fonte)
        {
            if (_painel == null)
            {
                _painel = new GameObject("QudPTBR_Tip");
                UnityEngine.Object.DontDestroyOnLoad(_painel);
                Canvas cv = _painel.AddComponent<Canvas>();
                cv.renderMode = RenderMode.ScreenSpaceOverlay;
                cv.sortingOrder = 32000;
                GameObject bg = new GameObject("bg");
                bg.transform.SetParent(_painel.transform, false);
                _bg = bg.AddComponent<RectTransform>();
                _bg.pivot = new Vector2(0f, 1f);
                _bg.anchorMin = _bg.anchorMax = new Vector2(0f, 0f);
                _fundo = NovaImagem("fundo", bg.transform, null, new Color(0.02f, 0.165f, 0.173f, 1f)); // azul-petróleo ~#052a2c (imitação)
                _fundo.rectTransform.anchorMin = Vector2.zero; _fundo.rectTransform.anchorMax = Vector2.one; _fundo.rectTransform.offsetMin = _fundo.rectTransform.offsetMax = Vector2.zero;
                if (!MontarMolduraDoJogo(bg.transform)) { MontarMolduraSimples(bg.transform); OriginaisUtil.Log("hover: sem TooltipStyle utilizável; moldura simples (imitação)"); }
                GameObject tx = new GameObject("txt");
                tx.transform.SetParent(bg.transform, false);
                _txt = tx.AddComponent<TextMeshProUGUI>();
                _txt.raycastTarget = false;
                _txt.richText = true;
                _txtRt = _txt.rectTransform;
                _txtRt.anchorMin = Vector2.zero; _txtRt.anchorMax = Vector2.one;
                OriginaisUtil.Log("hover: painel criado");
            }
            // mesma fonte / material / tamanho do texto sob o mouse
            if (fonte != null)
            {
                if (fonte.font != null) _txt.font = fonte.font;
                try { if (fonte.fontSharedMaterial != null) _txt.fontSharedMaterial = fonte.fontSharedMaterial; } catch { }
                _txt.fontSize = fonte.fontSize;
                _txt.fontStyle = fonte.fontStyle;
            }
            _txt.color = new Color(0.694f, 0.788f, 0.765f, 1f); // cor padrão do texto do jogo (&y, #b1c9c3)
            _txt.text = texto;
            Vector2 pref = _txt.GetPreferredValues(texto);
            float pad = _quadro + Mathf.Round(_txt.fontSize * 0.6f);   // moldura + 1 caractere
            float padV = _quadro + Mathf.Round(_txt.fontSize * 0.3f);
            _txtRt.offsetMin = new Vector2(pad, padV); _txtRt.offsetMax = new Vector2(-pad, -padV);
            _bg.sizeDelta = new Vector2(pref.x + 2f * pad, pref.y + 2f * padV);
            float esc = 1f;
            try { if (fonte != null) esc = Mathf.Max(0.1f, fonte.transform.lossyScale.x) * EscalaBloco; } catch { }   // herda a escala do Canvas do texto sob o mouse
            _escala = esc;
            _bg.localScale = new Vector3(esc, esc, 1f);
            _painel.SetActive(true);
        }

        static float _escala = 1f;

        static void Posicionar(Vector2 mouse)
        {
            if (_bg == null) return;
            Vector2 s = _bg.sizeDelta * _escala;
            float x = Mathf.Clamp(mouse.x + 16f, 0f, Mathf.Max(0f, Screen.width - s.x));
            float y = Mathf.Clamp(mouse.y - 12f, Mathf.Min(s.y, Screen.height), Screen.height);
            _bg.position = new Vector3(x, y, 0f);
        }
    }

    [HarmonyPatch]
    public static class TextoSetTheText
    {
        static int _n;
        static bool _busy; // anti-recursão
        static System.Reflection.FieldInfo _campo;
        [HarmonyTargetMethod] public static System.Reflection.MethodBase Target() { return AccessTools.Method(typeof(UITextSkin), "SetTheText"); }
        // 0.3.8h: Apply() (corrigido por PosSetTheText) regrava o TMP sem passar pelo setter text e apagava a marcação: remarca depois dele
        [HarmonyTargetMethods]
        public static System.Collections.Generic.IEnumerable<System.Reflection.MethodBase> Alvos()
        {
            System.Reflection.MethodBase a = Target();
            if (a != null) yield return a;
            System.Reflection.MethodBase b = AccessTools.Method(typeof(UITextSkin), "Apply");
            if (b != null) yield return b;
        }
        [HarmonyPrepare]
        public static bool Prepare()
        {
            try
            {
                _campo = AccessTools.Field(typeof(UITextSkin), "_tmp");
                bool ok = Target() != null && _campo != null && typeof(TMP_Text).IsAssignableFrom(_campo.FieldType);
                OriginaisUtil.Log("prepare TextoSetTheText alvo=" + (ok ? "ok" : "ausente") + " campo=" + (_campo == null ? "null" : _campo.FieldType.Name));
                return ok;
            }
            catch (Exception e) { OriginaisUtil.Log("ERRO prepare TextoSetTheText: " + e.Message); return false; }
        }
        // sem parâmetros do original (o span é ref struct): só __instance
        [HarmonyPriority(Priority.Last)]
        [HarmonyPostfix]
        public static void Postfix(UITextSkin __instance)
        {
            if (_busy) return;
            try
            {
                _busy = true;
                if (__instance == null || _campo == null || !OriginaisUtil.PtBR()) return;
                TMP_Text tmp = _campo.GetValue(__instance) as TMP_Text;
                if (tmp == null) return;
                TextoHover.TracoEscrita(tmp, "SetTheText");
                string t = tmp.text;
                string novo = TextoMarcador.Marcar(t);
                if (novo == t) TextoDiag.NaoMarcado("SetTheText", t);
                if (novo != t)
                {
                    tmp.text = novo;
                    TextoHover.Registrar(tmp);
                    if (_n++ < 5) OriginaisUtil.Log("marcado: " + OriginaisUtil.Cut(novo));
                }
            }
            catch (Exception e) { OriginaisUtil.Log("ERRO marcar: " + e.Message); }
            finally { _busy = false; }
        }
    }

    public static class TextoDiag
    {
        static int _n, _nm;
        static string[] _frag;
        static readonly HashSet<string> _jaVistos = new HashSet<string>();
        static readonly Regex _semTags = new Regex("<[^>]*>");
        // texto que contém um trecho (6 letras) de uma palavra criativa mas NÃO foi marcado: mostra contexto
        public static void NaoMarcado(string via, string texto)
        {
            try
            {
                if (_nm >= 30 || string.IsNullOrEmpty(texto) || texto.Length < 6 || texto.IndexOf("<link=", StringComparison.Ordinal) >= 0) return;
                if (_jaVistos.Count > 2000 || !_jaVistos.Add(texto)) return;   // dedupe por texto
                if (_frag == null)
                {
                    List<string> l = new List<string>();
                    foreach (string k in NomesData.PtParaEn.Keys) { string f = k.Length > 6 ? k.Substring(0, 6) : k; if (!l.Contains(f)) l.Add(f); }
                    _frag = l.ToArray();
                }
                string pl = _semTags.Replace(texto, "").ToLowerInvariant();
                for (int i = 0; i < _frag.Length; i++)
                {
                    int ix = pl.IndexOf(_frag[i], StringComparison.Ordinal);
                    if (ix < 0) continue;
                    _nm++;
                    int ini = Math.Max(0, ix - 20);
                    OriginaisUtil.Log("NAO-marcado via " + via + " ctx='" + pl.Substring(ini, Math.Min(70, pl.Length - ini)).Replace("\n", "\\n") + "' pilha=" + Pilha());
                    return;
                }
            }
            catch { }
        }
        public static string Pilha()
        {
            try
            {
                System.Diagnostics.StackTrace st = new System.Diagnostics.StackTrace(3, false);
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < st.FrameCount && i < 4; i++)
                {
                    System.Reflection.MethodBase m = st.GetFrame(i).GetMethod();
                    if (m == null) continue;
                    sb.Append(m.DeclaringType == null ? "?" : m.DeclaringType.Name).Append("::").Append(m.Name).Append(" < ");
                }
                return sb.ToString();
            }
            catch { return "?"; }
        }
        public static void Caminho(string via, string antes, string depois)
        {
            if (_n >= 40) return;
            _n++;
            OriginaisUtil.Log("caminho " + via + " texto=" + OriginaisUtil.Cut(depois) + " pilha=" + Pilha());
        }
    }

    // RTF direto (log de mensagens, menus, TextBlock/livros, tooltips, ToRTFCached): marca o resultado
    [HarmonyPatch]
    public static class TextoRTF
    {
        [HarmonyTargetMethod] public static System.Reflection.MethodBase Target() { return AccessTools.Method(typeof(Qud.UI.RTF), "FormatToRTF"); }
        [HarmonyPrepare] public static bool Prepare() { bool ok = false; try { ok = Target() != null; } catch { } OriginaisUtil.Log("prepare TextoRTF alvo=" + (ok ? "ok" : "ausente")); return ok; }
        [HarmonyPostfix]
        public static void Postfix(ref string __result)
        {
            try
            {
                if (!OriginaisUtil.PtBR()) return;
                string novo = TextoMarcador.Marcar(__result);
                if (novo != __result) { TextoDiag.Caminho("RTF.FormatToRTF", __result, novo); __result = novo; }
            }
            catch (Exception e) { OriginaisUtil.Log("ERRO rtf: " + e.Message); }
        }
    }

    [HarmonyPatch]
    public static class TextoSidebarRTF
    {
        [HarmonyTargetMethod] public static System.Reflection.MethodBase Target() { return AccessTools.Method(typeof(Sidebar), "FormatToRTF", new Type[] { typeof(string), typeof(string) }); }
        [HarmonyPrepare] public static bool Prepare() { bool ok = false; try { ok = Target() != null; } catch { } OriginaisUtil.Log("prepare TextoSidebarRTF alvo=" + (ok ? "ok" : "ausente")); return ok; }
        [HarmonyPostfix]
        public static void Postfix(ref string __result)
        {
            try
            {
                if (!OriginaisUtil.PtBR()) return;
                string novo = TextoMarcador.Marcar(__result);
                if (novo != __result) { TextoDiag.Caminho("Sidebar.FormatToRTF", __result, novo); __result = novo; }
            }
            catch (Exception e) { OriginaisUtil.Log("ERRO sidebar rtf: " + e.Message); }
        }
    }

    // Atribuição direta a TMP_Text.text (popups, itens de menu, etc.): marca o valor e registra qualquer TMP que fique com links
    [HarmonyPatch]
    public static class TextoSetText
    {
        [HarmonyTargetMethod] public static System.Reflection.MethodBase Target() { return AccessTools.PropertySetter(typeof(TMP_Text), "text"); }
        [HarmonyPrepare] public static bool Prepare() { bool ok = false; try { ok = Target() != null; } catch { } OriginaisUtil.Log("prepare TextoSetText alvo=" + (ok ? "ok" : "ausente")); return ok; }

        [HarmonyPrefix]
        public static void Prefix(TMP_Text __instance, ref string value)
        {
            try
            {
                if (value == null || value.Length < 4 || !OriginaisUtil.PtBR()) return;
                string novo = TextoMarcador.Marcar(value);
                if (novo == value) { TextoDiag.NaoMarcado("set_text", value); return; }
                if (__instance != null && __instance.GetComponentInParent<TMP_InputField>() != null) return;   // não mexe em campos de digitação
                TextoDiag.Caminho("TMP_Text.set_text", value, novo);
                value = novo;
            }
            catch (Exception e) { OriginaisUtil.Log("ERRO set_text: " + e.Message); }
        }

        [HarmonyPostfix]
        public static void Postfix(TMP_Text __instance, string value)
        {
            try { if (value != null && __instance != null) { TextoHover.TracoEscrita(__instance, "set_text"); if (value.IndexOf("<link=", StringComparison.Ordinal) >= 0) TextoHover.Registrar(__instance); } }
            catch { }
        }
    }
}
