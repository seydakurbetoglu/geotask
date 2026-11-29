using GeoTask.Application.DTOs.AI;

namespace GeoTask.Application.Interfaces
{
    public interface IAiService
    {
        Task<AiAnalizResponseDto> GorevAnalizEtAsync(string gorevMetni);
    }
}