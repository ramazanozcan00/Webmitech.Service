using FluentValidation;

namespace Webmitech.Application.Features.Tickets.Commands.CreateTicket;

public class CreateTicketCommandValidator : AbstractValidator<CreateTicketCommand>
{
    public CreateTicketCommandValidator()
    {
        // Müşteri ID'si boş olamaz (Guid.Empty olmamalı)
        RuleFor(x => x.CustomerId)
            .NotEmpty().WithMessage("Müşteri bilgisi zorunludur.");

        // Cihaz ID'si boş olamaz
        RuleFor(x => x.AssetId)
            .NotEmpty().WithMessage("Cihaz bilgisi zorunludur.");

        // Açıklama alanı boş olamaz ve en az 10 karakter olmalıdır
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Arıza açıklaması boş bırakılamaz.")
            .MinimumLength(10).WithMessage("Arıza açıklaması en az 10 karakter olmalıdır.");

        // Öncelik sadece belirli değerler alabilir
        RuleFor(x => x.Priority)
            .Must(p => new[] { "Low", "Medium", "High", "Critical" }.Contains(p))
            .WithMessage("Geçersiz öncelik seviyesi.");
    }
}