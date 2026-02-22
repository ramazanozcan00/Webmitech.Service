using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using Webmitech.Domain.Entities;

namespace Webmitech.Application.Common.Interfaces;

public interface IAppDbContext
{
    // Veritabanındaki tablolarımızın karşılıkları
    DbSet<Ticket> Tickets { get; }
    DbSet<Customer> Customers { get; }
    DbSet<Asset> Assets { get; }

    // Kaydetme işlemi için imza
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}