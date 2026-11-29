using System.ComponentModel.DataAnnotations;
using GeoTask.Domain.Enums;

namespace GeoTask.Domain.Entities
{
    public class Bildirim : BaseVarlik
    {
        [Required]
        public Guid KullaniciId { get; set; }

        [Required]
        public Guid GorevId { get; set; }

        public Guid? KonumKontrolId { get; set; }

        [Required, MaxLength(500)]
        public string Mesaj { get; set; } = string.Empty;

        public double TetiklenmeEnlemi { get; set; }

        public double TetiklenmeBoylami { get; set; }

        public bool OkunduMu { get; set; } = false;

        public DateTime? OkunmaTarihi { get; set; }

        public BildirimDurumu Durum { get; set; }
            = BildirimDurumu.Gonderildi;

        public DateTime? OnaylanmaTarihi { get; set; }

        public DateTime? ReddetmeTarihi { get; set; }


        // Navigation Properties

        public Kullanici Kullanici { get; set; } = null!;

        public Gorev Gorev { get; set; } = null!;

        public KonumKontrolu? KonumKontrolu { get; set; }
    }
}