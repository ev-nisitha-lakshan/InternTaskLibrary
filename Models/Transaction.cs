using System.ComponentModel.DataAnnotations;

namespace InternLibrary.Models
{
    public class Transaction
    {
        [Key]
        public int transID { get; set; }
        public DateTime borrowDate { get; set; }
        public DateTime returnDate { get; set; }
        public DateTime dueDate { get; set; }
        public float lateFee { get; set; }

        // Foreign key for User
        public int userID { get; set; }
        public User user { get; set; }

        // Foreign key for Item
        public int itemID { get; set; }
        public Item item { get; set; }
    }
}
