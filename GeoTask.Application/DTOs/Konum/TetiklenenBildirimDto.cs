namespace GeoTask.Application.DTOs.Konum
{
    public class TetiklenenBildirimDto
    {
        public Guid BildirimId { get; set; }

        public Guid GorevId { get; set; }

        public string GorevMetni { get; set; } = string.Empty;

        public string Mesaj { get; set; } = string.Empty;

        public string? MekanAdi { get; set; }

        public double? MesafeMetre { get; set; }
    }
}