using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Webmitech.Application.Common.Interfaces;
using Webmitech.Infrastructure.Persistence;
using Webmitech.Application.Features.Tickets.Commands.CreateTicket;
using Webmitech.Application.Behaviors;
using MediatR;
using Webmitech.Api.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// 1. Controller ve Swagger Ayarlarý
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. INFRASTRUCTURE: Veritabaný
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());

// 3. APPLICATION: MediatR ve Validation
builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(CreateTicketCommand).Assembly);
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

builder.Services.AddValidatorsFromAssembly(typeof(CreateTicketCommandValidator).Assembly);

var app = builder.Build();

// ==========================================================
// TOHUMLAMA (SEED) ÝÞLEMÝ - app.Run() öncesinde olmalý!
// ==========================================================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();

        Console.WriteLine("\n>>> Veritabaný baðlantýsý kontrol ediliyor...");

        // Veritabaný yoksa oluþturur, varsa dokunmaz.
        context.Database.EnsureCreated();

        if (!context.Customers.Any())
        {
            var customer = new Webmitech.Domain.Entities.Customer
            {
                FirstName = "Webmitech",
                LastName = "Admin",
                Email = "admin@webmitech.com"
            };

            var asset = new Webmitech.Domain.Entities.Asset
            {
                Name = "Test Cihazý",
                Brand = "Generic",
                SerialOrBarcodeNumber = "SN123456"
            };

            customer.Assets.Add(asset);
            context.Customers.Add(customer);
            context.SaveChanges();

            Console.WriteLine(">>> BAÞARILI: Veritabaný oluþturuldu ve örnek veriler eklendi!");
            Console.WriteLine($">>> Kullanýlabilir CustomerId: {customer.Id}");
            Console.WriteLine($">>> Kullanýlabilir AssetId: {asset.Id}\n");
        }
        else
        {
            var firstCust = context.Customers.First();
            var firstAsset = context.Assets.First();
            Console.WriteLine(">>> BÝLGÝ: Veritabaný zaten dolu.");
            Console.WriteLine($">>> Mevcut CustomerId: {firstCust.Id}");
            Console.WriteLine($">>> Mevcut AssetId: {firstAsset.Id}\n");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($">>> HATA: Veritabanýna baðlanýlamadý!");
        Console.WriteLine($">>> Detay: {ex.Message}");
        if (ex.InnerException != null)
            Console.WriteLine($">>> Ýç Hata: {ex.InnerException.Message}");
    }
}

// 4. HTTP PIPELINE
app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run(); // Uygulama burada baþlar, altýndaki kodlar asla çalýþmaz!