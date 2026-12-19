using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;

public static class UpdateVFXAndFreeRoam
{
    public static string Run()
    {
        // 1. Fix Transform_VFX material (no more magenta squares)
        var vfx = GameObject.Find("Transform_VFX");
        if (vfx != null)
        {
            var ps = vfx.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var main = ps.main;
                main.startColor = new Color(1f, 0.85f, 0.1f, 1f); // Sarı kıvılcım
                main.startSize = 0.15f;
            }
            var psr = vfx.GetComponent<ParticleSystemRenderer>();
            if (psr != null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Sprites/Default");
                psr.sharedMaterial = new Material(shader);
            }
        }

        // 2. Rename Btn_Yatak / Btn_Serbest -> Btn_Takil and wire TriggerFreeRoam
        var player = GameObject.Find("Player");
        var wu = player != null ? player.GetComponent<WakeUpSequence>() : null;
        var canvas = GameObject.Find("CV_Canvas");
        var navBar = canvas != null ? canvas.transform.Find("NavBar")?.gameObject : null;
        var btnYatak = navBar != null && navBar.transform.childCount > 0 ? navBar.transform.GetChild(0).gameObject : null;
        if (btnYatak != null)
        {
            btnYatak.name = "Btn_Takil";
            var txt = btnYatak.GetComponentInChildren<Text>();
            if (txt != null) txt.text = "Takıl";

            var btn = btnYatak.GetComponent<Button>();
            if (btn != null && wu != null)
            {
                while (btn.onClick.GetPersistentEventCount() > 0)
                    UnityEventTools.RemovePersistentListener(btn.onClick, 0);
                UnityEventTools.AddPersistentListener(btn.onClick, wu.TriggerFreeRoam);
            }
        }

        // Wire introPanel
        var pBed = GameObject.Find("Panel_Bed");
        if (wu != null && pBed != null)
        {
            var so = new SerializedObject(wu);
            so.FindProperty("introPanel").objectReferenceValue = pBed;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // 3. Disable Gizmos in GameView
        var gvType = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
        if (gvType != null)
        {
            var gv = EditorWindow.GetWindow(gvType, false, null, false);
            if (gv != null)
            {
                var prop = gvType.GetProperty("drawGizmos", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                        ?? gvType.GetProperty("gizmos", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (prop != null && prop.CanWrite)
                    prop.SetValue(gv, false);
            }
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        return "VFX fixed, Serbest button wired, Gizmos disabled!";
    }
}
