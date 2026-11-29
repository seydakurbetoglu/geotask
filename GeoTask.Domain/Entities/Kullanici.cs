using System.ComponentModel.DataAnnotations;

namespace GeoTask.Domain.Entities
{
    public class Kullanici : BaseVarlik
    {
        [Required]
        [MaxLength(100)]
        public string AdSoyad { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(200)]
        public string Eposta { get; set; } = string.Empty;

        [Required]
        public string SifreHash { get; set; } = string.Empty;

        public string? RefreshToken { get; set; }

        public DateTime? RefreshTokenSonGecerlilikTarihi { get; set; }

        public bool AktifMi { get; set; } = true;

        public DateTime? SonGirisTarihi { get; set; }

        // Navigation Properties
        public ICollection<Gorev> Gorevler { get; set; } = new List<Gorev>();

        public ICollection<KonumKontrolu> KonumKontrolleri { get; set; }
            = new List<KonumKontrolu>();

        public ICollection<Bildirim> Bildirimler { get; set; }
            = new List<Bildirim>();
    }
}