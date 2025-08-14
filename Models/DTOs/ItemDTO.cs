namespace InternLibrary.Models.DTOs
{
    public class ItemDTO
    {
        public string title { get; set; }
        public string author { get; set; }
        public DateTime pubDate { get; set; }
        public Boolean availability { get; set; }
        public itemCategory category { get; set; }
    }
}
