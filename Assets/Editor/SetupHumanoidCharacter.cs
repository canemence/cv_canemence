using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SetupHumanoidCharacter
{
    private static Dictionary<string, Material> matCache;

    public static string Run()
    {
        matCache = new Dictionary<string, Material>();

        var player = GameObject.Find("Player");
        if (player == null)
            return "Error: Player GameObject not found.";

        // 2x boyut (0.58 -> 1.16) + yatakta yastığa uyumlu sırtüstü yatış
        player.transform.localScale = new Vector3(1.16f, 1.16f, 1.16f);
        player.transform.position = new Vector3(-2.3f, 0.78f, 0.62f);
        player.transform.rotation = Quaternion.Euler(-90f, 180f, 0f);

        // Clean existing outfits
        var oldPijama = player.transform.Find("Pijama_Outfit");
        if (oldPijama != null) Object.DestroyImmediate(oldPijama.gameObject);
        var oldForma = player.transform.Find("Forma_Outfit");
        if (oldForma != null) Object.DestroyImmediate(oldForma.gameObject);

        // Milan Škriniar görünümü: açık ten, altın sarısı kısa/fade saç, kirli sarı sakal, açık mavi gözler, kol dövmeleri
        var skin = Mat(new Color(0.96f, 0.81f, 0.69f));
        var blondeHair = Mat(new Color(0.86f, 0.71f, 0.34f));      // Altın sarısı saç (üst)
        var blondeFade = Mat(new Color(0.75f, 0.61f, 0.32f));      // Kısa yan fade saç
        var blondeBeard = Mat(new Color(0.73f, 0.59f, 0.34f));     // Kısa sarışın sakal / kirli sakal
        var eyeBlue = Mat(new Color(0.26f, 0.52f, 0.78f));         // Açık mavi göz
        var eyeDark = Mat(new Color(0.08f, 0.10f, 0.14f));
        var eyeWhite = Mat(new Color(0.97f, 0.98f, 0.99f));
        var mouthCol = Mat(new Color(0.70f, 0.38f, 0.34f));
        var tattooInk = Mat(new Color(0.24f, 0.30f, 0.36f));       // Kol dövmesi detayı

        // Pijama renkleri
        var pijamaTop = Mat(new Color(0.18f, 0.34f, 0.58f));
        var pijamaStripe = Mat(new Color(0.86f, 0.92f, 0.99f));
        var pijamaPants = Mat(new Color(0.13f, 0.24f, 0.44f));
        var slipper = Mat(new Color(0.86f, 0.72f, 0.20f));

        // Fenerbahçe sarı-lacivert çubuklu forma
        var jerseyYellow = Mat(new Color(0.98f, 0.80f, 0.08f));
        var jerseyNavy = Mat(new Color(0.07f, 0.14f, 0.36f));
        var sockWhite = Mat(new Color(0.95f, 0.96f, 0.98f));
        var cleatDark = Mat(new Color(0.10f, 0.11f, 0.14f));
        var cleatGold = Mat(new Color(0.98f, 0.82f, 0.12f));

        // 1. Pijama_Outfit (uyuyan Milan Škriniar tarzı sarışın karakter)
        var pijamaRoot = BuildSkriniarHumanoid(
            "Pijama_Outfit",
            player.transform,
            isSleeping: true,
            skin, blondeHair, blondeFade, blondeBeard, eyeBlue, eyeDark, eyeWhite, mouthCol, tattooInk,
            torsoMain: pijamaTop, torsoStripe: pijamaStripe,
            sleeveMat: pijamaTop, shortsMat: pijamaPants,
            lowerLegMat: pijamaPants, shoeMat: slipper, shoeAccent: pijamaStripe,
            out _, out _, out _, out _, out _);
        pijamaRoot.SetActive(true);

        // 2. Forma_Outfit (uyanık Fenerbahçe formalı, kol dövmeli sarışın futbolcu)
        var formaRoot = BuildSkriniarHumanoid(
            "Forma_Outfit",
            player.transform,
            isSleeping: false,
            skin, blondeHair, blondeFade, blondeBeard, eyeBlue, eyeDark, eyeWhite, mouthCol, tattooInk,
            torsoMain: jerseyYellow, torsoStripe: jerseyNavy,
            sleeveMat: jerseyNavy, shortsMat: jerseyNavy,
            lowerLegMat: sockWhite, shoeMat: cleatDark, shoeAccent: cleatGold,
            out Transform armL, out Transform armR, out Transform legL, out Transform legR, out Transform headPivot);
        formaRoot.SetActive(false);

        // Wire WakeUpSequence references + updated 2x Takıl offset
        var wu = player.GetComponent<WakeUpSequence>();
        if (wu != null)
        {
            var so = new SerializedObject(wu);
            so.FindProperty("pijamaOutfit").objectReferenceValue = pijamaRoot;
            so.FindProperty("footballOutfit").objectReferenceValue = formaRoot;
            so.FindProperty("takilWorldOffset").vector3Value = new Vector3(0f, 2.35f, 0f);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // Attach & wire SimpleHumanoidAnimator
        var anim = player.GetComponent<SimpleHumanoidAnimator>() ?? player.AddComponent<SimpleHumanoidAnimator>();
        var soAnim = new SerializedObject(anim);
        soAnim.FindProperty("leftArmPivot").objectReferenceValue = armL;
        soAnim.FindProperty("rightArmPivot").objectReferenceValue = armR;
        soAnim.FindProperty("leftLegPivot").objectReferenceValue = legL;
        soAnim.FindProperty("rightLegPivot").objectReferenceValue = legR;
        soAnim.FindProperty("headPivot").objectReferenceValue = headPivot;
        soAnim.FindProperty("footballOutfit").objectReferenceValue = formaRoot;
        soAnim.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        return "2x scale blonde Milan Skriniar-style 3D character built and wired!";
    }

    private static GameObject BuildSkriniarHumanoid(
        string name,
        Transform parent,
        bool isSleeping,
        Material skin,
        Material blondeHair,
        Material blondeFade,
        Material blondeBeard,
        Material eyeBlue,
        Material eyeDark,
        Material eyeWhite,
        Material mouthCol,
        Material tattooInk,
        Material torsoMain,
        Material torsoStripe,
        Material sleeveMat,
        Material shortsMat,
        Material lowerLegMat,
        Material shoeMat,
        Material shoeAccent,
        out Transform armLPivot,
        out Transform armRPivot,
        out Transform legLPivot,
        out Transform legRPivot,
        out Transform headPivot)
    {
        var root = new GameObject(name);
        root.transform.SetParent(parent, false);
        root.transform.localPosition = Vector3.zero;

        // ---- HEAD PIVOT (y = 1.48) ----
        var headGo = new GameObject("Head_Pivot");
        headGo.transform.SetParent(root.transform, false);
        headGo.transform.localPosition = new Vector3(0f, 1.48f, 0f);
        headPivot = headGo.transform;

        // Güçlü stoper boynu
        Part(PrimitiveType.Cylinder, "Neck", root.transform, new Vector3(0f, 1.42f, 0f), new Vector3(0.18f, 0.10f, 0.18f), skin);

        // Kafa + köşeli atletik çene yapısı (Škriniar'ın karakteristik yüz hattı)
        Part(PrimitiveType.Sphere, "Head", headPivot, new Vector3(0f, 0.23f, 0f), new Vector3(0.44f, 0.47f, 0.43f), skin);
        Part(PrimitiveType.Cube, "Jaw", headPivot, new Vector3(0f, 0.11f, 0.04f), new Vector3(0.32f, 0.14f, 0.30f), skin);

        // Kısa sarışın sakal / kirli sakal
        Part(PrimitiveType.Cube, "Beard_Chin", headPivot, new Vector3(0f, 0.085f, 0.08f), new Vector3(0.33f, 0.10f, 0.27f), blondeBeard);
        Part(PrimitiveType.Cube, "Beard_Side_L", headPivot, new Vector3(-0.165f, 0.15f, 0.05f), new Vector3(0.045f, 0.14f, 0.24f), blondeBeard);
        Part(PrimitiveType.Cube, "Beard_Side_R", headPivot, new Vector3(0.165f, 0.15f, 0.05f), new Vector3(0.045f, 0.14f, 0.24f), blondeBeard);
        Part(PrimitiveType.Cube, "Mustache", headPivot, new Vector3(0f, 0.148f, 0.205f), new Vector3(0.13f, 0.026f, 0.025f), blondeBeard);

        // Kulaklar
        Part(PrimitiveType.Sphere, "Ear_L", headPivot, new Vector3(-0.22f, 0.22f, 0f), new Vector3(0.075f, 0.105f, 0.075f), skin);
        Part(PrimitiveType.Sphere, "Ear_R", headPivot, new Vector3(0.22f, 0.22f, 0f), new Vector3(0.075f, 0.105f, 0.075f), skin);

        // Škriniar tarzı sarışın kısa fade saç (yanlar kısa fade, üstte hafif kalkık altın sarısı saç)
        Part(PrimitiveType.Sphere, "Hair_Crown", headPivot, new Vector3(0f, 0.34f, -0.01f), new Vector3(0.45f, 0.30f, 0.44f), blondeHair);
        Part(PrimitiveType.Cube, "Hair_Quiff", headPivot, new Vector3(0f, 0.43f, 0.11f), new Vector3(0.33f, 0.11f, 0.22f), blondeHair, Quaternion.Euler(-16f, 0f, 0f));
        Part(PrimitiveType.Cube, "Hair_Fade_L", headPivot, new Vector3(-0.205f, 0.30f, -0.02f), new Vector3(0.055f, 0.14f, 0.28f), blondeFade);
        Part(PrimitiveType.Cube, "Hair_Fade_R", headPivot, new Vector3(0.205f, 0.30f, -0.02f), new Vector3(0.055f, 0.14f, 0.28f), blondeFade);
        Part(PrimitiveType.Cube, "Hair_Back", headPivot, new Vector3(0f, 0.28f, -0.18f), new Vector3(0.36f, 0.22f, 0.10f), blondeFade);

        // Yüz (+Z ileri)
        if (isSleeping)
        {
            Part(PrimitiveType.Cube, "Eye_L", headPivot, new Vector3(-0.085f, 0.245f, 0.205f), new Vector3(0.08f, 0.022f, 0.02f), blondeBeard);
            Part(PrimitiveType.Cube, "Eye_R", headPivot, new Vector3(0.085f, 0.245f, 0.205f), new Vector3(0.08f, 0.022f, 0.02f), blondeBeard);
        }
        else
        {
            Part(PrimitiveType.Sphere, "EyeW_L", headPivot, new Vector3(-0.085f, 0.25f, 0.195f), new Vector3(0.082f, 0.075f, 0.04f), eyeWhite);
            Part(PrimitiveType.Sphere, "EyeW_R", headPivot, new Vector3(0.085f, 0.25f, 0.195f), new Vector3(0.082f, 0.075f, 0.04f), eyeWhite);
            Part(PrimitiveType.Sphere, "Iris_L", headPivot, new Vector3(-0.085f, 0.25f, 0.212f), new Vector3(0.050f, 0.050f, 0.025f), eyeBlue);
            Part(PrimitiveType.Sphere, "Iris_R", headPivot, new Vector3(0.085f, 0.25f, 0.212f), new Vector3(0.050f, 0.050f, 0.025f), eyeBlue);
            Part(PrimitiveType.Sphere, "Pupil_L", headPivot, new Vector3(-0.085f, 0.25f, 0.222f), new Vector3(0.026f, 0.026f, 0.015f), eyeDark);
            Part(PrimitiveType.Sphere, "Pupil_R", headPivot, new Vector3(0.085f, 0.25f, 0.222f), new Vector3(0.026f, 0.026f, 0.015f), eyeDark);
            // Kararlı sarı kaşlar
            Part(PrimitiveType.Cube, "Brow_L", headPivot, new Vector3(-0.085f, 0.308f, 0.202f), new Vector3(0.095f, 0.024f, 0.022f), blondeHair, Quaternion.Euler(0f, 0f, -4f));
            Part(PrimitiveType.Cube, "Brow_R", headPivot, new Vector3(0.085f, 0.308f, 0.202f), new Vector3(0.095f, 0.024f, 0.022f), blondeHair, Quaternion.Euler(0f, 0f, 4f));
        }

        // Burun ve ağız
        Part(PrimitiveType.Cube, "Nose", headPivot, new Vector3(0f, 0.195f, 0.222f), new Vector3(0.045f, 0.075f, 0.05f), skin);
        Part(PrimitiveType.Cube, "Mouth", headPivot, new Vector3(0f, 0.122f, 0.210f), new Vector3(0.095f, 0.020f, 0.02f), mouthCol);

        // ---- ATLETİK GENİŞ OMUZLU GÖVDE (y = 0.82 to 1.38) ----
        Part(PrimitiveType.Cube, "Torso", root.transform, new Vector3(0f, 1.10f, 0f), new Vector3(0.50f, 0.56f, 0.27f), torsoMain);
        Part(PrimitiveType.Cube, "Stripe_L", root.transform, new Vector3(-0.13f, 1.10f, 0f), new Vector3(0.095f, 0.562f, 0.28f), torsoStripe);
        Part(PrimitiveType.Cube, "Stripe_R", root.transform, new Vector3(0.13f, 1.10f, 0f), new Vector3(0.095f, 0.562f, 0.28f), torsoStripe);
        Part(PrimitiveType.Cylinder, "Collar", root.transform, new Vector3(0f, 1.38f, 0f), new Vector3(0.24f, 0.03f, 0.24f), torsoStripe);

        // ---- KOLLAR (Formalı halde Škriniar'ın ikonik kol dövmeleri) ----
        armLPivot = BuildArm("Arm_L_Pivot", root.transform, -0.32f, sleeveMat, skin, tattooInk, isSleeping);
        armRPivot = BuildArm("Arm_R_Pivot", root.transform, 0.32f, sleeveMat, skin, tattooInk, isSleeping);

        // ---- KALÇA / ŞORT ----
        Part(PrimitiveType.Cube, "Hips", root.transform, new Vector3(0f, 0.78f, 0f), new Vector3(0.46f, 0.16f, 0.26f), shortsMat);

        // ---- BACAKLAR ----
        legLPivot = BuildLeg("Leg_L_Pivot", root.transform, -0.13f, shortsMat, skin, lowerLegMat, shoeMat, shoeAccent, isSleeping);
        legRPivot = BuildLeg("Leg_R_Pivot", root.transform, 0.13f, shortsMat, skin, lowerLegMat, shoeMat, shoeAccent, isSleeping);

        return root;
    }

    private static Transform BuildArm(string name, Transform parent, float xPos, Material sleeveMat, Material skin, Material tattooInk, bool longSleeve)
    {
        var pivot = new GameObject(name).transform;
        pivot.SetParent(parent, false);
        pivot.localPosition = new Vector3(xPos, 1.32f, 0f);

        Part(PrimitiveType.Sphere, "Shoulder", pivot, new Vector3(0f, -0.02f, 0f), new Vector3(0.16f, 0.16f, 0.16f), sleeveMat);
        Part(PrimitiveType.Cylinder, "UpperArm", pivot, new Vector3(0f, -0.14f, 0f), new Vector3(0.14f, 0.14f, 0.14f), sleeveMat);
        Part(PrimitiveType.Cylinder, "Forearm", pivot, new Vector3(0f, -0.36f, 0f), new Vector3(0.115f, 0.14f, 0.115f), longSleeve ? sleeveMat : skin);

        // Kısa kollu formada kol dövmesi bantları
        if (!longSleeve)
        {
            Part(PrimitiveType.Cylinder, "Tattoo_1", pivot, new Vector3(0f, -0.31f, 0f), new Vector3(0.119f, 0.035f, 0.119f), tattooInk);
            Part(PrimitiveType.Cylinder, "Tattoo_2", pivot, new Vector3(0f, -0.39f, 0f), new Vector3(0.118f, 0.028f, 0.118f), tattooInk);
        }

        Part(PrimitiveType.Sphere, "Hand", pivot, new Vector3(0f, -0.50f, 0f), new Vector3(0.115f, 0.115f, 0.115f), skin);

        return pivot;
    }

    private static Transform BuildLeg(
        string name,
        Transform parent,
        float xPos,
        Material shortsMat,
        Material skin,
        Material lowerLegMat,
        Material shoeMat,
        Material shoeAccent,
        bool fullPants)
    {
        var pivot = new GameObject(name).transform;
        pivot.SetParent(parent, false);
        pivot.localPosition = new Vector3(xPos, 0.72f, 0f);

        Part(PrimitiveType.Cylinder, "Thigh", pivot, new Vector3(0f, -0.15f, 0f), new Vector3(0.18f, 0.16f, 0.18f), shortsMat);
        Part(PrimitiveType.Sphere, "Knee", pivot, new Vector3(0f, -0.32f, 0f), new Vector3(0.145f, 0.12f, 0.145f), fullPants ? shortsMat : skin);
        Part(PrimitiveType.Cylinder, "Shin", pivot, new Vector3(0f, -0.49f, 0f), new Vector3(0.135f, 0.17f, 0.135f), lowerLegMat);
        Part(PrimitiveType.Cube, "Shoe", pivot, new Vector3(0f, -0.66f, 0.05f), new Vector3(0.155f, 0.11f, 0.27f), shoeMat);
        Part(PrimitiveType.Cube, "Shoe_Stripe", pivot, new Vector3(0f, -0.68f, 0.05f), new Vector3(0.16f, 0.03f, 0.275f), shoeAccent);

        return pivot;
    }

    private static GameObject Part(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 localScale, Material mat, Quaternion? localRot = null)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        var col = go.GetComponent<Collider>();
        if (col != null) Object.DestroyImmediate(col);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = localRot ?? Quaternion.identity;
        go.transform.localScale = localScale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    private static Material Mat(Color c)
    {
        string key = c.ToString();
        if (matCache.TryGetValue(key, out var m)) return m;
        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        m = new Material(shader) { color = c };
        matCache[key] = m;
        return m;
    }
}
