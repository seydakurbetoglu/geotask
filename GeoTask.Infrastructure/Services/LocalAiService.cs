using GeoTask.Application.DTOs;
using GeoTask.Application.DTOs.AI;
using GeoTask.Domain.Enums;
using GeoTask.Infrastructure.MachineLearning;

namespace GeoTask.Infrastructure.Services
{
    public class LocalAiService
    {
        private readonly GorevModelPredictor _predictor;

        public LocalAiService()
        {
            var modelYolu = Path.Combine(
                AppContext.BaseDirectory,
                "MachineLearning",
                "geotask_model.zip");

            _predictor = new GorevModelPredictor(modelYolu);
        }

        public AiAnalizResponseDto GorevAnalizEt(string gorevMetni)
        {
            var sonuc = _predictor.TahminEt(gorevMetni);
            var guvenSkoru = _predictor.GuvenSkoruHesapla(sonuc);

            var ayarlar = KategoriAyarlariProvider.Getir(
                sonuc.TahminEdilenKategori);

            return new AiAnalizResponseDto
            {
                MekanKategorileri = new List<string>
                {
                    sonuc.TahminEdilenKategori
                },

                AramaAnahtarKelimeleri = ayarlar.AnahtarKelimeler,

                YaricapMetre = ayarlar.YaricapMetre,

                Ozet =
                    $"Yerel ML modeli görevi {sonuc.TahminEdilenKategori} kategorisinde sınıflandırdı.",

                GuvenSkoru = guvenSkoru,

                KullanilanModel = "GeoTask-LocalML-v1",

                AciliyetDuzeyi = ayarlar.AciliyetDuzeyi
            };
        }

        public bool YerelModelKullanilabilirMi(string gorevMetni)
        {
            var sonuc = _predictor.TahminEt(gorevMetni);

            return _predictor.YerelModelKullanilabilirMi(sonuc);
        }
    }
}