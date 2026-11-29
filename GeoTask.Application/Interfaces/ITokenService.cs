using GeoTask.Domain.Entities;

namespace GeoTask.Application.Interfaces
{
    public interface ITokenService
    {
        string TokenOlustur(Kullanici kullanici);

        string RefreshTokenOlustur();
    }
}