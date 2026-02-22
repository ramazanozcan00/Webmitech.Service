using MediatR;
using Webmitech.Application.Common;

namespace Webmitech.Application.Features.Tickets.Commands.CreateTicket;

// IRequest<Result<Guid>> : Bu emir çalıştığında geriye yeni oluşturulan biletin ID'sini (Guid) dönecek.
// Mobil uygulamadan veya Angular arayüzünden bize sadece bu veriler gelecek.
public record CreateTicketCommand(
    Guid CustomerId,
    Guid AssetId,
    string Description,
    string Priority
) : IRequest<Result<Guid>>;