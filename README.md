# 🧩 Block Blast Arcade

> C# ve Windows Forms ile geliştirilmiş, klasik Block Blast mekaniğini masaüstüne taşıyan bulmaca oyunu.

[![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![.NET](https://img.shields.io/badge/.NET-512BD4?style=flat&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Platform](https://img.shields.io/badge/platform-Windows-0078D6?style=flat&logo=windows)](https://www.microsoft.com/windows)
[![License](https://img.shields.io/badge/license-MIT-green?style=flat)](LICENSE)

---

## 🎮 Oynanış Videosu

<!-- Buraya oynanış GIF'i veya ekran görüntüsü ekle -->
> 📌 *Ekran görüntüleri yakında eklenecek.*

---

## 🚀 Özellikler

- 🟦 **Blok yerleştirme** — Farklı şekillerdeki blokları ızgaraya sürükle ve bırak
- 💥 **Satır/sütun patlatma** — Dolu satır veya sütun otomatik temizlenir
- 🏆 **Skor sistemi** — Her temizlemede puan kazanılır
- 💾 **En yüksek skor kaydı** — Oyun kapansa bile rekor hafızada kalır
- 🎯 **Ana menü, oyun ve skor ekranları** — Tam oyun deneyimi

---

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|-----------|----------|
| C# | Uygulama dili |
| Windows Forms (WinForms) | Masaüstü arayüz çatısı |
| .NET Framework | Çalışma ortamı |
| GDI+ | Oyun grafikleri ve çizim işlemleri |

---

## 📂 Proje Yapısı

```
BlockBlastArcade/
├── WinFormsApp1/
│   ├── Form1.cs          # Ana menü ekranı
│   ├── GameForm.cs       # Oyun ekranı — ızgara ve blok mantığı
│   ├── ScoreForm.cs      # Skor ekranı
│   ├── Block.cs          # Blok modeli ve şekil tanımları
│   └── GameEngine.cs     # Oyun motoru — yerleştirme ve patlama mantığı
└── BlockBlastArcade.sln  # Visual Studio çözüm dosyası
```

---

## ⚙️ Kurulum

### Gereksinimler

- Visual Studio 2019 veya üzeri
- .NET Framework 4.7.2+
- Windows 10/11

### Adımlar

```bash
# 1. Repoyu klonla
git clone https://github.com/Mustafaerdm/BlockBlastArcade.git

# 2. BlockBlastArcade.sln dosyasını Visual Studio ile aç

# 3. Çalıştır (F5)
```

---

## 🎯 Nasıl Oynanır?

```
1. Ekranın altında 3 blok şekli belirir
2. Bloğu ızgaradaki bir hücreye yerleştir
3. Bir satır veya sütun tamamen dolduğunda patlar, puan kazanırsın
4. Hiçbir blok sığmadığında oyun biter
5. En yüksek skorun kaydedilir
```

---

## 🧠 Öğrenilen Konular

Bu projeyi geliştirirken derinlemesine çalıştığım teknik konular:

- **2D ızgara mantığı** — çok boyutlu dizilerle oyun tahtası yönetimi
- **GDI+ ile çizim** — `Graphics`, `Rectangle` ve renk işlemleri
- **Olay güdümlü programlama** — mouse click/drag olaylarıyla blok yerleştirme
- **Dosya I/O** — en yüksek skoru `StreamWriter`/`StreamReader` ile kaydetme ve okuma
- **OOP prensipleri** — `Block`, `GameEngine` sınıflarıyla modüler yapı

---

## 🗺️ Gelecek Planlar

- [ ] Animasyonlu patlama efekti
- [ ] Zorluk seviyeleri
- [ ] Online skor tablosu
- [ ] Ses efektleri

---

## 👤 Geliştirici

**Mehmet Mustafa Erdem**

[![LinkedIn](https://img.shields.io/badge/LinkedIn-0077B5?style=flat&logo=linkedin&logoColor=white)](https://linkedin.com/in/mehmet-mustafa-erdem-7073b4290)
[![GitHub](https://img.shields.io/badge/GitHub-181717?style=flat&logo=github&logoColor=white)](https://github.com/Mustafaerdm)

---

## 📄 Lisans

Bu proje [MIT Lisansı](LICENSE) ile lisanslanmıştır.
