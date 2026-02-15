using System.ComponentModel.DataAnnotations;

namespace Exam1Ver6.Entities.Data
{
    public class Category
    {
        public int Id { get; set; }
        [Required] // Ensures it's not null in DB
        public string? Name { get; set; } // Made nullable
    }
}
