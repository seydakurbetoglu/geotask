using GeoTask.Application.DTOs.Gorev;
using GeoTask.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GeoTask.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GorevController : ControllerBase
    {
        private readonly IGorevService _gorevService;

        public GorevController(IGorevService gorevService)
        {
            _gorevService = gorevService;
        }

        private Guid KullaniciIdGetir()
        {
            var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(kullaniciId))
                throw new UnauthorizedAccessException(
                    "Kullanıcı bilgisi bulunamadı.");

            return Guid.Parse(kullaniciId);
        }

        [HttpPost]
        public async Task<IActionResult> Olustur(
            GorevOlusturDto request)
        {
            try
            {
                var sonuc = await _gorevService.OlusturAsync(
                    KullaniciIdGetir(),
                    request);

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

        [HttpGet]
        public async Task<IActionResult> Listele()
        {
            var sonuc = await _gorevService.ListeleAsync(
                KullaniciIdGetir());

            return Ok(sonuc);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Getir(Guid id)
        {
            var sonuc = await _gorevService.GetirAsync(
                KullaniciIdGetir(),
                id);

            if (sonuc == null)
                return NotFound(new
                {
                    mesaj = "Görev bulunamadı."
                });

            return Ok(sonuc);
        }

        [HttpPut("{id:guid}/tamamla")]
        public async Task<IActionResult> Tamamla(Guid id)
        {
            try
            {
                var sonuc = await _gorevService.TamamlaAsync(
                    KullaniciIdGetir(),
                    id);

                if (!sonuc)
                    return NotFound(new
                    {
                        mesaj = "Görev bulunamadı."
                    });

                return Ok(new
                {
                    mesaj = "Görev tamamlandı."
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

        [HttpPut("{id:guid}/iptal")]
        public async Task<IActionResult> IptalEt(Guid id)
        {
            try
            {
                var sonuc = await _gorevService.IptalEtAsync(
                    KullaniciIdGetir(),
                    id);

                if (!sonuc)
                    return NotFound(new
                    {
                        mesaj = "Görev bulunamadı."
                    });

                return Ok(new
                {
                    mesaj = "Görev iptal edildi."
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
        [HttpPost("analiz")]
        public async Task<IActionResult> AnalizEt(
            [FromBody] GorevAnalizRequestDto request)
        {
            try
            {
                var sonuc =
                    await _gorevService.AnalizEtAsync(
                        request.Metin);

                return Ok(sonuc);
            }
            catch (Exception ex)
            {
                return BadRequest(
                    new
                    {
                        mesaj = ex.Message
                    });
            }
        }
    }
}