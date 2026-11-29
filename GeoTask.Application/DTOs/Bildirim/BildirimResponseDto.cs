using GeoTask.Domain.Enums;

namespace GeoTask.Application.DTOs.Bildirim
{
    public class BildirimResponseDto
    {
        public Guid Id { get; set; }

        public Guid GorevId { get; set; }

        public Guid? KonumKontrolId { get; set; }

        public string Mesaj { get; set; } = string.Empty;

        public double TetiklenmeEnlemi { get; set; }

        public double TetiklenmeBoylami { get; set; }

        public bool OkunduMu { get; set; }

        public DateTime? OkunmaTarihi { get; set; }

        public BildirimDurumu Durum { get; set; }

        public DateTime? OnaylanmaTarihi { get; set; }

        public DateTime? ReddetmeTarihi { get; set; }

        public DateTime OlusturmaTarihi { get; set; }
    }
}