🇬🇧 [English version](README.md)

# GeoTask

GeoTask, konum tabanlı akıllı bir görev yöneticisidir. Kullanıcı görevlerini doğal dilde yazar, sistem bunları yapay zekâ ile sınıflandırır ve kullanıcı göreve uygun bir mekânın yakınına geldiğinde hatırlatma oluşturur.

Stajım sırasında geliştirildi: backend, frontend, veritabanı ve yapay zekâ bileşenlerini ben geliştirdim.

## Fikir

Klasik hatırlatıcı uygulamalarında belirli bir saat ya da mekân seçmek gerekir. GeoTask'te kullanıcı sadece yapmak istediği işi yazar:

```text
Arabamın motorundan ses geliyor.
```

Sistem bu metni `car_repair` olarak sınıflandırır. Kullanıcı konumunu kontrol ettiğinde yakında bir oto servis varsa bildirim oluşur.

## Ekran Görüntüleri

<p align="center">
  <img src="screenshots/dashboard.png" width="48%" alt="Dashboard">
  <img src="screenshots/ai-analysis.png" width="48%" alt="AI görev analizi">
</p>
<p align="center">
  <img src="screenshots/tasks.png" width="48%" alt="Görev listesi">
  <img src="screenshots/notifications.png" width="48%" alt="Bildirimler">
</p>

## Nasıl Çalışır

```text
Kullanıcı görevi girer
        ↓
Yerel ML.NET modeli sınıflandırır
        ↓
Güven skoru >= 0.80 ?
   Evet ↙        ↘ Hayır
 Yerel sonuç     Gemini API
 kullanılır          ↓ (Gemini hata verirse)
                 Kural tabanlı analiz
        ↓
Mekân kategorisi (örn. car_repair)
        ↓
Görev kaydedilir
        ↓
Kullanıcı konum kontrolünü başlatır
        ↓
OpenStreetMap / Overpass API sorgusu
        ↓
Yakında uygun mekân varsa bildirim
        ↓
Onayla / Şimdi Değil
```

Desteklenen mekân kategorileri: `supermarket`, `pharmacy`, `clothing_store`, `car_repair`, `book_store`, `pet_store`, `hospital`, `electronics_store`, `restaurant`, `cafe`.

## Kullanılan Teknolojiler

**Backend:** ASP.NET Core Web API (.NET 10), C#, Entity Framework Core, PostgreSQL, JWT kimlik doğrulama ve refresh token rotation, ML.NET, Gemini API, OpenStreetMap Overpass API

**Frontend:** React, TypeScript, Vite, Material UI, Axios

## Mimari

```text
GeoTask.API              Controller'lar, başlangıç yapılandırması
GeoTask.Application      DTO ve interface tanımları
GeoTask.Domain           Entity ve enum sınıfları
GeoTask.Infrastructure   Servisler, EF Core, ML.NET modeli, migration'lar
geotask-ui               React arayüzü
```

## Yapay Zekâ Sistemi

- **Yerel model:** Yaklaşık 300 cümlelik, elle kontrol edilmiş küçük bir veri setiyle eğitilmiş ML.NET metin sınıflandırıcısı (veri seti yapay zekâ desteğiyle hazırlandı, %80 eğitim / %20 test). Test doğruluğu %87,5, Log Loss 0,4114.
- **Gemini yedeği:** Yerel modelin güven skoru 0.80'in altındaysa devreye girer.
- **Kural tabanlı yedek:** Gemini isteği başarısız olursa kullanılır.

## Konum ve Bildirimler

Kullanıcının koordinatları yalnızca kullanıcı konum kontrolünü başlattığında backend'e gönderilir, sunucu konumu sürekli takip etmez. Backend, aktif görevlerin kategorilerine uygun mekânları Overpass API üzerinden sorgular. Arama yarıçapı dinamiktir: backend, maksimum mesafeye kadar tek seferde sorgu yapar, sonra yarıçapı kademeli genişletir (yapay zekânın önerdiği yarıçap, ardından 1, 2 ve 3 km) ve ilk eşleşme bulunan yarıçapta durur. Kullanıcı başına en fazla 20 aktif görev oluşturulabilir.

Public Overpass sunucularının kesintilerine karşı birden fazla sunucu, retry mekanizması, kısa süreli cache ve HTTP timeout kullanılmıştır. Aynı görev için tekrar tekrar bildirim oluşmaması için 4 saatlik spam koruması vardır.

Bildirim işlemleri: **Görüldü**, **Onayla** (görev tamamlanır) ve **Şimdi Değil** (bildirim reddedilir, görev aktif kalır).

## Kimlik Doğrulama

JWT access token ve refresh token rotation kullanılır. Frontend, süresi dolan token'ı Axios interceptor ile otomatik yeniler.

```text
POST /api/Auth/kayit      kayıt
POST /api/Auth/giris      giriş
POST /api/Auth/refresh    token yenileme
```

## API Özeti

```text
POST /api/Gorev/analiz              görev metnini analiz et
POST /api/Gorev                     görev oluştur
GET  /api/Gorev                     görevleri listele
PUT  /api/Gorev/{id}/tamamla        görevi tamamla
PUT  /api/Gorev/{id}/iptal          görevi iptal et
POST /api/Konum/kontrol             konum kontrolü
GET  /api/Bildirim                  bildirimleri listele
PUT  /api/Bildirim/{id}/goruldu     görüldü yap
PUT  /api/Bildirim/{id}/onayla      onayla
PUT  /api/Bildirim/{id}/reddet      şimdi değil
```

Görev durumları: Beklemede (0), Aktif (1), Tetiklendi (2), Tamamlandi (3), Iptal (4).

## Kurulum

**Gereksinimler:** .NET 10 SDK, PostgreSQL, Node.js, bir Gemini API anahtarı.

### 1. Veritabanı

`GeoTaskDb` adında bir PostgreSQL veritabanı oluştur, ardından `GeoTask.API/appsettings.json` içine kendi bilgilerini yaz:

```json
"DefaultConnection": "Host=localhost;Port=5432;Database=GeoTaskDb;Username=YOUR_DB_USER;Password=YOUR_DB_PASSWORD"
```

Migration'ları uygula:

```bash
dotnet ef database update --project GeoTask.Infrastructure --startup-project GeoTask.API
```

### 2. Gizli bilgiler

Gizli bilgiler bu repoda tutulmaz. ASP.NET Core User Secrets ile tanımla:

```bash
cd GeoTask.API
dotnet user-secrets set "Jwt:Key" "YOUR_SECRET_KEY_AT_LEAST_32_CHARACTERS"
dotnet user-secrets set "Gemini:ApiKey" "YOUR_GEMINI_API_KEY"
```

Servisin başlaması için Gemini anahtarı tanımlı olmalıdır. Geçersiz bir anahtarla analiz, kural tabanlı yedeğe düşer.

### 3. Backend'i çalıştır

```bash
dotnet run --project GeoTask.API
```

Frontend, API'nin `https://localhost:7021` adresinde çalıştığını varsayar.

### 4. Frontend'i çalıştır

```bash
cd geotask-ui
npm install
npm run dev
```

`http://localhost:5173` adresini aç.

## Test Edilen Akışlar

Kayıt, giriş ve çıkış, JWT ve refresh token rotation, yerel ML sınıflandırması, Gemini yedeği, görev oluşturma/tamamlama/iptal, konum kontrolü, Overpass retry ve cache, bildirim oluşturma/görüldü/onay/ret, dashboard sayaçları, boş görev kontrolü ve konum izni hatası.
