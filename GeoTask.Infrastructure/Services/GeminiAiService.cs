using GeoTask.Application.DTOs;
using GeoTask.Application.DTOs.AI;
using GeoTask.Application.Interfaces;
using GeoTask.Infrastructure.MachineLearning;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;

namespace GeoTask.Infrastructure.Services
{
    public class GeminiAiService : IAiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GeminiAiService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;

            _apiKey = configuration["Gemini:ApiKey"]
                ?? throw new InvalidOperationException(
                    "Gemini API key bulunamadı.");
        }

        public async Task<AiAnalizResponseDto> GorevAnalizEtAsync(
            string gorevMetni)
        {
            var prompt = $"""
            Aşağıdaki Türkçe görev metnini analiz et.

            Görev:
            {gorevMetni}

            Sadece şu kategorilerden BİRİNİ seç:

            supermarket
            pharmacy
            clothing_store
            car_repair
            book_store
            pet_store
            hospital
            electronics_store
            restaurant
            cafe

            Cevap olarak sadece kategori adını yaz.
            Başka hiçbir açıklama ekleme.
            """;

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new
                            {
                                text = prompt
                            }
                        }
                    }
                }
            };

            var url =
                "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.8-flash:generateContent";

            using var request = new HttpRequestMessage(HttpMethod.Post, url);

            request.Headers.Add("x-goog-api-key", _apiKey);

            request.Content = JsonContent.Create(requestBody);

            var response = await _httpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();

            var kategori = json
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString()?
                .Trim()
                .ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(kategori))
                throw new InvalidOperationException(
                    "Gemini geçerli bir kategori döndürmedi.");

            var gecerliKategoriler = new HashSet<string>
            {
                "supermarket",
                "pharmacy",
                "clothing_store",
                "car_repair",
                "book_store",
                "pet_store",
                "hospital",
                "electronics_store",
                "restaurant",
                "cafe"
            };

            if (!gecerliKategoriler.Contains(kategori))
            {
                throw new InvalidOperationException(
                    $"Gemini geçersiz kategori döndürdü: {kategori}");
            }

            var ayarlar =
                KategoriAyarlariProvider.Getir(kategori);

            return new AiAnalizResponseDto
            {
                MekanKategorileri = new List<string>
                {
                    kategori
                },

                AramaAnahtarKelimeleri =
                    ayarlar.AnahtarKelimeler,

                YaricapMetre =
                    ayarlar.YaricapMetre,

                Ozet =
                    $"Gemini görevi {kategori} kategorisinde sınıflandırdı.",

                GuvenSkoru = 1.0,

                KullanilanModel =
                    "Gemini-3.8-Flash",

                AciliyetDuzeyi =
                    ayarlar.AciliyetDuzeyi
            };
        }
    }
}