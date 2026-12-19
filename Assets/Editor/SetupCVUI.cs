using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;

public static class SetupCVUI
{
    public static string Run()
    {
        // 1. EventSystem
        if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        // 2. Canvas
        var canvasObj = GameObject.Find("CV_Canvas");
        if (canvasObj == null)
        {
            canvasObj = new GameObject("CV_Canvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        // 3. CVManager
        var managerObj = GameObject.Find("CVManager");
        if (managerObj == null)
            managerObj = new GameObject("CVManager");

        var sectionMgr = managerObj.GetComponent<CVSectionManager>() ?? managerObj.AddComponent<CVSectionManager>();

        string[] camNames = { "Cam_Bed", "Cam_Skills", "Cam_Experience", "Cam_Contact" };
        var cams = new CinemachineCamera[camNames.Length];
        for (int i = 0; i < camNames.Length; i++)
        {
            var go = GameObject.Find(camNames[i]);
            if (go != null) cams[i] = go.GetComponent<CinemachineCamera>();
        }

        var so = new SerializedObject(sectionMgr);
        var camProp = so.FindProperty("sectionCameras");
        camProp.arraySize = cams.Length;
        for (int i = 0; i < cams.Length; i++)
            camProp.GetArrayElementAtIndex(i).objectReferenceValue = cams[i];
        so.ApplyModifiedPropertiesWithoutUndo();

        // 4. "Maça Hazırla!" Button
        var player = GameObject.Find("Player");
        var wakeUp = player != null ? player.GetComponent<WakeUpSequence>() : null;

        if (canvasObj.transform.Find("Btn_WakeUp") == null)
        {
            var btn = CreateButton("Btn_WakeUp", "Maça Hazırla!", canvasObj.transform, new Vector2(0.5f, 0.2f), new Vector2(280, 70), new Color(0.15f, 0.65f, 0.25f));
            if (wakeUp != null)
                UnityEventTools.AddPersistentListener(btn.onClick, wakeUp.TriggerWakeUp);
        }

        // Bottom Navigation Bar intentionally removed. Sections are opened by clicking the 3D room objects instead.

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        return "UI & CVManager created!";
    }

    private static Button CreateButton(string name, string label, Transform parent, Vector2 anchor, Vector2 size, Color bgColor)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.sizeDelta = size;

        var img = go.AddComponent<Image>();
        img.color = bgColor;
        var btn = go.AddComponent<Button>();

        var txtGo = new GameObject("Text");
        txtGo.transform.SetParent(go.transform, false);
        var txtRt = txtGo.AddComponent<RectTransform>();
        txtRt.anchorMin = Vector2.zero;
        txtRt.anchorMax = Vector2.one;
        txtRt.offsetMin = Vector2.zero;
        txtRt.offsetMax = Vector2.zero;

        var txt = txtGo.AddComponent<Text>();
        txt.text = label;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
        txt.fontSize = 22;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        return btn;
    }
}
