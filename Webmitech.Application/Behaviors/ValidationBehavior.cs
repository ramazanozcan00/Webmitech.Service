using FluentValidation;
using MediatR;
using ValidationException = Webmitech.Application.Common.Exceptions.ValidationException;

namespace Webmitech.Application.Behaviors;

// Sistemdeki TÜM IRequest'ler (Command veya Query) buradan geçer.
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    // Eğer bu request için yazılmış validator'lar varsa onları içeri al (Örn: CreateTicketCommandValidator)
    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);

            // Tüm validator'ları asenkron çalıştır
            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            // Hataları filtrele
            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .ToList();

            // Eğer hata varsa Handler'a (next) geçmeden exception fırlat!
            if (failures.Any())
                throw new ValidationException(failures);
        }

        // Hata yoksa işlemi Handler'a devret
        return await next();
    }
}