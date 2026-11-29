namespace GeoTask.Application.DTOs.Konum
{
    public class KonumKontrolResponseDto
    {
        public List<TetiklenenBildirimDto> TetiklenenBildirimler
        { get; set; } = new();

        public int KontrolEdilenGorevSayisi { get; set; }

        public int EslesenMekanSayisi { get; set; }
    }
}