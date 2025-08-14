using InternLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace InternLibrary.Data
{
    public class InternLibraryContext : DbContext
    {
        public InternLibraryContext(DbContextOptions<InternLibraryContext> options)
            : base(options)
        {
        }

        public DbSet<User> User { get; set; } = default!;
        public DbSet<Item> Item { get; set; } = default!;
        public DbSet<Book> Book { get; set; } = default!;
        public DbSet<Magazine> Magazine { get; set; } = default!;
        public DbSet<Newspaper> Newspaper { get; set; } = default!;
        public DbSet<Transaction> Transaction { get; set; } = default!;
    }
}
