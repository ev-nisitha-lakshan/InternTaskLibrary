namespace InternLibrary.Models
{
    public class User
    {
        public int userID { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public int contactNumber { get; set; }
        public int nicNumber { get; set; }

        //foreign key for borrows
        public ICollection<Transaction> Borrows { get; set; } = new List<Transaction>();
    }
}
