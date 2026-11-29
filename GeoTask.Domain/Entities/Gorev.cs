using System.ComponentModel.DataAnnotations;
using GeoTask.Domain.Enums;

namespace GeoTask.Domain.Entities
{
    public class Gorev : BaseVarlik
    {
        [Required]
        public Guid KullaniciId { get; set; }

        [Required, MaxLength(500)]
        public string Metin { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Aciklama { get; set; }

        public GorevDurumu Durum { get; set; } = GorevDurumu.Beklemede;

        public DateTime? TamamlanmaTarihi { get; set; }

        public DateTime? IptalTarihi { get; set; }

        public bool TekrarIzlensinMi { get; set; } = false;


        // Navigation Properties

        public Kullanici Kullanici { get; set; } = null!;

        public MekanOnerisi? MekanOnerisi { get; set; }

        public ICollection<Bildirim> Bildirimler { get; set; }
            = new List<Bildirim>();
    }
}