using GeoTask.Application.DTOs.Gorev;
using GeoTask.Application.Interfaces;
using GeoTask.Domain.Enums;
using GeoTask.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using GeoTask.Application.DTOs.AI;

namespace GeoTask.Infrastructure.Services
{
    public class GorevService : IGorevService
    {
        private readonly AppDbContext _context;
        private readonly IAiService _aiService;

        public GorevService(
            AppDbContext context,
            IAiService aiService)
        {
            _context = context;
            _aiService = aiService;
        }

        public async Task<AiAnalizResponseDto>
            AnalizEtAsync(
                string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                throw new Exception(
                    "Analiz edilecek görev metni boş olamaz.");
            }

            return await _aiService
                .GorevAnalizEtAsync(
                    metin.Trim());
        }

        public async Task<GorevResponseDto> OlusturAsync(
            Guid kullaniciId,
            GorevOlusturDto request)
        {
            var aktifGorevSayisi = await _context.Gorevler
                .CountAsync(x =>
                    x.KullaniciId == kullaniciId &&
                    (x.Durum == GorevDurumu.Beklemede ||
                     x.Durum == GorevDurumu.Aktif ||
                     x.Durum == GorevDurumu.Tetiklendi));

            if (aktifGorevSayisi >= 20)
            {
                throw new Exception(
                    "En fazla 20 aktif görev oluşturabilirsiniz.");
            }

            if (string.IsNullOrWhiteSpace(request.Metin))
            {
                throw new Exception(
                    "Görev metni boş olamaz.");
            }

            if (request.MekanKategorileri.Count == 0)
            {
                throw new Exception(
                    "Görev önce AI ile analiz edilmelidir.");
            }

            if (string.IsNullOrWhiteSpace(
                request.KullanilanAiModeli))
            {
                throw new Exception(
                    "AI analiz bilgisi eksik.");
            }

            var gorev = new Domain.Entities.Gorev
            {
                KullaniciId = kullaniciId,

                Metin =
                    request.Metin.Trim(),

                Aciklama =
                    request.Aciklama?.Trim(),

                // Analiz hazır olduğu için
                // direkt aktif oluşturuyoruz.
                Durum =
                    GorevDurumu.Aktif,

                TekrarIzlensinMi =
                    request.TekrarIzlensinMi
            };

            _context.Gorevler.Add(gorev);

            var mekanOnerisi =
                new Domain.Entities.MekanOnerisi
                {
                    GorevId =
                        gorev.Id,

                    MekanKategorileriJson =
                        JsonSerializer.Serialize(
                            request.MekanKategorileri),

                    AramaAnahterKelimelerJson =
                        JsonSerializer.Serialize(
                            request.AramaAnahtarKelimeleri),

                    YaricapMetre =
                        request.YaricapMetre,

                    AiOzeti =
                        request.AiOzeti,

                    GuvenSkoru =
                        request.GuvenSkoru,

                    KullanilanAiModeli =
                        request.KullanilanAiModeli,

                    AciliyetDuzeyi =
                        request.AciliyetDuzeyi
                };

            _context.MekanOnerileri.Add(
                mekanOnerisi);

            await _context.SaveChangesAsync();

            return DtoyaDonustur(gorev);
        }

        public async Task<List<GorevResponseDto>> ListeleAsync(
            Guid kullaniciId)
        {
            var gorevler = await _context.Gorevler
                .Where(x => x.KullaniciId == kullaniciId)
                .OrderByDescending(x => x.OlusturmaTarihi)
                .ToListAsync();

            return gorevler
                .Select(DtoyaDonustur)
                .ToList();
        }

        public async Task<GorevResponseDto?> GetirAsync(
            Guid kullaniciId,
            Guid gorevId)
        {
            var gorev = await _context.Gorevler
                .FirstOrDefaultAsync(x =>
                    x.Id == gorevId &&
                    x.KullaniciId == kullaniciId);

            if (gorev == null)
                return null;

            return DtoyaDonustur(gorev);
        }

        public async Task<bool> TamamlaAsync(
            Guid kullaniciId,
            Guid gorevId)
        {
            var gorev = await _context.Gorevler
                .FirstOrDefaultAsync(x =>
                    x.Id == gorevId &&
                    x.KullaniciId == kullaniciId);

            if (gorev == null)
                return false;

            if (gorev.Durum == GorevDurumu.Iptal)
                throw new Exception(
                    "İptal edilmiş görev tamamlanamaz.");

            if (gorev.Durum == GorevDurumu.Tamamlandi)
                throw new Exception(
                    "Görev zaten tamamlanmış.");

            gorev.Durum = GorevDurumu.Tamamlandi;
            gorev.TamamlanmaTarihi = DateTime.UtcNow;
            gorev.GuncellemeTarihi = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IptalEtAsync(
            Guid kullaniciId,
            Guid gorevId)
        {
            var gorev = await _context.Gorevler
                .FirstOrDefaultAsync(x =>
                    x.Id == gorevId &&
                    x.KullaniciId == kullaniciId);

            if (gorev == null)
                return false;

            if (gorev.Durum == GorevDurumu.Tamamlandi)
                throw new Exception(
                    "Tamamlanmış görev iptal edilemez.");

            if (gorev.Durum == GorevDurumu.Iptal)
                throw new Exception(
                    "Görev zaten iptal edilmiş.");

            gorev.Durum = GorevDurumu.Iptal;
            gorev.IptalTarihi = DateTime.UtcNow;
            gorev.GuncellemeTarihi = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        private static GorevResponseDto DtoyaDonustur(
            Domain.Entities.Gorev gorev)
        {
            return new GorevResponseDto
            {
                Id = gorev.Id,
                Metin = gorev.Metin,
                Aciklama = gorev.Aciklama,
                Durum = gorev.Durum,
                TekrarIzlensinMi = gorev.TekrarIzlensinMi,
                OlusturmaTarihi = gorev.OlusturmaTarihi,
                TamamlanmaTarihi = gorev.TamamlanmaTarihi,
                IptalTarihi = gorev.IptalTarihi
            };
        }
    }
}