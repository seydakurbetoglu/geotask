using GeoTask.Application.DTOs.Auth;
using GeoTask.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GeoTask.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("kayit")]
        public async Task<IActionResult> KayitOl(KayitRequestDto request)
        {
            try
            {
                var sonuc = await _authService.KayitOlAsync(request);
                return Ok(sonuc);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    mesaj = ex.Message
                });
            }
        }

        [HttpPost("giris")]
        public async Task<IActionResult> GirisYap(GirisRequestDto request)
        {
            try
            {
                var sonuc = await _authService.GirisYapAsync(request);
                return Ok(sonuc);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    mesaj = ex.Message
                });
            }
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken(RefreshTokenRequestDto request)
        {
            try
            {
                var sonuc =
                    await _authService.RefreshTokenAsync(request);

                return Ok(sonuc);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    mesaj = ex.Message
                });
            }
        }
    }
}