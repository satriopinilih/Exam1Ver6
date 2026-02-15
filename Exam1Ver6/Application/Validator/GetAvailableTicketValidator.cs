using Exam1Ver6.Application.Querry;
using FluentValidation;
namespace Exam1Ver6.Application.Validator

{


    public class GetAvailableTicketsValidator : AbstractValidator<GetAvailableTicketsQuery>
    {
        public GetAvailableTicketsValidator()
        {
            RuleFor(q => q.OrderBy)
                .Must(value => string.IsNullOrEmpty(value) || new[] { "Code", "Name", "EventDate", "Price" }.Contains(value))
                .WithMessage("OrderBy must be one of: Code, Name, EventDate, Price");

            RuleFor(q => q.OrderState)
                .Must(value => string.IsNullOrEmpty(value) || value.ToLower() == "asc" || value.ToLower() == "desc")
                .WithMessage("OrderState must be 'asc' or 'desc'");

            RuleFor(q => q.MinEventDate)
                .LessThanOrEqualTo(q => q.MaxEventDate)
                .When(q => q.MinEventDate.HasValue && q.MaxEventDate.HasValue)
                .WithMessage("MinEventDate must be less than or equal to MaxEventDate");
        }
    }
}
