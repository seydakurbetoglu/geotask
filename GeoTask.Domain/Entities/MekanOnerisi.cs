using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using GeoTask.Domain.Enums;

namespace GeoTask.Domain.Entities
{
    public class MekanOnerisi : BaseVarlik
    {
        [Required]
        public Guid GorevId { get; set; }

        public string MekanKategorileriJson { get; set; } = "[]";

        public string AramaAnahterKelimelerJson { get; set; } = "[]";

        public int YaricapMetre { get; set; } = 500;

        [MaxLength(500)]
        public string? AiOzeti { get; set; }

        public double GuvenSkoru { get; set; }

        [MaxLength(100)]
        public string KullanilanAiModeli { get; set; } = string.Empty;

        public AciliyetDuzeyi AciliyetDuzeyi { get; set; }
            = AciliyetDuzeyi.Orta;


        [NotMapped]
        public List<string> MekanKategorileri =>
            JsonSerializer.Deserialize<List<string>>(MekanKategorileriJson)
            ?? new();

        [NotMapped]
        public List<string> AramaAnahtarKelimeleri =>
            JsonSerializer.Deserialize<List<string>>(AramaAnahterKelimelerJson)
            ?? new();


        // Navigation Property

        public Gorev Gorev { get; set; } = null!;
    }
}