using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class SetupWorldSpaceCV
{
    private const string FontAssetFolder = "Assets/UI/Fonts";
    private const string FontAssetPath = FontAssetFolder + "/SegoeUI_Turkish_SDF.asset";
    private const string SymbolFontAssetPath = FontAssetFolder + "/SegoeUI_Symbol_SDF.asset";

    public static string Run()
    {
        // 0. Ensure TMP Essentials + Turkish-ready DynamicOS SDF Font
        var fontAsset = GetOrCreateTurkishFont();

        // 1. Clean old 2D left panels if any exist
        var uiCanvas = GameObject.Find("CV_Canvas");
        if (uiCanvas != null)
        {
            string[] oldPanels = { "Panel_Bed", "Panel_Skills", "Panel_Experience", "Panel_Contact" };
            foreach (var p in oldPanels)
            {
                var t = uiCanvas.transform.Find(p);
                if (t != null) Object.DestroyImmediate(t.gameObject);
            }
        }

        // Clean old WorldSpace canvases & plaques before rebuilding
        string[] worldCanvases =
        {
            "World_Skills_Canvas",
            "World_Experience_Canvas",
            "World_Experience_Label",
            "World_Contact_Canvas",
            "World_Contact_Label",
            "Skills_Plaque"
        };
        foreach (var wc in worldCanvases)
        {
            var old = GameObject.Find(wc);
            if (old != null) Object.DestroyImmediate(old);
        }

        var mgr = GameObject.Find("CVManager")?.GetComponent<CVSectionManager>();
        var player = GameObject.Find("Player");
        var wakeUp = player != null ? player.GetComponent<WakeUpSequence>() : null;

        // 2. HUD Buttons: compact "Uyandır!" + character-attached smaller "Takıl" (hidden until woken up)
        if (uiCanvas != null)
            SetupHudButtons(uiCanvas.transform, wakeUp, mgr, fontAsset);

        GraphicRaycaster skillsRaycaster = null;
        GraphicRaycaster expRaycaster = null;
        GraphicRaycaster contactRaycaster = null;

        var litShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

        // 3. YETENEKLER -> FM27 Oyuncu Profili Akıllı Tahtası (Tactics_Board)
        var board = GameObject.Find("Tactics_Board");
        if (board != null)
        {
            // Sleek widescreen FM27 smart display proportions on left wall
            board.transform.position = new Vector3(-3.38f, 1.82f, -0.55f);
            board.transform.localScale = new Vector3(0.06f, 1.44f, 2.54f);
            var boardRend = board.GetComponent<Renderer>();
            if (boardRend != null)
                boardRend.sharedMaterial = new Material(litShader) { color = new Color(0.07f, 0.08f, 0.16f) };

            var frame = board.transform.Find("Tactics_Frame");
            if (frame != null)
            {
                frame.localPosition = new Vector3(-0.15f, 0f, 0f);
                frame.localScale = new Vector3(0.85f, 1.04f, 1.03f);
                var frameRend = frame.GetComponent<Renderer>();
                if (frameRend != null)
                    frameRend.sharedMaterial = new Material(litShader) { color = new Color(0.18f, 0.20f, 0.32f) };
            }

            var clickBoard = board.GetComponent<ClickableCVObject>() ?? board.AddComponent<ClickableCVObject>();
            clickBoard.sectionIndex = 1;

            var skillsCanvas = CreateWorldCanvas("World_Skills_Canvas",
                board.transform.position + new Vector3(0.042f, 0f, 0f),
                Quaternion.Euler(0f, -90f, 0f),
                new Vector2(1120f, 630f), 0.00218f);
            skillsRaycaster = skillsCanvas.GetComponent<GraphicRaycaster>();

            BuildFM27PlayerProfileScreen(skillsCanvas, mgr, fontAsset);

            // Üstüne FM27 temalı "YETENEK" plakası
            var plaque = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plaque.name = "Skills_Plaque";
            plaque.transform.position = board.transform.position + new Vector3(0.04f, 0.88f, 0f);
            plaque.transform.localScale = new Vector3(0.04f, 0.22f, 0.82f);
            plaque.GetComponent<Renderer>().sharedMaterial = new Material(litShader) { color = new Color(0.11f, 0.12f, 0.24f) };
            var clickSkills = plaque.AddComponent<ClickableCVObject>();
            clickSkills.sectionIndex = 1;

            var pCanvas = CreateWorldCanvas("World_Skills_Label",
                plaque.transform.position + new Vector3(0.028f, 0f, 0f),
                Quaternion.Euler(0f, -90f, 0f),
                new Vector2(300f, 80f), 0.0026f, false);
            pCanvas.transform.SetParent(plaque.transform, true);
            AddCenteredTitle(pCanvas.transform, fontAsset, "Yetenekler", new Color(0.98f, 0.84f, 0.16f), 34f);

            var camSkills = GameObject.Find("Cam_Skills");
            if (camSkills != null)
            {
                camSkills.transform.position = board.transform.position + new Vector3(2.24f, 0f, 0f);
                camSkills.transform.LookAt(board.transform.position);
            }
        }

        // 4. DENEYİMLER -> Yeşil saha ve beyaz çizgi temalı tıklanabilir deneyim kartları
        var oldExpRug = GameObject.Find("Experience_Rug");
        if (oldExpRug != null) Object.DestroyImmediate(oldExpRug);

        var expRug = GameObject.CreatePrimitive(PrimitiveType.Cube);
        expRug.name = "Experience_Rug";
        var room = GameObject.Find("Room");
        if (room != null) expRug.transform.SetParent(room.transform, false);
        expRug.transform.position = new Vector3(0.4f, 0.015f, -1.55f);
        expRug.transform.localScale = new Vector3(1.55f, 0.022f, 0.55f);
        expRug.GetComponent<Renderer>().sharedMaterial = new Material(litShader) { color = new Color(0.09f, 0.40f, 0.21f) };

        var clickExp = expRug.AddComponent<ClickableCVObject>();
        clickExp.sectionIndex = 2;

        var expLabel = CreateWorldCanvas("World_Experience_Label",
            expRug.transform.position + new Vector3(0f, 0.028f, 0f),
            Quaternion.Euler(90f, 0f, 0f),
            new Vector2(380f, 100f), 0.0039f, false);
        var expLabelBorder = CreatePanel("Pitch_Border", expLabel.transform, Vector2.zero, Vector2.one, new Vector2(6f, 6f), new Vector2(-6f, -6f), new Color(1f, 1f, 1f, 0.06f));
        expLabelBorder.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
        var expLabelOut = expLabelBorder.AddComponent<UnityEngine.UI.Outline>();
        expLabelOut.effectColor = new Color(1f, 1f, 1f, 0.75f);
        expLabelOut.effectDistance = new Vector2(2f, -2f);
        AddCenteredTitle(expLabel.transform, fontAsset, "DENEYİMLER", Color.white, 33f);

        var pitchRug = GameObject.Find("Pitch_Rug");
        if (pitchRug != null)
        {
            var pitchClick = pitchRug.GetComponent<ClickableCVObject>() ?? pitchRug.AddComponent<ClickableCVObject>();
            pitchClick.sectionIndex = 2;

            var expCanvas = CreateWorldCanvas("World_Experience_Canvas",
                pitchRug.transform.position + new Vector3(0f, 0.032f, 0f),
                Quaternion.Euler(90f, 0f, 0f),
                new Vector2(780f, 470f), 0.0036f);
            expRaycaster = expCanvas.GetComponent<GraphicRaycaster>();

            BuildPitchThemedExperienceBoard(expCanvas, mgr, fontAsset);

            var camExp = GameObject.Find("Cam_Experience");
            if (camExp != null)
            {
                camExp.transform.position = pitchRug.transform.position + new Vector3(0f, 3.55f, -0.95f);
                camExp.transform.LookAt(pitchRug.transform.position);
            }
        }

        // 5. İLETİŞİM -> Monitor_Screen üzerinde sekmeli (Instagram / TikTok / Mail) ekran
        var desk = GameObject.Find("Desk_Area");
        var monitor = desk != null ? desk.transform.Find("Monitor_Screen") : null;
        if (monitor != null)
        {
            var contactCanvas = CreateWorldCanvas("World_Contact_Canvas",
                monitor.position + monitor.forward * -0.03f,
                monitor.rotation,
                new Vector2(640f, 360f), 0.0016f);
            contactRaycaster = contactCanvas.GetComponent<GraphicRaycaster>();

            BuildTabbedContactScreen(contactCanvas, mgr, fontAsset);

            var camContact = GameObject.Find("Cam_Contact");
            if (camContact != null)
            {
                camContact.transform.position = monitor.position + monitor.forward * -1.30f + new Vector3(0f, 0.05f, 0f);
                camContact.transform.LookAt(monitor.position);
            }

            var clickContact = monitor.gameObject.GetComponent<ClickableCVObject>() ?? monitor.gameObject.AddComponent<ClickableCVObject>();
            clickContact.sectionIndex = 3;
        }

        // 6. 2. Monitörde sadece "İLETİŞİM" yazsın ve tıklanabilir olsun
        var monitor2 = desk != null ? desk.transform.Find("Monitor_2_Screen") : null;
        if (monitor2 != null)
        {
            var c2 = CreateWorldCanvas("World_Contact_Label",
                monitor2.position + monitor2.forward * -0.03f,
                monitor2.rotation,
                new Vector2(360f, 180f), 0.0024f, false);
            AddCenteredTitle(c2.transform, fontAsset, "İLETİŞİM", Color.white, 40f);

            var clickContact2 = monitor2.gameObject.GetComponent<ClickableCVObject>() ?? monitor2.gameObject.AddComponent<ClickableCVObject>();
            clickContact2.sectionIndex = 3;
        }

        // 7. Wire sectionWorldRaycasters on CVSectionManager
        if (mgr != null)
        {
            var soMgr = new SerializedObject(mgr);
            var rayProp = soMgr.FindProperty("sectionWorldRaycasters");
            if (rayProp != null)
            {
                rayProp.arraySize = 4;
                rayProp.GetArrayElementAtIndex(0).objectReferenceValue = null;
                rayProp.GetArrayElementAtIndex(1).objectReferenceValue = skillsRaycaster;
                rayProp.GetArrayElementAtIndex(2).objectReferenceValue = expRaycaster;
                rayProp.GetArrayElementAtIndex(3).objectReferenceValue = contactRaycaster;
            }
            soMgr.ApplyModifiedPropertiesWithoutUndo();
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        return "FM27 Player Profile Skills screen and Green-White Pitch Experience board built and saved!";
    }

    private static TMP_FontAsset GetOrCreateTurkishFont()
    {
        if (!Directory.Exists("Assets/TextMesh Pro"))
        {
            TMP_PackageResourceImporter.ImportResources(true, false, false);
            AssetDatabase.Refresh();
        }

        var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
        if (existing != null)
        {
            EnsureSymbolFallback(existing);
            return existing;
        }

        if (!Directory.Exists(FontAssetFolder))
            Directory.CreateDirectory(FontAssetFolder);

        TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset("Segoe UI", "Regular", 64)
                               ?? TMP_FontAsset.CreateFontAsset("Arial", "Regular", 64);

        if (fontAsset == null)
        {
            var osFont = Font.CreateDynamicFontFromOSFont("Segoe UI", 36);
            fontAsset = TMP_FontAsset.CreateFontAsset(osFont);
        }

        if (fontAsset != null)
        {
            fontAsset.name = "SegoeUI_Turkish_SDF";
            AssetDatabase.CreateAsset(fontAsset, FontAssetPath);
            if (fontAsset.atlasTextures != null && fontAsset.atlasTextures.Length > 0 && fontAsset.atlasTextures[0] != null)
            {
                fontAsset.atlasTextures[0].name = "SegoeUI_Turkish_SDF Atlas";
                AssetDatabase.AddObjectToAsset(fontAsset.atlasTextures[0], fontAsset);
            }
            if (fontAsset.material != null)
            {
                fontAsset.material.name = "SegoeUI_Turkish_SDF Material";
                AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
            }
            EnsureSymbolFallback(fontAsset);
            AssetDatabase.SaveAssets();
        }

        return fontAsset;
    }

    private static void EnsureSymbolFallback(TMP_FontAsset mainFont)
    {
        if (mainFont == null) return;
        if (mainFont.fallbackFontAssetTable != null && mainFont.fallbackFontAssetTable.Count > 0 && mainFont.fallbackFontAssetTable[0] != null)
            return;

        var sym = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(SymbolFontAssetPath);
        if (sym == null)
        {
            sym = TMP_FontAsset.CreateFontAsset("Segoe UI Symbol", "Regular", 64);
            if (sym != null)
            {
                sym.name = "SegoeUI_Symbol_SDF";
                AssetDatabase.CreateAsset(sym, SymbolFontAssetPath);
                if (sym.atlasTextures != null && sym.atlasTextures.Length > 0 && sym.atlasTextures[0] != null)
                {
                    sym.atlasTextures[0].name = "SegoeUI_Symbol_SDF Atlas";
                    AssetDatabase.AddObjectToAsset(sym.atlasTextures[0], sym);
                }
                if (sym.material != null)
                {
                    sym.material.name = "SegoeUI_Symbol_SDF Material";
                    AssetDatabase.AddObjectToAsset(sym.material, sym);
                }
            }
        }

        if (sym != null)
        {
            if (mainFont.fallbackFontAssetTable == null)
                mainFont.fallbackFontAssetTable = new System.Collections.Generic.List<TMP_FontAsset>();
            mainFont.fallbackFontAssetTable.Add(sym);
            EditorUtility.SetDirty(mainFont);
            AssetDatabase.SaveAssets();
        }
    }

    private static void SetupHudButtons(Transform canvasTransform, WakeUpSequence wakeUp, CVSectionManager mgr, TMP_FontAsset font)
    {
        var oldWake = canvasTransform.Find("Btn_WakeUp");
        if (oldWake != null) Object.DestroyImmediate(oldWake.gameObject);

        var btnWakeGo = CreateStyledHudButton(
            "Btn_WakeUp",
            "Uyandır!",
            canvasTransform,
            new Vector2(0.35f, 0.62f),
            new Vector2(126f, 38f),
            new Color(0.11f, 0.56f, 0.28f, 0.96f),
            new Color(0.98f, 0.84f, 0.16f, 0.85f),
            16f,
            font);

        var btnWake = btnWakeGo.GetComponent<UnityEngine.UI.Button>();
        if (wakeUp != null && btnWake != null)
            UnityEventTools.AddPersistentListener(btnWake.onClick, wakeUp.TriggerWakeUp);

        var oldTakil = canvasTransform.Find("Btn_Takil");
        if (oldTakil != null) Object.DestroyImmediate(oldTakil.gameObject);

        var btnTakilGo = CreateStyledHudButton(
            "Btn_Takil",
            "Takıl",
            canvasTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(114f, 36f),
            new Color(0.08f, 0.16f, 0.34f, 0.96f),
            new Color(0.98f, 0.82f, 0.12f, 0.95f),
            16.5f,
            font);

        btnTakilGo.AddComponent<CanvasGroup>();
        var btnTakil = btnTakilGo.GetComponent<UnityEngine.UI.Button>();
        if (wakeUp != null && btnTakil != null)
            UnityEventTools.AddPersistentListener(btnTakil.onClick, wakeUp.TriggerFreeRoam);

        btnTakilGo.SetActive(false);

        if (wakeUp != null)
        {
            var so = new SerializedObject(wakeUp);
            var wakeProp = so.FindProperty("wakeUpButton");
            if (wakeProp != null) wakeProp.objectReferenceValue = btnWakeGo;

            var takilProp = so.FindProperty("takilButton");
            if (takilProp != null) takilProp.objectReferenceValue = btnTakilGo;

            var mgrProp = so.FindProperty("sectionManager");
            if (mgrProp != null) mgrProp.objectReferenceValue = mgr;

            var worldOffProp = so.FindProperty("takilWorldOffset");
            if (worldOffProp != null) worldOffProp.vector3Value = new Vector3(0f, 2.35f, 0f);

            var screenOffProp = so.FindProperty("takilScreenOffset");
            if (screenOffProp != null) screenOffProp.vector2Value = new Vector2(-74f, 18f);

            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    private static void BuildFM27PlayerProfileScreen(GameObject canvasGo, CVSectionManager mgr, TMP_FontAsset font)
    {
        var root = canvasGo.transform;

        // FM27 Deep Indigo-Slate Canvas Background (1120 x 630) — Sadeleştirilmiş 6 Özellik Profili
        var bg = CreatePanel("FM27_Bg", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.07f, 0.08f, 0.16f, 0.98f));
        bg.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
        var bgOutline = bg.AddComponent<UnityEngine.UI.Outline>();
        bgOutline.effectColor = new Color(0.89f, 0.12f, 0.48f, 0.75f);
        bgOutline.effectDistance = new Vector2(2f, -2f);

        // FM27 Neon Magenta Top Accent Line
        var topRibbon = CreatePanel("Top_Ribbon", bg.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -5f), Vector2.zero, new Color(0.91f, 0.12f, 0.49f, 1f));
        topRibbon.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;

        // Top Player Header Bar (Height: 88px)
        var header = CreatePanel("Header_Bar", bg.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(18f, -96f), new Vector2(-18f, -12f), new Color(0.11f, 0.12f, 0.23f, 0.98f));
        header.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
        var hdrOutline = header.AddComponent<UnityEngine.UI.Outline>();
        hdrOutline.effectColor = new Color(1f, 1f, 1f, 0.08f);
        hdrOutline.effectDistance = new Vector2(1f, -1f);

        // #10 Jersey Badge
        var jersey = CreatePanel("Jersey_Badge", header.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero, new Color(0.08f, 0.16f, 0.36f, 1f));
        var jRt = jersey.GetComponent<RectTransform>();
        jRt.pivot = new Vector2(0f, 0.5f);
        jRt.anchoredPosition = new Vector2(16f, 0f);
        jRt.sizeDelta = new Vector2(58f, 58f);
        jersey.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
        var jOut = jersey.AddComponent<UnityEngine.UI.Outline>();
        jOut.effectColor = new Color(0.98f, 0.82f, 0.12f, 0.95f);
        jOut.effectDistance = new Vector2(2f, -2f);

        CreateTmpText("Jersey_Num", jersey.transform, font, "10", 26f, FontStyles.Bold,
            new Color(0.98f, 0.84f, 0.14f, 1f), TextAlignmentOptions.Center, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        // Player Name + 5 Stars
        CreateTmpText("Player_Name", header.transform, font, "CAN EMENCE", 28f, FontStyles.Bold,
            Color.white, TextAlignmentOptions.BottomLeft,
            new Vector2(0f, 0.46f), new Vector2(0.50f, 1f), new Vector2(90f, 2f), new Vector2(0f, -8f));

        CreateTmpText("Ability_Stars", header.transform, font, "★ ★ ★ ★ ★", 16f, FontStyles.Bold,
            new Color(0.98f, 0.82f, 0.15f, 1f), TextAlignmentOptions.BottomLeft,
            new Vector2(0f, 0.48f), new Vector2(0.65f, 1f), new Vector2(288f, 5f), new Vector2(0f, -8f));

        CreateTmpText("Player_Sub", header.transform, font,
            "Oyun Kurucu & İş Bitirici   •   Ordu / Türkiye   •   Serbest Transfer", 14.5f, FontStyles.Normal,
            new Color(0.72f, 0.78f, 0.90f, 1f), TextAlignmentOptions.TopLeft,
            new Vector2(0f, 0f), new Vector2(0.80f, 0.46f), new Vector2(90f, 8f), new Vector2(0f, -2f));

        // Close Button
        var closeBtn = CreateFlatButton("Btn_Close", header.transform, font, "< Oda", 15f,
            new Color(0.20f, 0.23f, 0.38f, 1f), Color.white,
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-56f, 0f), new Vector2(84f, 36f));

        // ==================== SOL KART (280px): MİNİ SAHA & ÖZET ====================
        var leftTile = CreateFMTile("Tile_Profile", bg.transform, font, "OYUNCU ÖZETİ",
            new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(18f, 18f), new Vector2(304f, -110f));

        var miniPitch = CreatePanel("Mini_Pitch", leftTile.transform,
            new Vector2(0f, 1f), new Vector2(1f, 1f),
            new Vector2(16f, -242f), new Vector2(-16f, -48f),
            new Color(0.08f, 0.42f, 0.22f, 1f));
        miniPitch.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
        var mpOut = miniPitch.AddComponent<UnityEngine.UI.Outline>();
        mpOut.effectColor = new Color(1f, 1f, 1f, 0.65f);
        mpOut.effectDistance = new Vector2(1.5f, -1.5f);

        var halfLine = CreatePanel("Half_Line", miniPitch.transform, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0f, -0.75f), new Vector2(0f, 0.75f), new Color(1f, 1f, 1f, 0.40f));
        halfLine.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
        var topBox = CreatePanel("Top_Box", miniPitch.transform, new Vector2(0.25f, 1f), new Vector2(0.75f, 1f), new Vector2(0f, -28f), Vector2.zero, new Color(1f, 1f, 1f, 0.05f));
        topBox.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
        topBox.AddComponent<UnityEngine.UI.Outline>().effectColor = new Color(1f, 1f, 1f, 0.45f);
        var botBox = CreatePanel("Bot_Box", miniPitch.transform, new Vector2(0.25f, 0f), new Vector2(0.75f, 0f), Vector2.zero, new Vector2(0f, 28f), new Color(1f, 1f, 1f, 0.05f));
        botBox.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
        botBox.AddComponent<UnityEngine.UI.Outline>().effectColor = new Color(1f, 1f, 1f, 0.45f);

        CreatePitchPosMarker(miniPitch.transform, font, "ST", new Vector2(0f, 54f), new Color(0.10f, 0.88f, 0.48f, 1f));
        CreatePitchPosMarker(miniPitch.transform, font, "OOS", new Vector2(0f, 0f), new Color(0.10f, 0.88f, 0.48f, 1f));
        CreatePitchPosMarker(miniPitch.transform, font, "OS", new Vector2(0f, -54f), new Color(0.45f, 0.90f, 0.22f, 1f));

        AddFMInfoRow(leftTile.transform, font, "ROL", "Oyun Kurucu Kaptan", -262f, Color.white);
        AddFMInfoRow(leftTile.transform, font, "KİŞİLİK", "Lider & İş Bitirici", -320f, new Color(0.98f, 0.84f, 0.18f, 1f));
        AddFMInfoRow(leftTile.transform, font, "DURUM", "%100 Maça Hazır", -378f, new Color(0.20f, 0.90f, 0.54f, 1f));

        // ==================== SAĞ ANA KART: SADECE KULLANICININ 6 ÖZELLİĞİ (2x3) ====================
        var rightTile = CreateFMTile("Tile_Attributes", bg.transform, font, "YETENEKLER  (FM 1-20 ÖLÇEĞİ)",
            new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(318f, 18f), new Vector2(-18f, -110f));

        string[] attrNames =
        {
            "Liderlik", "Organizatörlük",
            "İş Bitirici", "Futbol",
            "Hamallık", "Gurmelik"
        };
        string[] attrSub =
        {
            "Zihinsel  •  Kaptanlık", "Zihinsel  •  Planlama",
            "Teknik  •  Sonuç Odaklı", "Teknik  •  Saha Hakimiyeti",
            "Fiziksel  •  Dayanıklılık", "Özel  •  Lezzet Seçimi"
        };
        int[] attrValues = { 20, 20, 20, 20, 15, 10 };

        float cardW = 366f;
        float cardH = 122f;
        float gapX = 18f;
        float gapY = 18f;
        float startX = 18f;
        float startY = -52f;

        for (int i = 0; i < 6; i++)
        {
            int col = i % 2;
            int row = i / 2;
            int val = attrValues[i];
            Color tierCol = GetFMAttributeColor(val);

            var rGo = CreatePanel("Attr_" + i, rightTile.transform,
                new Vector2(0f, 1f), new Vector2(0f, 1f), Vector2.zero, Vector2.zero,
                new Color(0.13f, 0.15f, 0.27f, 0.94f));
            var rRt = rGo.GetComponent<RectTransform>();
            rRt.pivot = new Vector2(0f, 1f);
            rRt.anchoredPosition = new Vector2(startX + col * (cardW + gapX), startY - row * (cardH + gapY));
            rRt.sizeDelta = new Vector2(cardW, cardH);
            rGo.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;

            var rOut = rGo.AddComponent<UnityEngine.UI.Outline>();
            rOut.effectColor = new Color(tierCol.r, tierCol.g, tierCol.b, 0.28f);
            rOut.effectDistance = new Vector2(1.5f, -1.5f);

            var leftBar = CreatePanel("Left_Bar", rGo.transform, new Vector2(0f, 0f), new Vector2(0f, 1f), Vector2.zero, new Vector2(6f, 0f), tierCol);
            leftBar.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;

            CreateTmpText("Name", rGo.transform, font, attrNames[i], 23f, FontStyles.Bold,
                Color.white, TextAlignmentOptions.BottomLeft,
                new Vector2(0f, 0.48f), new Vector2(1f, 1f), new Vector2(20f, 2f), new Vector2(-84f, -10f));

            CreateTmpText("Sub", rGo.transform, font, attrSub[i], 13.5f, FontStyles.Normal,
                new Color(0.66f, 0.73f, 0.86f, 1f), TextAlignmentOptions.TopLeft,
                new Vector2(0f, 0.22f), new Vector2(1f, 0.48f), new Vector2(20f, 0f), new Vector2(-84f, -2f));

            // Large FM 1-20 Rating Pill
            var valBadge = CreatePanel("Rating_Badge", rGo.transform, new Vector2(1f, 0.62f), new Vector2(1f, 0.62f), Vector2.zero, Vector2.zero, tierCol);
            var vbRt = valBadge.GetComponent<RectTransform>();
            vbRt.pivot = new Vector2(1f, 0.5f);
            vbRt.anchoredPosition = new Vector2(-18f, 0f);
            vbRt.sizeDelta = new Vector2(54f, 44f);
            valBadge.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;

            CreateTmpText("Val", valBadge.transform, font, val.ToString(), 24f, FontStyles.Bold,
                new Color(0.05f, 0.09f, 0.14f, 1f), TextAlignmentOptions.Center, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            // Progress Bar
            var track = CreatePanel("Bar_Track", rGo.transform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(20f, 16f), new Vector2(-18f, 26f), new Color(0.06f, 0.07f, 0.14f, 0.96f));
            track.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;

            var fill = CreatePanel("Bar_Fill", track.transform, new Vector2(0f, 0f), new Vector2(Mathf.Clamp01(val / 20f), 1f), Vector2.zero, Vector2.zero, tierCol);
            fill.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
        }

        // Bottom Legend
        var legend = CreatePanel("Legend_Bar", rightTile.transform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(18f, 14f), new Vector2(-18f, 44f), new Color(0.08f, 0.09f, 0.18f, 0.92f));
        legend.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
        CreateTmpText("Legend_Text", legend.transform, font,
            "FM 1-20 Derecelendirme   •   18-20 Seçkin   •   15-17 İyi   •   10-14 Orta",
            13f, FontStyles.Normal, new Color(0.70f, 0.77f, 0.90f, 1f), TextAlignmentOptions.Center,
            Vector2.zero, Vector2.one, new Vector2(8f, 0f), new Vector2(-8f, 0f));

        // Wire simplified FMPlayerProfileController
        var ctrl = canvasGo.AddComponent<FMPlayerProfileController>();
        var so = new SerializedObject(ctrl);
        so.FindProperty("closeButton").objectReferenceValue = closeBtn;
        so.FindProperty("sectionManager").objectReferenceValue = mgr;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static GameObject CreateFMTile(string name, Transform parent, TMP_FontAsset font, string headerTitle, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        var tile = CreatePanel(name, parent, anchorMin, anchorMax, offsetMin, offsetMax, new Color(0.10f, 0.11f, 0.21f, 0.97f));
        tile.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
        var outl = tile.AddComponent<UnityEngine.UI.Outline>();
        outl.effectColor = new Color(1f, 1f, 1f, 0.08f);
        outl.effectDistance = new Vector2(1f, -1f);

        var hdr = CreatePanel("Tile_Header", tile.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -34f), Vector2.zero, new Color(0.13f, 0.15f, 0.28f, 1f));
        hdr.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;

        CreateTmpText("Header_Label", hdr.transform, font, headerTitle, 13f, FontStyles.Bold,
            new Color(0.05f, 0.86f, 0.98f, 1f), TextAlignmentOptions.MidlineLeft,
            Vector2.zero, Vector2.one, new Vector2(14f, 0f), new Vector2(-14f, 0f));

        return tile;
    }

    private static void CreatePitchPosMarker(Transform pitch, TMP_FontAsset font, string posCode, Vector2 anchoredPos, Color dotColor)
    {
        var pill = CreatePanel("Pos_" + posCode, pitch, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, dotColor);
        var rt = pill.GetComponent<RectTransform>();
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = new Vector2(62f, 26f);
        pill.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;

        var outl = pill.AddComponent<UnityEngine.UI.Outline>();
        outl.effectColor = Color.white;
        outl.effectDistance = new Vector2(1.5f, -1.5f);

        CreateTmpText("Txt", pill.transform, font, posCode + " 20", 12.5f, FontStyles.Bold,
            new Color(0.04f, 0.16f, 0.08f, 1f), TextAlignmentOptions.Center, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
    }

    private static void AddFMInfoRow(Transform parent, TMP_FontAsset font, string caption, string value, float topY, Color valColor)
    {
        var box = CreatePanel("Info_" + caption, parent, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(14f, topY - 44f), new Vector2(-14f, topY), new Color(0.08f, 0.09f, 0.18f, 0.92f));
        box.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;

        CreateTmpText("Cap", box.transform, font, caption, 10.5f, FontStyles.Bold,
            new Color(0.58f, 0.66f, 0.80f, 1f), TextAlignmentOptions.BottomLeft,
            new Vector2(0f, 0.5f), new Vector2(1f, 1f), new Vector2(10f, 0f), new Vector2(-10f, -3f));

        CreateTmpText("Val", box.transform, font, value, 13.5f, FontStyles.Bold,
            valColor, TextAlignmentOptions.TopLeft,
            new Vector2(0f, 0f), new Vector2(1f, 0.52f), new Vector2(10f, 3f), new Vector2(-10f, 0f));
    }

    private static Color GetFMAttributeColor(int val)
    {
        if (val >= 18) return new Color(0.10f, 0.86f, 0.54f, 1f); // FM27 Exceptional Emerald
        if (val >= 15) return new Color(0.64f, 0.90f, 0.20f, 1f); // FM27 Good Lime
        return new Color(0.96f, 0.72f, 0.16f, 1f);                // FM27 Average Amber
    }

    private static void BuildPitchThemedExperienceBoard(GameObject canvasGo, CVSectionManager mgr, TMP_FontAsset font)
    {
        var root = canvasGo.transform;

        // Stadium Turf Green Board + Crisp Chalk-White Pitch Outline
        var boardBg = CreatePanel("Board_Bg", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.07f, 0.30f, 0.16f, 0.96f));
        boardBg.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
        var boardOutline = boardBg.AddComponent<UnityEngine.UI.Outline>();
        boardOutline.effectColor = new Color(1f, 1f, 1f, 0.92f);
        boardOutline.effectDistance = new Vector2(3f, -3f);

        // Subtle Lighter Turf Stripes + Chalk Midfield Line for Authentic Football Pitch Feel
        var turfStripe1 = CreatePanel("Turf_Stripe_1", boardBg.transform, new Vector2(0.25f, 0f), new Vector2(0.50f, 1f), Vector2.zero, new Vector2(0f, -62f), new Color(1f, 1f, 1f, 0.03f));
        turfStripe1.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
        var turfStripe2 = CreatePanel("Turf_Stripe_2", boardBg.transform, new Vector2(0.75f, 0f), new Vector2(1.00f, 1f), Vector2.zero, new Vector2(0f, -62f), new Color(1f, 1f, 1f, 0.03f));
        turfStripe2.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;

        // Header Bar (Deep Emerald + Chalk White Bottom Line)
        var header = CreatePanel("Header_Bar", boardBg.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -62f), Vector2.zero, new Color(0.05f, 0.22f, 0.12f, 0.98f));
        var headerLine = CreatePanel("Chalk_Line", header.transform, new Vector2(0f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, 2f), new Color(1f, 1f, 1f, 0.75f));
        headerLine.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;

        CreateTmpText("Header_Title", header.transform, font, "KARİYER & DENEYİMLER", 24f, FontStyles.Bold,
            Color.white, TextAlignmentOptions.MidlineLeft,
            new Vector2(0f, 0.5f), new Vector2(0.68f, 1f), new Vector2(22f, -4f), new Vector2(0f, -4f));

        CreateTmpText("Header_Subtitle", header.transform, font, "Detayını öne çıkarmak için soldaki deneyim kartlarından birine tıkla", 13.5f, FontStyles.Normal,
            new Color(0.78f, 0.96f, 0.84f, 1f), TextAlignmentOptions.MidlineLeft,
            new Vector2(0f, 0f), new Vector2(0.82f, 0.52f), new Vector2(22f, 4f), new Vector2(0f, 2f));

        // White-bordered pitch back button
        var closeBtn = CreateFlatButton("Btn_Close", header.transform, font, "< Oda", 15f,
            new Color(0.94f, 0.99f, 0.95f, 0.96f), new Color(0.05f, 0.24f, 0.12f, 1f),
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-54f, 0f), new Vector2(80f, 32f));

        // Left Selector Column (4 Clickable Pitch-Themed Experience Cards)
        string[] cardTitles =
        {
            "Robot Kulübü",
            "Koru by Hünkar",
            "Fatsa Mobilya Dünyası",
            "İstanbul Kristal"
        };
        string[] cardSubs =
        {
            "Organizatör  •  6 Yıl",
            "Komi  •  9 Ay",
            "Montajcı  •  3 Ay",
            "Züccaciye Nakliyatı  •  6 Ay"
        };

        var cardButtons = new UnityEngine.UI.Button[4];
        var cardRects = new RectTransform[4];
        var cardBgs = new UnityEngine.UI.Image[4];
        var cardOutlines = new UnityEngine.UI.Outline[4];
        var cardBars = new UnityEngine.UI.Image[4];
        var cardTitleTxts = new TMP_Text[4];
        var cardSubTxts = new TMP_Text[4];

        float cardHeight = 82f;
        float cardSpacing = 12f;
        float topOffset = -78f;

        for (int i = 0; i < 4; i++)
        {
            var cGo = new GameObject("ExpCard_" + (i + 1));
            cGo.transform.SetParent(boardBg.transform, false);
            var crt = cGo.AddComponent<RectTransform>();
            crt.anchorMin = new Vector2(0f, 1f);
            crt.anchorMax = new Vector2(0f, 1f);
            crt.pivot = new Vector2(0f, 1f);
            crt.anchoredPosition = new Vector2(20f, topOffset - i * (cardHeight + cardSpacing));
            crt.sizeDelta = new Vector2(268f, cardHeight);

            var cImg = cGo.AddComponent<UnityEngine.UI.Image>();
            cImg.color = new Color(0.08f, 0.33f, 0.18f, 0.94f);

            var cOutline = cGo.AddComponent<UnityEngine.UI.Outline>();
            cOutline.effectColor = new Color(1f, 1f, 1f, 0.30f);
            cOutline.effectDistance = new Vector2(1.5f, -1.5f);

            var cBtn = cGo.AddComponent<UnityEngine.UI.Button>();

            var leftBar = CreatePanel("Accent_Bar", cGo.transform, new Vector2(0f, 0f), new Vector2(0f, 1f), Vector2.zero, new Vector2(7f, 0f), Color.white);
            leftBar.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;

            var titleTmp = CreateTmpText("Card_Title", cGo.transform, font, cardTitles[i], 18.5f, FontStyles.Bold,
                Color.white, TextAlignmentOptions.BottomLeft,
                new Vector2(0f, 0.48f), new Vector2(1f, 1f), new Vector2(18f, 2f), new Vector2(-12f, -8f));

            var subTmp = CreateTmpText("Card_Sub", cGo.transform, font, cardSubs[i], 14.5f, FontStyles.Bold,
                new Color(0.78f, 0.95f, 0.83f, 1f), TextAlignmentOptions.TopLeft,
                new Vector2(0f, 0f), new Vector2(1f, 0.48f), new Vector2(18f, 8f), new Vector2(-12f, -2f));

            cardButtons[i] = cBtn;
            cardRects[i] = crt;
            cardBgs[i] = cImg;
            cardOutlines[i] = cOutline;
            cardBars[i] = leftBar.GetComponent<UnityEngine.UI.Image>();
            cardTitleTxts[i] = titleTmp;
            cardSubTxts[i] = subTmp;
        }

        // Right Spotlight Card (Rich Emerald Turf Card + Crisp White Chalk Border + Vibrant Top Accent)
        var spotGo = CreatePanel("Spotlight_Card", boardBg.transform,
            new Vector2(0f, 0f), new Vector2(1f, 1f),
            new Vector2(308f, 22f), new Vector2(-20f, -78f),
            new Color(0.06f, 0.26f, 0.14f, 0.98f));
        var spotRt = spotGo.GetComponent<RectTransform>();
        spotRt.pivot = new Vector2(0.5f, 0.5f);

        var spotOutline = spotGo.AddComponent<UnityEngine.UI.Outline>();
        spotOutline.effectColor = new Color(1f, 1f, 1f, 0.72f);
        spotOutline.effectDistance = new Vector2(2f, -2f);

        var spotTopBar = CreatePanel("Top_Accent", spotGo.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -7f), Vector2.zero, new Color(0.98f, 0.80f, 0.10f, 1f));
        spotTopBar.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;

        // Duration Badge Pill
        var badgeGo = CreatePanel("Duration_Badge", spotGo.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), Vector2.zero, Vector2.zero, new Color(0.98f, 0.80f, 0.10f, 1f));
        var badgeRt = badgeGo.GetComponent<RectTransform>();
        badgeRt.pivot = new Vector2(0f, 1f);
        badgeRt.anchoredPosition = new Vector2(24f, -22f);
        badgeRt.sizeDelta = new Vector2(265f, 30f);
        badgeGo.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;

        var badgeTxt = CreateTmpText("Badge_Text", badgeGo.transform, font, "6 YIL  •  KAPTAN & ORGANİZATÖR", 13.5f, FontStyles.Bold,
            new Color(0.05f, 0.16f, 0.09f, 1f), TextAlignmentOptions.Center,
            Vector2.zero, Vector2.one, new Vector2(8f, 0f), new Vector2(-8f, 0f));

        // Company Heading (Pure Chalk White)
        var companyTxt = CreateTmpText("Company_Title", spotGo.transform, font, "Cahit Zarifoğlu Anadolu Lisesi", 26f, FontStyles.Bold,
            Color.white, TextAlignmentOptions.MidlineLeft,
            new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(24f, -96f), new Vector2(-24f, -58f));

        // Role Subtitle
        var roleTxt = CreateTmpText("Role_Title", spotGo.transform, font, "Robot Kulübü Organizatörlüğü", 19f, FontStyles.Bold,
            new Color(0.98f, 0.86f, 0.25f, 1f), TextAlignmentOptions.MidlineLeft,
            new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(24f, -130f), new Vector2(-24f, -98f));

        // Chalk White Divider Line
        var div = CreatePanel("Divider", spotGo.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(24f, -142f), new Vector2(-24f, -140f), new Color(1f, 1f, 1f, 0.35f));
        div.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;

        // Summary Text
        var summaryTxt = CreateTmpText("Summary_Text", spotGo.transform, font,
            "Lise robotik kulübünün 6 yıl boyunca organizasyon, ekip koordinasyonu ve etkinlik süreçlerini yönetti.",
            16.5f, FontStyles.Normal, new Color(0.92f, 0.99f, 0.94f, 1f), TextAlignmentOptions.TopLeft,
            new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(24f, -220f), new Vector2(-24f, -152f));

        // Crisp White/Emerald Inner Highlights Box
        var hiBox = CreatePanel("Highlights_Box", spotGo.transform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(24f, 20f), new Vector2(-24f, 134f), new Color(0.04f, 0.18f, 0.10f, 0.92f));
        hiBox.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
        var hiOut = hiBox.AddComponent<UnityEngine.UI.Outline>();
        hiOut.effectColor = new Color(1f, 1f, 1f, 0.28f);

        var hiTxt = CreateTmpText("Highlights_Text", hiBox.transform, font,
            "• Ekip Liderliği & Görev Dağılımı\n• Yarışma & Etkinlik Organizasyonu\n• Kriz Çözme & İş Bitiricilik",
            15.5f, FontStyles.Bold, Color.white, TextAlignmentOptions.MidlineLeft,
            Vector2.zero, Vector2.one, new Vector2(16f, 8f), new Vector2(-16f, -8f));
        hiTxt.lineSpacing = 6f;

        // Wire ExperienceCardsController
        var ctrl = canvasGo.AddComponent<ExperienceCardsController>();
        var so = new SerializedObject(ctrl);

        SetObjectArray(so, "cardButtons", cardButtons);
        SetObjectArray(so, "cardRects", cardRects);
        SetObjectArray(so, "cardBackgrounds", cardBgs);
        SetObjectArray(so, "cardOutlines", cardOutlines);
        SetObjectArray(so, "cardLeftBars", cardBars);
        SetObjectArray(so, "cardTitleTexts", cardTitleTxts);
        SetObjectArray(so, "cardSubTexts", cardSubTxts);

        so.FindProperty("spotlightRect").objectReferenceValue = spotRt;
        so.FindProperty("spotlightTopAccent").objectReferenceValue = spotTopBar.GetComponent<UnityEngine.UI.Image>();
        so.FindProperty("spotlightBadgeBg").objectReferenceValue = badgeGo.GetComponent<UnityEngine.UI.Image>();
        so.FindProperty("spotlightBadgeText").objectReferenceValue = badgeTxt;
        so.FindProperty("spotlightCompanyText").objectReferenceValue = companyTxt;
        so.FindProperty("spotlightRoleText").objectReferenceValue = roleTxt;
        so.FindProperty("spotlightSummaryText").objectReferenceValue = summaryTxt;
        so.FindProperty("spotlightHighlightsText").objectReferenceValue = hiTxt;
        so.FindProperty("closeButton").objectReferenceValue = closeBtn;
        so.FindProperty("sectionManager").objectReferenceValue = mgr;
        so.ApplyModifiedPropertiesWithoutUndo();

        ctrl.SelectExperience(0);
    }

    private static void BuildTabbedContactScreen(GameObject canvasGo, CVSectionManager mgr, TMP_FontAsset font)
    {
        var root = canvasGo.transform;

        var bg = CreatePanel("Window_Bg", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.05f, 0.08f, 0.14f, 0.97f));
        bg.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
        var winOutline = bg.AddComponent<UnityEngine.UI.Outline>();
        winOutline.effectColor = new Color(0.20f, 0.55f, 0.90f, 0.55f);
        winOutline.effectDistance = new Vector2(2f, -2f);

        var topBar = CreatePanel("Top_Bar", bg.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -42f), Vector2.zero, new Color(0.08f, 0.12f, 0.21f, 1f));
        CreateTmpText("Window_Title", topBar.transform, font, "İLETİŞİM  •  CAN EMENCE", 17f, FontStyles.Bold,
            new Color(0.92f, 0.95f, 1f), TextAlignmentOptions.MidlineLeft,
            new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(18f, 0f), new Vector2(-110f, 0f));

        var closeBtn = CreateFlatButton("Btn_Close", topBar.transform, font, "< Oda", 14f,
            new Color(0.18f, 0.24f, 0.36f, 1f), new Color(0.88f, 0.92f, 0.98f, 1f),
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-46f, 0f), new Vector2(72f, 26f));

        string[] tabNames = { "Instagram", "TikTok", "Mail", "GitHub" };
        var tabButtons = new UnityEngine.UI.Button[4];
        var tabBgs = new UnityEngine.UI.Image[4];
        var tabIndicators = new UnityEngine.UI.Image[4];
        var tabLabels = new TMP_Text[4];

        float tabWidth = 144f;
        float tabGap = 9f;
        float totalW = 4 * tabWidth + 3 * tabGap;
        float startX = -totalW * 0.5f + tabWidth * 0.5f;

        for (int i = 0; i < 4; i++)
        {
            var tabGo = new GameObject("Tab_" + tabNames[i]);
            tabGo.transform.SetParent(bg.transform, false);
            var trt = tabGo.AddComponent<RectTransform>();
            trt.anchorMin = new Vector2(0.5f, 1f);
            trt.anchorMax = new Vector2(0.5f, 1f);
            trt.pivot = new Vector2(0.5f, 1f);
            trt.anchoredPosition = new Vector2(startX + i * (tabWidth + tabGap), -50f);
            trt.sizeDelta = new Vector2(tabWidth, 44f);

            var tImg = tabGo.AddComponent<UnityEngine.UI.Image>();
            tImg.color = new Color(0.08f, 0.12f, 0.20f, 1f);
            var tBtn = tabGo.AddComponent<UnityEngine.UI.Button>();

            var indGo = CreatePanel("Indicator", tabGo.transform, new Vector2(0f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, 4f), Color.white);
            indGo.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;

            var lbl = CreateTmpText("Label", tabGo.transform, font, tabNames[i], 16.5f, FontStyles.Bold,
                Color.white, TextAlignmentOptions.Center, Vector2.zero, Vector2.one, new Vector2(6f, 4f), new Vector2(-6f, -2f));

            tabButtons[i] = tBtn;
            tabBgs[i] = tImg;
            tabIndicators[i] = indGo.GetComponent<UnityEngine.UI.Image>();
            tabLabels[i] = lbl;
        }

        var card = CreatePanel("Content_Card", bg.transform, Vector2.zero, Vector2.one, new Vector2(18f, 16f), new Vector2(-18f, -104f), new Color(0.09f, 0.14f, 0.23f, 0.98f));
        var cardOutline = card.AddComponent<UnityEngine.UI.Outline>();
        cardOutline.effectColor = new Color(1f, 1f, 1f, 0.08f);
        cardOutline.effectDistance = new Vector2(1f, -1f);

        var badgeGo = CreatePanel("Badge_Pill", card.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, Vector2.zero, new Color(0.88f, 0.19f, 0.42f, 0.22f));
        var badgeRt = badgeGo.GetComponent<RectTransform>();
        badgeRt.pivot = new Vector2(0.5f, 1f);
        badgeRt.anchoredPosition = new Vector2(0f, -16f);
        badgeRt.sizeDelta = new Vector2(290f, 28f);
        badgeGo.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;

        var badgeTxt = CreateTmpText("Badge_Text", badgeGo.transform, font, "SOSYAL MEDYA  •  INSTAGRAM", 13.5f, FontStyles.Bold,
            Color.white, TextAlignmentOptions.Center, Vector2.zero, Vector2.one, new Vector2(8f, 0f), new Vector2(-8f, 0f));

        var mainValTxt = CreateTmpText("Main_Value", card.transform, font, "@canemence", 32f, FontStyles.Bold,
            Color.white, TextAlignmentOptions.Center,
            new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(20f, -100f), new Vector2(-20f, -52f));

        var descTxt = CreateTmpText("Description", card.transform, font,
            "Günlük paylaşımlar, hikayeler ve doğrudan DM ile iletişim.", 16f, FontStyles.Normal,
            new Color(0.74f, 0.80f, 0.90f, 1f), TextAlignmentOptions.Center,
            new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(36f, -154f), new Vector2(-36f, -106f));

        var actBtn = CreateFlatButton("Btn_Action", card.transform, font, "Instagram Profilini Aç", 17f,
            new Color(0.88f, 0.19f, 0.42f, 1f), Color.white,
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 34f), new Vector2(270f, 44f));
        var actImg = actBtn.GetComponent<UnityEngine.UI.Image>();
        var actLbl = actBtn.GetComponentInChildren<TMP_Text>();

        var ctrl = canvasGo.AddComponent<ContactTabsController>();
        var so = new SerializedObject(ctrl);

        SetObjectArray(so, "tabButtons", tabButtons);
        SetObjectArray(so, "tabBackgrounds", tabBgs);
        SetObjectArray(so, "tabIndicators", tabIndicators);
        SetObjectArray(so, "tabLabels", tabLabels);

        so.FindProperty("badgeBackground").objectReferenceValue = badgeGo.GetComponent<UnityEngine.UI.Image>();
        so.FindProperty("badgeText").objectReferenceValue = badgeTxt;
        so.FindProperty("mainValueText").objectReferenceValue = mainValTxt;
        so.FindProperty("descriptionText").objectReferenceValue = descTxt;
        so.FindProperty("actionButton").objectReferenceValue = actBtn;
        so.FindProperty("actionButtonBg").objectReferenceValue = actImg;
        so.FindProperty("actionButtonLabel").objectReferenceValue = actLbl;
        so.FindProperty("closeButton").objectReferenceValue = closeBtn;
        so.FindProperty("sectionManager").objectReferenceValue = mgr;
        so.ApplyModifiedPropertiesWithoutUndo();

        ctrl.SelectTab(0);
    }

    private static GameObject CreateStyledHudButton(
        string name,
        string label,
        Transform parent,
        Vector2 anchor,
        Vector2 size,
        Color bgColor,
        Color borderColor,
        float fontSize,
        TMP_FontAsset font)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = size;

        var img = go.AddComponent<UnityEngine.UI.Image>();
        img.color = bgColor;

        var outline = go.AddComponent<UnityEngine.UI.Outline>();
        outline.effectColor = borderColor;
        outline.effectDistance = new Vector2(1.5f, -1.5f);

        var shadow = go.AddComponent<UnityEngine.UI.Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.45f);
        shadow.effectDistance = new Vector2(0f, -2f);

        var btn = go.AddComponent<UnityEngine.UI.Button>();
        var colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
        colors.pressedColor = new Color(0.82f, 0.86f, 0.92f, 1f);
        colors.disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f);
        colors.fadeDuration = 0.12f;
        btn.colors = colors;

        var txtGo = new GameObject("Label");
        txtGo.transform.SetParent(go.transform, false);
        var txtRt = txtGo.AddComponent<RectTransform>();
        txtRt.anchorMin = Vector2.zero;
        txtRt.anchorMax = Vector2.one;
        txtRt.offsetMin = new Vector2(4f, 1f);
        txtRt.offsetMax = new Vector2(-4f, -1f);

        var tmp = txtGo.AddComponent<TextMeshProUGUI>();
        tmp.font = font;
        tmp.text = label;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.raycastTarget = false;

        return go;
    }

    private static void SetObjectArray<T>(SerializedObject so, string propName, T[] items) where T : Object
    {
        var prop = so.FindProperty(propName);
        if (prop == null) return;
        prop.arraySize = items.Length;
        for (int i = 0; i < items.Length; i++)
            prop.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
    }

    private static GameObject CreateWorldCanvas(string name, Vector3 pos, Quaternion rot, Vector2 size, float scale, bool addRaycaster = true)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        go.transform.rotation = rot;
        var c = go.AddComponent<Canvas>();
        c.renderMode = RenderMode.WorldSpace;
        if (Camera.main != null)
            c.worldCamera = Camera.main;
        if (addRaycaster)
            go.AddComponent<GraphicRaycaster>();
        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = size;
        rt.localScale = Vector3.one * scale;
        return go;
    }

    private static GameObject CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;
        var img = go.AddComponent<UnityEngine.UI.Image>();
        img.color = color;
        return go;
    }

    private static TMP_Text CreateTmpText(
        string name,
        Transform parent,
        TMP_FontAsset font,
        string content,
        float fontSize,
        FontStyles style,
        Color color,
        TextAlignmentOptions alignment,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 offsetMin,
        Vector2 offsetMax)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;

        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.font = font;
        tmp.text = content;
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = alignment;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static UnityEngine.UI.Button CreateFlatButton(
        string name,
        Transform parent,
        TMP_FontAsset font,
        string label,
        float fontSize,
        Color bgColor,
        Color textColor,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 anchoredPos,
        Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        var img = go.AddComponent<UnityEngine.UI.Image>();
        img.color = bgColor;

        var btn = go.AddComponent<UnityEngine.UI.Button>();
        var cols = btn.colors;
        cols.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
        cols.pressedColor = new Color(0.85f, 0.85f, 0.90f, 1f);
        cols.fadeDuration = 0.1f;
        btn.colors = cols;

        CreateTmpText("Label", go.transform, font, label, fontSize, FontStyles.Bold,
            textColor, TextAlignmentOptions.Center, Vector2.zero, Vector2.one, new Vector2(6f, 2f), new Vector2(-6f, -2f));

        return btn;
    }

    private static void AddCenteredTitle(Transform parent, TMP_FontAsset font, string title, Color color, float size)
    {
        CreateTmpText("Title", parent, font, title, size, FontStyles.Bold, color, TextAlignmentOptions.Center,
            Vector2.zero, Vector2.one, new Vector2(8f, 4f), new Vector2(-8f, -4f));
    }
}
