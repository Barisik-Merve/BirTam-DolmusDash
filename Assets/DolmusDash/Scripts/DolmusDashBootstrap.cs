using UnityEngine;
using UnityEngine.EventSystems;

namespace DolmusDash
{
    /// <summary>
    /// Oyunu başlatan tek bileşen. Sahnedeki boş bir objeye eklenir; Play'e basınca
    /// kamerayı, yolu, dolmuşu, trafiği ve tüm arayüzü kodla kurar.
    /// Kısayol: Unity menüsü > Dolmuş Dash > 1) Sahneyi Kur ve Aç
    /// </summary>
    public class DolmusDashBootstrap : MonoBehaviour
    {
        [Tooltip("Boş bırakılırsa varsayılan ayarlar kullanılır. Kendi ayarların için: Dolmuş Dash > 2) Ayar Dosyası Oluştur")]
        public GameConfig config;

        [Tooltip("Ekranın ne kadarını para tepsisi kaplasın (üstten)")]
        [Range(0.3f, 0.5f)] public float trayFraction = 0.42f;

        void Awake()
        {
            Application.targetFrameRate = 60;
            Screen.orientation = ScreenOrientation.Portrait;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            if (config == null) config = GameConfig.CreateDefault();

            var cam = SetupCamera();
            EnsureGlobalLight2D();
            EnsureEventSystem();

            var layout = new WorldLayout(cam, trayFraction);
            var gm = new GameObject("GameManager").AddComponent<GameManager>();
            gm.Setup(config, layout, cam);
        }

        static Camera SetupCamera()
        {
            var cam = Camera.main;
            if (cam == null)
            {
                var go = new GameObject("Main Camera");
                go.tag = "MainCamera";
                cam = go.AddComponent<Camera>();
            }
            if (Object.FindFirstObjectByType<AudioListener>() == null)
                cam.gameObject.AddComponent<AudioListener>();

            cam.orthographic = true;
            cam.orthographicSize = 10f;
            cam.transform.position = new Vector3(0f, 0f, -10f);
            cam.transform.rotation = Quaternion.identity;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Palette.Sidewalk;
            return cam;
        }

        /// <summary>
        /// URP 2D projelerinde sprite'lar ışık ister. Sahnede yoksa bir Global Light 2D ekler.
        /// (Reflection ile yapılır; URP olmayan projelerde de hata vermez.)
        /// </summary>
        static void EnsureGlobalLight2D()
        {
            try
            {
                var type = System.Type.GetType("UnityEngine.Rendering.Universal.Light2D, Unity.RenderPipelines.Universal.Runtime");
                if (type == null) return;
                if (Object.FindFirstObjectByType(type) != null) return;
                var go = new GameObject("Global Light 2D");
                var light = go.AddComponent(type);
                var prop = type.GetProperty("lightType");
                if (prop != null && prop.CanWrite)
                    prop.SetValue(light, System.Enum.Parse(prop.PropertyType, "Global"));
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("Dolmuş Dash: Global Light 2D eklenemedi: " + e.Message);
            }
        }

        static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            var module = go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            module.AssignDefaultActions();
#else
            go.AddComponent<StandaloneInputModule>();
#endif
        }
    }
}
