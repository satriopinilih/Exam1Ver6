using Exam1Ver6.Application.DTO;
using MediatR;

namespace Exam1Ver6.Application.Command
{
    public class RevokeTicketCommand : IRequest<RevokeTicketResponse>
    {
        public int BookedTicketId { get; set; }
        public string? TicketCode { get; set; }
        public int Qty { get; set; }
    }
}
