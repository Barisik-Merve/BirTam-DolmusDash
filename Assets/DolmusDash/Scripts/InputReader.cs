using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace DolmusDash
{
    /// <summary>
    /// Girdi: ekranın alt yarısında (yol) sola/sağa kaydırma ile şerit değiştirme.
    /// Bilgisayarda test için klavye: A/D veya ok tuşları, 1-5 para, Enter ver, Backspace geri al, Esc mola.
    /// Hem yeni Input System hem eski Input Manager ile çalışır.
    /// </summary>
    public class InputReader : MonoBehaviour
    {
        static readonly int[] CoinValues = { 1, 5, 10, 20, 50 };

        GameManager gm;
        readonly Dictionary<int, Vector2> starts = new Dictionary<int, Vector2>();
        readonly HashSet<int> brakeTouches = new HashSet<int>();
        bool keyBrake;

        float SwipeThreshold => Mathf.Max(40f, Screen.width * 0.06f);
        float RoadTopScreenY => Screen.height * (1f - gm.Layout.TrayFrac);

        public void Init(GameManager manager)
        {
            gm = manager;
        }

        /// <summary>Basılı parmakları, kaydırmaları ve fren tuşlarını unutur (mola, odak kaybı, yeni sefer).</summary>
        public void ResetState()
        {
            starts.Clear();
            brakeTouches.Clear();
            keyBrake = false;
            if (gm != null)
            {
                gm.Difficulty.BrakeInput = false;
                if (gm.Hud != null && gm.Hud.Brake != null) gm.Hud.Brake.Release();
            }
        }

        void Update()
        {
            if (gm == null) return;
            ReadPointers();
            ReadKeyboard();

            // Fren: FREN butonu, aşağı kaydırıp basılı tutmak veya ↓ / S tuşu
            var hold = gm.Hud != null && gm.Hud.Brake != null && gm.Hud.Brake.Held;
            gm.Difficulty.BrakeInput = gm.State == GameState.Playing && (hold || brakeTouches.Count > 0 || keyBrake);
        }

        // ---------- Dokunma ve fare ----------

        void Begin(int id, Vector2 pos)
        {
            if (gm.State != GameState.Playing) return;
            if (pos.y > RoadTopScreenY) return; // tepsiye dokunuş kaydırma sayılmaz
            var br = gm.Hud != null && gm.Hud.Brake != null ? gm.Hud.Brake.Rect : null;
            if (br != null && RectTransformUtility.RectangleContainsScreenPoint(br, pos, null)) return; // FREN butonu
            starts[id] = pos;
        }

        void Drag(int id, Vector2 pos)
        {
            if (!starts.TryGetValue(id, out Vector2 start)) return;
            Vector2 d = pos - start;
            if (Mathf.Abs(d.x) > SwipeThreshold && Mathf.Abs(d.x) > Mathf.Abs(d.y))
            {
                gm.Player.Move(d.x > 0 ? 1 : -1);
                starts[id] = pos; // parmağı kaldırmadan ikinci şeride de geçebilsin
                brakeTouches.Remove(id);
            }
            else if (-d.y > SwipeThreshold && Mathf.Abs(d.y) > Mathf.Abs(d.x))
            {
                brakeTouches.Add(id); // aşağı kaydırıp basılı tut = fren
            }
        }

        void End(int id)
        {
            starts.Remove(id);
            brakeTouches.Remove(id);
        }

        void ReadPointers()
        {
#if ENABLE_INPUT_SYSTEM
            var ts = Touchscreen.current;
            bool anyTouch = false;
            if (ts != null)
            {
                foreach (var touch in ts.touches)
                {
                    int id = touch.touchId.ReadValue();
                    Vector2 pos = touch.position.ReadValue();
                    if (touch.press.wasPressedThisFrame) { Begin(id, pos); anyTouch = true; }
                    else if (touch.press.isPressed) { Drag(id, pos); anyTouch = true; }
                    else if (touch.press.wasReleasedThisFrame) End(id);
                }
            }
            var mouse = Mouse.current;
            if (!anyTouch && mouse != null)
            {
                Vector2 pos = mouse.position.ReadValue();
                if (mouse.leftButton.wasPressedThisFrame) Begin(-1, pos);
                else if (mouse.leftButton.isPressed) Drag(-1, pos);
                else if (mouse.leftButton.wasReleasedThisFrame) End(-1);
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Input.touchCount > 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    var t = Input.GetTouch(i);
                    if (t.phase == TouchPhase.Began) Begin(t.fingerId, t.position);
                    else if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary) Drag(t.fingerId, t.position);
                    else End(t.fingerId);
                }
            }
            else
            {
                Vector2 pos = Input.mousePosition;
                if (Input.GetMouseButtonDown(0)) Begin(-1, pos);
                else if (Input.GetMouseButton(0)) Drag(-1, pos);
                else if (Input.GetMouseButtonUp(0)) End(-1);
            }
#endif
        }

        // ---------- Klavye (bilgisayarda test) ----------

        void ReadKeyboard()
        {
            bool left = false, right = false, give = false, undo = false, pause = false, start = false;
            int coin = -1;

#if ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            if (k == null) return;
            keyBrake = k.downArrowKey.isPressed || k.sKey.isPressed;
            left = k.leftArrowKey.wasPressedThisFrame || k.aKey.wasPressedThisFrame;
            right = k.rightArrowKey.wasPressedThisFrame || k.dKey.wasPressedThisFrame;
            give = k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame;
            undo = k.backspaceKey.wasPressedThisFrame;
            pause = k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame;
            start = k.spaceKey.wasPressedThisFrame || give;
            if (k.digit1Key.wasPressedThisFrame || k.numpad1Key.wasPressedThisFrame) coin = 0;
            else if (k.digit2Key.wasPressedThisFrame || k.numpad2Key.wasPressedThisFrame) coin = 1;
            else if (k.digit3Key.wasPressedThisFrame || k.numpad3Key.wasPressedThisFrame) coin = 2;
            else if (k.digit4Key.wasPressedThisFrame || k.numpad4Key.wasPressedThisFrame) coin = 3;
            else if (k.digit5Key.wasPressedThisFrame || k.numpad5Key.wasPressedThisFrame) coin = 4;
#elif ENABLE_LEGACY_INPUT_MANAGER
            keyBrake = Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S);
            left = Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A);
            right = Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D);
            give = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
            undo = Input.GetKeyDown(KeyCode.Backspace);
            pause = Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P);
            start = Input.GetKeyDown(KeyCode.Space) || give;
            if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1)) coin = 0;
            else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) coin = 1;
            else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3)) coin = 2;
            else if (Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Keypad4)) coin = 3;
            else if (Input.GetKeyDown(KeyCode.Alpha5) || Input.GetKeyDown(KeyCode.Keypad5)) coin = 4;
#endif

            switch (gm.State)
            {
                case GameState.Playing:
                    if (left) gm.Player.Move(-1);
                    if (right) gm.Player.Move(1);
                    if (coin >= 0) gm.Fares.AddCoin(CoinValues[coin]);
                    if (undo) gm.Fares.Undo();
                    if (give) gm.Fares.Give();
                    if (pause) gm.TogglePause();
                    break;
                case GameState.Paused:
                    if (pause || start) gm.TogglePause();
                    break;
                case GameState.Menu:
                    if (start) gm.StartGame();
                    break;
                case GameState.GameOver:
                    if (start && gm.CanRestart) gm.StartGame();
                    break;
            }
        }
    }
}
