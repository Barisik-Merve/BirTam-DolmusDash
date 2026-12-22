using System.Collections.Generic;
using UnityEngine;

namespace DolmusDash
{
    public enum RoadObjectType
    {
        Car, Bus, Truck, Police, Wreck, Cones,   // çarpınca oyun biter
        Pothole, Puddle,                         // sarsar, paraları dağıtır
        Passenger, DropZone,                     // yolcu al / yolcu indir
        Simit, Tea, Heart,                       // toplanabilir
        Shelter                                  // süs: kaldırımdaki durak
    }

    /// <summary>Yoldaki her nesnenin verisi.</summary>
    public class RoadObject : MonoBehaviour
    {
        public RoadObjectType Type;
        public SpriteRenderer Renderer;
        public SpriteRenderer Blinker;
        public SpriteRenderer SirenA, SirenB;
        public Vector2 BaseSize;
        public float SpeedFactor = 1f;
        public int Lane;
        public int TargetLane;
        public bool WillChange;
        public bool Changing;
        public float ChangeAtY;
        public float ChangeT;
        public bool Hit;
        public bool Passed;
        public float Phase;

        public bool IsDeadly => Type <= RoadObjectType.Cones;
        public bool IsVehicle => Type == RoadObjectType.Car || Type == RoadObjectType.Bus || Type == RoadObjectType.Truck || Type == RoadObjectType.Police;
        public bool IsPickup => Type == RoadObjectType.Simit || Type == RoadObjectType.Tea || Type == RoadObjectType.Heart;
        public bool IsDecor => Type == RoadObjectType.Shelter;
    }

    /// <summary>
    /// Trafik üretici: araçlar, çukurlar, yolcular, toplanabilirler ve özel olaylar
    /// (polis çevirmesi, kaza yapmış araç, polis arabası, "inecek var!" durağı).
    /// Çarpışmaları ve "kıl payı" anlarını kontrol eder. Nesneler havuzda tekrar kullanılır.
    /// </summary>
    public class TrafficSpawner : MonoBehaviour
    {
        class Warning
        {
            public SpriteRenderer Renderer;
            public float Time;
        }

        GameManager gm;
        readonly List<RoadObject> active = new List<RoadObject>();
        readonly Dictionary<RoadObjectType, Stack<RoadObject>> pools = new Dictionary<RoadObjectType, Stack<RoadObject>>();
        readonly List<Warning> warnings = new List<Warning>();
        readonly Stack<SpriteRenderer> warningPool = new Stack<SpriteRenderer>();
        readonly bool[] usedLanes = new bool[3];

        float rowTimer;
        float passengerTimer;
        float eventTimer;
        float dropDelay = -1f;
        int lastCarLane = -1;
        int pendingTargetWarning = -1;

        public void Init(GameManager manager)
        {
            gm = manager;
            foreach (RoadObjectType t in System.Enum.GetValues(typeof(RoadObjectType)))
                pools[t] = new Stack<RoadObject>();
            ResetTimers();
        }

        public void ResetTimers()
        {
            rowTimer = 1.2f;
            passengerTimer = 1.5f;
            eventTimer = 16f;
            dropDelay = -1f;
            lastCarLane = -1;
        }

        public void Clear()
        {
            for (int i = active.Count - 1; i >= 0; i--) Recycle(active[i]);
            foreach (var w in warnings)
            {
                w.Renderer.gameObject.SetActive(false);
                warningPool.Push(w.Renderer);
            }
            warnings.Clear();
        }

        // =====================================================================

