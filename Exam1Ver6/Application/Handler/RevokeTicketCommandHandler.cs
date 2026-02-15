using System.Net;
using Exam1Ver6.Application.Command;
using Exam1Ver6.Application.DTO;
using Exam1Ver6.Entities.DB;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace Exam1Ver6.Application.Handler
{


    public class RevokeTicketCommandHandler : IRequestHandler<RevokeTicketCommand, RevokeTicketResponse>
    {
        private readonly TicketDbContext _context;

        public RevokeTicketCommandHandler(TicketDbContext context)
        {
            _context = context;
        }

        public async Task<RevokeTicketResponse> Handle(RevokeTicketCommand request, CancellationToken cancellationToken)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                 
                var bookedTicket = await _context.BookedTickets
                    .Include(bt => bt.Ticket)
                        .ThenInclude(t => t.Category)
                    .FirstOrDefaultAsync(bt => bt.Id == request.BookedTicketId, cancellationToken);

                if (bookedTicket == null)
                    throw new RevokeProblemsException("Not Found", $"BookedTicketId '{request.BookedTicketId}' is not registered.", (int)HttpStatusCode.NotFound);

                if (bookedTicket.Ticket?.Code != request.TicketCode)
                    throw new RevokeProblemsException("Validation Error", $"TicketCode '{request.TicketCode}' does not match the booked ticket.", (int)HttpStatusCode.BadRequest);

                if (request.Qty > bookedTicket.Quantity)
                    throw new RevokeProblemsException("Validation Error", $"Qty '{request.Qty}' exceeds the booked quantity '{bookedTicket.Quantity}'.", (int)HttpStatusCode.BadRequest);

             
                bookedTicket.Quantity -= request.Qty;

                if (bookedTicket.Quantity == 0)
                {
                     
                    _context.BookedTickets.Remove(bookedTicket);
                }
                else
                {
                     
                    _context.BookedTickets.Update(bookedTicket);
                }

                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return new RevokeTicketResponse
                {
                    TicketCode = bookedTicket.Ticket?.Code,
                    TicketName = bookedTicket.Ticket?.Name,
                    CategoryName = bookedTicket.Ticket?.Category?.Name,
                    RemainingQuantity = bookedTicket.Quantity  
                };
            }
            catch (RevokeProblemsException)
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }

    public class RevokeProblemsException : Exception
    {
        public string Title { get; }
        public string Detail { get; }
        public int Status { get; }

        public RevokeProblemsException(string title, string detail, int status)
        {
            Title = title;
            Detail = detail;
            Status = status;
        }
    }
}
