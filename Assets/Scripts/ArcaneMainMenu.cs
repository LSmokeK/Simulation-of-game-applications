
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ArcaneMainMenu : MonoBehaviour
{
    [Header("Menu")]
    public Texture2D background;
    public string arenaPath;

    [Header("Sound Effects")]
    public AudioClip hoverSound;
    public AudioClip clickSound;

    [Header("Ambient Sounds")]
    public AudioClip bambooSound;
    public AudioClip waterfallSound;
    public AudioClip windSound;

    [Header("Sound Volume")]
    [Range(0f, 1f)]
    public float hoverVolume = 0.25f;

    [Range(0f, 1f)]
    public float clickVolume = 0.4f;

    [Range(0f, 1f)]
    public float bambooVolume = 0.25f;

    [Range(0f, 1f)]
    public float waterfallVolume = 0.2f;

    [Range(0f, 1f)]
    public float windVolume = 0.15f;

    [Header("Visual Effects")]
    public float glowSpeed = 6f;
    public float glowSize = 65f;

    [Header("Environment Animation")]
    [Range(0f, 1f)] public float lanternIntensity = 0.55f;
    [Range(0f, 1f)] public float waterIntensity = 0.28f;
    [Range(0f, 1f)] public float fogIntensity = 0.16f;
    [Range(0f, 1f)] public float leafIntensity = 0.8f;

    private Texture2D leafTexture;
    private Texture2D waterTexture;
    private int panel;
    private int hoveredButton = -1;

    private float volume = 1f;
    private bool fullscreen;
    private bool loading;

    private AudioSource soundSource;
    private Texture2D glowTexture;

    private readonly string[] labels =
    {
        "Play",
        "Settings",
        "Statistics",
        "Exit"
    };

    private readonly float[] glowAmounts = new float[4];

    private readonly Color normalColor =
        new Color(1f, 0.91f, 0.72f);

    private readonly Color hoverColor =
        new Color(0.55f, 1f, 0.72f);

    private void Start()
    {
        volume = PlayerPrefs.GetFloat("ArcaneVolume", 1f);

        AudioListener.volume = volume;
        fullscreen = Screen.fullScreen;

        soundSource = gameObject.AddComponent<AudioSource>();
        soundSource.playOnAwake = false;
        soundSource.spatialBlend = 0f;

        glowTexture = CreateGlowTexture();
        leafTexture = CreateLeafTexture();
        waterTexture = CreateWaterTexture();

        PlayAmbient(bambooSound, bambooVolume);
        PlayAmbient(waterfallSound, waterfallVolume);
        PlayAmbient(windSound, windVolume);
    }

    private void Update()
    {
        // Плавне підсвічування кнопок
        for (int i = 0; i < glowAmounts.Length; i++)
        {
            float target = hoveredButton == i ? 1f : 0f;

            glowAmounts[i] = Mathf.MoveTowards(
                glowAmounts[i],
                target,
                Time.unscaledDeltaTime * glowSpeed
            );
        }
    }

    private void OnGUI()
    {
        float scale = Mathf.Min(
            Screen.width / 1670f,
            Screen.height / 941f
        );

        Matrix4x4 previous = GUI.matrix;

        GUI.matrix = Matrix4x4.TRS(
            new Vector3(
                (Screen.width - 1670f * scale) / 2f,
                (Screen.height - 941f * scale) / 2f,
                0f
            ),
            Quaternion.identity,
            new Vector3(scale, scale, 1f)
        );

        // Фонове зображення
        if (background != null)
        {
            GUI.DrawTexture(
                new Rect(0, 0, 1670, 941),
                background,
                ScaleMode.StretchToFill
            );
        }

        GUIStyle style = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 40,
            fontStyle = FontStyle.Bold
        };

        // Визначення кнопки під курсором
        if (Event.current.type == EventType.Repaint)
        {
            UpdateHover();
        }

        if (Event.current.type == EventType.Repaint)
        {
            DrawEnvironment();
        }

        DrawMainCrystal();

        // Відображення кнопок
        for (int i = 0; i < labels.Length; i++)
        {
            DrawMenuButton(i, style);
        }

        if (panel != 0)
        {
            DrawPanel(style);
        }

        GUI.matrix = previous;
    }

    private Rect GetButtonRect(int index)
    {
        return new Rect(
            200,
            238 + index * 130,
            465,
            92
        );
    }

    private void UpdateHover()
    {
        int newHoveredButton = -1;

        if (panel == 0 && !loading)
        {
            for (int i = 0; i < labels.Length; i++)
            {
                if (GetButtonRect(i).Contains(
                    Event.current.mousePosition))
                {
                    newHoveredButton = i;
                    break;
                }
            }
        }

        // Звук відтворюється один раз при наведенні
        if (newHoveredButton != hoveredButton)
        {
            hoveredButton = newHoveredButton;

            if (hoveredButton >= 0)
            {
                PlaySound(hoverSound, hoverVolume);
            }
        }
    }

    private void DrawMenuButton(int index, GUIStyle style)
    {
        Rect rect = GetButtonRect(index);

        float glow = glowAmounts[index];

        // Підсвічування бічних кристалів
        if (glow > 0f)
        {
            DrawGlow(
                rect.x + 10f,
                rect.center.y,
                glowSize,
                glow * 0.85f
            );

            DrawGlow(
                rect.xMax - 10f,
                rect.center.y,
                glowSize,
                glow * 0.85f
            );
        }

        // Колір тексту
        style.normal.textColor = Color.Lerp(
            normalColor,
            hoverColor,
            glow
        );

        // М'яке світіння навколо тексту
        if (glow > 0f)
        {
            style.normal.textColor = new Color(
                0.2f,
                1f,
                0.45f,
                glow * 0.25f
            );

            GUI.Label(
                new Rect(rect.x - 2f, rect.y,
                    rect.width, rect.height),
                labels[index],
                style
            );

            GUI.Label(
                new Rect(rect.x + 2f, rect.y,
                    rect.width, rect.height),
                labels[index],
                style
            );
        }

        style.normal.textColor = Color.Lerp(
            normalColor,
            hoverColor,
            glow
        );

        GUI.Label(rect, labels[index], style);

        // Невидима кнопка без зміни дерев'яної плашки
        if (panel == 0 && !loading)
        {
            if (GUI.Button(
                rect,
                GUIContent.none,
                GUIStyle.none))
            {
                StartCoroutine(ActivateButton(index));
            }
        }
    }

    private void DrawMainCrystal()
    {
        // Повільна пульсація верхнього кристала
        float pulse =
            0.3f + Mathf.Sin(Time.unscaledTime * 1.5f) * 0.12f;

        DrawGlow(425f, 122f, 95f, pulse);
    }

    private void DrawGlow(
        float x,
        float y,
        float size,
        float intensity)
    {
        if (glowTexture == null)
        {
            return;
        }

        Color previousColor = GUI.color;

        GUI.color = new Color(
            0.2f,
            1f,
            0.45f,
            intensity
        );

        GUI.DrawTexture(
            new Rect(
                x - size / 2f,
                y - size / 2f,
                size,
                size
            ),
            glowTexture
        );

        GUI.color = previousColor;
    }

    private Texture2D CreateGlowTexture()
    {
        int size = 128;

        Texture2D texture = new Texture2D(
            size,
            size,
            TextureFormat.RGBA32,
            false
        );

        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;

        Vector2 center = new Vector2(
            (size - 1) / 2f,
            (size - 1) / 2f
        );

        // Створення плавного світіння
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(
                    new Vector2(x, y),
                    center
                );

                float alpha = Mathf.Clamp01(
                    1f - distance / center.x
                );

                alpha = Mathf.Pow(alpha, 2.5f);

                texture.SetPixel(
                    x,
                    y,
                    new Color(1f, 1f, 1f, alpha)
                );
            }
        }

        texture.Apply();

        return texture;
    }

    private void PlaySound(AudioClip clip, float soundVolume)
    {
        if (clip != null && soundSource != null)
        {
            soundSource.PlayOneShot(clip, soundVolume);
        }
    }

    private void PlayAmbient(AudioClip clip, float soundVolume)
    {
        if (clip == null)
        {
            return;
        }

        AudioSource source =
            gameObject.AddComponent<AudioSource>();

        source.clip = clip;
        source.volume = soundVolume;
        source.loop = true;
        source.spatialBlend = 0f;

        source.Play();
    }

    private IEnumerator ActivateButton(int index)
    {
        loading = true;
        hoveredButton = -1;

        PlaySound(clickSound, clickVolume);

        if (index == 0 || index == 3)
        {
            // Даємо звуку відтворитися перед переходом
            if (clickSound != null)
            {
                yield return new WaitForSecondsRealtime(
                    Mathf.Min(clickSound.length, 0.5f)
                );
            }
        }

        switch (index)
        {
            case 0:
                if (!string.IsNullOrEmpty(arenaPath) && Application.CanStreamedLevelBeLoaded(arenaPath))
                    SceneManager.LoadScene(arenaPath);
                else
                    panel = 3;
                break;

            case 1:
                panel = 1;
                break;

            case 2:
                panel = 2;
                break;

            case 3:
                #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
                break;
        }

        loading = false;
    }

    private string StatisticsText()
    {
        int wins=PlayerPrefs.GetInt("ArcaneStats_VICTORY",0);
        int losses=PlayerPrefs.GetInt("ArcaneStats_DEFEAT",0);
        int draws=PlayerPrefs.GetInt("ArcaneStats_DRAW",0);
        return "Battles: "+(wins+losses+draws)+"\nVictories: "+wins+"\nDefeats: "+losses+"\nDraws: "+draws;
    }
    private void DrawPanel(GUIStyle style)
    {
        GUI.color = new Color(
            0.12f, 0.10f, 0.08f, 0.98f
        );

        GUI.DrawTexture(
            new Rect(780, 210, 700, 500),
            Texture2D.whiteTexture
        );

        GUI.color = Color.white;

        style.normal.textColor = normalColor;

        GUI.Label(
            new Rect(800, 230, 660, 70),
            panel == 1 ? "Settings" : panel == 2 ? "Statistics" : "Play",
            style
        );

        GUIStyle small = new GUIStyle(style)
        {
            fontSize = 27
        };

        if (panel == 1)
        {
            GUI.Label(
                new Rect(850, 320, 550, 50),
                "Volume: " +
                Mathf.RoundToInt(volume * 100) + "%",
                small
            );

            float value = GUI.HorizontalSlider(
                new Rect(900, 390, 450, 35),
                volume,
                0f,
                1f
            );

            if (value != volume)
            {
                volume = value;

                AudioListener.volume = volume;

                PlayerPrefs.SetFloat(
                    "ArcaneVolume",
                    volume
                );

                PlayerPrefs.Save();
            }

            bool valueFullscreen = GUI.Toggle(
                new Rect(900, 450, 400, 40),
                fullscreen,
                "Fullscreen"
            );

            if (valueFullscreen != fullscreen)
            {
                fullscreen = valueFullscreen;
                Screen.fullScreen = fullscreen;
            }
        }
        else
        {
            GUI.Label(
                new Rect(810, 315, 640, 240),
                panel == 2 ? StatisticsText() : "Battle arena will be connected in the next stage",
                small
            );
        }

        if (GUI.Button(
            new Rect(980, 590, 300, 65),
            "Back"))
        {
            PlaySound(clickSound, clickVolume);

            panel = 0;
        }
    }

    // Координати ефектів відповідають фону 1670 x 941.
    private void DrawEnvironment()
    {
        float time = Time.unscaledTime;
        Color previousColor = GUI.color;

        DrawWaterfall(new Rect(975, 451, 66, 92), time);
        DrawWaterfall(new Rect(1038, 572, 65, 83), time + 1.3f);

        DrawLantern(804f, 530f, 75f, time);
        DrawLantern(1590f, 510f, 130f, time + 2f);
        DrawLantern(1198f, 504f, 27f, time + 4f);
        DrawLantern(1004f, 287f, 55f, time + 1f);

        // Туман рухається лише у правій частині меню.
        for (int i = 0; i < 5; i++)
        {
            float phase = time * 0.09f + i * 1.25f;
            float x = 1190f + Mathf.Sin(phase) * 160f;
            float y = 665f + Mathf.Sin(phase * 0.7f) * 45f;
            GUI.color = new Color(0.72f, 0.79f, 0.81f, fogIntensity);
            GUI.DrawTexture(new Rect(x - 210f, y - 35f, 420f, 70f), glowTexture);
        }

        DrawFallingLeaves(time);
        GUI.color = previousColor;
    }

    private void DrawLantern(float x, float y, float size, float time)
    {
        float flicker = 0.65f + Mathf.Sin(time * 7f) * 0.15f
            + Mathf.Sin(time * 13.7f) * 0.1f;

        GUI.color = new Color(1f, 0.57f, 0.19f, lanternIntensity * flicker);
        GUI.DrawTexture(new Rect(x - size / 2f, y - size / 2f, size, size), glowTexture);
    }

    private void DrawWaterfall(Rect area, float time)
    {
        // М'які рухомі відблиски поверх намальованої води.
        GUI.BeginGroup(area);

        for (int i = 0; i < 5; i++)
        {
            float progress = Mathf.Repeat(time * 0.85f + i * 0.2f, 1f);
            float fade = Mathf.Sin(progress * Mathf.PI);
            float x = 7f + i * (area.width - 22f) / 4f + progress * 6f;
            float y = progress * area.height;
            GUI.color = new Color(0.77f, 0.9f, 1f, waterIntensity * fade);
            GUI.DrawTexture(new Rect(x, y - 15f, 10f, 30f), waterTexture);
        }

        GUI.EndGroup();
    }

    private void DrawFallingLeaves(float time)
    {
        for (int i = 0; i < 12; i++)
        {
            float progress = Mathf.Repeat(time * (0.055f + i % 3 * 0.012f) + i * 0.137f, 1f);
            float x = 810f + Mathf.Repeat(i * 137f, 770f)
                + Mathf.Sin(time * 0.8f + i) * 35f;
            float y = -25f + progress * 990f;
            float size = 12f + i % 4 * 3f;
            float fade = Mathf.Clamp01(Mathf.Min(progress, 1f - progress) * 12f);

            Matrix4x4 previousMatrix = GUI.matrix;
            GUIUtility.RotateAroundPivot(Mathf.Sin(time * 1.5f + i) * 100f, new Vector2(x, y));
            GUI.color = new Color(0.85f, 0.26f + i % 3 * 0.06f, 0.13f, leafIntensity * fade);
            GUI.DrawTexture(new Rect(x - size / 2f, y - size / 2f, size, size), leafTexture);
            GUI.matrix = previousMatrix;
        }
    }

    private Texture2D CreateWaterTexture()
    {
        Texture2D texture = new Texture2D(32, 64, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < 64; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                float alpha = Mathf.Pow(Mathf.Sin(Mathf.PI * x / 31f), 3f)
                    * Mathf.Sin(Mathf.PI * y / 63f);
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(alpha)));
            }
        }

        texture.Apply();
        return texture;
    }

    private Texture2D CreateLeafTexture()
    {
        Texture2D texture = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < 64; y++)
        {
            for (int x = 0; x < 64; x++)
            {
                Vector2 point = new Vector2((x - 31.5f) / 31.5f, (y - 31.5f) / 31.5f);
                float angle = Mathf.Atan2(point.y, point.x);
                float radius = 0.48f + 0.29f * Mathf.Cos(5f * (angle - Mathf.PI / 2f));
                float alpha = Mathf.Clamp01((radius - point.magnitude) * 24f);
                float shade = 0.7f + 0.3f * Mathf.Abs(point.x);
                texture.SetPixel(x, y, new Color(shade, shade, shade, alpha));
            }
        }

        texture.Apply();
        return texture;
    }

    private void OnDestroy()
    {
        if (glowTexture != null)
        {
            Destroy(glowTexture);
        }

        if (leafTexture != null)
        {
            Destroy(leafTexture);
        }

        if (waterTexture != null)
        {
            Destroy(waterTexture);
        }
    }
}
