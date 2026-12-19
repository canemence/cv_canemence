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

    private int currentSection = 0;
    private GameObject cachedPlayer;
    public int CurrentSection => currentSection;

    private void Start()
    {
        FocusSection(0);
    }

    private void Update()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        // Yakınlaştırılmış görünümdeyken kart/monitör dışındaki odaya tıklanırsa genel görünüme dön.
        if (currentSection != 0)
        {
            if (IsPointerOverInteractiveUI())
                return;

            FocusSection(0);
            return;
        }

        // Genel oda görünümündeyken önce UI butonuna (Uyandır / Takıl) tıklanıp tıklanmadığını kontrol et.
        if (IsPointerOverButton())
            return;

        var cam = Camera.main;
        if (cam == null) return;

        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            var clickable = hit.collider.GetComponentInParent<ClickableCVObject>();
            if (clickable != null && clickable.sectionIndex != 0)
                FocusSection(clickable.sectionIndex);
        }
    }

    private bool IsPointerOverButton()
    {
        var es = EventSystem.current;
        if (es == null) return false;

        var data = new PointerEventData(es) { position = Mouse.current.position.ReadValue() };
        var results = new List<RaycastResult>();
        es.RaycastAll(data, results);
        foreach (var result in results)
        {
            if (result.gameObject.GetComponentInParent<UnityEngine.UI.Button>() != null)
                return true;
        }
        return false;
    }

    private bool IsPointerOverInteractiveUI()
    {
        var es = EventSystem.current;
        if (es == null) return false;

        var data = new PointerEventData(es) { position = Mouse.current.position.ReadValue() };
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

        // İletişim (monitör) yakın çekiminde koltukta oturan karakter ekranı kapatmasın
        SetPlayerRenderersVisible(index != 3);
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
