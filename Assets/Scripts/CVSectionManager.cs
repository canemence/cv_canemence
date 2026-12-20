using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CVSectionManager : MonoBehaviour
{
    [SerializeField] private CinemachineCamera[] sectionCameras;
    [SerializeField] private GameObject[] sectionPanels;
    [SerializeField] private GraphicRaycaster[] sectionWorldRaycasters;

    private const float ReferenceAspect = 16f / 9f;

    private int currentSection = 0;
    private GameObject cachedPlayer;
    private GameObject cachedChair;
    private float[] baseCameraFovs;
    private Vector3[] baseCameraPositions;
    private Quaternion[] baseCameraRotations;
    private float[] baseFocusDistances;
    private int lastScreenW = -1;
    private int lastScreenH = -1;
    private CanvasScaler hudScaler;

    public int CurrentSection => currentSection;

    private void Awake()
    {
        CacheBaseCameraFovs();
    }

    private void Start()
    {
        CacheBaseCameraFovs();
        var cvCanvas = GameObject.Find("CV_Canvas");
        if (cvCanvas != null)
            hudScaler = cvCanvas.GetComponent<CanvasScaler>();

        ApplyResponsiveLayoutAndFov(true);
        FocusSection(0);
    }

    private void CacheBaseCameraFovs()
    {
        if (sectionCameras == null) return;
        if (baseCameraFovs != null && baseCameraFovs.Length == sectionCameras.Length) return;

        int n = sectionCameras.Length;
        baseCameraFovs = new float[n];
        baseCameraPositions = new Vector3[n];
        baseCameraRotations = new Quaternion[n];
        baseFocusDistances = new float[n];

        var board = GameObject.Find("Tactics_Board");
        var pitch = GameObject.Find("Pitch_Rug");
        var desk = GameObject.Find("Desk_Area");
        var monitor = desk != null ? desk.transform.Find("Monitor_Screen") : null;

        for (int i = 0; i < n; i++)
        {
            var cm = sectionCameras[i];
            if (cm == null)
            {
                baseCameraFovs[i] = 40f;
                baseFocusDistances[i] = 3f;
                continue;
            }

            baseCameraFovs[i] = cm.Lens.FieldOfView > 1f ? cm.Lens.FieldOfView : 40f;
            baseCameraPositions[i] = cm.transform.position;
            baseCameraRotations[i] = cm.transform.rotation;

            Vector3 targetPos = new Vector3(0f, 1.0f, 0.5f);
            if (i == 1 && board != null) targetPos = board.transform.position;
            else if (i == 2 && pitch != null) targetPos = pitch.transform.position;
            else if (i == 3 && monitor != null) targetPos = monitor.position;

            baseFocusDistances[i] = Mathf.Max(0.8f, Vector3.Distance(baseCameraPositions[i], targetPos));
        }
    }

    private void Update()
    {
        ApplyResponsiveLayoutAndFov(false);

        if (!TryGetTapDown(out Vector2 tapPos))
            return;

        // Yakınlaştırılmış görünümdeyken kart/monitör dışındaki odaya tıklanırsa/dokunulursa genel görünüme dön.
        if (currentSection != 0)
        {
            if (IsPointerOverInteractiveUI(tapPos))
                return;

            FocusSection(0);
            return;
        }

        // Genel oda görünümündeyken önce UI butonuna (Uyandır / Takıl) basılıp basılmadığını kontrol et.
        if (IsPointerOverButton(tapPos))
            return;

        var cam = Camera.main;
        if (cam == null) return;

        Ray ray = cam.ScreenPointToRay(tapPos);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            var clickable = hit.collider.GetComponentInParent<ClickableCVObject>();
            if (clickable != null && clickable.sectionIndex != 0)
                FocusSection(clickable.sectionIndex);
        }
    }

    private void ApplyResponsiveLayoutAndFov(bool force)
    {
        int w = Screen.width;
        int h = Screen.height;
        if (!force && w == lastScreenW && h == lastScreenH)
            return;

        lastScreenW = w;
        lastScreenH = h;

        float aspect = (float)w / Mathf.Max(1, h);

        // Dik (portrait) ve dar ekranlarda yatay görüş alanını bozulmasız (balıkgözü olmadan) koru:
        // FOV'u en fazla 56°'ye kadar açıp kalan mesafeyi kamerayı geriye çekerek tamamla.
        if (sectionCameras != null && baseCameraFovs != null)
        {
            for (int i = 0; i < sectionCameras.Length; i++)
            {
                var cm = sectionCameras[i];
                if (cm == null) continue;

                float baseFov = baseCameraFovs[i];
                float baseDist = baseFocusDistances[i];
                float targetFov = baseFov;
                float extraBack = 0f;

                if (aspect < ReferenceAspect)
                {
                    float margin = (i == 0) ? 1.08f : 1.06f;
                    float safeAspect = Mathf.Max(0.30f, aspect);
                    float halfWidth = baseDist * Mathf.Tan(baseFov * 0.5f * Mathf.Deg2Rad) * ReferenceAspect * margin;

                    float idealVRad = 2f * Mathf.Atan(halfWidth / (baseDist * safeAspect));
                    targetFov = Mathf.Clamp(idealVRad * Mathf.Rad2Deg, baseFov, 56f);

                    float neededDist = halfWidth / (Mathf.Tan(targetFov * 0.5f * Mathf.Deg2Rad) * safeAspect);
                    extraBack = Mathf.Max(0f, neededDist - baseDist);
                }

                var lens = cm.Lens;
                lens.FieldOfView = targetFov;
                cm.Lens = lens;

                Vector3 forward = baseCameraRotations[i] * Vector3.forward;
                cm.transform.position = baseCameraPositions[i] - forward * extraBack;
            }
        }

        // Mobil dik ekranda HUD butonlarının rahat tıklanabilir boyutta kalmasını sağla
        if (hudScaler != null)
        {
            hudScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            hudScaler.referenceResolution = new Vector2(1920f, 1080f);
            hudScaler.matchWidthOrHeight = aspect < 1f ? 0.92f : 0.5f;
        }
    }

    private static bool TryGetTapDown(out Vector2 screenPosition)
    {
        // 1. Mobil dokunmatik ekran (Touchscreen)
        if (Touchscreen.current != null)
        {
            var touches = Touchscreen.current.touches;
            for (int i = 0; i < touches.Count; i++)
            {
                if (touches[i].press.wasPressedThisFrame)
                {
                    screenPosition = touches[i].position.ReadValue();
                    return true;
                }
            }
        }

        // 2. Masaüstü fare (Mouse)
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            screenPosition = Mouse.current.position.ReadValue();
            return true;
        }

        // 3. Genel Pointer yedek (kalem / hibrit dokunmatik tarayıcılar)
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            screenPosition = Pointer.current.position.ReadValue();
            return true;
        }

        screenPosition = Vector2.zero;
        return false;
    }

    private bool IsPointerOverButton(Vector2 screenPos)
    {
        var es = EventSystem.current;
        if (es == null) return false;

        var data = new PointerEventData(es) { position = screenPos };
        var results = new List<RaycastResult>();
        es.RaycastAll(data, results);
        foreach (var result in results)
        {
            if (result.gameObject.GetComponentInParent<UnityEngine.UI.Button>() != null)
                return true;
        }
        return false;
    }

    private bool IsPointerOverInteractiveUI(Vector2 screenPos)
    {
        var es = EventSystem.current;
        if (es == null) return false;

        var data = new PointerEventData(es) { position = screenPos };
        var results = new List<RaycastResult>();
        es.RaycastAll(data, results);
        foreach (var result in results)
        {
            if (result.gameObject.GetComponentInParent<UnityEngine.UI.Button>() != null)
                return true;

            if (sectionWorldRaycasters != null && currentSection >= 0 && currentSection < sectionWorldRaycasters.Length)
            {
                var activeRaycaster = sectionWorldRaycasters[currentSection];
                if (activeRaycaster != null && result.module == activeRaycaster)
                    return true;
            }
        }
        return false;
    }

    public void FocusSection(int index)
    {
        if (sectionCameras == null) return;

        currentSection = index;
        for (int i = 0; i < sectionCameras.Length; i++)
        {
            if (sectionCameras[i] != null)
                sectionCameras[i].Priority = (i == index) ? 10 : 0;
        }

        if (sectionWorldRaycasters != null)
        {
            for (int i = 0; i < sectionWorldRaycasters.Length; i++)
            {
                if (sectionWorldRaycasters[i] != null)
                    sectionWorldRaycasters[i].enabled = (i == index);
            }
        }

        // Yakın çekimlerde karakter veya oyuncu koltuğu kameranın önünü kapatmasın
        SetPlayerRenderersVisible(index == 0 || index == 2);
        SetChairRenderersVisible(index != 3);
    }

    private void SetChairRenderersVisible(bool visible)
    {
        if (cachedChair == null)
            cachedChair = GameObject.Find("Gaming_Chair");
        if (cachedChair == null) return;

        var renderers = cachedChair.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
                renderers[i].enabled = visible;
        }
    }

    private void SetPlayerRenderersVisible(bool visible)
    {
        if (cachedPlayer == null)
            cachedPlayer = GameObject.Find("Player");
        if (cachedPlayer == null) return;

        var renderers = cachedPlayer.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
                renderers[i].enabled = visible;
        }
    }

    public void OpenExternalLink(string url)
    {
        if (!string.IsNullOrEmpty(url))
            Application.OpenURL(url);
    }
}
