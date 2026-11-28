using FluentValidation;

namespace Helpdesk;

public sealed record CreateTicket(string? Title);
public sealed record TicketDto(int Id, string Title, bool IsClosed);

public sealed class CreateTicketValidator : AbstractValidator<CreateTicket>
{
    public CreateTicketValidator()
    {
        RuleFor(request => request.Title)
            .NotEmpty().WithMessage("Укажите тему обращения.")
            .MaximumLength(120).WithMessage("Максимум 120 символов.");
    }
}