        public void Tick(float dt)
        {
            var L = gm.Layout;
            var D = gm.Difficulty;
            float sdt = dt * D.WorldScale;
            bool calm = D.CalmTraffic;

            rowTimer -= sdt;
            if (gm.Fares.CanAcceptPassenger) passengerTimer -= sdt;
            if (gm.PlayTime > 12f) eventTimer -= sdt;

            if (dropDelay > 0f)
            {
                dropDelay -= sdt;
                if (dropDelay <= 0f) SpawnSimple(RoadObjectType.DropZone, Random.Range(1, 3), 1.4f);
            }

            if (rowTimer <= 0f)
            {
                if (eventTimer <= 0f && !calm) // hesap yaparken özel olay gelmez
                {
                    SpawnEvent();
                    eventTimer = Random.Range(12f, 18f) * D.EventRate;
                    rowTimer = D.CarInterval * 1.6f;
                }
                else
                {
                    SpawnRow();
                    rowTimer = D.CarInterval * Random.Range(0.85f, 1.15f) * (calm ? gm.Config.payingTrafficFactor : 1f);
                }
            }

            UpdateWarnings(sdt);

            var player = gm.Player;
            Vector3 pp = player.Position;
            Vector2 ps = player.Size;
            int magnet = Garage.MagnetLevel;

            for (int i = active.Count - 1; i >= 0; i--)
            {
                var o = active[i];
                var pos = o.transform.position;
                float prevY = pos.y;
                pos.y -= D.Speed * o.SpeedFactor * dt;

                // Şerit değiştiren araç
                if (o.WillChange && !o.Changing && pos.y <= o.ChangeAtY)
                {
                    // Güvenlik: oyuncunun şeridine girecekse ve oyuncuya 1,2 saniyeden yakınsa vazgeçer
                    float closing = Mathf.Max(0.1f, D.Speed * o.SpeedFactor);
                    float gap = pos.y - pp.y - (o.BaseSize.y + 2.8f) * 0.5f * L.Scale;
                    if (o.TargetLane == player.Lane && gap < closing * 1.2f)
                    {
                        o.WillChange = false;
                        o.TargetLane = o.Lane;
                    }
                    else
                    {
                        o.Changing = true;
                        o.ChangeT = 0f;
                    }
                }
                if (o.Changing)
                {
                    o.ChangeT += sdt / 0.6f;
                    pos.x = Mathf.Lerp(L.LaneX(o.Lane), L.LaneX(o.TargetLane), Mathf.SmoothStep(0f, 1f, o.ChangeT));
                    if (o.ChangeT >= 1f)
                    {
                        o.Lane = o.TargetLane;
                        o.Changing = false;
                        o.WillChange = false;
                    }
                }
                if (o.Blinker != null)
                    o.Blinker.enabled = (o.WillChange || o.Changing) && Mathf.Repeat(Time.time * 6f, 2f) < 1f;

                // Animasyonlar
                o.Phase += dt;
                if (o.IsPickup)
                {
                    float s = L.Scale * (1f + Mathf.Sin(o.Phase * 6f) * 0.08f);
                    o.transform.localScale = new Vector3(s, s, 1f);

                    // Simit mıknatısı: yan şeritteki toplanabilirleri çeker
                    if (magnet > 0 && Mathf.Abs(pos.x - pp.x) < L.LaneW * 1.25f && pos.y - pp.y < 1f + magnet * 1.2f && pos.y > pp.y - 1f)
                        pos.x = Mathf.MoveTowards(pos.x, pp.x, 14f * dt);
                }
                else if (o.Type == RoadObjectType.DropZone)
                {
                    o.Renderer.color = new Color(1f, 1f, 1f, 0.75f + Mathf.Sin(o.Phase * 8f) * 0.25f);
                }
                else if (o.Type == RoadObjectType.Police)
                {
                    bool a = Mathf.Repeat(o.Phase * 6f, 2f) < 1f;
                    o.SirenA.color = a ? Palette.Coral : new Color(0.4f, 0.1f, 0.1f, 0.5f);
                    o.SirenB.color = a ? new Color(0.1f, 0.2f, 0.5f, 0.5f) : Palette.Hex("3D7BFF");
                }
                else if (o.Type == RoadObjectType.Wreck && Random.value < dt * 5f)
                {
                    gm.FX.Smoke(pos + new Vector3(0f, 0.9f * L.Scale, 0f), 1);
                }

                o.transform.position = pos;
                if (o.IsDecor)
                {
                    if (pos.y < -L.HalfH - 4f) Recycle(o);
                    continue;
                }

                Vector2 os = o.BaseSize * L.Scale;
                bool overlap = Mathf.Abs(pos.x - pp.x) < (os.x + ps.x) * 0.5f * 0.85f
                               && Mathf.Abs(pos.y - pp.y) < (os.y + ps.y) * 0.5f * 0.85f;

                if (overlap && !o.Hit)
                {
                    if (o.IsDeadly)
                    {
                        o.Hit = true; // aynı engel ikinci kez vurmasın
                        if (player.Protected) continue; // kaza sonrası koruma: içinden geçer
                        gm.Feedback.Crash();
                        gm.FX.Sparks((pos + pp) * 0.5f);
                        string reason = CrashReason(o.Type);
                        if (gm.Score.Hearts <= 1)
                        {
                            player.Crash();
                            gm.Score.LoseHeart(reason, "kaza: " + o.Type + ", şerit " + o.Lane);
                            return;
                        }
                        gm.Score.LoseHeart(reason, "kaza: " + o.Type + ", şerit " + o.Lane);
                        player.Hit(gm.Config.hitProtection);
                        gm.Feedback.Punch(0.6f);
                        gm.Feedback.FloatWorld(reason + " -1 kalp", pp + new Vector3(0f, 2f, 0f), Palette.Coral);
                        continue;
                    }
                    if (HandleTouch(o, pos)) continue;
                }

                // Araç yanından geçti mi? (kıl payı)
                if (o.IsVehicle && !o.Hit && !o.Passed && prevY >= pp.y && pos.y < pp.y)
                {
                    o.Passed = true;
                    bool dodged = o.Lane == player.PreviousLane && player.Lane != o.Lane
                                  && Time.time - player.LastChangeTime < 1.3f
                                  && Mathf.Abs(pos.x - pp.x) < L.LaneW * 1.3f;
                    if (dodged)
                    {
                        int pts = gm.Score.AddNearMiss();
                        gm.Feedback.NearMiss();
                        gm.Feedback.Punch(0.35f);
                        gm.FX.SpeedLines(1f);
                        gm.Feedback.FloatWorld("Kıl payı! +" + pts, pp + new Vector3(0f, 2f, 0f), Palette.Yellow);
                        gm.ReportMission(MissionType.NearMiss, 1);
                    }
                }

                // Durak kaçırıldı mı?
                if (o.Type == RoadObjectType.DropZone && !o.Hit && !o.Passed && pos.y < pp.y - 1.5f)
                {
                    o.Passed = true;
                    gm.Score.MissDropOff();
                    gm.Feedback.Wrong();
                    gm.Feedback.FloatWorld("Durağı kaçırdın! Seri bozuldu", pp + new Vector3(0f, 2f, 0f), Palette.Coral);
                }

                if (pos.y < -L.HalfH - 4f) Recycle(o);
            }
        }

