using GeoTask.Domain.Enums;

namespace GeoTask.Application.DTOs.Gorev
{
    public class GorevOlusturDto
    {
        public string Metin { get; set; } = string.Empty;

        public string? Aciklama { get; set; }

        public bool TekrarIzlensinMi { get; set; } = false;

        // Önceden yapılmış AI analiz sonucu
        public List<string> MekanKategorileri { get; set; } = new();

        public List<string> AramaAnahtarKelimeleri { get; set; } = new();

        public int YaricapMetre { get; set; } = 500;

        public string? AiOzeti { get; set; }

        public double GuvenSkoru { get; set; }

        public string KullanilanAiModeli { get; set; } = string.Empty;

        public AciliyetDuzeyi AciliyetDuzeyi { get; set; }
    }
}