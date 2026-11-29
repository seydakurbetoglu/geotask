using GeoTask.Application.DTOs.Auth;

namespace GeoTask.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> KayitOlAsync(KayitRequestDto request);
        Task<AuthResponseDto> GirisYapAsync(GirisRequestDto request);

        Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request);
    }
}