        static string CrashReason(RoadObjectType t)
        {
            switch (t)
            {
                case RoadObjectType.Cones: return "Dubalara çarptın!";
                case RoadObjectType.Wreck: return "Kazaya karıştın!";
                case RoadObjectType.Police: return "Polise çarptın!";
                case RoadObjectType.Bus: return "Otobüse çarptın!";
                case RoadObjectType.Truck: return "Kamyona çarptın!";
                default: return "Kaza yaptın!";
            }
        }

        /// <summary>Çukur, yolcu, durak veya toplanabilir ile temas. Nesne kaldırıldıysa true.</summary>
        bool HandleTouch(RoadObject o, Vector3 pos)
        {
            switch (o.Type)
            {
                case RoadObjectType.Pothole:
                    o.Hit = true;
                    gm.Player.Bump();
                    gm.Feedback.Pothole();
                    gm.FX.Dust(pos);
                    gm.Fares.Scatter();
                    return false;

                case RoadObjectType.Puddle:
                    o.Hit = true;
                    gm.Player.Bump();
                    gm.Feedback.Splash();
                    gm.FX.Splash(pos);
                    gm.Fares.Scatter();
                    return false;

                case RoadObjectType.Passenger:
                    if (!gm.Fares.CanAcceptPassenger) return false;
                    gm.Fares.AddPassenger();
                    gm.FX.Sparkle(pos, Palette.Teal);
                    Recycle(o);
                    return true;

                case RoadObjectType.DropZone:
                {
                    o.Hit = true;
                    int pts = gm.Score.AddDropOff();
                    gm.Feedback.PowerUp();
                    gm.FX.Sparkle(pos, Palette.Green);
                    gm.Feedback.FloatWorld("“Sağ ol şoför!” +" + pts, pos, Palette.Green);
                    gm.ReportMission(MissionType.DropOff, 1);
                    Recycle(o);
                    return true;
                }

                case RoadObjectType.Simit:
                {
                    int pts = gm.Score.AddSimit();
                    gm.Feedback.PowerUp();
                    gm.FX.Sparkle(pos, Palette.Yellow);
                    gm.Feedback.FloatWorld("Simit! +" + pts, pos, Palette.Amber);
                    gm.ReportMission(MissionType.Simit, 1);
                    Recycle(o);
                    return true;
                }

                case RoadObjectType.Tea:
                    gm.Difficulty.StartSlowMotion();
                    gm.Feedback.PowerUp();
                    gm.FX.Sparkle(pos, Palette.Coral);
                    gm.Feedback.FloatWorld("Çay molası! Ağır çekim", pos, Palette.Coral);
                    Recycle(o);
                    return true;

                case RoadObjectType.Heart:
                    bool added = gm.Score.AddHeart();
                    gm.Feedback.PowerUp();
                    gm.FX.Sparkle(pos, Palette.Coral);
                    gm.Feedback.FloatWorld(added ? "+1 kalp" : "Kalpler dolu! +5", pos, Palette.Coral);
                    if (!added) gm.Score.AddSimit();
                    Recycle(o);
                    return true;
            }
            return false;
        }

