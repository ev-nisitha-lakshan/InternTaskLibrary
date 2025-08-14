namespace InternLibrary.Models
{
    public class Magazine : Item
    {
        public string ISSN { get; set; }
        public string magazineCategory { get; set; }
        public ICollection<Transaction> Borrows { get; set; } = new List<Transaction>();
    }
}
