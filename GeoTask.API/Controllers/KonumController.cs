using GeoTask.Application.DTOs.Konum;
using GeoTask.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GeoTask.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class KonumController : ControllerBase
    {
        private readonly IKonumService _konumService;

        public KonumController(IKonumService konumService)
        {
            _konumService = konumService;
        }

        private Guid KullaniciIdGetir()
        {
            var kullaniciId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(kullaniciId))
                throw new UnauthorizedAccessException(
                    "Kullanıcı bilgisi bulunamadı.");

            return Guid.Parse(kullaniciId);
        }

        [HttpPost("kontrol")]
        public async Task<IActionResult> KontrolEt(
            KonumKontrolRequestDto request)
        {
            try
            {
                var sonuc =
                    await _konumService.KontrolEtAsync(
                        KullaniciIdGetir(),
                        request);

                return Ok(sonuc);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    mesaj = "Kullanıcı doğrulanamadı."
                });
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(503, new
                {
                    mesaj = "Yakındaki mekanlar şu anda sorgulanamadı.",
                    detay = ex.Message
                });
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