using System.ComponentModel.DataAnnotations;

namespace GeoTask.Domain.Entities
{
    public class KonumKontrolu : BaseVarlik
    {
        [Required]
        public Guid KullaniciId { get; set; }

        [Range(-90, 90)]
        public double Enlem { get; set; }

        [Range(-180, 180)]
        public double Boylam { get; set; }

        public double? HassasiyetMetre { get; set; }

        public int KontrolEdilenGorevSayisi { get; set; }

        public int TetiklenenBildirimSayisi { get; set; }

        public int IslemSuresiMs { get; set; }


        // Navigation Properties

        public Kullanici Kullanici { get; set; } = null!;

        public ICollection<Bildirim> Bildirimler { get; set; }
            = new List<Bildirim>();
    }
}