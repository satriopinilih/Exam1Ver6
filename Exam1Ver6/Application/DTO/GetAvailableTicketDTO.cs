namespace Exam1Ver6.Application.DTO
{
    public class GetAvailableTicketDTO
    {
        public string CategoryName { get; set; }
        public string TicketCode { get; set; }
        public string TicketName { get; set; }
        public DateTime EventDate { get; set; }
        public decimal Price { get; set; }
        public int RemainingQuota { get; set; }
    }
}
