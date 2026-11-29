using GeoTask.Domain.Enums;

namespace GeoTask.Application.DTOs.Gorev
{
    public class GorevResponseDto
    {
        public Guid Id { get; set; }

        public string Metin { get; set; } = string.Empty;

        public string? Aciklama { get; set; }

        public GorevDurumu Durum { get; set; }

        public bool TekrarIzlensinMi { get; set; }

        public DateTime OlusturmaTarihi { get; set; }

        public DateTime? TamamlanmaTarihi { get; set; }

        public DateTime? IptalTarihi { get; set; }
    }
}