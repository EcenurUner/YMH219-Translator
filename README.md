# YMH219 - Çok Dilli Sözlük ve Çeviri Uygulaması (API)

Bu proje, **YMH 219 Nesne Tabanlı Programlama** dersi ek uygulama ödevi kapsamında geliştirilmiş; **HttpClient** ve asenkron programlama (`async/await`) kullanarak **MyMemory Translation API** üzerinden metin çevirisi ve sözlük eşleşmesi sunan, `System.Text.Json` ile JSON yanıtlarını çözümleyen bir Windows Forms masaüstü uygulamasıdır.

---

## 🚀 Proje Amacı ve Açıklaması
Bu uygulamanın temel amacı; harici bir web servisine (`REST API`) asenkron HTTP istekleri göndererek arayüzü kilitlemeden canlı çeviri almak ve gelen JSON verilerini nesne tabanlı bir servis katmanıyla yönetmektir. Uygulama:
- Kaynak ve hedef dil seçimi ile anlık çeviri yapar ve tek tuşla dilleri (`⇄`) değiştirebilir.
- Ağ/internet kesintisi veya zaman aşımı durumlarında uygulamayı çökertmeden kullanıcıya anlaşılır hata geri bildirimi sunar.
- Çeviri geçmişini tutar, geçmişe tıklayınca önceki çeviriyi geri yükler ve tüm geçmişi `.txt` dosyasına kaydeder.
- Çevrilen metni `System.Speech` kullanarak sesli okutur.

---

## 🛠️ Kullanılan Teknolojiler ve API Tercihi
- **Programlama Dili:** C# 13 / .NET 10.0
- **Platform:** Windows Forms (WinForms Desktop)
- **Web API Tercihi:** **MyMemory Translation API** (`https://api.mymemory.translated.net/get`) — *Ücretsiz ve API anahtarı gerektirmeyen (anahtarsız) bir REST API olduğu için güvenli ve doğrudan çalıştırılabilir şekilde tercih edilmiştir.*
- **Ağ ve Asenkron İletişim:** `System.Net.Http.HttpClient`, `async` / `await`
- **JSON Çözümleme:** `System.Text.Json` (`JsonDocument`, `JsonElement`)
- **Ses Sentezleme (NuGet):** `System.Speech` (`SpeechSynthesizer`)
- **Dosya İşlemleri:** `System.IO.StreamWriter`
- **Sürüm Kontrolü:** Git & GitHub

---

## 💻 Kurulum ve Çalıştırma Adımları

1. **Depoyu Klonlayın:**
   ```bash
   git clone https://github.com/EcenurUner/YMH219-Translator.git
   ```
2. **Projeyi Açın:**
   - `YMH219-Translator.sln` veya `.csproj` dosyasını **Visual Studio 2022 / 2026** ile açın.
3. **Çalıştırın:**
   - `F5` tuşuna basarak uygulamayı derleyin ve başlatın.
   - Kaynak ve hedef dili seçip metninizi yazın ve **"🚀 Çevir"** butonuna tıklayın.
   - Çeviriyi dinlemek için **"🔊 Sesli Oku"**, geçmişi kaydetmek için **"💾 Geçmişi Kaydet"** butonlarını kullanabilirsiniz.

---

## ✨ Uygulamanın Temel Özellikleri ve OOP Mimarisi

Proje, sorumlulukların ayrılığı ilkesine uygun olarak 4 temel sınıftan oluşmaktadır:

- **`LanguageItem.cs` (Dil Modeli):** Desteklenen 10 dilin adını, ISO dil kodunu (`tr`, `en`, `de`, `fr` vb.) ve seslendirme kültür bilgisini kapsülleyen model sınıfıdır.
- **`TranslationEntry.cs` (Çeviri Kayıt Modeli):** Kaynak metni, çevrilen metni, dilleri, sözlük alternatiflerini (`AlternativeMatches`) ve tarih bilgisini tutan sınıftır.
- **`CeviriServisi.cs` (API & Çeviri Servis Sınıfı):** Tekil `HttpClient` örneğiyle asenkron API çağrısını yöneten (`TranslateAsync`), `JsonDocument` ile ana çeviriyi ve alternatif eşleşmeleri ayrıştıran, çevrimdışı/ağ hatalarını yakalayan, geçmişi dosyaya yazan (`SaveHistoryToFile`) ve seslendirme yapan (`SpeakText`) çekirdek servis sınıfıdır.
- **`Form1.cs` (Arayüz & Olay Yönetimi):** Dil seçicileri, çift yönlü dil değiştirme butonu, sözlük alternatifleri listesi, çeviri geçmişi ve anlık durum çubuğu ile asenkron kullanıcı etkileşimini yöneten formdur.

---

## 📸 Ekran Görüntüleri

### 1. Canlı Çeviri, Sözlük Alternatifleri ve Geçmiş Ekranı
Türkçe'den İngilizce'ye asenkron API çevirisi, alternatif eşleşmeler ve zaman damgalı geçmiş listesi:
![Canlı Çeviri Ekranı](screenshot1.png)

### 2. Çevrimdışı / Ağ Hatası Yönetimi
İnternet bağlantısı kesik veya zaman aşımı durumunda uygulamanın donmadan/kapanmadan anlaşılır hata mesajı göstermesi:
![Ağ Hatası Kontrolü](screenshot2.png)

---

## ⚠️ Bilinen Sınırlamalar / Geliştirme Notları
- Uygulama canlı çeviri için internet bağlantısı gerektirmektedir.
- Ücretsiz MyMemory API günlük anonim istek kotasına sahiptir.
- Gelecek sürümlerde favori kelimeler sözlüğü ve çevrimdışı önbellek (cache) desteği eklenebilir.

---

## 👤 Öğrenci Bilgileri
- **Ad Soyad:** Ecenur Üner
- **Öğrenci No:** [250541078]
- **Ders:** Nesne Tabanlı Programlama (YMH 219)