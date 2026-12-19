using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class SetupMiniGoal
{
    public static string Run()
    {
        var room = GameObject.Find("Room");
        var oldGoal = GameObject.Find("Mini_Goal");
        if (oldGoal != null) Object.DestroyImmediate(oldGoal);

        var goal = new GameObject("Mini_Goal");
        if (room != null) goal.transform.SetParent(room.transform, false);

        goal.transform.position = new Vector3(-2.6f, 0f, -2.0f);
        goal.transform.rotation = Quaternion.Euler(0f, 70f, 0f);

        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        var whiteMat = new Material(shader) { color = Color.white };
        var netMat = new Material(shader) { color = new Color(0.96f, 0.96f, 0.98f, 0.65f) };
        netMat.SetFloat("_Surface", 1f); // Transparent in URP Lit
        netMat.renderQueue = 3000;

        // Silindirik Kale Direkleri + Eğimli Arka Destekler (Fotoğraftaki gibi)
        CreateCylinder("Post_L", goal.transform, new Vector3(-0.5f, 0.37f, 0f), new Vector3(0.05f, 0.37f, 0.05f), Vector3.zero, whiteMat);
        CreateCylinder("Post_R", goal.transform, new Vector3(0.5f, 0.37f, 0f), new Vector3(0.05f, 0.37f, 0.05f), Vector3.zero, whiteMat);
        CreateCylinder("Crossbar", goal.transform, new Vector3(0f, 0.74f, 0f), new Vector3(0.05f, 0.52f, 0.05f), new Vector3(0f, 0f, 90f), whiteMat);

        // Eğimli arka destek boruları ve yer çerçevesi
        CreateCylinder("Back_Strut_L", goal.transform, new Vector3(-0.5f, 0.37f, -0.22f), new Vector3(0.04f, 0.43f, 0.04f), new Vector3(31f, 0f, 0f), whiteMat);
        CreateCylinder("Back_Strut_R", goal.transform, new Vector3(0.5f, 0.37f, -0.22f), new Vector3(0.04f, 0.43f, 0.04f), new Vector3(31f, 0f, 0f), whiteMat);
        CreateCylinder("Base_Back", goal.transform, new Vector3(0f, 0.02f, -0.44f), new Vector3(0.04f, 0.5f, 0.04f), new Vector3(0f, 0f, 90f), whiteMat);
        CreateCylinder("Base_L", goal.transform, new Vector3(-0.5f, 0.02f, -0.22f), new Vector3(0.04f, 0.22f, 0.04f), new Vector3(90f, 0f, 0f), whiteMat);
        CreateCylinder("Base_R", goal.transform, new Vector3(0.5f, 0.02f, -0.22f), new Vector3(0.04f, 0.22f, 0.04f), new Vector3(90f, 0f, 0f), whiteMat);

        // Yumuşak İp File (Eğimli arka çerçeveye tam oturan)
        var netGroup = new GameObject("Net_Group");
        netGroup.transform.SetParent(goal.transform, false);

        var backNet = new GameObject("Back_Net");
        backNet.transform.SetParent(netGroup.transform, false);
        backNet.transform.localPosition = new Vector3(0f, 0.37f, -0.22f);
        backNet.transform.localEulerAngles = new Vector3(31f, 0f, 0f);

        for (int i = -6; i <= 6; i++)
            CreateCylinder("Net_V_" + i, backNet.transform, new Vector3(i * 0.078f, 0f, 0f), new Vector3(0.005f, 0.41f, 0.005f), Vector3.zero, netMat);
        for (int j = -3; j <= 3; j++)
            CreateCylinder("Net_H_" + j, backNet.transform, new Vector3(0f, j * 0.11f, 0f), new Vector3(0.005f, 0.49f, 0.005f), new Vector3(0f, 0f, 90f), netMat);

        for (int j = 1; j <= 4; j++)
        {
            float y = j * 0.14f;
            float halfLen = 0.21f * (1f - y / 0.78f);
            CreateCylinder("Net_L_" + j, netGroup.transform, new Vector3(-0.5f, y, -halfLen), new Vector3(0.005f, halfLen, 0.005f), new Vector3(90f, 0f, 0f), netMat);
            CreateCylinder("Net_R_" + j, netGroup.transform, new Vector3(0.5f, y, -halfLen), new Vector3(0.005f, halfLen, 0.005f), new Vector3(90f, 0f, 0f), netMat);
        }

        // Oyuncu koltuğunu 1.6x büyüt
        var chair = GameObject.Find("Gaming_Chair");
        if (chair != null) chair.transform.localScale = Vector3.one * 1.6f;

        // Futbol Topu Deseni (Prosedürel Siyah-Beyaz)
        var ball = GameObject.Find("Soccer_Ball");
        if (ball != null)
        {
            var tex = new Texture2D(128, 128);
            for (int y = 0; y < 128; y++)
            {
                for (int x = 0; x < 128; x++)
                {
                    bool patch = ((x / 24 + y / 24) % 2 == 0) && ((x % 24 > 4 && x % 24 < 20) && (y % 24 > 4 && y % 24 < 20));
                    tex.SetPixel(x, y, patch ? new Color(0.12f, 0.12f, 0.12f) : Color.white);
                }
            }
            tex.Apply();
            var ballMat = new Material(shader) { mainTexture = tex };
            ball.GetComponent<Renderer>().sharedMaterial = ballMat;
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        return "Upgraded Mini_Goal & Soccer_Ball!";
    }

    private static void CreateCylinder(string name, Transform parent, Vector3 pos, Vector3 scale, Vector3 rot, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        go.transform.localEulerAngles = rot;
        go.GetComponent<Renderer>().sharedMaterial = mat;
    }

    private static void CreateBox(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
    }
}
