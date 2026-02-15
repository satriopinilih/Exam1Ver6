using Exam1Ver6.Application.Command;
using FluentValidation;
namespace Exam1Ver6.Application.Validator
{


    public class RevokeTicketCommandValidator : AbstractValidator<RevokeTicketCommand>
    {
        public RevokeTicketCommandValidator()
        {
            RuleFor(cmd => cmd.BookedTicketId)
                .GreaterThan(0).WithMessage("BookedTicketId must be a positive integer.");
            RuleFor(cmd => cmd.TicketCode)
                .NotEmpty().WithMessage("TicketCode is required.");
            RuleFor(cmd => cmd.Qty)
                .GreaterThan(0).WithMessage("Qty must be greater than 0.");
        }
    }
}


