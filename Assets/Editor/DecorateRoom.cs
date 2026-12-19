using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Odanın duvarlarını futbol / sarı-lacivert konseptine göre boyar ve süsler.
// Tekrar çalıştırılabilir: önceki "Room_Decor" nesnesini silip yeniden kurar.
public static class DecorateRoom
{
    private static readonly Color Navy = new Color(0.08f, 0.13f, 0.31f);
    private static readonly Color NavyLight = new Color(0.11f, 0.17f, 0.38f);
    private static readonly Color NavyDark = new Color(0.05f, 0.08f, 0.19f);
    private static readonly Color Royal = new Color(0.12f, 0.24f, 0.62f);
    private static readonly Color Yellow = new Color(0.98f, 0.80f, 0.10f);
    private static readonly Color White = new Color(0.95f, 0.95f, 0.93f);
    private static readonly Color Gold = new Color(0.95f, 0.75f, 0.20f);
    private static readonly Color PitchGreen = new Color(0.12f, 0.48f, 0.22f);
    private static readonly Color PitchGreenLight = new Color(0.15f, 0.55f, 0.26f);
    private static readonly Color OrduPurple = new Color(0.36f, 0.12f, 0.56f);
    private static readonly Color OrduPurpleDark = new Color(0.24f, 0.07f, 0.38f);

    private static Dictionary<string, Material> matCache;
    private static TMP_FontAsset font;

    public static string Run()
    {
        matCache = new Dictionary<string, Material>();
        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/UI/Fonts/SegoeUI_Turkish_SDF.asset");

        var old = GameObject.Find("Room_Decor");
        if (old != null) Object.DestroyImmediate(old);

        var room = GameObject.Find("Room");
        var root = new GameObject("Room_Decor").transform;
        if (room != null) root.SetParent(room.transform, true);

        // 1. Duvar boyası
        var wb = GameObject.Find("Wall_Back");
        var wl = GameObject.Find("Wall_Left");
        if (wb != null) wb.GetComponent<Renderer>().sharedMaterial = Mat(Navy);
        if (wl != null) wl.GetComponent<Renderer>().sharedMaterial = Mat(Navy);

        BuildWallPaint(root);
        BuildBunting(root);
        BuildScarf(root);
        FixTrophies(root);
        BuildJerseyFrame(root);
        BuildNeonSign(root);
        BuildTacticsPoster(root);
        BuildOrduBanner(root);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        return "Room walls painted and decorated!";
    }

    // ---------- Duvar boyası: forma çizgileri, lambri, sarı şerit, süpürgelik ----------
    private static void BuildWallPaint(Transform root)
    {
        var paint = new GameObject("Wall_Paint").transform;
        paint.SetParent(root, false);

        // Üst duvarda forma gibi dikey çizgiler
        for (int i = 0; i < 14; i += 2)
        {
            float c = -3.25f + 0.5f * i;
            Cube("Back_Band_" + i, paint, new Vector3(c, 2.325f, 3.418f), new Vector3(0.5f, 2.11f, 0.01f), Mat(NavyLight));
            Cube("Left_Band_" + i, paint, new Vector3(-3.418f, 2.325f, c), new Vector3(0.01f, 2.11f, 0.5f), Mat(NavyLight));
        }

        // Alt lambri (koyu lacivert)
        Cube("Back_Wainscot", paint, new Vector3(0f, 0.62f, 3.415f), new Vector3(6.85f, 1.04f, 0.012f), Mat(NavyDark));
        Cube("Left_Wainscot", paint, new Vector3(-3.415f, 0.62f, 0f), new Vector3(0.012f, 1.04f, 6.85f), Mat(NavyDark));

        // Sarı ana şerit + ince beyaz şerit
        Cube("Back_Stripe_Yellow", paint, new Vector3(0f, 1.18f, 3.41f), new Vector3(6.85f, 0.08f, 0.012f), Mat(Yellow, 0.25f));
        Cube("Left_Stripe_Yellow", paint, new Vector3(-3.41f, 1.18f, 0f), new Vector3(0.012f, 0.08f, 6.85f), Mat(Yellow, 0.25f));
        Cube("Back_Stripe_White", paint, new Vector3(0f, 1.245f, 3.41f), new Vector3(6.85f, 0.025f, 0.012f), Mat(White));
        Cube("Left_Stripe_White", paint, new Vector3(-3.41f, 1.245f, 0f), new Vector3(0.012f, 0.025f, 6.85f), Mat(White));

        // Süpürgelik ve tavan şeridi
        Cube("Back_Skirting", paint, new Vector3(0f, 0.06f, 3.405f), new Vector3(6.85f, 0.12f, 0.03f), Mat(White));
        Cube("Left_Skirting", paint, new Vector3(-3.405f, 0.06f, 0f), new Vector3(0.03f, 0.12f, 6.85f), Mat(White));
        Cube("Back_Crown", paint, new Vector3(0f, 3.40f, 3.41f), new Vector3(6.85f, 0.06f, 0.012f), Mat(Yellow, 0.2f));
        Cube("Left_Crown", paint, new Vector3(-3.41f, 3.40f, 0f), new Vector3(0.012f, 0.06f, 6.85f), Mat(Yellow, 0.2f));
    }