        // =====================================================================
        //  Satır ve olay üretimi
        // =====================================================================

        void SpawnRow()
        {
            var D = gm.Difficulty;
            var c = gm.Config;
            usedLanes[0] = usedLanes[1] = usedLanes[2] = false;

            if (passengerTimer <= 0f && gm.Fares.CanAcceptPassenger)
            {
                var pas = SpawnSimple(RoadObjectType.Passenger, 2, 1.2f);
                var sh = Get(RoadObjectType.Shelter);
                sh.transform.position = new Vector3(gm.Layout.RoadHalfWidth + 0.45f, pas.transform.position.y, 0f);
                passengerTimer = Random.Range(c.passengerIntervalMin, c.passengerIntervalMax);
                if (D.Stage >= 2 && Random.value < 0.4f) SpawnVehicle(0, false);
                MaybeSpawnPickup();
                return;
            }

            int lane = Random.Range(0, 3);
            if (lane == lastCarLane && Random.value < 0.5f) lane = (lane + Random.Range(1, 3)) % 3;

            bool rain = gm.Weather.Raining;
            if ((D.Potholes || rain) && Random.value < c.potholeChance)
            {
                SpawnSimple(rain ? RoadObjectType.Puddle : RoadObjectType.Pothole, lane, 1f);
                MaybeSpawnPickup();
                return;
            }

            // Hesap modunda yan yana iki araç ve şerit değiştiren araç gelmez
            bool calm = D.CalmTraffic;
            bool second = !calm && D.SecondCars && Random.value < c.secondCarChance * D.TrafficBoost;
            bool change = !calm && !second && D.LaneChangers && Random.value < c.laneChangeCarChance * D.TrafficBoost;
            SpawnVehicle(lane, change);
            lastCarLane = lane;

            if (second)
            {
                int lane2 = (lane + Random.Range(1, 3)) % 3;
                SpawnVehicle(lane2, false);
            }
            else MaybeSpawnPickup();
        }

