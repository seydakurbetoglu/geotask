using GeoTask.Application.DTOs.Konum;

namespace GeoTask.Application.Interfaces
{
    public interface IKonumService
    {
        Task<KonumKontrolResponseDto> KontrolEtAsync(
            Guid kullaniciId,
            KonumKontrolRequestDto request);
    }
}