    // ---------- Tavana yakın bayrak dizisi ----------
    private static void BuildBunting(Transform root)
    {
        var b = new GameObject("Bunting").transform;
        b.SetParent(root, false);

        Cube("Back_String", b, new Vector3(0f, 3.16f, 3.40f), new Vector3(6.7f, 0.012f, 0.012f), Mat(White));
        Cube("Left_String", b, new Vector3(-3.40f, 3.16f, 0f), new Vector3(0.012f, 0.012f, 6.7f), Mat(White));

        for (int i = 0; i <= 16; i++)
        {
            float p = -3.2f + 0.4f * i;
            var col = (i % 2 == 0) ? Mat(Yellow) : Mat(White);
            float tilt = (i % 2 == 0) ? 4f : -4f;
            Cube("Back_Flag_" + i, b, new Vector3(p, 3.04f, 3.395f), new Vector3(0.16f, 0.2f, 0.01f), col, Quaternion.Euler(0f, 0f, tilt));
            Cube("Left_Flag_" + i, b, new Vector3(-3.395f, 3.04f, p), new Vector3(0.01f, 0.2f, 0.16f), col, Quaternion.Euler(tilt, 0f, 0f));
        }
    }

    // ---------- Yatağın üstünde taraftar atkısı ----------
    private static void BuildScarf(Transform root)
    {
        var s = new GameObject("Scarf").transform;
        s.SetParent(root, false);

        const float cx = -2.15f, cy = 2.70f, w = 1.9f;
        Cube("Scarf_Body", s, new Vector3(cx, cy, 3.40f), new Vector3(w, 0.24f, 0.015f), Mat(Royal));
        Cube("Scarf_Edge_Top", s, new Vector3(cx, cy + 0.105f, 3.393f), new Vector3(w, 0.03f, 0.01f), Mat(Yellow));
        Cube("Scarf_Edge_Bottom", s, new Vector3(cx, cy - 0.105f, 3.393f), new Vector3(w, 0.03f, 0.01f), Mat(Yellow));

        for (int side = -1; side <= 1; side += 2)
        {
            for (int k = 0; k < 5; k++)
            {
                float y = cy - 0.09f + k * 0.045f;
                float x = cx + side * (w * 0.5f + 0.04f);
                Cube("Fringe_" + side + "_" + k, s, new Vector3(x, y, 3.40f), new Vector3(0.08f, 0.02f, 0.01f), (k % 2 == 0) ? Mat(Yellow) : Mat(White));
            }
        }

        WorldText("Scarf_Text", s, new Vector3(cx, cy, 3.389f), Quaternion.identity,
            new Vector2(760f, 80f), 0.0025f, "CAN EMENCE  •  10", 46f, Yellow);
    }

    // ---------- Raf üzerindeki kupaları düzgün boyuta getir ----------
    private static void FixTrophies(Transform root)
    {
        var shelf = GameObject.Find("Trophy_Shelf");
        if (shelf == null) return;

        var sp = shelf.transform.position;
        float shelfTop = sp.y + shelf.transform.lossyScale.y * 0.5f;
        var ls = shelf.transform.lossyScale;

        var t = new GameObject("Trophy_Tops").transform;
        t.SetParent(root, false);

        for (int i = 0; i < 3; i++)
        {
            var cup = shelf.transform.Find("Trophy_" + (i + 1));
            if (cup == null) continue;

            float h = (i == 1) ? 0.22f : 0.16f; // ortadaki kupa daha büyük
            var worldScale = new Vector3(0.12f, h, 0.12f);
            cup.localScale = new Vector3(worldScale.x / ls.x, worldScale.y / ls.y, worldScale.z / ls.z);
            cup.position = new Vector3(sp.x - 0.5f + i * 0.5f, shelfTop + h, sp.z);
            cup.rotation = Quaternion.identity;
            var r = cup.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial = Mat(Gold, 0.15f);

            float topY = shelfTop + 2f * h;
            Sphere("Cup_" + i, t, new Vector3(cup.position.x, topY + 0.06f, sp.z), Vector3.one * (i == 1 ? 0.2f : 0.16f), Mat(Gold, 0.15f));
            Cube("Cup_Base_" + i, t, new Vector3(cup.position.x, shelfTop + 0.02f, sp.z), new Vector3(0.18f, 0.04f, 0.18f), Mat(NavyDark));
        }
    }

