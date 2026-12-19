using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class SetupCVScene
{
    public static string Run()
    {
        // 1. Bed
        var bed = GameObject.Find("Bed");
        if (bed == null)
        {
            bed = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bed.name = "Bed";
            bed.transform.position = new Vector3(0f, 0.25f, 0f);
            bed.transform.localScale = new Vector3(1.4f, 0.5f, 2.2f);
        }

        // 2. Player + Outfits + VFX
        var player = GameObject.Find("Player");
        if (player == null)
        {
            player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 0.5f, 0f);
        }

        var pijama = player.transform.Find("Pijama_Outfit")?.gameObject;
        if (pijama == null)
        {
            pijama = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            pijama.name = "Pijama_Outfit";
            pijama.transform.SetParent(player.transform, false);
            pijama.transform.localPosition = new Vector3(0f, 1f, 0f);
        }
        pijama.SetActive(true);

        var forma = player.transform.Find("Forma_Outfit")?.gameObject;
        if (forma == null)
        {
            forma = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            forma.name = "Forma_Outfit";
            forma.transform.SetParent(player.transform, false);
            forma.transform.localPosition = new Vector3(0f, 1f, 0f);
            var rend = forma.GetComponent<Renderer>();
            if (rend != null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                var mat = new Material(shader);
                mat.color = Color.green;
                rend.sharedMaterial = mat;
            }
        }
        forma.SetActive(false);

        var vfxObj = player.transform.Find("Transform_VFX")?.gameObject;
        if (vfxObj == null)
        {
            vfxObj = new GameObject("Transform_VFX");
            vfxObj.transform.SetParent(player.transform, false);
            vfxObj.transform.localPosition = new Vector3(0f, 1f, 0f);
            var ps = vfxObj.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.playOnAwake = false;
            main.duration = 0.5f;
            main.startLifetime = 0.6f;
            main.startSpeed = 4f;
            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 30) });
        }

        // Attach WakeUpSequence to Player if not present
        var wakeUp = player.GetComponent<WakeUpSequence>();
        if (wakeUp == null)
            wakeUp = player.AddComponent<WakeUpSequence>();

        // Wire serialized fields via SerializedObject
        var so = new SerializedObject(wakeUp);
        so.FindProperty("pijamaOutfit").objectReferenceValue = pijama;
        so.FindProperty("footballOutfit").objectReferenceValue = forma;
        so.FindProperty("transformVfx").objectReferenceValue = vfxObj.GetComponent<ParticleSystem>();
        so.ApplyModifiedPropertiesWithoutUndo();

        // 3. Cinemachine Cameras
        var cmType = Type.GetType("Unity.Cinemachine.CinemachineCamera, Unity.Cinemachine");
        string[] camNames = { "Cam_Bed", "Cam_Skills", "Cam_Experience", "Cam_Contact" };
        Vector3[] camPositions = {
            new Vector3(2.5f, 2.2f, -3.0f),
            new Vector3(-3.0f, 2.0f, 0f),
            new Vector3(3.0f, 2.0f, 2.5f),
            new Vector3(0f, 2.2f, 3.5f)
        };

        for (int i = 0; i < camNames.Length; i++)
        {
            var camObj = GameObject.Find(camNames[i]);
            if (camObj == null)
            {
                camObj = new GameObject(camNames[i]);
                camObj.transform.position = camPositions[i];
                camObj.transform.LookAt(player.transform.position + Vector3.up);
                if (cmType != null)
                {
                    var comp = camObj.AddComponent(cmType);
                    var prop = cmType.GetProperty("Priority");
                    if (prop != null)
                    {
                        var priorityVal = prop.GetValue(comp);
                        var valField = priorityVal.GetType().GetField("Value");
                        if (valField != null)
                        {
                            valField.SetValue(priorityVal, i == 0 ? 10 : 0);
                            prop.SetValue(comp, priorityVal);
                        }
                    }
                }
            }
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        return "Done! Cinemachine=" + (cmType != null);
    }
}
