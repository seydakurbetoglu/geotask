using GeoTask.Domain.Enums;

namespace GeoTask.Application.DTOs.AI
{
    public class AiAnalizResponseDto
    {
        public List<string> MekanKategorileri { get; set; } = new();

        public List<string> AramaAnahtarKelimeleri { get; set; } = new();

        public int YaricapMetre { get; set; } = 500;

        public string? Ozet { get; set; }

        public double GuvenSkoru { get; set; }

        public string KullanilanModel { get; set; } = string.Empty;

        public AciliyetDuzeyi AciliyetDuzeyi { get; set; }
    }
}