        void SpawnEvent()
        {
            var D = gm.Difficulty;
            usedLanes[0] = usedLanes[1] = usedLanes[2] = false;
            float r = Random.value;

            if (r < 0.3f && D.Stage >= 2)
            {
                // Polis çevirmesi: iki şerit dubalarla kapalı, tek şerit açık
                int open = Random.Range(0, 3);
                for (int ln = 0; ln < 3; ln++)
                    if (ln != open) SpawnStatic(RoadObjectType.Cones, ln);
                gm.Feedback.Siren();
                gm.Hud.ShowBanner("ÇEVİRME VAR!", "Dubalara çarpma, açık şeride geç", Palette.Hex("7FB2FF"));
            }
            else if (r < 0.55f)
            {
                // Kaza yapmış araç
                int lane = Random.Range(0, 3);
                SpawnStatic(RoadObjectType.Wreck, lane);
                gm.Hud.ShowBanner("İLERİDE KAZA VAR!", "Dumanı gördüğün şeritten uzak dur", Palette.Hex("FF9F6B"));
            }
            else if (r < 0.85f || D.Stage < 3)
            {
                // Yolcu inmek istiyor
                dropDelay = 1.4f;
                gm.Feedback.Pickup();
                gm.Hud.ShowBanner("“MÜSAİT BİR YERDE!”", "Yeşil DURAK alanından geç: +15 puan", Palette.Hex("7FD1A6"));
                SpawnRow();
            }
            else
            {
                // Siren çalan polis arabası şerit değiştirir
                int lane = Random.Range(0, 3);
                var o = SpawnVehicle(lane, true, RoadObjectType.Police);
                o.ChangeAtY = gm.Layout.RoadTopY - 1.2f;
                gm.Feedback.Siren();
            }
        }

        void MaybeSpawnPickup()
        {
            var D = gm.Difficulty;
            RoadObjectType? type = null;
            float r = Random.value;
            if (D.PowerUps && r < 0.07f) type = RoadObjectType.Tea;
            else if (D.PowerUps && r < 0.13f && gm.Score.Hearts < gm.Score.MaxHearts) type = RoadObjectType.Heart;
            else if (r < 0.4f) type = RoadObjectType.Simit;
            if (type == null) return;

            int start = Random.Range(0, 3);
            for (int k = 0; k < 3; k++)
            {
                int ln = (start + k) % 3;
                if (!usedLanes[ln])
                {
                    SpawnSimple(type.Value, ln, 1.4f);
                    return;
                }
            }
        }

        RoadObject SpawnVehicle(int lane, bool change, RoadObjectType forced = RoadObjectType.Car)
        {
            var L = gm.Layout;
            var D = gm.Difficulty;

            RoadObjectType type = forced;
            if (forced == RoadObjectType.Car && D.BigVehicles && !change)
            {
                float r = Random.value;
                if (r < 0.12f) type = RoadObjectType.Bus;
                else if (r < 0.22f) type = RoadObjectType.Truck;
            }

            var o = Get(type);
            if (type == RoadObjectType.Car) o.Renderer.sprite = SpriteFactory.RandomCar();
            o.Lane = lane;
            o.TargetLane = lane;
            o.WillChange = false;
            usedLanes[lane] = true;

            if (change && o.Blinker != null)
            {
                int dir = lane == 0 ? 1 : lane == 2 ? -1 : (Random.value < 0.5f ? -1 : 1);
                o.TargetLane = lane + dir;
                o.WillChange = true;
                // Şerit değişimi yolun ÜST kısmında olur: oyuncuya tepki süresi kalsın
                o.ChangeAtY = Random.Range(L.RoadTopY - 2.2f, L.RoadTopY - 0.6f);
                o.Blinker.transform.localPosition = new Vector3(dir * 0.62f, 1.0f, 0f);
                usedLanes[o.TargetLane] = true;
                pendingTargetWarning = o.TargetLane;
            }

            float travel = D.Speed * o.SpeedFactor * gm.Config.warningTime;
            o.transform.position = new Vector3(L.LaneX(lane), L.RoadTopY + o.BaseSize.y * 0.6f * L.Scale + travel, 0f);
            ShowWarning(lane);
            if (pendingTargetWarning >= 0)
            {
                ShowWarning(pendingTargetWarning); // gideceği şeritte de uyarı oku
                pendingTargetWarning = -1;
            }
            return o;
        }

