namespace Exam1Ver6.Application.DTO
{
    public class GetBookedTicketResponse
    {
        public string? TicketCode { get; set; }
        public string? TicketName { get; set; }
        public DateTime EventDate { get; set; }
        public List<CategoryQuantity> CategoryQuantities { get; set; } = new();
    }

    public class CategoryQuantity
    {
        public string? CategoryName { get; set; }
        public int TotalQuantity { get; set; }
    }
}
