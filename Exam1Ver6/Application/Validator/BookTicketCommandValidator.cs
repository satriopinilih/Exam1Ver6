using Exam1Ver6.Application.Command;
using FluentValidation;
namespace Exam1Ver6.Application.Validator
{


    public class BookTicketCommandValidator : AbstractValidator<BookTicketCommand>
    {
        public BookTicketCommandValidator()
        {
            RuleFor(cmd => cmd.Request.Tickets)
                .NotEmpty().WithMessage("At least one ticket must be provided.");

            RuleForEach(cmd => cmd.Request.Tickets).ChildRules(ticket =>
            {
                ticket.RuleFor(t => t.TicketCode)
                    .NotEmpty().WithMessage("Ticket code is required.");
                ticket.RuleFor(t => t.TicketQuantity)
                    .GreaterThan(0).WithMessage("Quantity must be greater than 0.");
            });
        }
    }
}
