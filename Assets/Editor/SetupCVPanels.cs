using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;

public static class SetupCVPanels
{
    public static string Run()
    {
        var canvas = GameObject.Find("CV_Canvas");
        var managerObj = GameObject.Find("CVManager");
        if (canvas == null || managerObj == null)
            return "Error: CV_Canvas or CVManager not found.";

        var sectionMgr = managerObj.GetComponent<CVSectionManager>();

        string[] panelNames = { "Panel_Bed", "Panel_Skills", "Panel_Experience", "Panel_Contact" };
        foreach (var pn in panelNames)
        {
            var old = canvas.transform.Find(pn);
            if (old != null) Object.DestroyImmediate(old.gameObject);
        }

        var panels = new GameObject[4];

        var vfx = GameObject.Find("Transform_VFX");
        if (vfx != null) Object.DestroyImmediate(vfx);

        // 0. Panel_Bed
        panels[0] = CreateCard("Panel_Bed", canvas.transform, "CAN EMENCE",
            "Tembellikten sahaya (ve işe) çıkmaya hazır.\nBaşlamak için 'Uyandır!' butonuna tıkla.",
            new Vector2(0.03f, 0.55f), new Vector2(460, 200));

        // 1. Panel_Skills (FM 1-20 Style)
        panels[1] = CreateCard("Panel_Skills", canvas.transform, "OYUNCU ÖZELLİKLERİ (FM 1-20)",
            "• Liderlik: 20\n• Organizatörlük: 20\n• İş Bitirici: 20\n• Futbol: 20\n• Hamallık: 15\n• Gurmelik: 10",
            new Vector2(0.03f, 0.35f), new Vector2(460, 320));

        // 2. Panel_Experience
        panels[2] = CreateCard("Panel_Experience", canvas.transform, "KARİYER SEZONLARI",
            "• Cahit Zarifoğlu Anadolu Lisesi\n  Robot Kulübü Organizatörlüğü (6 yıl)\n\n" +
            "• Koru by Hünkar — Komi (9 ay)\n" +
            "• Fatsa Mobilya Dünyası — Montajcı (3 ay)\n" +
            "• İstanbul Kristal — Züccaciye Nakliyatı (6 ay)",
            new Vector2(0.03f, 0.30f), new Vector2(520, 360));

        // 3. Panel_Contact
        panels[3] = CreateCard("Panel_Contact", canvas.transform, "TRANSFER SÖZLEŞMESİ",
            "E-posta: canemence@gmail.com\nInstagram: @canemence\nTikTok: @canemence",
            new Vector2(0.03f, 0.38f), new Vector2(460, 320));

        AddLinkButton(panels[3].transform, "Mail Gönder", "mailto:canemence@gmail.com", new Vector2(0, -55), sectionMgr);
        AddLinkButton(panels[3].transform, "Instagram", "https://instagram.com/canemence", new Vector2(0, -105), sectionMgr);
        AddLinkButton(panels[3].transform, "TikTok", "https://tiktok.com/@canemence", new Vector2(0, -155), sectionMgr);

        // Wire to CVSectionManager
        var so = new SerializedObject(sectionMgr);
        var prop = so.FindProperty("sectionPanels");
        prop.arraySize = panels.Length;
        for (int i = 0; i < panels.Length; i++)
        {
            prop.GetArrayElementAtIndex(i).objectReferenceValue = panels[i];
            panels[i].SetActive(i == 0);
        }
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        return "CV Panels created and wired!";
    }

    private static GameObject CreateCard(string name, Transform parent, string title, string body, Vector2 anchorMin, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMin;
        rt.pivot = new Vector2(0, 0);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = size;

        var img = go.AddComponent<Image>();
        img.color = new Color(0.08f, 0.10f, 0.14f, 0.88f);

        var titleGo = new GameObject("Title");
        titleGo.transform.SetParent(go.transform, false);
        var trt = titleGo.AddComponent<RectTransform>();
        trt.anchorMin = new Vector2(0, 1);
        trt.anchorMax = new Vector2(1, 1);
        trt.pivot = new Vector2(0.5f, 1);
        trt.anchoredPosition = new Vector2(0, -14);
        trt.sizeDelta = new Vector2(-30, 36);
        var tTxt = titleGo.AddComponent<Text>();
        tTxt.text = title;
        tTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tTxt.fontSize = 22;
        tTxt.fontStyle = FontStyle.Bold;
        tTxt.color = new Color(0.3f, 0.9f, 0.45f);

        var bodyGo = new GameObject("Body");
        bodyGo.transform.SetParent(go.transform, false);
        var brt = bodyGo.AddComponent<RectTransform>();
        brt.anchorMin = Vector2.zero;
        brt.anchorMax = Vector2.one;
        brt.offsetMin = new Vector2(18, 15);
        brt.offsetMax = new Vector2(-18, -56);
        var bTxt = bodyGo.AddComponent<Text>();
        bTxt.text = body;
        bTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        bTxt.fontSize = 18;
        bTxt.color = Color.white;

        return go;
    }

    private static void AddLinkButton(Transform parent, string label, string url, Vector2 pos, CVSectionManager mgr)
    {
        var go = new GameObject("Btn_" + label);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(240, 38);

        var img = go.AddComponent<Image>();
        img.color = new Color(0.18f, 0.55f, 0.30f);
        var btn = go.AddComponent<Button>();
        UnityEventTools.AddStringPersistentListener(btn.onClick, mgr.OpenExternalLink, url);

        var txtGo = new GameObject("Text");
        txtGo.transform.SetParent(go.transform, false);
        var trt = txtGo.AddComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;
        var txt = txtGo.AddComponent<Text>();
        txt.text = label;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
        txt.fontSize = 17;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }
}
