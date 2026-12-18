using ArizaBakimTakip.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArizaBakimTakip.Infrastructure.Data;

public sealed class ArizaBakimDbContext : DbContext
{
    public ArizaBakimDbContext(DbContextOptions<ArizaBakimDbContext> options) : base(options) { }

    public DbSet<Makine> Makineler => Set<Makine>();
    public DbSet<Olcum> Olcumler => Set<Olcum>();
    public DbSet<BakimKaydi> BakimKayitlari => Set<BakimKaydi>();
    public DbSet<AnalizSonucu> AnalizSonuclari => Set<AnalizSonucu>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Makine>(entity =>
        {
            entity.ToTable("Makineler");
            entity.HasKey(m => m.Id);
            entity.Property(m => m.Kod).HasMaxLength(30).IsRequired();
            entity.HasIndex(m => m.Kod).IsUnique();
            entity.Property(m => m.Ad).HasMaxLength(100).IsRequired();
            entity.Property(m => m.Model).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Olcum>(entity =>
        {
            entity.ToTable("Olcumler");
            entity.HasKey(o => o.Id);
            entity.Property(o => o.UrunTipi).HasMaxLength(1).IsRequired();
            entity.HasOne(o => o.Makine)
                .WithMany(m => m.Olcumler)
                .HasForeignKey(o => o.MakineId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BakimKaydi>(entity =>
        {
            entity.ToTable("BakimKayitlari");
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Aciklama).HasMaxLength(1000).IsRequired();
            entity.HasOne(b => b.Makine)
                .WithMany(m => m.BakimKayitlari)
                .HasForeignKey(b => b.MakineId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AnalizSonucu>(entity =>
        {
            entity.ToTable("AnalizSonuclari");
            entity.HasKey(a => a.Id);
            entity.Property(a => a.ModelSurumu).HasMaxLength(100).IsRequired();
            entity.HasOne(a => a.Olcum)
                .WithMany(o => o.AnalizSonuclari)
                .HasForeignKey(a => a.OlcumId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