        void SpawnStatic(RoadObjectType type, int lane)
        {
            var L = gm.Layout;
            var o = Get(type);
            o.Lane = lane;
            usedLanes[lane] = true;
            float travel = gm.Difficulty.Speed * gm.Config.warningTime;
            o.transform.position = new Vector3(L.LaneX(lane), L.RoadTopY + o.BaseSize.y * 0.6f * L.Scale + travel, 0f);
            ShowWarning(lane);
        }

        RoadObject SpawnSimple(RoadObjectType type, int lane, float yOffset)
        {
            var L = gm.Layout;
            var o = Get(type);
            o.Lane = lane;
            usedLanes[lane] = true;
            o.transform.position = new Vector3(L.LaneX(lane), L.RoadTopY + yOffset, 0f);
            return o;
        }

        // =====================================================================
        //  Uyarı okları
        // =====================================================================

        void ShowWarning(int lane)
        {
            var L = gm.Layout;
            SpriteRenderer sr;
            if (warningPool.Count > 0) sr = warningPool.Pop();
            else
            {
                var go = new GameObject("Warning");
                go.transform.SetParent(transform, false);
                sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = SpriteFactory.Arrow;
                sr.sortingOrder = 23;
            }
            sr.gameObject.SetActive(true);
            sr.transform.position = new Vector3(L.LaneX(lane), L.RoadTopY - 0.7f, 0f);
            sr.transform.localScale = Vector3.one * L.Scale;
            warnings.Add(new Warning { Renderer = sr, Time = gm.Config.warningTime + 0.2f });

            if (lane == gm.Player.Lane) gm.Feedback.Horn();
        }

        void UpdateWarnings(float sdt)
        {
            for (int i = warnings.Count - 1; i >= 0; i--)
            {
                var w = warnings[i];
                w.Time -= sdt;
                var c = w.Renderer.color;
                c.a = (Mathf.Repeat(w.Time * 8f, 2f) < 1.2f) ? 1f : 0.35f;
                w.Renderer.color = c;
                float pulse = gm.Layout.Scale * (1f + Mathf.Repeat(w.Time * 4f, 1f) * 0.15f);
                w.Renderer.transform.localScale = new Vector3(pulse, pulse, 1f);
                if (w.Time <= 0f)
                {
                    w.Renderer.gameObject.SetActive(false);
                    warningPool.Push(w.Renderer);
                    warnings.RemoveAt(i);
                }
            }
        }

        // =====================================================================
        //  Havuz
        // =====================================================================

        RoadObject Get(RoadObjectType type)
        {
            RoadObject o = pools[type].Count > 0 ? pools[type].Pop() : Create(type);
            o.gameObject.SetActive(true);
            o.Hit = false;
            o.Passed = false;
            o.Changing = false;
            o.WillChange = false;
            o.Phase = Random.value * 3f;
            o.transform.localScale = Vector3.one * gm.Layout.Scale;
            o.Renderer.color = Color.white;
            if (o.Blinker != null) o.Blinker.enabled = false;
            active.Add(o);
            return o;
        }

