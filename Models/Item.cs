namespace InternLibrary.Models
{
    public enum itemCategory
    {
        Book,
        Magazine,
        Newspaper
    }

    public class Item
    {
        public int itemID { get; set; }
        public string title { get; set; }
        public string author { get; set; }
        public DateTime pubDate { get; set; }
        public Boolean availability { get; set; }
        public itemCategory category { get; set; }

        //foreign key for borrows
        public ICollection<Transaction> Borrows { get; set; } = new List<Transaction>();
    }
}
