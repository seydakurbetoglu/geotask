namespace GeoTask.Application.DTOs.Auth
{
    public class AuthResponseDto
    {
        public Guid KullaniciId { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Eposta { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime TokenSonGecerlilikTarihi { get; set; }
    }
}