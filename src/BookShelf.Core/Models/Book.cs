using SQLite;
namespace BookShelf.Core.Models;

[Table("Books")]
public sealed class Book
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [NotNull, MaxLength(180)] public string Title { get; set; } = "";
    [NotNull, MaxLength(120)] public string Author { get; set; } = "";
    [NotNull, MaxLength(254)] public string AuthorEmail { get; set; } = "";
    [NotNull, MaxLength(13)] public string Isbn { get; set; } = "";
    [Ignore] public string Initial => string.IsNullOrWhiteSpace(Title) ? "B" : Title[..1].ToUpperInvariant();
    [Ignore] public string IsbnLabel => $"ISBN {Isbn}";
}
