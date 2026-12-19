using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class SetupGamingChair
{
    public static string Run()
    {
        var desk = GameObject.Find("Desk_Area");
        var oldChair = GameObject.Find("Gaming_Chair");
        if (oldChair != null) Object.DestroyImmediate(oldChair);

        var chair = new GameObject("Gaming_Chair");
        if (desk != null) chair.transform.SetParent(desk.transform, false);
        chair.transform.localPosition = new Vector3(0f, 0f, -0.75f);
        chair.transform.localScale = Vector3.one * 1.1f;

        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        var blackMat = new Material(shader) { color = new Color(0.10f, 0.10f, 0.11f) };   // Siyah deri
        var fabricMat = new Material(shader) { color = new Color(0.24f, 0.25f, 0.27f) };  // Koyu gri kumaş
        var metalMat = new Material(shader) { color = new Color(0.18f, 0.18f, 0.20f) };

        // 5 Kollu Yıldız Ayak + Tekerlekler + Piston
        for (int i = 0; i < 5; i++)
        {
            var leg = CreateBox("Leg_" + i, chair.transform, Vector3.zero, new Vector3(0.06f, 0.04f, 0.34f), blackMat);
            leg.transform.localEulerAngles = new Vector3(0f, i * 72f, 0f);
            leg.transform.localPosition = leg.transform.forward * 0.16f + new Vector3(0f, 0.06f, 0f);

            var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = "Wheel_" + i;
            wheel.transform.SetParent(chair.transform, false);
            wheel.transform.localPosition = leg.transform.forward * 0.30f + new Vector3(0f, 0.03f, 0f);
            wheel.transform.localScale = new Vector3(0.06f, 0.025f, 0.06f);
            wheel.transform.localEulerAngles = new Vector3(0f, i * 72f, 90f);
            wheel.GetComponent<Renderer>().sharedMaterial = metalMat;
        }
        CreateCylinder("Piston", chair.transform, new Vector3(0f, 0.20f, 0f), new Vector3(0.06f, 0.16f, 0.06f), metalMat);

        // Mouse & Mousepad on Desk
        if (desk != null && desk.transform.Find("Mouse") == null)
        {
            CreateBox("Mousepad", desk.transform, new Vector3(0.42f, 0.79f, -0.15f), new Vector3(0.28f, 0.01f, 0.24f), blackMat);
            CreateBox("Mouse", desk.transform, new Vector3(0.42f, 0.81f, -0.15f), new Vector3(0.07f, 0.03f, 0.11f), metalMat);
        }

        // Oturak (Kumaş orta + Siyah yanlar)
        CreateBox("Seat_Center", chair.transform, new Vector3(0f, 0.38f, 0f), new Vector3(0.42f, 0.09f, 0.48f), fabricMat);
        CreateBox("Seat_Side_L", chair.transform, new Vector3(-0.24f, 0.40f, 0f), new Vector3(0.08f, 0.11f, 0.48f), blackMat);
        CreateBox("Seat_Side_R", chair.transform, new Vector3(0.24f, 0.40f, 0f), new Vector3(0.08f, 0.11f, 0.48f), blackMat);

        // Sırtlık (Hafif geriye yaslı)
        var back = new GameObject("Backrest_Group");
        back.transform.SetParent(chair.transform, false);
        back.transform.localPosition = new Vector3(0f, 0.42f, -0.22f);
        back.transform.localEulerAngles = new Vector3(-8f, 0f, 0f);

        CreateBox("Back_Fabric", back.transform, new Vector3(0f, 0.42f, 0f), new Vector3(0.38f, 0.80f, 0.08f), fabricMat);
        CreateBox("Back_Wing_L", back.transform, new Vector3(-0.22f, 0.38f, 0.03f), new Vector3(0.08f, 0.72f, 0.10f), blackMat);
        CreateBox("Back_Wing_R", back.transform, new Vector3(0.22f, 0.38f, 0.03f), new Vector3(0.08f, 0.72f, 0.10f), blackMat);

        // Boyun & Bel Yastıkları
        CreateBox("Head_Pillow", back.transform, new Vector3(0f, 0.72f, 0.06f), new Vector3(0.26f, 0.14f, 0.07f), fabricMat);
        CreateBox("Lumbar_Pillow", back.transform, new Vector3(0f, 0.18f, 0.06f), new Vector3(0.30f, 0.14f, 0.08f), fabricMat);

        // T-Şekilli Kolçaklar
        CreateBox("Arm_Stem_L", chair.transform, new Vector3(-0.28f, 0.50f, -0.02f), new Vector3(0.04f, 0.18f, 0.05f), blackMat);
        CreateBox("Arm_Pad_L", chair.transform, new Vector3(-0.28f, 0.60f, 0.02f), new Vector3(0.08f, 0.03f, 0.28f), blackMat);
        CreateBox("Arm_Stem_R", chair.transform, new Vector3(0.28f, 0.50f, -0.02f), new Vector3(0.04f, 0.18f, 0.05f), blackMat);
        CreateBox("Arm_Pad_R", chair.transform, new Vector3(0.28f, 0.60f, 0.02f), new Vector3(0.08f, 0.03f, 0.28f), blackMat);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        return "xDrive-style Gaming_Chair created!";
    }

    private static GameObject CreateBox(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    private static void CreateCylinder(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
    }
}
