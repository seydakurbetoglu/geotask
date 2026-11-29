using GeoTask.Application.DTOs.Places;

namespace GeoTask.Application.Interfaces
{
    public interface IPlacesService
    {
        Task<List<YakinMekanDto>> YakinMekanlariGetirAsync(
            double enlem,
            double boylam,
            int yaricapMetre,
            List<string> kategoriler);
    }
}