using BookShelf.Core.Models;
using System.ComponentModel.DataAnnotations;
using SQLite;
namespace BookShelf.Core.Services;

public sealed class BookRepository : IBookRepository, IAsyncDisposable
{
    private readonly SQLiteAsyncConnection database;
    private readonly SemaphoreSlim gate = new(1, 1);
    private bool initialized;
    public BookRepository(string path)
    {
        SQLitePCL.Batteries_V2.Init();
        database = new SQLiteAsyncConnection(path, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.FullMutex);
    }
    private async Task InitializeAsync()
    {
        if (initialized) return;
        await gate.WaitAsync();
        try
        {
            if (initialized) return;
            await database.CreateTableAsync<Book>();
            await database.ExecuteAsync("PRAGMA user_version = 1");
            initialized = true;
        }
        finally { gate.Release(); }
    }
    public async Task<List<Book>> ListAsync()
    {
        await InitializeAsync();
        return (await database.Table<Book>().ToListAsync()).OrderBy(b => b.Title, StringComparer.CurrentCultureIgnoreCase).ToList();
    }
    public async Task<Book?> FindAsync(int id) { await InitializeAsync(); return await database.FindAsync<Book>(id); }
    public async Task SaveAsync(Book book)
    {
        var errors = BookValidation.Validate(book);
        if (errors.Count > 0) throw new ValidationException(string.Join("\n", errors.Values));
        book.Title = book.Title.Trim(); book.Author = book.Author.Trim(); book.AuthorEmail = book.AuthorEmail.Trim(); book.Isbn = BookValidation.NormalizeIsbn(book.Isbn);
        await InitializeAsync();
        if (book.Id == 0) await database.InsertAsync(book);
        else if (await database.UpdateAsync(book) == 0) throw new KeyNotFoundException("Este livro não está mais na biblioteca.");
    }
    public async Task DeleteAsync(int id)
    {
        await InitializeAsync();
        if (await database.DeleteAsync<Book>(id) == 0) throw new KeyNotFoundException("Este livro não está mais na biblioteca.");
    }
    public async ValueTask DisposeAsync() { await database.CloseAsync(); gate.Dispose(); }
}