    // ---------- Çerçeveli 10 numara forma ----------
    private static void BuildJerseyFrame(Transform root)
    {
        var j = new GameObject("Jersey_Frame").transform;
        j.SetParent(root, false);

        const float cx = -0.05f, cy = 2.0f;
        Cube("Frame", j, new Vector3(cx, cy, 3.405f), new Vector3(0.62f, 0.74f, 0.02f), Mat(White));
        Cube("Backing", j, new Vector3(cx, cy, 3.396f), new Vector3(0.56f, 0.68f, 0.01f), Mat(NavyDark));
        Cube("Body", j, new Vector3(cx, cy - 0.04f, 3.39f), new Vector3(0.26f, 0.32f, 0.008f), Mat(Yellow));
        Cube("Sleeve_L", j, new Vector3(cx - 0.18f, cy + 0.06f, 3.39f), new Vector3(0.13f, 0.10f, 0.008f), Mat(Yellow), Quaternion.Euler(0f, 0f, 30f));
        Cube("Sleeve_R", j, new Vector3(cx + 0.18f, cy + 0.06f, 3.39f), new Vector3(0.13f, 0.10f, 0.008f), Mat(Yellow), Quaternion.Euler(0f, 0f, -30f));
        Cube("Collar", j, new Vector3(cx, cy + 0.115f, 3.387f), new Vector3(0.09f, 0.03f, 0.006f), Mat(Royal));

        var canvas = MakeCanvas("Jersey_Text", j, new Vector3(cx, cy - 0.04f, 3.384f), Quaternion.identity, new Vector2(260f, 320f), 0.001f);
        AddText(canvas.transform, "EMENCE", 36f, Royal, new Vector2(0f, 0.72f), new Vector2(1f, 0.95f));
        AddText(canvas.transform, "10", 170f, Royal, new Vector2(0f, 0.05f), new Vector2(1f, 0.75f));

        Cube("Plate", j, new Vector3(cx, cy - 0.43f, 3.405f), new Vector3(0.34f, 0.07f, 0.015f), Mat(Gold, 0.1f));
        WorldText("Plate_Text", j, new Vector3(cx, cy - 0.43f, 3.396f), Quaternion.identity,
            new Vector2(340f, 70f), 0.001f, "KAPTAN", 40f, NavyDark);
    }

    // ---------- Masanın üstünde neon tabela ----------
    private static void BuildNeonSign(Transform root)
    {
        var n = new GameObject("Neon_Sign").transform;
        n.SetParent(root, false);

        const float cx = 1.8f, cy = 2.45f, w = 1.6f, h = 0.40f;
        Cube("Panel", n, new Vector3(cx, cy, 3.405f), new Vector3(w, h, 0.015f), Mat(NavyDark));
        var neon = Mat(Yellow, 2.2f);
        Cube("Border_T", n, new Vector3(cx, cy + h * 0.5f, 3.396f), new Vector3(w, 0.02f, 0.012f), neon);
        Cube("Border_B", n, new Vector3(cx, cy - h * 0.5f, 3.396f), new Vector3(w, 0.02f, 0.012f), neon);
        Cube("Border_L", n, new Vector3(cx - w * 0.5f, cy, 3.396f), new Vector3(0.02f, h, 0.012f), neon);
        Cube("Border_R", n, new Vector3(cx + w * 0.5f, cy, 3.396f), new Vector3(0.02f, h, 0.012f), neon);

        WorldText("Neon_Text", n, new Vector3(cx, cy, 3.394f), Quaternion.identity,
            new Vector2(1560f, 380f), 0.001f, "SAHADA & İŞTE LİDER", 120f, new Color(1f, 0.95f, 0.70f));

        var lightGo = new GameObject("Neon_Glow");
        lightGo.transform.SetParent(n, false);
        lightGo.transform.position = new Vector3(cx, cy - 0.05f, 3.05f);
        var l = lightGo.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = new Color(1f, 0.85f, 0.35f);
        l.intensity = 1.2f;
        l.range = 1.8f;
    }

