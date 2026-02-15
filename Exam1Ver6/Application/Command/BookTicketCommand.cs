using Exam1Ver6.Application.DTO;
using MediatR;
namespace Exam1Ver6.Application.Command

{


    public class BookTicketCommand : IRequest<BookTicketResponse>
    {
        public BookTicketRequest Request { get; set; } = new();
    }
}
