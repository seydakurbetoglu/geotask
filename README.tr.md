# GeoTask

GeoTask, kullanıcının doğal dilde oluşturduğu görevleri yapay zekâ ile analiz eden ve kullanıcının konumuna göre uygun mekânların yakınında hatırlatma oluşturan konum tabanlı akıllı görev yönetim uygulamasıdır.

## Projenin Amacı

Klasik hatırlatıcı uygulamalarında kullanıcı genellikle belirli bir saat veya mekân seçmek zorundadır.

GeoTask'te kullanıcı yalnızca yapmak istediği işi doğal dilde yazar.

Örneğin:

```text
Arabamın motorundan ses geliyor.
```

Sistem bu metni analiz ederek görevin `car_repair` kategorisiyle ilişkili olduğunu belirler.

Kullanıcının konumu kontrol edildiğinde yakın çevrede uygun bir oto servis bulunursa sistem kullanıcı için bildirim oluşturur.

## Sistem Akışı

```text
Kullanıcı görev metnini girer
        ↓
AI ile Analiz Et
        ↓
Yerel ML.NET modeli
        ↓
Güven skoru yeterli mi?
     ↙             ↘
   Evet            Hayır
    ↓                ↓
Local ML          Gemini
     ↘             ↙
      Mekân kategorisi
             ↓
      Görev kaydedilir
             ↓
       Konum kontrolü
             ↓
 OpenStreetMap / Overpass
             ↓
  Yakındaki uygun mekân
             ↓
       Bildirim oluşur
             ↓
 Onayla / Şimdi Değil
```

## Kullanılan Teknolojiler

### Backend

- ASP.NET Core Web API
- C#
- Entity Framework Core
- PostgreSQL
- JWT Authentication
- Refresh Token
- ML.NET
- Gemini API
- OpenStreetMap
- Overpass API

### Frontend

- React
- TypeScript
- Vite
- Material UI
- Axios

## Proje Katmanları

```text
GeoTask.API
GeoTask.Application
GeoTask.Domain
GeoTask.Infrastructure
```

### GeoTask.Domain

Entity ve enum sınıflarını içerir.

Başlıca entity'ler:

- Kullanici
- Gorev
- MekanOnerisi
- Bildirim
- KonumKontrolu

### GeoTask.Application

DTO ve interface tanımlarını içerir.

### GeoTask.Infrastructure

Servislerin ve veritabanı işlemlerinin bulunduğu katmandır.

Örnek servisler:

- AuthService
- GorevService
- BildirimService
- KonumService
- HybridAiService
- GeminiAiService
- OverpassPlacesService

### GeoTask.API

Controller'ları ve uygulamanın başlangıç yapılandırmalarını içerir.

## Yapay Zekâ Sistemi

GeoTask hibrit bir AI mimarisi kullanmaktadır.

İlk olarak lokal ML.NET modeli görev metnini sınıflandırır.

Yerel modelin güven skoru belirlenen eşik değerinin üzerindeyse sonuç doğrudan kullanılır.

Güven skoru düşükse Gemini API yedek model olarak devreye girer.

Desteklenen temel mekân kategorileri:

```text
supermarket
pharmacy
clothing_store
car_repair
book_store
pet_store
hospital
electronics_store
restaurant
cafe
```

Örnek:

```text
Arabamın motorundan ses geliyor
```

Sonuç:

```text
Kategori: car_repair
Model: GeoTask-LocalML-v1
Güven: %99
```

## Konum Sistemi

Kullanıcının koordinatları frontend üzerinden backend'e gönderilir.

Backend aktif görevlerin daha önce belirlenmiş mekân kategorilerini kullanarak OpenStreetMap / Overpass API üzerinden yakın mekânları sorgular.

Uygun bir mekân bulunursa uygulama içerisinde bildirim oluşturulur.

Sistem kullanıcının konumunu sürekli olarak sunucudan takip etmez. Konum kontrolü kullanıcı tarafından frontend üzerinden tetiklenir.

## Overpass Dayanıklılığı

Public Overpass servislerinde oluşabilecek geçici kesintiler için:

- Birden fazla Overpass sunucusu
- Retry mekanizması
- Kısa süreli cache
- HTTP timeout kontrolü

kullanılmıştır.

Aynı görev için kısa süre içerisinde tekrar bildirim oluşturulmasını önlemek amacıyla 4 saatlik spam koruması bulunmaktadır.

## Bildirim İşlemleri

Kullanıcı oluşturulan bildirimi:

- Görüldü
- Onayla
- Şimdi Değil

seçenekleriyle yönetebilir.

