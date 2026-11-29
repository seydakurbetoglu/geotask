using GeoTask.Application.DTOs.Places;
using GeoTask.Application.Interfaces;
using System.Globalization;
using System.Text.Json;
using System.Collections.Concurrent;

namespace GeoTask.Infrastructure.Services
{
    public class OverpassPlacesService
        : IPlacesService
    {
        private readonly HttpClient _httpClient;

        private static readonly ConcurrentDictionary<
            string,
            (DateTime Tarih, List<YakinMekanDto> Mekanlar)>
            _cache = new();

        private static readonly TimeSpan CacheSuresi =
            TimeSpan.FromMinutes(5);

        public OverpassPlacesService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;

            _httpClient.DefaultRequestHeaders
                .UserAgent
                .ParseAdd("GeoTaskReminderAPI/1.0");
        }

        public async Task<List<YakinMekanDto>>
            YakinMekanlariGetirAsync(
                double enlem,
                double boylam,
                int yaricapMetre,
                List<string> kategoriler)
        {
            var sonuc =
                new List<YakinMekanDto>();

            if (
                kategoriler == null ||
                kategoriler.Count == 0)
            {
                return sonuc;
            }

            var cacheKey =
                $"{Math.Round(enlem, 3)}|" +
                $"{Math.Round(boylam, 3)}|" +
                $"{yaricapMetre}|" +
                string.Join(
                    ",",
                    kategoriler
                        .OrderBy(x => x));

            if (
                _cache.TryGetValue(
                    cacheKey,
                    out var cacheKaydi) &&
                DateTime.UtcNow -
                    cacheKaydi.Tarih <
                    CacheSuresi)
            {
                Console.WriteLine(
                    "Overpass sonucu cache'den kullanıldı.");

                return cacheKaydi.Mekanlar;
            }

            var enlemText =
                enlem.ToString(
                    CultureInfo.InvariantCulture);

            var boylamText =
                boylam.ToString(
                    CultureInfo.InvariantCulture);

            var sorgular =
                new List<string>();

            foreach (var kategori in kategoriler)
            {
                var osmKategori =
                    KategoriyiDonustur(
                        kategori);

                if (osmKategori == null)
                {
                    continue;
                }

                sorgular.Add(
                    $"nwr[{osmKategori}]" +
                    $"(around:{yaricapMetre}," +
                    $"{enlemText}," +
                    $"{boylamText});");
            }

            sorgular = sorgular
                .Distinct()
                .ToList();

            if (sorgular.Count == 0)
            {
                return sonuc;
            }

            /*
             * Overpass query timeout'u artık
             * 25 saniye değil 7 saniye.
             */
            var overpassQuery =
                "[out:json][timeout:20];(" +
                string.Join(
                    "",
                    sorgular) +
                ");out center;";

            /*
             * Birbirinden bağımsız public
             * Overpass sunucuları.
             *
             * Birincisi cevap vermezse
             * otomatik diğerine geçilir.
             */
            var sunucular = new[]
            {
                "https://overpass-api.de/api/interpreter",

                "https://maps.mail.ru/osm/tools/overpass/api/interpreter",

                "https://overpass.private.coffee/api/interpreter"
            };

            HttpResponseMessage? response =
                null;

            Exception? sonHata =
                null;
            foreach (var sunucu in sunucular)
            {
                for (var deneme = 1; deneme <= 2; deneme++)
                {
                    try
                    {
                        using var sunucuContent =
                            new FormUrlEncodedContent(
                                new Dictionary<string, string>
                                {
                                    ["data"] =
                                        overpassQuery
                                });

                        using var cts =
                            new CancellationTokenSource(
                                TimeSpan.FromSeconds(15));

                        Console.WriteLine(
                            $"Overpass deneniyor: {sunucu} " +
                            $"(Deneme {deneme}/2)");

                        response =
                            await _httpClient.PostAsync(
                                sunucu,
                                sunucuContent,
                                cts.Token);

                        if (response.IsSuccessStatusCode)
                        {
                            Console.WriteLine(
                                $"Overpass başarılı: {sunucu}");

                            break;
                        }

                        Console.WriteLine(
                            $"Overpass HTTP hata: {sunucu} - " +
                            $"{(int)response.StatusCode} " +
                            $"{response.StatusCode}");

                        sonHata =
                            new HttpRequestException(
                                "Overpass sunucusu hata döndürdü: " +
                                $"{(int)response.StatusCode} " +
                                $"{response.StatusCode}");

                        response.Dispose();
                        response = null;
                    }
                    catch (Exception ex)
                        when (
                            ex is HttpRequestException ||
                            ex is TaskCanceledException ||
                            ex is OperationCanceledException)
                    {
                        Console.WriteLine(
                            $"Overpass başarısız: {sunucu} " +
                            $"(Deneme {deneme}/2)");

                        Console.WriteLine(
                            $"Hata: {ex.Message}");

                        sonHata = ex;

                        response?.Dispose();
                        response = null;
                    }

                    if (response != null)
                    {
                        break;
                    }

                    if (deneme == 1)
                    {
                        await Task.Delay(750);
                    }
                }

                if (response != null)
                {
                    break;
                }
            }

            if (response == null)
            {
                throw new HttpRequestException(
                    "Yakındaki mekanlar şu anda " +
                    "sorgulanamadı. " +
                    "Overpass servisleri geçici " +
                    "olarak yanıt vermiyor.",
                    sonHata);
            }

            using (response)
            {
                if (
                    !response.IsSuccessStatusCode)
                {
                    var hataIcerigi =
                        await response.Content
                            .ReadAsStringAsync();

                    throw new HttpRequestException(
                        "Overpass API hatası. " +
                        $"Status: " +
                        $"{(int)response.StatusCode} " +
                        $"{response.StatusCode}. " +
                        $"Detay: {hataIcerigi}");
                }

                var json =
                    await response.Content
                        .ReadAsStringAsync();

                using var document =
                    JsonDocument.Parse(json);

                if (
                    !document.RootElement
                        .TryGetProperty(
                            "elements",
                            out var elements))
                {
                    return sonuc;
                }

                foreach (
                    var element
                    in elements.EnumerateArray())
                {
                    double? mekanEnlem =
                        null;

                    double? mekanBoylam =
                        null;

                    /*
                     * Node ise doğrudan
                     * lat/lon gelir.
                     */
                    if (
                        element.TryGetProperty(
                            "lat",
                            out var lat) &&
                        element.TryGetProperty(
                            "lon",
                            out var lon))
                    {
                        mekanEnlem =
                            lat.GetDouble();

                        mekanBoylam =
                            lon.GetDouble();
                    }

                    /*
                     * Way veya relation ise
                     * out center sayesinde
                     * center bilgisi gelir.
                     */
                    else if (
                        element.TryGetProperty(
                            "center",
                            out var center) &&
                        center.TryGetProperty(
                            "lat",
                            out var centerLat) &&
                        center.TryGetProperty(
                            "lon",
                            out var centerLon))
                    {
                        mekanEnlem =
                            centerLat.GetDouble();

                        mekanBoylam =
                            centerLon.GetDouble();
                    }

                    if (
                        mekanEnlem == null ||
                        mekanBoylam == null)
                    {
                        continue;
                    }

                    var mekanAdi =
                        "İsimsiz Mekan";

                    var bulunanKategoriler =
                        new List<string>();

                    if (
                        element.TryGetProperty(
                            "tags",
                            out var tags))
                    {
                        if (
                            tags.TryGetProperty(
                                "name",
                                out var name))
                        {
                            mekanAdi =
                                name.GetString()
                                ??
                                "İsimsiz Mekan";
                        }

                        if (
                            tags.TryGetProperty(
                                "shop",
                                out var shop))
                        {
                            bulunanKategoriler.Add(
                                shop.GetString()
                                ?? "");
                        }

                        if (
                            tags.TryGetProperty(
                                "amenity",
                                out var amenity))
                        {
                            bulunanKategoriler.Add(
                                amenity.GetString()
                                ?? "");
                        }
                    }

                    var mesafe =
                        MesafeHesapla(
                            enlem,
                            boylam,
                            mekanEnlem.Value,
                            mekanBoylam.Value);

                    /*
                     * Overpass around filtresi
                     * uygulasa da ikinci güvenlik
                     * katmanı olarak kendimiz
                     * tekrar kontrol ediyoruz.
                     */
                    if (
                        mesafe <= yaricapMetre)
                    {
                        sonuc.Add(
                            new YakinMekanDto
                            {
                                Ad =
                                    mekanAdi,

                                Enlem =
                                    mekanEnlem.Value,

                                Boylam =
                                    mekanBoylam.Value,

                                MesafeMetre =
                                    mesafe,

                                Kategoriler =
                                    bulunanKategoriler
                            });
                    }
                }
            }

            /*
             * Aynı OSM objesi farklı kategoriler
             * nedeniyle birden fazla dönerse
             * koordinat + ad üzerinden
             * duplicate sonuçları kaldır.
             */
            var temizSonuc =
                sonuc
                    .GroupBy(x => new
                    {
                        x.Ad,

                        Enlem =
                            Math.Round(
                                x.Enlem,
                                6),

                        Boylam =
                            Math.Round(
                            x.Boylam,
                            6)
                    })
                    .Select(x => x.First())
                    .OrderBy(x =>
                        x.MesafeMetre)
                    .ToList();

            _cache[cacheKey] =
                (
                    DateTime.UtcNow,
                    temizSonuc
                );

            Console.WriteLine(
                $"Overpass sonucu cache'e alındı. " +
                $"Mekan sayısı: {temizSonuc.Count}");

            return temizSonuc;
        }

