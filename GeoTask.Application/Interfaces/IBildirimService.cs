using GeoTask.Application.DTOs.Bildirim;


namespace GeoTask.Application.Interfaces
{
    public interface IBildirimService
    {
        Task<List<BildirimResponseDto>> ListeleAsync(Guid kullaniciId);

        Task<bool> GorulduAsync(
            Guid kullaniciId,
            Guid bildirimId);

        Task<bool> OnaylaAsync(
            Guid kullaniciId,
            Guid bildirimId);

        Task<bool> ReddetAsync(
            Guid kullaniciId,
            Guid bildirimId);
    }
}