        RoadObject Create(RoadObjectType type)
        {
            var go = new GameObject(type.ToString());
            go.transform.SetParent(transform, false);
            var o = go.AddComponent<RoadObject>();
            o.Type = type;
            o.Renderer = go.AddComponent<SpriteRenderer>();
            o.Renderer.sortingOrder = 6;
            o.SpeedFactor = 1f;

            switch (type)
            {
                case RoadObjectType.Car:
                    o.BaseSize = new Vector2(1.4f, 2.4f);
                    o.SpeedFactor = 0.75f;
                    AddBlinker(o);
                    break;
                case RoadObjectType.Bus:
                    o.Renderer.sprite = SpriteFactory.Bus;
                    o.BaseSize = new Vector2(1.5f, 4.3f);
                    o.SpeedFactor = 0.6f;
                    break;
                case RoadObjectType.Truck:
                    o.Renderer.sprite = SpriteFactory.Truck;
                    o.BaseSize = new Vector2(1.45f, 3.3f);
                    o.SpeedFactor = 0.65f;
                    break;
                case RoadObjectType.Police:
                    o.Renderer.sprite = SpriteFactory.Police;
                    o.BaseSize = new Vector2(1.4f, 2.4f);
                    o.SpeedFactor = 0.8f;
                    AddBlinker(o);
                    o.SirenA = AddChild(o, SpriteFactory.Siren, new Vector3(-0.2f, -0.02f, 0f), 0.45f, 8);
                    o.SirenB = AddChild(o, SpriteFactory.Siren, new Vector3(0.2f, -0.02f, 0f), 0.45f, 8);
                    break;
                case RoadObjectType.Wreck:
                    o.Renderer.sprite = SpriteFactory.Wreck;
                    o.BaseSize = new Vector2(1.4f, 2.4f);
                    o.Renderer.transform.localRotation = Quaternion.identity;
                    break;
                case RoadObjectType.Cones:
                    o.Renderer.sprite = SpriteFactory.Cones;
                    o.Renderer.sortingOrder = 5;
                    o.BaseSize = new Vector2(2.0f, 0.8f);
                    break;
                case RoadObjectType.Pothole:
                    o.Renderer.sprite = SpriteFactory.Pothole;
                    o.Renderer.sortingOrder = 4;
                    o.BaseSize = new Vector2(1.3f, 0.7f);
                    break;
                case RoadObjectType.Puddle:
                    o.Renderer.sprite = SpriteFactory.Puddle;
                    o.Renderer.sortingOrder = 4;
                    o.BaseSize = new Vector2(1.4f, 0.8f);
                    break;
                case RoadObjectType.Passenger:
                    o.Renderer.sprite = SpriteFactory.Passenger;
                    o.Renderer.sortingOrder = 5;
                    o.BaseSize = new Vector2(1.6f, 1.6f);
                    break;
                case RoadObjectType.DropZone:
                    o.Renderer.sprite = SpriteFactory.DropZone;
                    o.Renderer.sortingOrder = 3;
                    o.BaseSize = new Vector2(1.8f, 1.8f);
                    break;
                case RoadObjectType.Simit:
                    o.Renderer.sprite = SpriteFactory.Simit;
                    o.Renderer.sortingOrder = 5;
                    o.BaseSize = new Vector2(1.2f, 1.2f);
                    break;
                case RoadObjectType.Tea:
                    o.Renderer.sprite = SpriteFactory.Tea;
                    o.Renderer.sortingOrder = 5;
                    o.BaseSize = new Vector2(1.2f, 1.3f);
                    break;
                case RoadObjectType.Heart:
                    o.Renderer.sprite = SpriteFactory.HeartPickup;
                    o.Renderer.sortingOrder = 5;
                    o.BaseSize = new Vector2(1.2f, 1.2f);
                    break;
                case RoadObjectType.Shelter:
                    o.Renderer.sprite = SpriteFactory.Shelter;
                    o.Renderer.sortingOrder = 4;
                    o.BaseSize = Vector2.zero;
                    break;
            }
            return o;
        }

        static void AddBlinker(RoadObject o)
        {
            o.Blinker = AddChild(o, SpriteFactory.Circle, Vector3.zero, 0.45f, 8);
            o.Blinker.color = Palette.Hex("FF9F1C");
            o.Blinker.enabled = false;
        }

        static SpriteRenderer AddChild(RoadObject o, Sprite sprite, Vector3 localPos, float scale, int order)
        {
            var b = new GameObject("Light");
            b.transform.SetParent(o.transform, false);
            b.transform.localPosition = localPos;
            b.transform.localScale = new Vector3(scale, scale, 1f);
            var sr = b.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }

        void Recycle(RoadObject o)
        {
            o.gameObject.SetActive(false);
            active.Remove(o);
            pools[o.Type].Push(o);
        }
    }
}
