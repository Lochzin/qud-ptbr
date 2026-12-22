// QudPTBR 0.3.5 (protótipo) - atalho F9 para alternar pt-BR <-> en.
// O jogo NÃO troca idioma em tempo de execução: o seletor do menu principal grava Options "Language" e chama GameManager.Restart()
// (abre um novo processo do jogo e fecha o atual). Este atalho faz exatamente isso, com duas proteções:
//   - só vale fora de partida (GameManager.Playing == false), para não perder progresso;
//   - exige apertar F9 duas vezes em 3 s.
// CONFIRMADO (IL/metadados): Options.SetOption(string,string), Options.get_Language, LanguageLoader.Languages (Dictionary<string,LanguageData>),
//   GameManager.Restart() (static), GameManager.Playing (static bool), LanguageLoader.ActiveLanguage lê a opção "Language".
// PRESUMIDO: que F9 não esteja ocupado por outro comando; que Playing seja false no menu principal; nome dos códigos em Languages.
using System;
using HarmonyLib;
using UnityEngine;
using XRL.Language;
using XRL.UI;

namespace QudPTBR
{
    // Alvo irrelevante: usamos o [HarmonyPrepare] (roda ao aplicar patches) só para inscrever o poller de teclado.
    [HarmonyPatch(typeof(Options), "SetOption", new Type[] { typeof(string), typeof(string) })]
    public static class TrocaIdioma
    {
        static bool _ligado;
        static float _primeira = -100f;
        static System.Reflection.PropertyInfo _kbCur, _kbF9; static System.Reflection.PropertyInfo _wasPressed; static bool _kbTentado;

        [HarmonyPrepare]
        public static bool Prepare()
        {
            try
            {
                if (!_ligado) { _ligado = true; Canvas.willRenderCanvases += Tick; OriginaisUtil.Log("prepare TrocaIdioma (F9 duas vezes: alterna idioma e reinicia, só fora de partida)"); }
            }
            catch (Exception e) { OriginaisUtil.Log("ERRO prepare TrocaIdioma: " + e.Message); }
            return true;
        }

        [HarmonyPostfix] public static void Postfix() { }

        static bool F9()
        {
            try
            {
                if (!_kbTentado)
                {
                    _kbTentado = true;
                    Type k = Type.GetType("UnityEngine.InputSystem.Keyboard, Unity.InputSystem");
                    if (k != null) { _kbCur = k.GetProperty("current"); _kbF9 = k.GetProperty("f9Key"); if (_kbF9 != null) _wasPressed = _kbF9.PropertyType.GetProperty("wasPressedThisFrame"); }
                }
                if (_kbCur != null && _kbF9 != null && _wasPressed != null)
                {
                    object kb = _kbCur.GetValue(null, null);
                    if (kb != null) { object tecla = _kbF9.GetValue(kb, null); if (tecla != null && (bool)_wasPressed.GetValue(tecla, null)) return true; }
                }
            }
            catch { }
            try { return Input.GetKeyDown(KeyCode.F9); } catch { return false; }
        }

        static void Tick()
        {
            try
            {
                if (!F9()) return;
                float agora = Time.unscaledTime;
                if (agora - _primeira > 3f) { _primeira = agora; OriginaisUtil.Log("idioma: F9 apertado; aperte de novo em 3 s para trocar"); return; }
                _primeira = -100f;
                bool jogando = false; try { jogando = GameManager.Playing; } catch { }
                if (jogando) { OriginaisUtil.Log("idioma: recusado (partida em andamento); salve e volte ao menu principal"); return; }
                string atual = LanguageLoader.ActiveLanguage ?? "en";
                bool paraEn = atual.StartsWith("pt", StringComparison.OrdinalIgnoreCase);
                string alvo = paraEn ? "en" : null;
                if (alvo == null) foreach (string c in LanguageLoader.Languages.Keys) if (c.StartsWith("pt", StringComparison.OrdinalIgnoreCase)) { alvo = c; break; }
                if (alvo == null) { OriginaisUtil.Log("idioma: nenhum código pt em LanguageLoader.Languages"); return; }
                OriginaisUtil.Log("idioma: " + atual + " → " + alvo);
                Options.SetOption("Language", alvo);
                GameManager.Restart();
            }
            catch (Exception e) { OriginaisUtil.Log("ERRO troca idioma: " + e.Message); }
        }
    }
}
