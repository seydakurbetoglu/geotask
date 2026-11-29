using GeoTask.Application.DTOs.Konum;
using GeoTask.Application.Interfaces;
using GeoTask.Domain.Entities;
using GeoTask.Domain.Enums;
using GeoTask.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace GeoTask.Infrastructure.Services
{
    public class KonumService : IKonumService
    {
        private readonly AppDbContext _context;
        private readonly IPlacesService _placesService;

        public KonumService(
            AppDbContext context,
            IPlacesService placesService)
        {
            _context = context;
            _placesService = placesService;
        }

        public async Task<KonumKontrolResponseDto> KontrolEtAsync(
            Guid kullaniciId,
            KonumKontrolRequestDto request)
        {
            if (request.Enlem < -90 || request.Enlem > 90)
            {
                throw new Exception(
                    "Enlem -90 ile 90 arasında olmalıdır.");
            }

            if (request.Boylam < -180 || request.Boylam > 180)
            {
                throw new Exception(
                    "Boylam -180 ile 180 arasında olmalıdır.");
            }

            var kronometre = Stopwatch.StartNew();

            // Aktif veya tetiklenmiş görevleri
            // mekan önerileri ile birlikte getir.
            var gorevler = await _context.Gorevler
                .Include(x => x.MekanOnerisi)
                .Where(x =>
                    x.KullaniciId == kullaniciId &&
                    (x.Durum == GorevDurumu.Aktif ||
                     x.Durum == GorevDurumu.Tetiklendi) &&
                    x.MekanOnerisi != null)
                .ToListAsync();

            var response = new KonumKontrolResponseDto
            {
                KontrolEdilenGorevSayisi = gorevler.Count
            };

            var konumKontrolu = new KonumKontrolu
            {
                KullaniciId = kullaniciId,
                Enlem = request.Enlem,
                Boylam = request.Boylam,
                HassasiyetMetre = request.Hassasiyet,
                KontrolEdilenGorevSayisi = gorevler.Count
            };

            _context.KonumKontrolleri.Add(
                konumKontrolu);

            foreach (var gorev in gorevler)
            {
                var mekanOnerisi =
                    gorev.MekanOnerisi!;

                var kategoriler =
                    mekanOnerisi.MekanKategorileri;

                if (kategoriler.Count == 0)
                {
                    continue;
                }

                /*
                 * Dinamik yarıçap mantığı:
                 *
                 * Örneğin AI yarıçapı 500 metre verdiyse:
                 *
                 * 500 m
                 * 1000 m
                 * 2000 m
                 * 3000 m
                 *
                 * Ancak Overpass'a 4 ayrı istek atmıyoruz.
                 * Tek seferde maksimum mesafeye kadar
                 * sorgulayıp aşağıda kademeli filtreliyoruz.
                 */

                var baslangicYaricapi =
                    Math.Max(
                        mekanOnerisi.YaricapMetre,
                        100);

                var yaricapKademeleri = new[]
                {
                    baslangicYaricapi,
                    Math.Max(
                        baslangicYaricapi,
                        1000),
                    Math.Max(
                        baslangicYaricapi,
                        2000),
                    Math.Max(
                        baslangicYaricapi,
                        3000)
                }
                .Distinct()
                .OrderBy(x => x)
                .ToList();

                var maksimumAramaYaricapi =
                    yaricapKademeleri.Last();

                // Overpass'a yalnızca bir kere istek atılır.
                var bulunanTumMekanlar =
                    await _placesService
                        .YakinMekanlariGetirAsync(
                            request.Enlem,
                            request.Boylam,
                            maksimumAramaYaricapi,
                            kategoriler);

                if (bulunanTumMekanlar.Count == 0)
                {
                    continue;
                }

                /*
                 * İlk sonuç bulunan yarıçapı kullan.
                 *
                 * 500 m'de sonuç varsa 1-3 km'deki
                 * mekanlara çıkılmaz.
                 */
                var yakinMekanlar =
                    new List<
                        GeoTask.Application.DTOs.Places
                            .YakinMekanDto>();

                foreach (
                    var yaricap
                    in yaricapKademeleri)
                {
                    var buYaricaptakiMekanlar =
                        bulunanTumMekanlar
                            .Where(x =>
                                x.MesafeMetre <= yaricap)
                            .OrderBy(x =>
                                x.MesafeMetre)
                            .ToList();

                    if (
                        buYaricaptakiMekanlar.Count > 0)
                    {
                        yakinMekanlar =
                            buYaricaptakiMekanlar;

                        break;
                    }
                }

                if (yakinMekanlar.Count == 0)
                {
                    continue;
                }

                response.EslesenMekanSayisi +=
                    yakinMekanlar.Count;

                var enYakinMekan =
                    yakinMekanlar
                        .OrderBy(x =>
                            x.MesafeMetre)
                        .First();

                // Aynı görev için 4 saatlik
                // spam koruması.
                var dortSaatOnce =
                    DateTime.UtcNow.AddHours(-4);

                var yakinZamandaBildirimVarMi =
                    await _context.Bildirimler
                        .AnyAsync(x =>
                            x.KullaniciId ==
                                kullaniciId &&
                            x.GorevId ==
                                gorev.Id &&
                            x.OlusturmaTarihi >=
                                dortSaatOnce);

                if (yakinZamandaBildirimVarMi)
                {
                    continue;
                }

                var bildirim = new Bildirim
                {
                    KullaniciId = kullaniciId,
                    GorevId = gorev.Id,

                    KonumKontrolId =
                        konumKontrolu.Id,

                    Mesaj =
                        $"{gorev.Metin} - " +
                        $"Yakınınızda " +
                        $"{enYakinMekan.Ad} bulundu. " +
                        $"({Math.Round(enYakinMekan.MesafeMetre)} m)",

                    TetiklenmeEnlemi =
                        request.Enlem,

                    TetiklenmeBoylami =
                        request.Boylam,

                    OkunduMu = false,

                    Durum =
                        BildirimDurumu.Gonderildi
                };

                _context.Bildirimler.Add(
                    bildirim);

                gorev.Durum =
                    GorevDurumu.Tetiklendi;

                gorev.GuncellemeTarihi =
                    DateTime.UtcNow;

                response.TetiklenenBildirimler.Add(
                    new TetiklenenBildirimDto
                    {
                        BildirimId =
                            bildirim.Id,

                        GorevId =
                            gorev.Id,

                        GorevMetni =
                            gorev.Metin,

                        Mesaj =
                            bildirim.Mesaj,

                        MekanAdi =
                            enYakinMekan.Ad,

                        MesafeMetre =
                            enYakinMekan.MesafeMetre
                    });
            }

            konumKontrolu
                .TetiklenenBildirimSayisi =
                response
                    .TetiklenenBildirimler
                    .Count;

            kronometre.Stop();

            konumKontrolu.IslemSuresiMs =
                (int)kronometre
                    .ElapsedMilliseconds;

            await _context.SaveChangesAsync();

            return response;
        }
    }
}