### Onayla

Görev `Tamamlandi` durumuna geçer.

### Şimdi Değil

Bildirim `Reddedildi` durumuna geçer fakat görev tekrar `Aktif` kalır.

## Görev Durumları

```text
Beklemede = 0
Aktif = 1
Tetiklendi = 2
Tamamlandi = 3
Iptal = 4
```

## Authentication

Sistem JWT tabanlı kimlik doğrulama kullanmaktadır.

Endpointler:

```text
POST /api/Auth/kayit
POST /api/Auth/giris
POST /api/Auth/refresh
```

Refresh Token Rotation uygulanmıştır.

Access token süresi dolduğunda frontend Axios interceptor üzerinden otomatik olarak yeni access token almaktadır.

## Temel API Endpointleri

### Görev

```text
POST /api/Gorev/analiz
POST /api/Gorev
GET /api/Gorev
PUT /api/Gorev/{id}/tamamla
PUT /api/Gorev/{id}/iptal
```

### Konum

```text
POST /api/Konum/kontrol
```

### Bildirim

```text
GET /api/Bildirim
PUT /api/Bildirim/{id}/goruldu
PUT /api/Bildirim/{id}/onayla
PUT /api/Bildirim/{id}/reddet
```

## Veritabanı

PostgreSQL kullanılmaktadır.

Varsayılan geliştirme veritabanı adı:

```text
geotask_db
```

Bağlantı bilgisi `appsettings.json` içerisindeki `DefaultConnection` alanından yapılandırılır.

> Not: PostgreSQL kullanıcı adı ve şifre bilgileri geliştiricinin kendi ortamına göre düzenlenmelidir.

## Backend Çalıştırma

Visual Studio üzerinden:

```text
GeoTask.API
```

startup project olarak seçilir ve proje çalıştırılır.

Varsayılan geliştirme API adresi:

```text
https://localhost:7021
```

Migration gerekiyorsa:

```powershell
Update-Database
```

veya .NET CLI ile:

```bash
dotnet ef database update --project GeoTask.Infrastructure --startup-project GeoTask.API
```

## Frontend Çalıştırma

Terminalde:

```bash
cd geotask-ui
npm install
npm run dev
```

Frontend varsayılan olarak:

```text
http://localhost:5173
```

adresinde çalışır.

## Güvenlik Notu

Gemini API anahtarı ve PostgreSQL şifresi gibi gizli bilgiler repoya veya paylaşılacak proje dosyasına açık şekilde eklenmemelidir.

Projeyi çalıştıracak kişi kendi API anahtarını ve veritabanı bağlantı bilgilerini yapılandırmalıdır.

Gemini API anahtarı güvenlik nedeniyle proje dosyalarına dahil edilmemiştir.

Anahtar ASP.NET Core User Secrets yapısı üzerinden Gemini:ApiKey adıyla tanımlanmaktadır ve secrets.json dosyası proje klasörünün dışında tutulduğu için paylaşılan ZIP dosyasına dahil olmaz.

Projeyi Gemini desteğiyle çalıştırmak isteyen kişinin kendi API anahtarını User Secrets üzerinden tanımlaması gerekir.

Sistem öncelikle yerel ML.NET modelini kullanır. Gemini yalnızca yerel modelin güven skoru düşük olduğunda fallback olarak devreye girer.

## Gerçekleştirilen Testler

Projede aşağıdaki akışlar test edilmiştir:

- Kullanıcı kayıt
- Kullanıcı giriş
- Logout / Login
- JWT Authentication
- Refresh Token
- Refresh Token Rotation
- Local ML sınıflandırması
- Gemini fallback
- AI analiz ekranı
- Görev oluşturma
- Görev tamamlama
- Görev iptal etme
- Konum kontrolü
- Overpass API sorguları
- Retry mekanizması
- Cache mekanizması
- Bildirim oluşturma
- Bildirimi görüldü yapma
- Bildirimi onaylama
- Bildirimi reddetme
- Dashboard sayaçlarının güncellenmesi
- Boş görev kontrolü
- Konum izni hata kontrolü

## Projenin Genel Özeti

GeoTask, doğal dil işleme, makine öğrenmesi ve konum servislerini bir araya getirerek kullanıcının günlük görevlerini bulunduğu konuma göre hatırlatmayı amaçlayan bir uygulamadır.

Sistem görev metnini AI ile analiz eder, uygun gerçek dünya mekân kategorisini belirler ve kullanıcının konumu bu kategorideki bir mekâna yaklaştığında uygulama içerisinde bildirim oluşturur.