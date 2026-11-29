using GeoTask.Domain.Enums;

namespace GeoTask.Infrastructure.MachineLearning
{
    public static class KategoriAyarlariProvider
    {
        public static KategoriAyarlari Getir(string kategori)
        {
            return kategori switch
            {
                "supermarket" => new KategoriAyarlari
                {
                    AnahtarKelimeler = new List<string>
                    {
                        "market", "supermarket", "bakkal", "alışveriş"
                    },
                    YaricapMetre = 500,
                    AciliyetDuzeyi = AciliyetDuzeyi.Orta
                },

                "pharmacy" => new KategoriAyarlari
                {
                    AnahtarKelimeler = new List<string>
                    {
                        "eczane", "ilaç", "reçete"
                    },
                    YaricapMetre = 500,
                    AciliyetDuzeyi = AciliyetDuzeyi.Yuksek
                },

                "clothing_store" => new KategoriAyarlari
                {
                    AnahtarKelimeler = new List<string>
                    {
                        "giyim", "kıyafet", "mağaza"
                    },
                    YaricapMetre = 700,
                    AciliyetDuzeyi = AciliyetDuzeyi.Dusuk
                },

                "car_repair" => new KategoriAyarlari
                {
                    AnahtarKelimeler = new List<string>
                    {
                        "oto servis", "araç bakım", "tamirci", "sanayi"
                    },
                    YaricapMetre = 1000,
                    AciliyetDuzeyi = AciliyetDuzeyi.Orta
                },

                "book_store" => new KategoriAyarlari
                {
                    AnahtarKelimeler = new List<string>
                    {
                        "kitapçı", "kitabevi", "kitap"
                    },
                    YaricapMetre = 700,
                    AciliyetDuzeyi = AciliyetDuzeyi.Dusuk
                },

                "pet_store" => new KategoriAyarlari
                {
                    AnahtarKelimeler = new List<string>
                    {
                        "pet shop", "evcil hayvan", "mama"
                    },
                    YaricapMetre = 700,
                    AciliyetDuzeyi = AciliyetDuzeyi.Orta
                },

                "hospital" => new KategoriAyarlari
                {
                    AnahtarKelimeler = new List<string>
                    {
                        "hastane", "sağlık ocağı", "doktor", "acil"
                    },
                    YaricapMetre = 1500,
                    AciliyetDuzeyi = AciliyetDuzeyi.Yuksek
                },

                "electronics_store" => new KategoriAyarlari
                {
                    AnahtarKelimeler = new List<string>
                    {
                        "elektronik", "telefon", "bilgisayar", "teknoloji mağazası"
                    },
                    YaricapMetre = 800,
                    AciliyetDuzeyi = AciliyetDuzeyi.Dusuk
                },

                "restaurant" => new KategoriAyarlari
                {
                    AnahtarKelimeler = new List<string>
                    {
                        "restoran", "lokanta", "yemek"
                    },
                    YaricapMetre = 700,
                    AciliyetDuzeyi = AciliyetDuzeyi.Orta
                },

                "cafe" => new KategoriAyarlari
                {
                    AnahtarKelimeler = new List<string>
                    {
                        "kafe", "kahve", "cafe"
                    },
                    YaricapMetre = 500,
                    AciliyetDuzeyi = AciliyetDuzeyi.Dusuk
                },

                _ => new KategoriAyarlari()
            };
        }
    }
}