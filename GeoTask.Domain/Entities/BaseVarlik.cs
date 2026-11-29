namespace GeoTask.Domain.Entities
{
    public abstract class BaseVarlik
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

        public DateTime? GuncellemeTarihi { get; set; }
    }
}