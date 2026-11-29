using GeoTask.Domain.Enums;

namespace GeoTask.Infrastructure.MachineLearning
{
    public class KategoriAyarlari
    {
        public List<string> AnahtarKelimeler { get; set; } = new();

        public int YaricapMetre { get; set; } = 500;

        public AciliyetDuzeyi AciliyetDuzeyi { get; set; } = AciliyetDuzeyi.Orta;
    }
}