    // ---------- Sol duvarda, yatağın üstünde 4-3-3 taktik posteri ----------
    private static void BuildTacticsPoster(Transform root)
    {
        var p = new GameObject("Tactics_Poster").transform;
        p.SetParent(root, false);

        const float cz = 1.95f, cy = 1.95f;
        Cube("Frame", p, new Vector3(-3.405f, cy, cz), new Vector3(0.015f, 0.80f, 1.26f), Mat(White));

        var canvas = MakeCanvas("Poster_Canvas", p, new Vector3(-3.396f, cy, cz), Quaternion.Euler(0f, -90f, 0f), new Vector2(1200f, 740f), 0.001f);
        var c = canvas.transform;

        Rect(c, "Bg", 0f, 0f, 1200f, 740f, PitchGreen);
        for (int i = 0; i < 10; i += 2)
            Rect(c, "Stripe_" + i, -560f + 56f + i * 112f, 30f, 112f, 600f, PitchGreenLight);

        // Saha çizgileri (alan: x -560..560, y -270..330)
        const float th = 6f;
        Rect(c, "L_Top", 0f, 330f, 1120f, th, White);
        Rect(c, "L_Bot", 0f, -270f, 1120f, th, White);
        Rect(c, "L_Left", -560f, 30f, th, 600f, White);
        Rect(c, "L_Right", 560f, 30f, th, 600f, White);
        Rect(c, "L_Half", 0f, 30f, th, 600f, White);
        Rect(c, "L_Spot", 0f, 30f, 16f, 16f, White);
        for (int side = -1; side <= 1; side += 2)
        {
            float edge = side * 560f;
            float boxX = side * 420f;
            Rect(c, "Box_T" + side, (edge + boxX) * 0.5f, 160f, 140f, th, White);
            Rect(c, "Box_B" + side, (edge + boxX) * 0.5f, -100f, 140f, th, White);
            Rect(c, "Box_S" + side, boxX, 30f, th, 260f, White);
            float gX = side * 505f;
            Rect(c, "Goal_T" + side, (edge + gX) * 0.5f, 90f, 55f, th, White);
            Rect(c, "Goal_B" + side, (edge + gX) * 0.5f, -30f, 55f, th, White);
            Rect(c, "Goal_S" + side, gX, 30f, th, 120f, White);
        }

        // 4-3-3 dizilişi
        Dot(c, -520f, 30f, "1");
        float[] defY = { -170f, -40f, 100f, 230f };
        string[] defN = { "2", "4", "5", "3" };
        for (int i = 0; i < 4; i++) Dot(c, -340f, defY[i], defN[i]);
        Dot(c, -140f, -100f, "6");
        Dot(c, -140f, 160f, "8");
        float[] fwdY = { -170f, 30f, 230f };
        string[] fwdN = { "7", "9", "11" };
        for (int i = 0; i < 3; i++) Dot(c, 300f, fwdY[i], fwdN[i]);

        // Öne çıkan 10 numara
        var star = Rect(c, "Dot_10", 80f, 30f, 64f, 64f, White);
        AddText(star.transform, "10", 32f, NavyDark, Vector2.zero, Vector2.one);
        var lbl = new GameObject("Lbl_10", typeof(RectTransform));
        lbl.transform.SetParent(c, false);
        var lrt = lbl.GetComponent<RectTransform>();
        lrt.anchoredPosition = new Vector2(80f, -24f);
        lrt.sizeDelta = new Vector2(160f, 40f);
        AddText(lbl.transform, "CAN", 28f, Yellow, Vector2.zero, Vector2.one);

        // Alt başlık şeridi
        var bar = Rect(c, "Title_Bar", 0f, -335f, 1200f, 70f, NavyDark);
        AddText(bar.transform, "4-3-3  •  10 NUMARA: CAN EMENCE", 40f, Yellow, Vector2.zero, Vector2.one);
    }

