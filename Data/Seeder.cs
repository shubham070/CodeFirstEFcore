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

    public async Task SeedAsync()
    {
        const int targetBookCount = 50;
        var currentBookCount = _db.Books.Count();
        if (currentBookCount >= targetBookCount)
            return;

        var authorNames = new[]
        {
            "Jane Austen",
            "George Orwell",
            "Harper Lee",
            "Mark Twain",
            "Mary Shelley",
            "Leo Tolstoy",
            "Virginia Woolf",
            "Ernest Hemingway",
            "Charles Dickens",
            "Fyodor Dostoevsky"
        };

        var categoryNames = new[]
        {
            "Classic",
            "Dystopia",
            "Historical Fiction",
            "Science Fiction",
            "Drama",
            "Fantasy",
            "Mystery",
            "Philosophy"
        };

        var publisherNames = new[]
        {
            "Penguin Classics",
            "HarperCollins",
            "Oxford Press",
            "Vintage Books",
            "Random House",
            "Secker & Warburg"
        };

        var authors = _db.Authors.ToList();
        if (authors.Count == 0)
        {
            authors = authorNames.Select(name => new Author { Name = name }).ToList();
            _db.AddRange(authors);
        }

        var categories = _db.Categories.ToList();
        if (categories.Count == 0)
        {
            categories = categoryNames.Select(name => new Category { Name = name }).ToList();
            _db.AddRange(categories);
        }

        var publishers = _db.Publishers.ToList();
        if (publishers.Count == 0)
        {
            publishers = publisherNames.Select(name => new Publisher { Name = name }).ToList();
            _db.AddRange(publishers);
        }

        var booksToAdd = Enumerable.Range(currentBookCount + 1, targetBookCount - currentBookCount)
            .Select(i => new Book
            {
                Title = $"Book Title {i:00}",
                Author = authors[(i - 1) % authors.Count],
                Category = categories[(i - 1) % categories.Count],
                Publisher = publishers[(i - 1) % publishers.Count]
            })
            .ToList();

        _db.AddRange(booksToAdd);

        await _db.SaveChangesAsync();
    }
}
