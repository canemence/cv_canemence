using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class ExperienceCardsController : MonoBehaviour
{
    [Serializable]
    public class ExperienceEntry
    {
        public string shortTitle;
        public string companyName;
        public string roleTitle;
        public string durationBadge;
        public string summary;
        public string highlights;
        public Color accentColor = new Color(0.98f, 0.84f, 0.16f, 1f);
    }

    [Header("Sol Liste Kartları")]
    [SerializeField] private UnityEngine.UI.Button[] cardButtons;
    [SerializeField] private RectTransform[] cardRects;
    [SerializeField] private UnityEngine.UI.Image[] cardBackgrounds;
    [SerializeField] private UnityEngine.UI.Outline[] cardOutlines;
    [SerializeField] private UnityEngine.UI.Image[] cardLeftBars;
    [SerializeField] private TMP_Text[] cardTitleTexts;
    [SerializeField] private TMP_Text[] cardSubTexts;

    [Header("Sağ Öne Çıkan Detay Kartı")]
    [SerializeField] private RectTransform spotlightRect;
    [SerializeField] private UnityEngine.UI.Image spotlightTopAccent;
    [SerializeField] private UnityEngine.UI.Image spotlightBadgeBg;
    [SerializeField] private TMP_Text spotlightBadgeText;
    [SerializeField] private TMP_Text spotlightCompanyText;
    [SerializeField] private TMP_Text spotlightRoleText;
    [SerializeField] private TMP_Text spotlightSummaryText;
    [SerializeField] private TMP_Text spotlightHighlightsText;
    [SerializeField] private UnityEngine.UI.Button closeButton;
    [SerializeField] private CVSectionManager sectionManager;

    [Header("Deneyim Verileri ve Ses Kancası")]
    [SerializeField] private ExperienceEntry[] entries;
    [SerializeField] private UnityEvent onExperienceSelected;

    // Yeşil saha ve beyaz çizgi temasına uyumlu kart renkleri
    private static readonly Color SelectedCardBg = new Color(0.95f, 0.99f, 0.96f, 0.98f);   // Parlak saha beyazı (seçili kart öne çıkar)
    private static readonly Color UnselectedCardBg = new Color(0.08f, 0.33f, 0.18f, 0.94f); // Koyu çim yeşili
    private static readonly Color SelectedTitleCol = new Color(0.05f, 0.23f, 0.12f, 1f);    // Koyu zümrüt yeşil yazı (beyaz kart üstünde yüksek kontrast)
    private static readonly Color UnselectedTitleCol = Color.white;
    private static readonly Color SelectedSubCol = new Color(0.11f, 0.44f, 0.23f, 1f);
    private static readonly Color UnselectedSubCol = new Color(0.78f, 0.95f, 0.83f, 1f);

    private int selectedIndex = 0;
    private float popTimer = 0f;

    public int SelectedIndex => selectedIndex;

    private void Awake()
    {
        EnsureDefaultEntries();

        if (cardButtons != null)
        {
            for (int i = 0; i < cardButtons.Length; i++)
            {
                int captured = i;
                if (cardButtons[i] != null)
                {
                    cardButtons[i].onClick.RemoveAllListeners();
                    cardButtons[i].onClick.AddListener(() => SelectExperience(captured));
                }
            }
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

        SelectExperience(0, false);
    }

    private void Update()
    {
        if (popTimer > 0f && spotlightRect != null)
        {
            popTimer -= Time.deltaTime;
            float t = 1f - Mathf.Clamp01(popTimer / 0.16f);
            float scale = 1f + Mathf.Sin(t * Mathf.PI) * 0.025f;
            spotlightRect.localScale = new Vector3(scale, scale, 1f);
            if (popTimer <= 0f)
                spotlightRect.localScale = Vector3.one;
        }
    }

    private void EnsureDefaultEntries()
    {
        if (entries != null && entries.Length >= 4) return;

        entries = new[]
        {
            new ExperienceEntry
            {
                shortTitle = "Robot Kulübü",
                companyName = "Cahit Zarifoğlu Anadolu Lisesi",
                roleTitle = "Robot Kulübü Organizatörlüğü",
                durationBadge = "6 YIL  •  KAPTAN & ORGANİZATÖR",
                summary = "Lise robotik kulübünün 6 yıl boyunca organizasyon, ekip koordinasyonu ve etkinlik süreçlerini yönetti.",
                highlights = "• Ekip Liderliği & Görev Dağılımı\n• Yarışma & Etkinlik Organizasyonu\n• Kriz Çözme & İş Bitiricilik",
                accentColor = new Color(0.98f, 0.80f, 0.10f, 1f) // Şampiyonluk Altını
            },
            new ExperienceEntry
            {
                shortTitle = "Koru by Hünkar",
                companyName = "Koru by Hünkar",
                roleTitle = "Komi  •  Servis Operasyonu",
                durationBadge = "9 AY  •  SAHA & SERVİS",
                summary = "Yüksek tempolu restoran servisinde misafir memnuniyeti, masa düzeni ve ekip içi hızlı koordinasyon sağladı.",
                highlights = "• Yoğun Tempoda Hız & Disiplin\n• Takım İçi İletişim\n• Misafir Odaklı Hizmet",
                accentColor = new Color(0.16f, 0.78f, 0.44f, 1f) // Canlı Çim Yeşili
            },
            new ExperienceEntry
            {
                shortTitle = "Fatsa Mobilya",
                companyName = "Fatsa Mobilya Dünyası",
                roleTitle = "Montajcı  •  Teknik Kurulum",
                durationBadge = "3 AY  •  TEKNİK MONTAJ",
                summary = "Mobilya parça birleştirme, yerinde kurulum ve müşteri teslimat süreçlerinde aktif görev aldı.",
                highlights = "• Yerinde Kurulum & El Becerisi\n• Pratik Problem Çözme\n• Temiz & Zamanında Teslimat",
                accentColor = new Color(0.14f, 0.68f, 0.94f, 1f) // Turkuaz / Gökyüzü Mavisi
            },
            new ExperienceEntry
            {
                shortTitle = "İstanbul Kristal",
                companyName = "İstanbul Kristal",
                roleTitle = "Züccaciye Nakliyatı  •  Lojistik",
                durationBadge = "6 AY  •  LOJİSTİK & SEVKİYAT",
                summary = "Kırılabilir züccaciye ürünlerinin güvenli paketleme, yükleme ve sevkiyat operasyonlarını yürüttü.",
                highlights = "• Hassas Ürün Güvenliği & Düzen\n• Fiziksel Dayanıklılık\n• Planlı Sevkiyat Takibi",
                accentColor = new Color(0.96f, 0.47f, 0.16f, 1f) // Canlı Mercan / Turuncu
            }
        };
    }

    public void SelectExperience(int index)
    {
        SelectExperience(index, true);
    }

    private void SelectExperience(int index, bool animate)
    {
        EnsureDefaultEntries();
        if (entries == null || entries.Length == 0) return;

        selectedIndex = Mathf.Clamp(index, 0, entries.Length - 1);
        var active = entries[selectedIndex];

        for (int i = 0; i < entries.Length; i++)
        {
            bool isSel = (i == selectedIndex);

            if (cardBackgrounds != null && i < cardBackgrounds.Length && cardBackgrounds[i] != null)
                cardBackgrounds[i].color = isSel ? SelectedCardBg : UnselectedCardBg;

            if (cardOutlines != null && i < cardOutlines.Length && cardOutlines[i] != null)
            {
                cardOutlines[i].effectColor = isSel
                    ? active.accentColor
                    : new Color(1f, 1f, 1f, 0.28f);
                cardOutlines[i].effectDistance = isSel ? new Vector2(2.5f, -2.5f) : new Vector2(1f, -1f);
            }

            if (cardLeftBars != null && i < cardLeftBars.Length && cardLeftBars[i] != null)
                cardLeftBars[i].color = isSel ? active.accentColor : new Color(1f, 1f, 1f, 0.35f);

            if (cardRects != null && i < cardRects.Length && cardRects[i] != null)
                cardRects[i].localScale = isSel ? new Vector3(1.04f, 1.04f, 1f) : Vector3.one;

            if (cardTitleTexts != null && i < cardTitleTexts.Length && cardTitleTexts[i] != null)
                cardTitleTexts[i].color = isSel ? SelectedTitleCol : UnselectedTitleCol;

            if (cardSubTexts != null && i < cardSubTexts.Length && cardSubTexts[i] != null)
                cardSubTexts[i].color = isSel ? SelectedSubCol : UnselectedSubCol;
        }

        if (spotlightTopAccent != null)
            spotlightTopAccent.color = active.accentColor;

        if (spotlightBadgeBg != null)
            spotlightBadgeBg.color = active.accentColor;

        if (spotlightBadgeText != null)
        {
            spotlightBadgeText.text = active.durationBadge;
            float lum = 0.299f * active.accentColor.r + 0.587f * active.accentColor.g + 0.114f * active.accentColor.b;
            spotlightBadgeText.color = lum > 0.60f ? new Color(0.05f, 0.16f, 0.09f, 1f) : Color.white;
        }

        if (spotlightCompanyText != null)
            spotlightCompanyText.text = active.companyName;

        if (spotlightRoleText != null)
        {
            spotlightRoleText.text = active.roleTitle;
            // Koyu yeşil zemin üzerinde parlak okunaklı vurgu rengi
            spotlightRoleText.color = Color.Lerp(active.accentColor, Color.white, 0.30f);
        }

        if (spotlightSummaryText != null)
            spotlightSummaryText.text = active.summary;

        if (spotlightHighlightsText != null)
            spotlightHighlightsText.text = active.highlights;

        if (animate)
        {
            popTimer = 0.16f;
            onExperienceSelected?.Invoke();
        }
    }
}
