using Exam1Ver6.Application.DTO;
using MediatR;
namespace Exam1Ver6.Application.Querry
{
    public class GetBookedTicketQuery : IRequest<GetBookedTicketResponse>
    {
        public int BookedTicketId { get; set; }
    }
}
