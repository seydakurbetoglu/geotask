using GeoTask.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoTask.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Gorev> Gorevler { get; set; }
        public DbSet<MekanOnerisi> MekanOnerileri { get; set; }
        public DbSet<KonumKontrolu> KonumKontrolleri { get; set; }
        public DbSet<Bildirim> Bildirimler { get; set; }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            // Kullanici e-posta adresi benzersiz olacak
            mb.Entity<Kullanici>()
                .HasIndex(k => k.Eposta)
                .IsUnique();

            // Gorev -> MekanOnerisi (1:1)
            mb.Entity<Gorev>()
                .HasOne(g => g.MekanOnerisi)
                .WithOne(m => m.Gorev)
                .HasForeignKey<MekanOnerisi>(m => m.GorevId)
                .OnDelete(DeleteBehavior.Cascade);

            // KonumKontrolu -> Bildirim (1:N)
            mb.Entity<KonumKontrolu>()
                .HasMany(k => k.Bildirimler)
                .WithOne(b => b.KonumKontrolu)
                .HasForeignKey(b => b.KonumKontrolId)
                .OnDelete(DeleteBehavior.SetNull);

            // Aktif olmayan kullanicilari otomatik filtrele
            mb.Entity<Kullanici>()
                .HasQueryFilter(k => k.AktifMi);
        }
    }


}