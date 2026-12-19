using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class ContactTabsController : MonoBehaviour
{
    [Serializable]
    public class ContactTabItem
    {
        public string tabTitle;
        public string badgeText;
        public string handleOrAddress;
        public string description;
        public string actionLabel;
        public string url;
        public Color accentColor = new Color(0.95f, 0.78f, 0.15f, 1f);
    }

    [Header("Sekme Butonları")]
    [SerializeField] private UnityEngine.UI.Button[] tabButtons;
    [SerializeField] private UnityEngine.UI.Image[] tabBackgrounds;
    [SerializeField] private UnityEngine.UI.Image[] tabIndicators;
    [SerializeField] private TMP_Text[] tabLabels;

    [Header("İçerik Alanı")]
    [SerializeField] private UnityEngine.UI.Image badgeBackground;
    [SerializeField] private TMP_Text badgeText;
    [SerializeField] private TMP_Text mainValueText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private UnityEngine.UI.Button actionButton;
    [SerializeField] private UnityEngine.UI.Image actionButtonBg;
    [SerializeField] private TMP_Text actionButtonLabel;
    [SerializeField] private UnityEngine.UI.Button closeButton;
    [SerializeField] private CVSectionManager sectionManager;

    [Header("Veriler ve Ses Kancası")]
    [SerializeField] private ContactTabItem[] tabs;
    [SerializeField] private UnityEvent onTabChanged;

    private static readonly Color ActiveTabBg = new Color(0.14f, 0.20f, 0.32f, 1f);
    private static readonly Color InactiveTabBg = new Color(0.07f, 0.10f, 0.17f, 0.92f);
    private static readonly Color ActiveTextCol = Color.white;
    private static readonly Color InactiveTextCol = new Color(0.62f, 0.68f, 0.78f, 1f);

    private int activeTabIndex = 0;
    public int ActiveTabIndex => activeTabIndex;

    private void Awake()
    {
        EnsureDefaultTabs();

        if (tabButtons != null)
        {
            for (int i = 0; i < tabButtons.Length; i++)
            {
                int captured = i;
                if (tabButtons[i] != null)
                {
                    tabButtons[i].onClick.RemoveAllListeners();
                    tabButtons[i].onClick.AddListener(() => SelectTab(captured));
                }
            }
        }

        if (actionButton != null)
        {
            actionButton.onClick.RemoveAllListeners();
            actionButton.onClick.AddListener(OpenCurrentTabLink);
        }

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(() =>
            {
                if (sectionManager == null)
                    sectionManager = FindFirstObjectByType<CVSectionManager>();
                if (sectionManager != null)
                    sectionManager.FocusSection(0);
            });
        }

        SelectTab(0, false);
    }

    private void EnsureDefaultTabs()
    {
        if (tabs != null && tabs.Length >= 4) return;

        tabs = new[]
        {
            new ContactTabItem
            {
                tabTitle = "Instagram",
                badgeText = "SOSYAL MEDYA  •  INSTAGRAM",
                handleOrAddress = "@canemence",
                description = "Günlük paylaşımlar, hikayeler ve doğrudan DM ile iletişim.",
                actionLabel = "Instagram Profilini Aç",
                url = "https://instagram.com/canemence",
                accentColor = new Color(0.88f, 0.19f, 0.42f, 1f)
            },
            new ContactTabItem
            {
                tabTitle = "TikTok",
                badgeText = "VİDEO & İÇERİK  •  TIKTOK",
                handleOrAddress = "@canemence",
                description = "Kısa videolar, projeler ve güncel içerikler.",
                actionLabel = "TikTok Profilini Aç",
                url = "https://tiktok.com/@canemence",
                accentColor = new Color(0.05f, 0.78f, 0.82f, 1f)
            },
            new ContactTabItem
            {
                tabTitle = "Mail",
                badgeText = "RESMİ İLETİŞİM  •  E-POSTA",
                handleOrAddress = "canemence@gmail.com",
                description = "İş teklifleri, iş birlikleri ve resmi yazışmalar için e-posta.",
                actionLabel = "Hemen Mail Gönder",
                url = "mailto:canemence@gmail.com",
                accentColor = new Color(0.96f, 0.76f, 0.14f, 1f)
            },
            new ContactTabItem
            {
                tabTitle = "GitHub",
                badgeText = "KOD & PROJELER  •  GITHUB",
                handleOrAddress = "github.com/canemence",
                description = "Unity 3D projeleri, kod depoları ve geliştirme çalışmaları.",
                actionLabel = "GitHub Profilini Aç",
                url = "https://github.com/canemence",
                accentColor = new Color(0.56f, 0.36f, 0.96f, 1f)
            }
        };
    }

    public void SelectTab(int index)
    {
        SelectTab(index, true);
    }

    private void SelectTab(int index, bool invokeEvent)
    {
        EnsureDefaultTabs();
        if (tabs == null || tabs.Length == 0) return;

        activeTabIndex = Mathf.Clamp(index, 0, tabs.Length - 1);
        var current = tabs[activeTabIndex];

        for (int i = 0; i < tabs.Length; i++)
        {
            bool isActive = (i == activeTabIndex);

            if (tabBackgrounds != null && i < tabBackgrounds.Length && tabBackgrounds[i] != null)
                tabBackgrounds[i].color = isActive ? ActiveTabBg : InactiveTabBg;

            if (tabIndicators != null && i < tabIndicators.Length && tabIndicators[i] != null)
            {
                tabIndicators[i].color = isActive ? current.accentColor : new Color(1f, 1f, 1f, 0.06f);
                tabIndicators[i].rectTransform.sizeDelta = new Vector2(0f, isActive ? 4f : 2f);
            }

            if (tabLabels != null && i < tabLabels.Length && tabLabels[i] != null)
            {
                tabLabels[i].color = isActive ? ActiveTextCol : InactiveTextCol;
                tabLabels[i].fontStyle = isActive ? FontStyles.Bold : FontStyles.Normal;
            }
        }

        if (badgeBackground != null)
            badgeBackground.color = new Color(current.accentColor.r, current.accentColor.g, current.accentColor.b, 0.22f);

        if (badgeText != null)
        {
            badgeText.text = current.badgeText;
            badgeText.color = Color.Lerp(current.accentColor, Color.white, 0.35f);
        }

        if (mainValueText != null)
            mainValueText.text = current.handleOrAddress;

        if (descriptionText != null)
            descriptionText.text = current.description;

        if (actionButtonBg != null)
            actionButtonBg.color = current.accentColor;

        if (actionButtonLabel != null)
        {
            actionButtonLabel.text = current.actionLabel;
            float luminance = 0.299f * current.accentColor.r + 0.587f * current.accentColor.g + 0.114f * current.accentColor.b;
            actionButtonLabel.color = luminance > 0.62f ? new Color(0.06f, 0.09f, 0.14f, 1f) : Color.white;
        }

        if (invokeEvent)
            onTabChanged?.Invoke();
    }

    public void OpenCurrentTabLink()
    {
        EnsureDefaultTabs();
        if (tabs == null || activeTabIndex < 0 || activeTabIndex >= tabs.Length) return;

        string url = tabs[activeTabIndex].url;
        if (string.IsNullOrEmpty(url)) return;

        if (sectionManager != null)
            sectionManager.OpenExternalLink(url);
        else
            Application.OpenURL(url);
    }
}
