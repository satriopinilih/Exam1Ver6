using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Net;
using Exam1Ver6.Application.Querry;   
using Exam1Ver6.Application.DTO;
using Exam1Ver6.Entities.DB;

namespace Exam1Ver6.Application.Handlers
{
    public class GetBookedTicketQueryHandler : IRequestHandler<GetBookedTicketQuery, GetBookedTicketResponse>
    {
        private readonly TicketDbContext _context;

        public GetBookedTicketQueryHandler(TicketDbContext context)
        {
            _context = context;
        }

        public async Task<GetBookedTicketResponse> Handle(GetBookedTicketQuery request, CancellationToken cancellationToken)
        {
             
            var bookedTicket = await _context.BookedTickets
                .Include(bt => bt.Ticket)
                    .ThenInclude(t => t.Category)
                .FirstOrDefaultAsync(bt => bt.Id == request.BookedTicketId, cancellationToken);

            if (bookedTicket == null)
                throw new CustomProblemDetailsException("Not Found", $"BookedTicketId '{request.BookedTicketId}' is not registered.", (int)HttpStatusCode.NotFound);

             
            var categoryQuantities = await _context.BookedTickets
                .Include(bt => bt.Ticket)
                    .ThenInclude(t => t.Category)
                .GroupBy(bt => bt.Ticket.Category.Name)
                .Select(g => new CategoryQuantity
                {
                    CategoryName = g.Key,
                    TotalQuantity = g.Sum(bt => bt.Quantity)
                })
                .ToListAsync(cancellationToken);

            return new GetBookedTicketResponse
            {
                TicketCode = bookedTicket.Ticket?.Code,
                TicketName = bookedTicket.Ticket?.Name,
                EventDate = bookedTicket.Ticket?.EventDate ?? DateTime.MinValue,
                CategoryQuantities = categoryQuantities
            };
        }
    }

    public class CustomProblemDetailsException : Exception
    {
        public string Title { get; }
        public string Detail { get; }
        public int Status { get; }

        public CustomProblemDetailsException(string title, string detail, int status)
        {
            Title = title;
            Detail = detail;
            Status = status;
        }
    }
}