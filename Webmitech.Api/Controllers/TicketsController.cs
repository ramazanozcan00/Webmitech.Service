using MediatR;
using Microsoft.AspNetCore.Mvc;
using Webmitech.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore; // İşte eksik olan anahtar bu!
using Webmitech.Application.Features.Tickets.Commands.CreateTicket;

namespace Webmitech.Api.Controllers;

[ApiController] // Bu sınıfın bir API Controller olduğunu belirtir
[Route("api/[controller]")] // Adresi ayarlar: localhost:port/api/tickets
public class TicketsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TicketsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTicket([FromBody] CreateTicketCommand command)
    {
        // 1. Gelen isteği MediatR'a gönderiyoruz. 
        // MediatR bunu önce ValidationBehavior'dan geçirir (Hata varsa GlobalExceptionMiddleware yakalar 400 döner).
        // Doğrulamayı geçerse CreateTicketCommandHandler'a götürür ve veritabanına kaydeder.
        var result = await _mediator.Send(command);

        // 2. Sonucu başarılı bir şekilde döneriz
        return Ok(result);
    }
    [HttpGet("seed-data-info")]
    public async Task<IActionResult> GetSeedData([FromServices] IAppDbContext context)
    {
        // Veritabanından EN SON eklenenleri çekiyoruz
        var customer = await context.Customers.OrderBy(x => x.CreatedAt).LastOrDefaultAsync();
        var asset = await context.Assets.OrderBy(x => x.CreatedAt).LastOrDefaultAsync();

        if (customer == null || asset == null)
        {
            return BadRequest("Veritabanı hala boş! Lütfen API'yi yeniden başlatın.");
        }

        return Ok(new
        {
            customer_id = customer.Id,
            asset_id = asset.Id
        });
    }
}