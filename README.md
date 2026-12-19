# Can Emence — İnteraktif 3D CV (Unity WebGL)

Unity 6 (URP) ile geliştirilmiş, tarayıcıda doğrudan oynanabilen etkileşimli **3D oda ve CV deneyimi**.

🌐 **Canlı Demo:** https://canemence.github.io/cv_canemence/

---

## Özellikler

- **Etkileşimli Karakter Sekansı (`Uyandır!` & `Takıl`):**
  - Sarı-lacivert yatakta pijamalı halde uyuyan 3D karakteri uyandırın; zıplayarak sarı-lacivert çubuklu formasına geçer.
  - Karakter uyandıktan sonra kafasının sol üstünde beliren **Takıl** butonu ile topa şut çekip kaleye gol atar ve oyuncu koltuğuna oturur (tekrar kullanılabilir).
- **Yetenekler Ekranı (FM 1–20 Oyuncu Profili):**
  - Sol duvardaki akıllı ekrana tıklayarak Football Manager tarzı sadeleştirilmiş oyuncu profiline yakınlaşın (*Liderlik 20, Organizatörlük 20, İş Bitirici 20, Futbol 20, Hamallık 15, Gurmelik 10*).
- **Deneyimler Ekranı (Tıklanabilir Saha Kartları):**
  - Yeşil futbol sahası halısı (`Pitch_Rug`) üzerindeki tıklanabilir kariyer kartlarına basarak ilgili deneyimi öne çıkarın.
- **İletişim Ekranı (4 Sekmeli Monitör):**
  - Çalışma masasındaki monitöre tıklayarak **Instagram**, **TikTok**, **Mail** ve **GitHub** sekmeleri arasında geçiş yapın ve bağlantıları doğrudan açın.
- **Oda Konsepti & Dekorasyon:**
  - Koyu gri ahşap parke zemin, sarı-lacivert taraftar duvar tasarımı, **52 ORDU** mor-beyaz flaması, kupa rafı, çerçeveli 10 numara forma ve neon tabela.

---

## Teknoloji Yığını

- **Oyun Motoru:** Unity `6000.6.6f1` (Universal Render Pipeline — URP)
- **Kamera:** Unity Cinemachine `6.6.0` (bölümler arası yumuşak kamera geçişleri)
- **Girdi Sistemi:** Unity Input System `1.20.0`
- **Arayüz:** uGUI (`com.unity.ugui`) + Türkçe karakter destekli Statik TextMeshPro SDF fontları
- **Yayın:** Unity WebGL (`Gzip` + `Decompression Fallback`) → GitHub Pages (`/docs`)

---

## Proje Yapısı

```text
Assets/
├── Scenes/
│   └── SampleScene.unity              # Ana 3D CV sahnesi
├── Scripts/
│   ├── CVSectionManager.cs            # 3D obje raycast, kamera odaklama ve WorldSpace raycaster yönetimi
│   ├── WakeUpSequence.cs              # Uyandır / Takıl sekansı, şut-koltuk animasyonu ve buton takibi
│   ├── SimpleHumanoidAnimator.cs      # Yürüme, nefes alma ve koltukta oturma kol-bacak animasyonları
│   ├── ContactTabsController.cs       # Monitördeki 4 sekmeli (Instagram/TikTok/Mail/GitHub) iletişim paneli
│   ├── ExperienceCardsController.cs   # Halı üzerindeki tıklanabilir deneyim kartları kontrolcüsü
│   ├── FMPlayerProfileController.cs   # Yetenekler ekranı navigasyon kontrolcüsü
│   └── ClickableCVObject.cs           # Tıklanabilir 3D nesne bileşeni
├── Editor/
│   ├── SetupWorldSpaceCV.cs           # Tüm WorldSpace/HUD UI kurulum scripti
│   ├── SetupHumanoidCharacter.cs      # 3D insan karakter (Pijama + Forma) oluşturucu
│   ├── SetupParquetFloor.cs           # Prosedürel koyu gri parke dokusu ve materyali
│   ├── DecorateRoom.cs                # Duvar boyası, 52 ORDU flaması, atkı, neon tabela ve dekorlar
│   └── BuildWebGLForGitHubPages.cs    # Statik font paketleme ve docs/ klasörüne WebGL build alma
├── Textures/ & Materials/             # Parke dokusu ve materyali
└── UI/Fonts/                          # Statik Türkçe & sembol SDF font varlıkları
docs/                                  # GitHub Pages üzerinde yayınlanan WebGL build çıktısı
```

---

## Yerelde Çalıştırma & WebGL Build Alma

1. Projeyi **Unity `6000.6.6f1`** (Web Build Support modülü kurulu) ile açın.
2. `Assets/Scenes/SampleScene.unity` sahnesini açıp **Play** tuşuna basın.
3. Canlı GitHub Pages build'ini güncellemek için Unity Editor içinde `BuildWebGLForGitHubPages.BuildToDocs()` metodunu çalıştırın; çıktı doğrudan `docs/` klasörüne yazılır.
4. Değişiklikleri `main` dalına pushladığınızda GitHub Pages otomatik olarak güncellenir.

---

## İletişim

- **E-posta:** canemence@gmail.com
- **Instagram:** [@canemence](https://instagram.com/canemence)
- **TikTok:** [@canemence](https://tiktok.com/@canemence)
- **GitHub:** [github.com/canemence](https://github.com/canemence)
