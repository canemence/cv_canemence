using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class SetupSpeechBubble
{
    public static string Run()
    {
        // 1. Remove Panel_Bed & make Btn_WakeUp small and subtle above character
        var canvas = GameObject.Find("CV_Canvas");
        if (canvas != null)
        {
            var pBed = canvas.transform.Find("Panel_Bed");
            if (pBed != null) Object.DestroyImmediate(pBed.gameObject);

            var btnWake = canvas.transform.Find("Btn_WakeUp");
            if (btnWake != null)
            {
                var brt = btnWake.GetComponent<RectTransform>();
                brt.anchorMin = new Vector2(0.36f, 0.62f);
                brt.anchorMax = new Vector2(0.36f, 0.62f);
                brt.sizeDelta = new Vector2(145, 38);
                var bimg = btnWake.GetComponent<Image>();
                if (bimg != null) bimg.color = new Color(0.15f, 0.22f, 0.30f, 0.85f);
                var btxt = btnWake.GetComponentInChildren<Text>();
                if (btxt != null) btxt.fontSize = 17;
            }
        }

        // 2. Create WorldSpace Speech Bubble above Player
        var player = GameObject.Find("Player");
        if (player == null) return "Player not found";

        var oldBubble = GameObject.Find("Speech_Bubble");
        if (oldBubble != null) Object.DestroyImmediate(oldBubble);

        var bubbleGo = new GameObject("Speech_Bubble");
        bubbleGo.transform.position = player.transform.position + new Vector3(0f, 1.55f, 0f);
        var cam = GameObject.Find("Cam_Bed");
        if (cam != null)
            bubbleGo.transform.rotation = Quaternion.LookRotation(bubbleGo.transform.position - cam.transform.position);

        var c = bubbleGo.AddComponent<Canvas>();
        c.renderMode = RenderMode.WorldSpace;
        var rt = bubbleGo.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(320, 90);
        rt.localScale = Vector3.one * 0.006f;

        var bg = bubbleGo.AddComponent<Image>();
        bg.color = Color.white;

        var txtGo = new GameObject("Text");
        txtGo.transform.SetParent(bubbleGo.transform, false);
        var trt = txtGo.AddComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = new Vector2(12, 8);
        trt.offsetMax = new Vector2(-12, -8);

        var txt = txtGo.AddComponent<Text>();
        txt.text = "Zzz... 5 dakika daha...";
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = 24;
        txt.fontStyle = FontStyle.Bold;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = new Color(0.1f, 0.12f, 0.18f);

        bubbleGo.SetActive(false);

        // Wire to WakeUpSequence
        var wu = player.GetComponent<WakeUpSequence>();
        if (wu != null)
        {
            var so = new SerializedObject(wu);
            so.FindProperty("speechBubble").objectReferenceValue = bubbleGo;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        return "Speech_Bubble created & Panel_Bed removed!";
    }
}
