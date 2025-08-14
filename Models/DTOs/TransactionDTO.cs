namespace InternLibrary.Models.DTOs
{
    public class TransactionDTO
    {
        public DateTime borrowDate { get; set; }
        public DateTime returnDate { get; set; }
        public DateTime dueDate { get; set; }
        public float lateFee { get; set; }
        public int userID { get; set; }
        public int itemID { get; set; }
    }
}
