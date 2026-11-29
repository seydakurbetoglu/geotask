using GeoTask.Application.DTOs.AI;
using GeoTask.Application.Interfaces;
using GeoTask.Domain.Enums;

namespace GeoTask.Infrastructure.Services
{
    public class AiService : IAiService
    {
        public Task<AiAnalizResponseDto> GorevAnalizEtAsync(
            string gorevMetni)
        {
            var metin = gorevMetni.ToLowerInvariant();

            var sonuc = new AiAnalizResponseDto
            {
                YaricapMetre = 500,
                GuvenSkoru = 0.80,
                KullanilanModel = "GeoTask-RuleBased-v1",
                AciliyetDuzeyi = AciliyetDuzeyi.Orta
            };

            if (metin.Contains("süt") ||
                metin.Contains("market") ||
                metin.Contains("alışveriş"))
            {
                sonuc.MekanKategorileri =
                [
                    "supermarket",
                    "grocery_store",
                    "convenience_store"
                ];

                sonuc.AramaAnahtarKelimeleri =
                [
                    "market",
                    "bakkal",
                    "migros",
                    "carrefour"
                ];

                sonuc.Ozet =
                    "Görev market veya süpermarket ile ilişkilendirildi.";
            }
            else if (metin.Contains("pantolon") ||
                     metin.Contains("kıyafet") ||
                     metin.Contains("giyim"))
            {
                sonuc.MekanKategorileri =
                [
                    "clothing_store"
                ];

                sonuc.AramaAnahtarKelimeleri =
                [
                    "giyim",
                    "mağaza",
                    "kıyafet"
                ];

                sonuc.Ozet =
                    "Görev giyim mağazası ile ilişkilendirildi.";

                sonuc.AciliyetDuzeyi = AciliyetDuzeyi.Dusuk;
            }
            else if (metin.Contains("ilaç") ||
                     metin.Contains("eczane"))
            {
                sonuc.MekanKategorileri =
                [
                    "pharmacy"
                ];

                sonuc.AramaAnahtarKelimeleri =
                [
                    "eczane",
                    "ilaç"
                ];

                sonuc.Ozet =
                    "Görev eczane ile ilişkilendirildi.";

                sonuc.AciliyetDuzeyi = AciliyetDuzeyi.Yuksek;
            }
            else
            {
                sonuc.MekanKategorileri = [];
                sonuc.AramaAnahtarKelimeleri = [];

                sonuc.Ozet =
                    "Görev için uygun mekan kategorisi belirlenemedi.";

                sonuc.GuvenSkoru = 0.30;
            }

            return Task.FromResult(sonuc);
        }
    }
}