using GeoTask.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GeoTask.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BildirimController : ControllerBase
    {
        private readonly IBildirimService _bildirimService;

        public BildirimController(IBildirimService bildirimService)
        {
            _bildirimService = bildirimService;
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

        [HttpGet]
        public async Task<IActionResult> Listele()
        {
            var sonuc = await _bildirimService
                .ListeleAsync(KullaniciIdGetir());

            return Ok(sonuc);
        }

        [HttpPut("{id:guid}/goruldu")]
        public async Task<IActionResult> Goruldu(Guid id)
        {
            var sonuc = await _bildirimService
                .GorulduAsync(KullaniciIdGetir(), id);

            if (!sonuc)
            {
                return NotFound(new
                {
                    mesaj = "Bildirim bulunamadı."
                });
            }

            return Ok(new
            {
                mesaj = "Bildirim görüldü olarak işaretlendi."
            });
        }

        [HttpPut("{id:guid}/onayla")]
        public async Task<IActionResult> Onayla(Guid id)
        {
            var sonuc = await _bildirimService
                .OnaylaAsync(KullaniciIdGetir(), id);

            if (!sonuc)
            {
                return NotFound(new
                {
                    mesaj = "Bildirim bulunamadı."
                });
            }

            return Ok(new
            {
                mesaj = "Bildirim onaylandı ve görev tamamlandı."
            });
        }

        [HttpPut("{id:guid}/reddet")]
        public async Task<IActionResult> Reddet(Guid id)
        {
            var sonuc = await _bildirimService
                .ReddetAsync(KullaniciIdGetir(), id);

            if (!sonuc)
            {
                return NotFound(new
                {
                    mesaj = "Bildirim bulunamadı."
                });
            }

            return Ok(new
            {
                mesaj = "Bildirim reddedildi. Görev izlenmeye devam edecek."
            });
        }
    }
}