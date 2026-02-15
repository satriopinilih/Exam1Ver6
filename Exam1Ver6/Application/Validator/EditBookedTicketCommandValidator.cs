using Exam1Ver6.Application.Command;
using FluentValidation;

namespace Exam1Ver6.Application.Validator
{
    public class EditBookedTicketCommandValidator : AbstractValidator<EditBookedTicketCommand>
    {
        public EditBookedTicketCommandValidator()
        {
            RuleFor(cmd => cmd.BookedTicketId)
                .GreaterThan(0).WithMessage("BookedTicketId must be a positive integer.");
            RuleFor(cmd => cmd.Request.Tickets)
                .NotEmpty().WithMessage("At least one ticket must be provided.");
            RuleForEach(cmd => cmd.Request.Tickets).ChildRules(ticket =>
            {
                ticket.RuleFor(t => t.TicketCode)
                    .NotEmpty().WithMessage("TicketCode is required.");
                ticket.RuleFor(t => t.LatestQuantity)
                    .GreaterThanOrEqualTo(1).WithMessage("LatestQuantity must be at least 1.");
            });
        }
    }
}
