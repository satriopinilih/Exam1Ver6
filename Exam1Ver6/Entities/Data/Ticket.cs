using System.ComponentModel.DataAnnotations;

namespace Exam1Ver6.Entities.Data
{
    public class Ticket
    {
        public int Id { get; set; }
        [Required]
        public string? Code { get; set; }  
        [Required]
        public string? Name { get; set; }  
        public DateTime EventDate { get; set; }
        public decimal Price { get; set; }
        public int TotalQuota { get; set; }
        public int SoldQuota { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }  
        public int RemainingQuota => TotalQuota - SoldQuota;
    }
}
