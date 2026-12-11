using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InventoryMvcApp.Models
{
    public class Borrower
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "ID Number")]
        public string IdNumber { get; set; } = string.Empty;

        public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
    }
}