using Exam1Ver6.Application.Querry;
using FluentValidation;
namespace Exam1Ver6.Application.Validator
{


    public class GetBookedTicketQueryValidator : AbstractValidator<GetBookedTicketQuery>
    {
        public GetBookedTicketQueryValidator()
        {
            RuleFor(q => q.BookedTicketId)
                .GreaterThan(0).WithMessage("BookedTicketId must be a positive integer.");
        }
    }
}
