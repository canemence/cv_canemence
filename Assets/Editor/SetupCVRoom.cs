using Unity.Cinemachine;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class SetupCVRoom
{
    public static string Run()
    {
        var oldRoom = GameObject.Find("Room");
        if (oldRoom != null) Object.DestroyImmediate(oldRoom);

        var room = new GameObject("Room");

        // Materials
        var floorMat = MakeMat(new Color(0.28f, 0.22f, 0.18f));
        var wallMat = MakeMat(new Color(0.18f, 0.21f, 0.27f));
        var pitchMat = MakeMat(new Color(0.14f, 0.52f, 0.22f));
        var woodMat = MakeMat(new Color(0.42f, 0.28f, 0.16f));
        var darkMat = MakeMat(new Color(0.1f, 0.1f, 0.12f));
        var screenMat = MakeMat(new Color(0.15f, 0.65f, 0.95f));
        var goldMat = MakeMat(new Color(0.95f, 0.78f, 0.2f));
        var whiteMat = MakeMat(Color.white);

        // 1. Floor & Walls (L-shape isometric room)
        CreateBox("Floor", room.transform, new Vector3(0, -0.05f, 0), new Vector3(7f, 0.1f, 7f), floorMat);
        CreateBox("Pitch_Rug", room.transform, new Vector3(0.4f, 0.01f, 0.2f), new Vector3(3.2f, 0.02f, 2.2f), pitchMat);
        CreateBox("Wall_Back", room.transform, new Vector3(0, 1.75f, 3.5f), new Vector3(7f, 3.5f, 0.15f), wallMat);
        CreateBox("Wall_Left", room.transform, new Vector3(-3.5f, 1.75f, 0), new Vector3(0.15f, 3.5f, 7f), wallMat);

        // 2. Computer / Dev Desk (Back-Right)
        var desk = new GameObject("Desk_Area");
        desk.transform.SetParent(room.transform, false);
        desk.transform.position = new Vector3(1.8f, 0f, 2.6f);

        CreateBox("Desk_Top", desk.transform, new Vector3(0, 0.75f, 0), new Vector3(1.8f, 0.08f, 0.9f), woodMat);
        CreateBox("Desk_Leg_L", desk.transform, new Vector3(-0.8f, 0.37f, 0), new Vector3(0.08f, 0.74f, 0.8f), darkMat);
        CreateBox("Desk_Leg_R", desk.transform, new Vector3(0.8f, 0.37f, 0), new Vector3(0.08f, 0.74f, 0.8f), darkMat);
        CreateBox("Monitor_Frame", desk.transform, new Vector3(0, 1.15f, 0.25f), new Vector3(0.9f, 0.55f, 0.05f), darkMat);
        CreateBox("Monitor_Screen", desk.transform, new Vector3(0, 1.15f, 0.22f), new Vector3(0.82f, 0.47f, 0.02f), screenMat);
        CreateBox("Keyboard", desk.transform, new Vector3(0, 0.8f, -0.15f), new Vector3(0.5f, 0.03f, 0.18f), darkMat);
        CreateBox("PC_Case", desk.transform, new Vector3(0.68f, 1.0f, 0.1f), new Vector3(0.24f, 0.45f, 0.45f), darkMat);
        CreateBox("Contract_Folder", desk.transform, new Vector3(-0.55f, 0.8f, -0.15f), new Vector3(0.28f, 0.03f, 0.35f), whiteMat);

        // 3. Football & Skills Area (Left Wall)
        var tactics = CreateBox("Tactics_Board", room.transform, new Vector3(-3.38f, 1.8f, -0.5f), new Vector3(0.06f, 1.1f, 1.6f), pitchMat);
        CreateBox("Tactics_Frame", tactics.transform, Vector3.zero, new Vector3(0.04f, 1.18f, 1.68f), whiteMat);

        // Trophy Shelf (Back-Left)
        var shelf = CreateBox("Trophy_Shelf", room.transform, new Vector3(-1.5f, 1.9f, 3.3f), new Vector3(1.6f, 0.06f, 0.35f), woodMat);
        for (int i = 0; i < 3; i++)
        {
            var cup = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cup.name = "Trophy_" + (i + 1);
            cup.transform.SetParent(shelf.transform, false);
            cup.transform.localPosition = new Vector3(-0.35f + i * 0.35f, 0.22f, 0f);
            cup.transform.localScale = new Vector3(0.14f, 0.18f, 0.14f);
            cup.GetComponent<Renderer>().sharedMaterial = goldMat;
        }

        // Soccer Ball on the floor
        var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Soccer_Ball";
        ball.transform.SetParent(room.transform, false);
        ball.transform.position = new Vector3(1.4f, 0.22f, -0.8f);
        ball.transform.localScale = Vector3.one * 0.44f;
        ball.GetComponent<Renderer>().sharedMaterial = whiteMat;

        // 4. Ensure Main Camera has CinemachineBrain
        var mainCam = Camera.main;
        if (mainCam != null && mainCam.GetComponent<CinemachineBrain>() == null)
            mainCam.gameObject.AddComponent<CinemachineBrain>();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        return "Room & CinemachineBrain ready!";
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

    private static Material MakeMat(Color c)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        var m = new Material(shader);
        m.color = c;
        return m;
    }
}