    // ---------- Sol duvar ön tarafta 52 ORDU flaması (Mor-Beyaz) ----------
    private static void BuildOrduBanner(Transform root)
    {
        var b = new GameObject("Ordu_52_Banner").transform;
        b.SetParent(root, false);

        const float cz = -2.75f, cy = 2.05f;
        Cube("Rod", b, new Vector3(-3.39f, cy + 0.52f, cz), new Vector3(0.03f, 0.03f, 0.72f), Mat(White));
        Cube("Rod_Cap_L", b, new Vector3(-3.39f, cy + 0.52f, cz - 0.37f), new Vector3(0.045f, 0.045f, 0.045f), Mat(Gold, 0.1f));
        Cube("Rod_Cap_R", b, new Vector3(-3.39f, cy + 0.52f, cz + 0.37f), new Vector3(0.045f, 0.045f, 0.045f), Mat(Gold, 0.1f));
        Cube("Body", b, new Vector3(-3.405f, cy, cz), new Vector3(0.012f, 1.0f, 0.6f), Mat(OrduPurple));
        Cube("Stripe_A", b, new Vector3(-3.398f, cy, cz - 0.26f), new Vector3(0.01f, 1.0f, 0.075f), Mat(White));
        Cube("Stripe_B", b, new Vector3(-3.398f, cy, cz + 0.26f), new Vector3(0.01f, 1.0f, 0.075f), Mat(White));
        Cube("Inner_Band", b, new Vector3(-3.399f, cy - 0.17f, cz), new Vector3(0.01f, 0.16f, 0.45f), Mat(OrduPurpleDark));
        Cube("Tip", b, new Vector3(-3.404f, cy - 0.5f, cz), new Vector3(0.012f, 0.42f, 0.42f), Mat(OrduPurple), Quaternion.Euler(45f, 0f, 0f));

        var canvas = MakeCanvas("Banner_Text", b, new Vector3(-3.386f, cy + 0.04f, cz), Quaternion.Euler(0f, -90f, 0f), new Vector2(480f, 800f), 0.001f);
        AddText(canvas.transform, "52", 290f, White, new Vector2(0f, 0.32f), new Vector2(1f, 0.94f));
        AddText(canvas.transform, "ORDU", 82f, White, new Vector2(0f, 0.08f), new Vector2(1f, 0.34f));
    }

    // ======================= Yardımcılar =======================
    private static Material Mat(Color c, float emission = 0f)
    {
        string key = c.ToString() + "_" + emission;
        if (matCache.TryGetValue(key, out var m)) return m;
        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        m = new Material(shader) { color = c, name = "Decor_" + matCache.Count };
        if (emission > 0f)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", c * emission);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        matCache[key] = m;
        return m;
    }

    private static GameObject Cube(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, Quaternion? rot = null)
    {
        return Prim(PrimitiveType.Cube, name, parent, pos, scale, mat, rot);
    }

    private static GameObject Sphere(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
    {
        return Prim(PrimitiveType.Sphere, name, parent, pos, scale, mat, null);
    }

    private static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, Quaternion? rot)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        // Dekor tıklamaları engellemesin
        var col = go.GetComponent<Collider>();
        if (col != null) Object.DestroyImmediate(col);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.rotation = rot ?? Quaternion.identity;
        go.transform.localScale = scale;
        var r = go.GetComponent<Renderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return go;
    }

    private static GameObject MakeCanvas(string name, Transform parent, Vector3 pos, Quaternion rot, Vector2 size, float scale)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.rotation = rot;
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = size;
        rt.localScale = Vector3.one * scale;
        return go;
    }

    private static void WorldText(string name, Transform parent, Vector3 pos, Quaternion rot, Vector2 size, float scale, string text, float fontSize, Color color)
    {
        var canvas = MakeCanvas(name, parent, pos, rot, size, scale);
        AddText(canvas.transform, text, fontSize, color, Vector2.zero, Vector2.one);
    }

    private static TMP_Text AddText(Transform parent, string text, float size, Color color, Vector2 anchorMin, Vector2 anchorMax)
    {
        var go = new GameObject("Text", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        var tmp = go.AddComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static GameObject Rect(Transform parent, string name, float x, float y, float w, float h, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(w, h);
        var img = go.AddComponent<UnityEngine.UI.Image>();
        img.color = color;
        img.raycastTarget = false;
        return go;
    }

    private static void Dot(Transform parent, float x, float y, string num)
    {
        var d = Rect(parent, "Dot_" + num, x, y, 44f, 44f, Yellow);
        AddText(d.transform, num, 24f, NavyDark, Vector2.zero, Vector2.one);
    }
}