        private static string?
            KategoriyiDonustur(
                string kategori)
        {
            return kategori
                .ToLowerInvariant()
                switch
            {
                "supermarket" =>
                    "\"shop\"=\"supermarket\"",

                "grocery_store" =>
                    "\"shop\"=\"supermarket\"",

                "convenience_store" =>
                    "\"shop\"=\"convenience\"",

                "clothing_store" =>
                    "\"shop\"=\"clothes\"",

                "pharmacy" =>
                    "\"amenity\"=\"pharmacy\"",

                "hospital" =>
                    "\"amenity\"=\"hospital\"",

                "book_store" =>
                    "\"shop\"=\"books\"",

                "pet_store" =>
                    "\"shop\"=\"pet\"",

                "electronics_store" =>
                    "\"shop\"=\"electronics\"",

                "car_repair" =>
                    "\"shop\"=\"car_repair\"",

                "restaurant" =>
                    "\"amenity\"=\"restaurant\"",

                "cafe" =>
                    "\"amenity\"=\"cafe\"",

                _ => null
            };
        }

        private static double MesafeHesapla(
            double enlem1,
            double boylam1,
            double enlem2,
            double boylam2)
        {
            const double DunyaYaricapiKm =
                6371.0;

            var dEnlem =
                DereceyiRadyana(
                    enlem2 - enlem1);

            var dBoylam =
                DereceyiRadyana(
                    boylam2 - boylam1);

            var a =
                Math.Sin(dEnlem / 2) *
                Math.Sin(dEnlem / 2) +

                Math.Cos(
                    DereceyiRadyana(
                        enlem1)) *

                Math.Cos(
                    DereceyiRadyana(
                        enlem2)) *

                Math.Sin(dBoylam / 2) *
                Math.Sin(dBoylam / 2);

            var c =
                2 *
                Math.Atan2(
                    Math.Sqrt(a),
                    Math.Sqrt(1 - a));

            return
                DunyaYaricapiKm *
                c *
                1000;
        }

        private static double
            DereceyiRadyana(
                double derece)
        {
            return
                derece *
                Math.PI /
                180;
        }
    }
}