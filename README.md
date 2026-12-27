# Kargo Desi ve Ücret Hesaplama Otomasyonu

Manisa Celal Bayar Üniversitesi — Kırkağaç Meslek Yüksekokulu  
**BLI 1117 Programlama Temelleri** Dersi 2026-2027 Güz Yarıyılı Ekip Projesi

## Ekip Üyeleri
- **1. Üye (Depo Sahibi):** [Ad Soyad] - [Öğrenci No] (`@demensercan-oss`)
- **2. Üye:** [Arkadaşının Adı Soyadı] - [Öğrenci No] (`@arkadasin_kullanici_adi`)

## Proje Hakkında
Bu C# konsol uygulaması; kargo paketlerinin en, boy ve yükseklik değerlerini alarak desi hesabını yapar, paket sınıfına göre taban ücreti belirler ve aktarma bölgesi sayısına göre kademeli ek ücreti özyinelemeli (recursive) olarak hesaplar.

## Özellikler ve Kullanılan Yapılar
- **Veri Doğrulama:** `while` döngüsü ve `TryParse` ile sıfır/negatif veya hatalı giriş engelleme
- **Desi ve Sınıf Hesabı:** Değer döndüren metot (`(En × Boy × Yükseklik) / 3000`), `if-else if` ve `switch-case`
- **Kayıt Yönetimi:** Program belleğinde dizilerle gönderi saklama ve `for` ile listeleme
- **Arama ve Sıralama:** `string` metotları (`Trim`, `ToLower`, `Contains`) ile takip no / alıcı arama, `Array.Sort` ve `foreach` ile ücret sıralama
- **Özyinelemeli (Recursive) Metot:** Aktarma bölgesi sayısına göre kademeli ek ücret hesabı

## Çalıştırma
1. Depoyu bilgisayarınıza klonlayın (`git clone https://github.com/demensercan-oss/KargoDesiOtomasyonu.git`).
2. `KargoDesiOtomasyonu.sln` dosyasını Visual Studio ile açıp `F5` tuşuna basın.
