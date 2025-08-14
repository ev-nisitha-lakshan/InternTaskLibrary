namespace InternLibrary.Models
{
    public class Newspaper : Item
    {
        public string ISSN { get; set; }
        public string edition { get; set; }
        public ICollection<Transaction> Borrows { get; set; } = new List<Transaction>();
    }
}
