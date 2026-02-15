using Exam1Ver6.Application.DTO;
using MediatR;
namespace Exam1Ver6.Application.Querry
{


    public class GetAvailableTicketsQuery : IRequest<IEnumerable<GetAvailableTicketDTO>>
    {
        public string? CategoryName { get; set; }
        public string? TicketCode { get; set; }
        public string? TicketName { get; set; }
        public decimal? Price { get; set; }
        public DateTime? MinEventDate { get; set; }
        public DateTime? MaxEventDate { get; set; }
        public string? OrderBy { get; set; }  
        public string? OrderState { get; set; }  
    }


}
