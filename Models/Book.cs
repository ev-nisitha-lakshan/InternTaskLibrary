namespace InternLibrary.Models
{
    public class Book : Item
    {
        public string ISBN { get; set; }
        public string bookType { get; set; }
        public ICollection<Transaction> Borrows { get; set; } = new List<Transaction>();
    }
}
