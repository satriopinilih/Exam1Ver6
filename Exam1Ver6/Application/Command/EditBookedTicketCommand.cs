using Exam1Ver6.Application.DTO;
using MediatR;

namespace Exam1Ver6.Application.Command
{
    public class EditBookedTicketCommand : IRequest<EditBookedTicketResponse>
    {
        public int BookedTicketId { get; set; }
        public EditBookedTicketRequest Request { get; set; } = new();
    }
}
