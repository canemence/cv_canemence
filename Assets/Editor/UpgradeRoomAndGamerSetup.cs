using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class UpgradeRoomAndGamerSetup
{
    public static string Run()
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        var darkMat = new Material(shader) { color = new Color(0.1f, 0.1f, 0.12f) };
        var screenMat = new Material(shader) { color = new Color(0.12f, 0.7f, 1f) };
        screenMat.EnableKeyword("_EMISSION");
        screenMat.SetColor("_EmissionColor", new Color(0.1f, 0.55f, 0.9f) * 1.2f);

        var rgbMat = new Material(shader) { color = new Color(0.8f, 0.1f, 1f) };
        rgbMat.EnableKeyword("_EMISSION");
        rgbMat.SetColor("_EmissionColor", new Color(0.8f, 0.1f, 1f) * 2.0f);

        // 1. Scale Player down so he fits inside Gaming_Chair cleanly
        var player = GameObject.Find("Player");
        if (player != null)
            player.transform.localScale = new Vector3(0.58f, 0.58f, 0.58f);

        // 2. Scale Bed 1.3x
        var bed = GameObject.Find("Bed");
        if (bed != null)
            bed.transform.localScale = new Vector3(1.82f, 0.65f, 2.86f);

        // 3. Upgrade Desk_Area: 1.3x scale, Dual Monitors, PC_Case on the floor with RGB lights
        var desk = GameObject.Find("Desk_Area");
        if (desk != null)
        {
            desk.transform.localScale = Vector3.one * 1.3f;

            // Angle Monitor 1 slightly
            var m1f = desk.transform.Find("Monitor_Frame");
            var m1s = desk.transform.Find("Monitor_Screen");
            if (m1f != null) { m1f.localPosition = new Vector3(-0.35f, 1.12f, 0.25f); m1f.localEulerAngles = new Vector3(0f, -12f, 0f); }
            if (m1s != null) { m1s.localPosition = new Vector3(-0.35f, 1.12f, 0.22f); m1s.localEulerAngles = new Vector3(0f, -12f, 0f); m1s.GetComponent<Renderer>().sharedMaterial = screenMat; }

            // Add Monitor 2 if not present
            if (desk.transform.Find("Monitor_2_Frame") == null)
            {
                var m2f = CreateBox("Monitor_2_Frame", desk.transform, new Vector3(0.45f, 1.12f, 0.20f), new Vector3(0.75f, 0.48f, 0.05f), darkMat);
                m2f.transform.localEulerAngles = new Vector3(0f, 18f, 0f);
                var m2s = CreateBox("Monitor_2_Screen", desk.transform, new Vector3(0.44f, 1.12f, 0.17f), new Vector3(0.68f, 0.42f, 0.02f), screenMat);
                m2s.transform.localEulerAngles = new Vector3(0f, 18f, 0f);
            }

            // Move PC_Case to the floor next to desk & add RGB strips
            var pc = desk.transform.Find("PC_Case");
            if (pc != null)
            {
                pc.localPosition = new Vector3(1.12f, 0.24f, 0.05f);
                if (pc.Find("RGB_Strip") == null)
                {
                    CreateBox("RGB_Strip", pc, new Vector3(0f, 0f, -0.51f), new Vector3(0.15f, 0.85f, 0.04f), rgbMat);
                    CreateBox("RGB_Side", pc, new Vector3(-0.51f, 0f, 0f), new Vector3(0.04f, 0.7f, 0.7f), rgbMat);
                }
            }

            // Desk RGB back strip
            if (desk.transform.Find("Desk_RGB") == null)
                CreateBox("Desk_RGB", desk.transform, new Vector3(0f, 0.75f, 0.46f), new Vector3(1.78f, 0.04f, 0.03f), rgbMat);
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        return "Gamer setup & 1.3x room props updated!";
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
}
