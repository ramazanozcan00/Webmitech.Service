using MediatR;
using Webmitech.Application.Common;
using Webmitech.Application.Common.Interfaces;
using Webmitech.Domain.Entities;

namespace Webmitech.Application.Features.Tickets.Commands.CreateTicket;

public class CreateTicketCommandHandler : IRequestHandler<CreateTicketCommand, Result<Guid>>
{
    private readonly IAppDbContext _context;

    // Bağımlılık (Dependency Injection) ile sözleşmemizi (IAppDbContext) içeri alıyoruz.
    public CreateTicketCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
    {
        // 1. Yeni Domain nesnemizi yaratıyoruz
        var ticket = new Ticket
        {
            CustomerId = request.CustomerId,
            AssetId = request.AssetId,
            Description = request.Description,
            Priority = request.Priority,
            Status = "New"
        };

        // 2. Veritabanına (Context'e) ekliyoruz
        _context.Tickets.Add(ticket);

        // 3. Değişiklikleri kaydediyoruz
        await _context.SaveChangesAsync(cancellationToken);

        // [Gelecek Vizyonu]: İleride Coolify/VPS üzerinde koşan Evolution API'yi 
        // tetikleyip müşteriye WhatsApp'tan "Arıza kaydınız açıldı" mesajını tam bu satırda, 
        // araya bir Event fırlatarak göndereceğiz.

        // 4. İşlem başarılı, yeni Ticket'ın Id'sini (Guid) geri dönüyoruz.
        return Result<Guid>.Success(ticket.Id);
    }
}