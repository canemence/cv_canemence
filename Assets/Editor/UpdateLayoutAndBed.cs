using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class UpdateLayoutAndBed
{
    public static string Run()
    {
        // 1. Move Bed against left wall & add Fenerbahce blanket + pillow
        var bed = GameObject.Find("Bed");
        if (bed != null)
        {
            bed.transform.position = new Vector3(-2.3f, 0.25f, 1.6f);
            bed.transform.localScale = new Vector3(1.4f, 0.5f, 2.2f);

            // Clean old blanket/pillow if re-running
            for (int i = bed.transform.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(bed.transform.GetChild(i).gameObject);

            var navyMat = MakeMat(new Color(0.05f, 0.12f, 0.35f));   // Lacivert
            var yellowMat = MakeMat(new Color(0.98f, 0.82f, 0.05f)); // Sarı
            var whiteMat = MakeMat(Color.white);

            // Pillow
            var pillow = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pillow.name = "Pillow";
            pillow.transform.SetParent(bed.transform, false);
            pillow.transform.localPosition = new Vector3(0f, 0.62f, 0.38f);
            pillow.transform.localScale = new Vector3(0.75f, 0.25f, 0.22f);
            pillow.GetComponent<Renderer>().sharedMaterial = whiteMat;

            // Fenerbahce Yorgan (Sarı-Lacivert)
            var blanketNavy = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blanketNavy.name = "Blanket_Navy";
            blanketNavy.transform.SetParent(bed.transform, false);
            blanketNavy.transform.localPosition = new Vector3(-0.25f, 0.56f, -0.12f);
            blanketNavy.transform.localScale = new Vector3(0.52f, 0.16f, 0.72f);
            blanketNavy.GetComponent<Renderer>().sharedMaterial = navyMat;

            var blanketYellow = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blanketYellow.name = "Blanket_Yellow";
            blanketYellow.transform.SetParent(bed.transform, false);
            blanketYellow.transform.localPosition = new Vector3(0.25f, 0.56f, -0.12f);
            blanketYellow.transform.localScale = new Vector3(0.52f, 0.16f, 0.72f);
            blanketYellow.GetComponent<Renderer>().sharedMaterial = yellowMat;
        }

        // 2. Place Player lying on the bed
        var player = GameObject.Find("Player");
        if (player != null)
        {
            player.transform.position = new Vector3(-2.3f, 0.72f, 1.5f);
            player.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }

        // 3. Move Cam_Bed further away and higher up
        var camBed = GameObject.Find("Cam_Bed");
        if (camBed != null)
        {
            camBed.transform.position = new Vector3(5.2f, 4.8f, -5.2f);
            camBed.transform.LookAt(new Vector3(0f, 1.0f, 0.5f));
        }

        // 4. Update UI: "Uyandır!" button + hide NavBar initially + wire WakeUpSequence
        var btnWake = GameObject.Find("Btn_WakeUp");
        if (btnWake != null)
        {
            var txt = btnWake.GetComponentInChildren<Text>();
            if (txt != null) txt.text = "Uyandır!";
        }

        var navBar = GameObject.Find("NavBar");
        if (navBar != null)
            navBar.SetActive(false);

        if (player != null)
        {
            var wu = player.GetComponent<WakeUpSequence>();
            if (wu != null)
            {
                var so = new SerializedObject(wu);
                if (btnWake != null) so.FindProperty("wakeUpButton").objectReferenceValue = btnWake;
                if (navBar != null) so.FindProperty("navBar").objectReferenceValue = navBar;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        return "Layout, Fenerbahce bed, and UI updated!";
    }

    private static Material MakeMat(Color c)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        var m = new Material(shader);
        m.color = c;
        return m;
    }
}
