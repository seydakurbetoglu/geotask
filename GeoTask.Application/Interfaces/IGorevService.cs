using GeoTask.Application.DTOs.Gorev;
using GeoTask.Application.DTOs.AI;

namespace GeoTask.Application.Interfaces
{
    public interface IGorevService
    {
        Task<GorevResponseDto> OlusturAsync(
            Guid kullaniciId,
            GorevOlusturDto request);

        Task<AiAnalizResponseDto>
            AnalizEtAsync(
                string metin);

        Task<List<GorevResponseDto>> ListeleAsync(
            Guid kullaniciId);

        Task<GorevResponseDto?> GetirAsync(
            Guid kullaniciId,
            Guid gorevId);

        Task<bool> TamamlaAsync(
            Guid kullaniciId,
            Guid gorevId);

        Task<bool> IptalEtAsync(
            Guid kullaniciId,
            Guid gorevId);
    }
}