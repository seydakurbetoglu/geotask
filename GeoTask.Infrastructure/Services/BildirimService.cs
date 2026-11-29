using GeoTask.Application.Interfaces;
using GeoTask.Domain.Entities;
using GeoTask.Domain.Enums;
using GeoTask.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using GeoTask.Application.DTOs.Bildirim;

namespace GeoTask.Infrastructure.Services
{
    public class BildirimService : IBildirimService
    {
        private readonly AppDbContext _context;

        public BildirimService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<BildirimResponseDto>> ListeleAsync(
            Guid kullaniciId)
        {
            return await _context.Bildirimler
                .Where(x => x.KullaniciId == kullaniciId)
                .OrderByDescending(x => x.OlusturmaTarihi)
                .Select(x => new BildirimResponseDto
                {
                    Id = x.Id,
                    GorevId = x.GorevId,
                    KonumKontrolId = x.KonumKontrolId,
                    Mesaj = x.Mesaj,
                    TetiklenmeEnlemi = x.TetiklenmeEnlemi,
                    TetiklenmeBoylami = x.TetiklenmeBoylami,
                    OkunduMu = x.OkunduMu,
                    OkunmaTarihi = x.OkunmaTarihi,
                    Durum = x.Durum,
                    OnaylanmaTarihi = x.OnaylanmaTarihi,
                    ReddetmeTarihi = x.ReddetmeTarihi,
                    OlusturmaTarihi = x.OlusturmaTarihi
                })
                .ToListAsync();
        }

        public async Task<bool> GorulduAsync(
            Guid kullaniciId,
            Guid bildirimId)
        {
            var bildirim = await _context.Bildirimler
                .FirstOrDefaultAsync(x =>
                    x.Id == bildirimId &&
                    x.KullaniciId == kullaniciId);

            if (bildirim == null)
                return false;

            bildirim.OkunduMu = true;
            bildirim.OkunmaTarihi ??= DateTime.UtcNow;

            if (bildirim.Durum == BildirimDurumu.Gonderildi)
            {
                bildirim.Durum = BildirimDurumu.Goruldu;
            }

            bildirim.GuncellemeTarihi = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> OnaylaAsync(
            Guid kullaniciId,
            Guid bildirimId)
        {
            var bildirim = await _context.Bildirimler
                .Include(x => x.Gorev)
                .FirstOrDefaultAsync(x =>
                    x.Id == bildirimId &&
                    x.KullaniciId == kullaniciId);

            if (bildirim == null)
                return false;

            bildirim.OkunduMu = true;

            bildirim.OkunmaTarihi ??=
                DateTime.UtcNow;

            bildirim.Durum =
                BildirimDurumu.Onaylandi;

            bildirim.OnaylanmaTarihi =
                DateTime.UtcNow;

            bildirim.GuncellemeTarihi =
                DateTime.UtcNow;

            // Kullanıcı görevi yaptığını onayladı.
            bildirim.Gorev.Durum =
                GorevDurumu.Tamamlandi;

            bildirim.Gorev.TamamlanmaTarihi =
                DateTime.UtcNow;

            bildirim.Gorev.GuncellemeTarihi =
                DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ReddetAsync(
            Guid kullaniciId,
            Guid bildirimId)
        {
            var bildirim = await _context.Bildirimler
                .Include(x => x.Gorev)
                .FirstOrDefaultAsync(x =>
                    x.Id == bildirimId &&
                    x.KullaniciId == kullaniciId);

            if (bildirim == null)
                return false;

            bildirim.OkunduMu = true;

            bildirim.OkunmaTarihi ??=
                DateTime.UtcNow;

            bildirim.Durum =
                BildirimDurumu.Reddedildi;

            bildirim.ReddetmeTarihi =
                DateTime.UtcNow;

            bildirim.GuncellemeTarihi =
                DateTime.UtcNow;

            // "Şimdi değil" dedi.
            // Görev izlenmeye devam edecek.
            bildirim.Gorev.Durum =
                GorevDurumu.Aktif;

            bildirim.Gorev.GuncellemeTarihi =
                DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}