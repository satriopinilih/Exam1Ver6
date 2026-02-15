using System.Net;
using Exam1Ver6.Application.DTO;
using Exam1Ver6.Application.Querry;
using Exam1Ver6.Entities.DB;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace Exam1Ver6.Application.Handler
{


    using System.Net;
    using Exam1Ver6.Application.Command;
    using MediatR;
    using Microsoft.EntityFrameworkCore;

    public class BookTicketCommandHandler : IRequestHandler<BookTicketCommand, BookTicketResponse>
    {
        private readonly TicketDbContext _context;

        public BookTicketCommandHandler(TicketDbContext context)
        {
            _context = context;
        }

        public async Task<BookTicketResponse> Handle(BookTicketCommand request, CancellationToken cancellationToken)
        {
            var bookingDate = DateTime.UtcNow;
            var bookedTickets = new List<BookedTicketDetail>();
            var categoryTotals = new Dictionary<string, decimal>();
            decimal grandTotal = 0;

            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                foreach (var item in request.Request.Tickets)
                {
                    var ticket = await _context.Tickets
                        .Include(t => t.Category)   
                        .FirstOrDefaultAsync(t => t.Code == item.TicketCode, cancellationToken);

                    if (ticket == null)
                        throw new ValidationException($"Ticket code '{item.TicketCode}' is not registered.");

                    var remainingQuota = ticket.TotalQuota - ticket.SoldQuota;
                    if (remainingQuota <= 0)
                        throw new ValidationException($"Ticket code '{item.TicketCode}' quota is exhausted.");

                    if (item.TicketQuantity > remainingQuota)
                        throw new ValidationException($"Quantity for ticket code '{item.TicketCode}' exceeds remaining quota ({remainingQuota}).");

                    if (ticket.EventDate <= bookingDate.Date)
                        throw new ValidationException($"Event date for ticket code '{item.TicketCode}' has passed.");

                     
                    ticket.SoldQuota += item.TicketQuantity;
                    _context.Tickets.Update(ticket);

                    
                    var booked = new BookedTicket { TicketId = ticket.Id, Quantity = item.TicketQuantity };
                    _context.BookedTickets.Add(booked);
                    await _context.SaveChangesAsync(cancellationToken);

                    
                    var detail = new BookedTicketDetail
                    {
                        TicketName = ticket.Name ?? "Unknown",
                        TicketCode = ticket.Code ?? "Unknown",
                        Price = ticket.Price * item.TicketQuantity
                    };
                    bookedTickets.Add(detail);

                 
                    var categoryName = ticket.Category?.Name ?? "Unknown";
                    if (!categoryTotals.ContainsKey(categoryName))
                        categoryTotals[categoryName] = 0;
                    categoryTotals[categoryName] += detail.Price;

                    grandTotal += detail.Price;
                }

                await transaction.CommitAsync(cancellationToken);

                return new BookTicketResponse
                {
                    BookedTickets = bookedTickets,
                    CategoryTotals = categoryTotals.Select(kv => new CategoryTotal { CategoryName = kv.Key, TotalPrice = kv.Value }).ToList(),
                    GrandTotal = grandTotal
                };
            }
            catch (ValidationException ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                throw new BookTicketsException("Validation Error", ex.Message, (int)HttpStatusCode.BadRequest);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                Console.WriteLine($"Unexpected error: {ex.Message}");  // Temporary
                throw new BookTicketsException("Internal Server Error", "An unexpected error occurred.", (int)HttpStatusCode.InternalServerError);
            }
        }
    }

    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) { }
    }

    public class BookTicketsException : Exception
    {
        public string Title { get; }
        public string Detail { get; }
        public int Status { get; }

        public BookTicketsException(string title, string detail, int status)
        {
            Title = title;
            Detail = detail;
            Status = status;
        }
    }
}
