using System.Net.Sockets;
using Exam1Ver6.Entities.Data;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;


namespace Exam1Ver6.Entities.DB
{


    public class TicketDbContext : DbContext
    {
        public TicketDbContext(DbContextOptions<TicketDbContext> options) : base(options) { }

        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<BookedTicket> BookedTickets { get; set; }
    }
}
