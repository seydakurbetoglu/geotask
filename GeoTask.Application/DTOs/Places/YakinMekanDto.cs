namespace GeoTask.Application.DTOs.Places
{
    public class YakinMekanDto
    {
        public string Ad { get; set; } = string.Empty;

        public double Enlem { get; set; }

        public double Boylam { get; set; }

        public double MesafeMetre { get; set; }

        public List<string> Kategoriler { get; set; } = new();
    }
}