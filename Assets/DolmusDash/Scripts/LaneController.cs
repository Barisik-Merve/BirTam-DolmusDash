using UnityEngine;

namespace DolmusDash
{
    /// <summary>
    /// Oyuncunun dolmuşu: 3 şerit arasında geçiş, yumuşak hareket, eğilme, çukur sarsıntısı,
    /// gece farları ve kaza animasyonu.
    /// </summary>
    public class LaneController : MonoBehaviour
    {
        GameManager gm;
        int lane = 1;
        float velX;
        float bump;
        bool crashed;
        float crashTimer;
        float protectTimer;
        SpriteRenderer headlight;
        SpriteRenderer body;
        SpriteRenderer brakeL, brakeR;

        public int Lane => lane;
        public int PreviousLane { get; private set; } = 1;
        public float LastChangeTime { get; private set; } = -10f;
        public Vector2 Size => new Vector2(1.5f, 2.8f) * gm.Layout.Scale;
        public Vector3 Position => transform.position;
        /// <summary>Kazadan sonraki kısa koruma: trafik hasarı almaz (yanıp söner).</summary>
        public bool Protected => protectTimer > 0f;

        public void Init(GameManager manager)
        {
            gm = manager;
            body = gameObject.AddComponent<SpriteRenderer>();
            body.sprite = SpriteFactory.Dolmus;
            body.sortingOrder = 7;
            transform.localScale = Vector3.one * gm.Layout.Scale;

            var hl = new GameObject("Headlight");
            hl.transform.SetParent(transform, false);
            hl.transform.localPosition = new Vector3(0f, 2.95f, 0f);
            headlight = hl.AddComponent<SpriteRenderer>();
            headlight.sprite = SpriteFactory.Headlight;
            headlight.sortingOrder = 21; // gece karanlığının üstünde parlasın
            headlight.color = new Color(1f, 1f, 1f, 0f);

            brakeL = BrakeLight(new Vector3(-0.55f, -1.42f, 0f));
            brakeR = BrakeLight(new Vector3(0.55f, -1.42f, 0f));

            ResetPlayer();
        }

        SpriteRenderer BrakeLight(Vector3 local)
        {
            var go = new GameObject("BrakeLight");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = local;
            go.transform.localScale = new Vector3(0.9f, 0.9f, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.Glow;
            sr.sortingOrder = 21;
            sr.color = new Color(1f, 0.15f, 0.1f, 0f);
            return sr;
        }

        /// <summary>Garajda seçilen dolmuş görünümünü uygular.</summary>
        public void RefreshSkin()
        {
            body.sprite = SpriteFactory.Dolmus;
        }

        public void ResetPlayer()
        {
            lane = 1;
            PreviousLane = 1;
            LastChangeTime = -10f;
            velX = 0f;
            bump = 0f;
            crashed = false;
            crashTimer = 0f;
            protectTimer = 0f;
            if (body != null) body.color = Color.white;
            transform.position = new Vector3(gm.Layout.LaneX(lane), gm.Layout.PlayerY, 0f);
            transform.rotation = Quaternion.identity;
        }

        /// <summary>dir: -1 sol, +1 sağ</summary>
        public void Move(int dir)
        {
            if (gm.State != GameState.Playing) return;
            int next = Mathf.Clamp(lane + dir, 0, 2);
            if (next == lane) return;
            PreviousLane = lane;
            lane = next;
            LastChangeTime = Time.time;
            gm.Feedback.Swoosh();
        }

        public void Tick(float dt)
        {
            float targetX = gm.Layout.LaneX(lane);
            float smooth = gm.Weather != null && gm.Weather.Raining ? 0.16f : 0.07f; // yağmurda yol kaygan
            float x = Mathf.SmoothDamp(transform.position.x, targetX, ref velX, smooth, Mathf.Infinity, dt);

            if (protectTimer > 0f)
            {
                protectTimer = Mathf.Max(0f, protectTimer - dt);
                bool on = protectTimer <= 0f || Mathf.Repeat(protectTimer * 10f, 2f) < 1f;
                body.color = new Color(1f, 1f, 1f, on ? 1f : 0.3f);
            }

            bump = Mathf.Max(0f, bump - dt * 4f);
            float bumpY = Mathf.Sin(bump * Mathf.PI * 3f) * 0.15f * bump;

            transform.position = new Vector3(x, gm.Layout.PlayerY + bumpY, 0f);
            float tilt = Mathf.Clamp(-velX * 2.5f, -14f, 14f);
            transform.rotation = Quaternion.Euler(0f, 0f, tilt);
        }

        public void Bump()
        {
            bump = 1f;
        }

        /// <summary>Kalp kaybettiren ama oyunu bitirmeyen kaza: sarsıntı + kısa koruma.</summary>
        public void Hit(float protection)
        {
            bump = 1f;
            protectTimer = protection;
        }

        /// <summary>Son kalp giden kaza: dönme animasyonu.</summary>
        public void Crash()
        {
            crashed = true;
            crashTimer = 0f;
        }

        void Update()
        {
            if (gm != null)
            {
                headlight.color = new Color(1f, 1f, 1f, Mathf.Clamp01(gm.Difficulty.Darkness * 1.4f));
                float b = gm.State == GameState.Playing && gm.Difficulty.Braking ? 0.95f : 0f;
                var c = brakeL.color;
                c.a = Mathf.MoveTowards(c.a, b, Time.unscaledDeltaTime * 8f);
                brakeL.color = c;
                brakeR.color = c;
            }

            if (!crashed || crashTimer > 0.7f) return;
            crashTimer += Time.unscaledDeltaTime;
            transform.Rotate(0f, 0f, 540f * Time.unscaledDeltaTime * (1f - crashTimer / 0.7f));
        }
    }
}
