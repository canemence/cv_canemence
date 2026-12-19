# AGENT.md — Unity 3D CV (`cv_canemence`) Geliştirme Rehberi

Bu dosya, bu Unity projesi üzerinde çalışan yapay zeka ajanları ve geliştiriciler için mimari özet, kurallar ve doğrulama akışını tanımlar.

## Proje Özeti

- **Unity Sürümü:** `6000.6.6f1` (URP `17.6.0`)
- **Aktif Sahne:** `Assets/Scenes/SampleScene.unity`
- **Girdi Sistemi:** Yeni Input System (`activeInputHandler: 1`, `EventSystem` üzerinde `InputSystemUIInputModule`)
- **UI Çatısı:** `uGUI` (`com.unity.ugui`) + `TextMeshPro` (World Space paneller + Screen Space Overlay HUD)
- **Canlı Yayın:** `docs/` klasörüne alınan WebGL build, GitHub Pages (`main` → `/docs`) üzerinden sunulur.

---

## Kod ve Sahne Mimarisi

### Çalışma Zamanı Scriptleri (`Assets/Scripts/`)
| Dosya | Sorumluluk |
|---|---|
| `CVSectionManager.cs` | 3D nesne tıklamasıyla Cinemachine kamera geçişleri (`0: Oda, 1: Yetenekler, 2: Deneyimler, 3: İletişim`) ve aktif bölüme göre `sectionWorldRaycasters` açma/kapama. |
| `WakeUpSequence.cs` | 2 tıklamalı `Uyandır!` akışı, kıyafet değişimi, karaktere sabit ekran-uzayı `Takıl` butonu takibi (`takilScreenOffset`), tekrarlanabilir şut + oyuncu koltuğuna oturma rutini. |
| `SimpleHumanoidAnimator.cs` | `Forma_Outfit` aktifken yürüme/koşma kol-bacak salınımı, bekleme nefesi ve koltukta oturma pozu. |
| `ContactTabsController.cs` | Birinci monitördeki 4 sekmeli (`Instagram`, `TikTok`, `Mail`, `GitHub`) iletişim arayüzü. |
| `ExperienceCardsController.cs` | `Pitch_Rug` üzerindeki 4 tıklanabilir yeşil-beyaz deneyim kartı ve sağdaki öne çıkan detay alanı. |
| `FMPlayerProfileController.cs` | Sol duvardaki sadeleştirilmiş FM 1–20 Yetenekler ekranı navigasyonu. |
| `ClickableCVObject.cs` | Tıklanabilir 3D oda nesnelerini `sectionIndex` ile eşler. |

### İdempotent Editor Kurulum Scriptleri (`Assets/Editor/`)
Sahnedeki UI, karakter, zemin ve dekorasyonlar tekrar çalıştırılabilir (idempotent) C# Editor scriptleriyle üretilir:
- `SetupWorldSpaceCV.Run()` — HUD butonları, Yetenekler (FM27), Deneyimler (yeşil-beyaz saha) ve İletişim (4 sekme) ekranlarını kurar ve sahneyi kaydeder.
- `SetupHumanoidCharacter.Run()` — 2x ölçekli sarışın insan karakter (`Pijama_Outfit` + `Forma_Outfit`) oluşturur ve `WakeUpSequence` / `SimpleHumanoidAnimator` bağlantılarını yapar.
- `SetupParquetFloor.Run()` — `Assets/Textures/WoodParquet_Albedo.png` ve `Assets/Materials/Floor_Parquet.mat` koyu gri parke materyalini üretip `Floor` nesnesine atar.
- `DecorateRoom.Run()` — Lacivert-sarı duvar şeritleri, `52 ORDU` mor-beyaz flaması, atkı, neon tabela, kupa rafı ve taktik posterini oluşturur.
- `BuildWebGLForGitHubPages.BuildToDocs()` — Türkçe & sembol SDF fontlarını Statik moda çevirip `docs/` klasörüne GitHub Pages uyumlu WebGL build alır.

---

## Kritik Kurallar

1. **Canlı Editor Varken `.unity` YAML Dosyasını Elle Düzenleme:**
   - Unity Editor açıkken sahne/obje değişikliklerini her zaman Unity CLI (`unity command script eval`) veya Editor scriptleri üzerinden uygula ve sahneyi `EditorSceneManager.SaveOpenScenes()` ile kaydet.
2. **uGUI Tip Niteleme & Raycast Güvenliği:**
   - C# kodlarında belirsizliği önlemek için `UnityEngine.UI.Image`, `UnityEngine.UI.Button`, `UnityEngine.UI.Outline` şeklinde tam nitelikli tipler kullan.
   - Dekoratif `Image` ve `TMP_Text` bileşenlerinde `raycastTarget = false` bırak.
3. **WebGL Türkçe Font Kuralı:**
   - WebGL tarayıcıda işletim sistemi fontlarına erişemez (`DynamicOS` metinleri boş çıkar). WebGL build öncesi `SegoeUI_Turkish_SDF.asset` ve `SegoeUI_Symbol_SDF.asset` fontlarının `BuildWebGLForGitHubPages.PrepareFontsAndSettings()` ile **Static** olarak paketlendiğinden emin ol.
4. **GitHub Pages WebGL Ayarları:**
   - GitHub Pages özel `Content-Encoding` başlığı göndermediği için `PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip` ve `PlayerSettings.WebGL.decompressionFallback = true` korunmalıdır.
   - `com.unity.dt.app-ui` paketindeki kullanılmayan `libAppUITextMateLib.a` yüzünden `PlayerSettings.WebGL.emscriptenArgs = "-sERROR_ON_UNDEFINED_SYMBOLS=0"` ayarı korunmalıdır.
   - `docs/.nojekyll` dosyasını silme.
5. **Console & Yedekleme:**
   - Asla `console clear` çalıştırma; değişiklik öncesi `console status` cursor'ını kaydedip yalnızca yeni hataları (`--since <cursor> --level error`) kontrol et.
   - Büyük sahne/UI değişikliklerinden önce `Temp/restore/` altında hızlı yedek al (`Temp/` Unity tarafından import edilmez).

---

## Sık Kullanılan Komutlar (Unity CLI)

```powershell
# Bağlı Unity Editor durumunu kontrol et
unity status --format json

# UI, dekor, karakter ve parke kurulumlarını çalıştır
unity command script eval --project-path . 'return SetupWorldSpaceCV.Run();'
unity command script eval --project-path . 'return DecorateRoom.Run();'
unity command script eval --project-path . 'return SetupHumanoidCharacter.Run();'
unity command script eval --project-path . 'return SetupParquetFloor.Run();'

# GitHub Pages için WebGL build al (docs/ klasörüne)
unity command script eval --project-path . --timeout 600 -- --code 'return BuildWebGLForGitHubPages.BuildToDocs();' --timeout 600000
```
