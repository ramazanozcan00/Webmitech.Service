using Microsoft.EntityFrameworkCore;
using Webmitech.Application.Common.Interfaces;
using Webmitech.Domain.Entities;
using Webmitech.Domain.Primitives;

namespace Webmitech.Infrastructure.Persistence;

// Hem DbContext'ten miras alıyoruz hem de Application katmanındaki sözleşmeyi (IAppDbContext) imzalıyoruz.
public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Asset> Assets => Set<Asset>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // GLOBAL QUERY FILTERS (Soft Delete için)
        // Biri bizden "Tüm Ticket'ları getir" dediğinde, "IsDeleted = true" olanları veritabanı otomatik gizleyecek.
        builder.Entity<Ticket>().HasQueryFilter(x => !x.IsDeleted);
        builder.Entity<Customer>().HasQueryFilter(x => !x.IsDeleted);
        builder.Entity<Asset>().HasQueryFilter(x => !x.IsDeleted);

        // Performans için veritabanı indeksleri
        // Ticket'ları durumlarına (Status) ve oluşturulma tarihlerine göre çok arayacağımız için indeksliyoruz.
        builder.Entity<Ticket>().HasIndex(t => new { t.Status, t.CreatedAt });

        // Cihaz seri numarası aramaları çok hızlı olmalı ve benzersiz (Unique) olmalı
        builder.Entity<Asset>().HasIndex(a => a.SerialOrBarcodeNumber).IsUnique();
    }

    // SaveChangesAsync metodunu eziyoruz (override)
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // O an veritabanına giden tüm değişiklikleri (Ekleme, Güncelleme, Silme) yakala
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow; // Otomatik tarih ata
                    // entry.Entity.Id alanı zaten Guid.NewGuid() olarak BaseEntity'de atanıyor.
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow; // Otomatik güncelleme tarihi
                    break;
                case EntityState.Deleted:
                    // Veriyi Gerkçekten SİLME! Durumunu "Modified" yap ve IsDeleted bayrağını true yap (Soft Delete)
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}