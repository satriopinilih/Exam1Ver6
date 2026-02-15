namespace Exam1Ver6.Application.DTO
{
    public class BookTicketResponse
    {
        public List<BookedTicketDetail> BookedTickets { get; set; } = new();
        public List<CategoryTotal> CategoryTotals { get; set; } = new();
        public decimal GrandTotal { get; set; }
    }

    public class BookedTicketDetail
    {
        public string? TicketName { get; set; }
        public string? TicketCode { get; set; }
        public decimal Price { get; set; }
    }

    public class CategoryTotal
    {
        public string? CategoryName { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
