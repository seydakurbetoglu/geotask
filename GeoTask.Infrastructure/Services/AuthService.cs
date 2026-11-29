using GeoTask.Application.DTOs.Auth;
using GeoTask.Application.Interfaces;
using GeoTask.Domain.Entities;
using GeoTask.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GeoTask.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly ITokenService _tokenService;
        private readonly PasswordHasher<Kullanici> _passwordHasher;

        public AuthService(
            AppDbContext context,
            ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
            _passwordHasher = new PasswordHasher<Kullanici>();
        }

        public async Task<AuthResponseDto> KayitOlAsync(KayitRequestDto request)
        {
            var eposta = request.Eposta.Trim().ToLower();

            var kullaniciVarMi = await _context.Kullanicilar
                .AnyAsync(x => x.Eposta == eposta);

            if (kullaniciVarMi)
                throw new Exception("Bu e-posta adresi zaten kayıtlı.");

            var kullanici = new Kullanici
            {
                AdSoyad = request.AdSoyad.Trim(),
                Eposta = eposta,
                AktifMi = true
            };

            kullanici.SifreHash = _passwordHasher.HashPassword(
                kullanici,
                request.Sifre
            );

            var refreshToken = _tokenService.RefreshTokenOlustur();

            kullanici.RefreshToken = refreshToken;
            kullanici.RefreshTokenSonGecerlilikTarihi =
                DateTime.UtcNow.AddDays(7);

            _context.Kullanicilar.Add(kullanici);
            await _context.SaveChangesAsync();

            var token = _tokenService.TokenOlustur(kullanici);

            return new AuthResponseDto
            {
                KullaniciId = kullanici.Id,
                AdSoyad = kullanici.AdSoyad,
                Eposta = kullanici.Eposta,
                Token = token,
                RefreshToken = refreshToken,
                TokenSonGecerlilikTarihi = DateTime.UtcNow.AddMinutes(60)
            };
        }

        public async Task<AuthResponseDto> GirisYapAsync(GirisRequestDto request)
        {
            var eposta = request.Eposta.Trim().ToLower();

            var kullanici = await _context.Kullanicilar
                .FirstOrDefaultAsync(x => x.Eposta == eposta);

            if (kullanici == null)
                throw new Exception("E-posta veya şifre hatalı.");

            var sonuc = _passwordHasher.VerifyHashedPassword(
                kullanici,
                kullanici.SifreHash,
                request.Sifre
            );

            if (sonuc == PasswordVerificationResult.Failed)
                throw new Exception("E-posta veya şifre hatalı.");

            kullanici.SonGirisTarihi = DateTime.UtcNow;

            var refreshToken = _tokenService.RefreshTokenOlustur();

            kullanici.RefreshToken = refreshToken;
            kullanici.RefreshTokenSonGecerlilikTarihi =
                DateTime.UtcNow.AddDays(7);

            await _context.SaveChangesAsync();

            var token = _tokenService.TokenOlustur(kullanici);

            return new AuthResponseDto
            {
                KullaniciId = kullanici.Id,
                AdSoyad = kullanici.AdSoyad,
                Eposta = kullanici.Eposta,
                Token = token,
                RefreshToken = refreshToken,
                TokenSonGecerlilikTarihi = DateTime.UtcNow.AddMinutes(60)
            };
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(
    RefreshTokenRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
                throw new Exception("Refresh token boş olamaz.");

            var kullanici = await _context.Kullanicilar
                .FirstOrDefaultAsync(x =>
                    x.RefreshToken == request.RefreshToken);

            if (kullanici == null)
                throw new Exception("Geçersiz refresh token.");

            if (kullanici.RefreshTokenSonGecerlilikTarihi == null ||
                kullanici.RefreshTokenSonGecerlilikTarihi <= DateTime.UtcNow)
            {
                throw new Exception(
                    "Refresh token süresi dolmuş. Tekrar giriş yapınız.");
            }

            // Yeni access token oluştur.
            var yeniToken =
                _tokenService.TokenOlustur(kullanici);

            // Refresh token rotation:
            // Eski refresh token artık kullanılamaz.
            var yeniRefreshToken =
                _tokenService.RefreshTokenOlustur();

            kullanici.RefreshToken =
                yeniRefreshToken;

            kullanici.RefreshTokenSonGecerlilikTarihi =
                DateTime.UtcNow.AddDays(7);

            kullanici.GuncellemeTarihi =
                DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new AuthResponseDto
            {
                KullaniciId = kullanici.Id,
                AdSoyad = kullanici.AdSoyad,
                Eposta = kullanici.Eposta,

                Token = yeniToken,

                RefreshToken = yeniRefreshToken,

                TokenSonGecerlilikTarihi =
                    DateTime.UtcNow.AddMinutes(60)
            };
        }
    }
}