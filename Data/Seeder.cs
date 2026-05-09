using System.Linq;
using System.Threading.Tasks;
using CodeFirstEFcore.Models;

namespace CodeFirstEFcore.Data;

public class Seeder
{
    private readonly AppDbContext _db;

    public Seeder(AppDbContext db)
    {
        _db = db;
    }

    public Task SeedAsync()
    {
        if (_db.Books.Any())
            return Task.CompletedTask;

        var author1 = new Author { Name = "Jane Austen" };
        var author2 = new Author { Name = "George Orwell" };

        var category1 = new Category { Name = "Classic" };
        var category2 = new Category { Name = "Dystopia" };

        var publisher1 = new Publisher { Name = "Penguin Classics" };
        var publisher2 = new Publisher { Name = "Secker & Warburg" };

        var book1 = new Book { Title = "Pride and Prejudice", Author = author1, Category = category1, Publisher = publisher1 };
        var book2 = new Book { Title = "1984", Author = author2, Category = category2, Publisher = publisher2 };

        _db.AddRange(author1, author2, category1, category2, publisher1, publisher2, book1, book2);
        _db.SaveChanges();

        return Task.CompletedTask;
    }
}
