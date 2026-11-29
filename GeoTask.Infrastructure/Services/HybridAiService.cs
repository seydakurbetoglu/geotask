using GeoTask.Application.DTOs;
using GeoTask.Application.DTOs.AI;
using GeoTask.Application.Interfaces;

namespace GeoTask.Infrastructure.Services
{
    public class HybridAiService : IAiService
    {
        private readonly LocalAiService _localAiService;
        private readonly GeminiAiService _geminiAiService;
        private readonly AiService _ruleBasedAiService;

        public HybridAiService(
            LocalAiService localAiService,
            GeminiAiService geminiAiService,
            AiService ruleBasedAiService)
        {
            _localAiService = localAiService;
            _geminiAiService = geminiAiService;
            _ruleBasedAiService = ruleBasedAiService;
        }

        public async Task<AiAnalizResponseDto> GorevAnalizEtAsync(
            string gorevMetni)
        {
            var localSonuc =
                _localAiService.GorevAnalizEt(gorevMetni);

            if (localSonuc.GuvenSkoru >= 0.80)
            {
                return localSonuc;
            }

            try
            {
                return await _geminiAiService
                    .GorevAnalizEtAsync(gorevMetni);
            }
            catch
            {
                return await _ruleBasedAiService
                    .GorevAnalizEtAsync(gorevMetni);
            }
        }
    }
}