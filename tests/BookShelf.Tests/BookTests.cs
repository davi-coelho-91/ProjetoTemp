using BookShelf.Core.Models;
using BookShelf.Core.Services;
using BookShelf.Core.ViewModels;
using System.ComponentModel.DataAnnotations;
namespace BookShelf.Tests;

public sealed class BookTests : IAsyncLifetime
{
    private readonly string path = Path.Combine(Path.GetTempPath(), $"bookshelf-{Guid.NewGuid():N}.db3");
    private BookRepository repository = null!;
    public Task InitializeAsync() { repository = new BookRepository(path); return Task.CompletedTask; }
    public async Task DisposeAsync() { await repository.DisposeAsync(); if (File.Exists(path)) File.Delete(path); }
    private static Book SampleBook(string title = "Dom Casmurro", string author = "Machado de Assis", string isbn = "9788535914849") => new() { Title = title, Author = author, AuthorEmail = "autor@example.com", Isbn = isbn };

    [Theory]
    [InlineData("9788535914849", true)] [InlineData("978-85-359-1484-9", true)]
    [InlineData("0-306-40615-2", true)] [InlineData("080442957X", true)]
    [InlineData("9780132350884", true)] [InlineData("9788535914840", false)]
    [InlineData("9780000000000", false)] [InlineData("1234567890128", false)]
    [InlineData("0306406153", false)] [InlineData("", false)] [InlineData("X306406152", false)]
    public void IsbnValidatesDigitsAndBothFormats(string input, bool expected) => Assert.Equal(expected, BookValidation.IsValidIsbn(input));

    [Fact] public void ValidatesRequiredFieldsAndEmail()
    {
        var errors = BookValidation.Validate(new Book()); Assert.Equal(4, errors.Count);
        var book = SampleBook(); book.AuthorEmail = "invalid@address"; Assert.Contains(nameof(Book.AuthorEmail), BookValidation.Validate(book).Keys);
        book.AuthorEmail = "Nome <autor@example.com>"; Assert.Contains(nameof(Book.AuthorEmail), BookValidation.Validate(book).Keys);
        book.AuthorEmail = "autor@example.com"; Assert.Empty(BookValidation.Validate(book));
    }

    [Fact] public async Task SqliteCrudPersistsAcrossConnections()
    {
        var book = SampleBook(); await repository.SaveAsync(book); Assert.True(book.Id > 0);
        Assert.Equal(book.Title, (await repository.FindAsync(book.Id))!.Title);
        book.Title = "Dom Casmurro — edição revisada"; await repository.SaveAsync(book);
        await repository.DisposeAsync(); repository = new BookRepository(path);
        var persisted = await repository.FindAsync(book.Id); Assert.Equal(book.Title, persisted!.Title);
        Assert.Equal(book.AuthorEmail, persisted.AuthorEmail); Assert.Equal(book.Isbn, persisted.Isbn);
        await repository.DeleteAsync(book.Id); Assert.Empty(await repository.ListAsync()); Assert.Null(await repository.FindAsync(book.Id));
    }

    [Fact] public async Task InvalidBookNeverReachesDatabaseAndIsbnIsNormalized()
    {
        await Assert.ThrowsAsync<ValidationException>(() => repository.SaveAsync(new Book()));
        Assert.Empty(await repository.ListAsync());
        var book = SampleBook(); book.Isbn = "978-85-359-1484-9"; book.Title = "  Dom Casmurro  ";
        await repository.SaveAsync(book); var result = await repository.FindAsync(book.Id);
        Assert.Equal("9788535914849", result!.Isbn); Assert.Equal("Dom Casmurro", result.Title);
    }

    [Fact] public async Task LibrarySearchSortAndDashboardAreDynamic()
    {
        await repository.SaveAsync(SampleBook("Zebra", "Autor A")); await repository.SaveAsync(SampleBook("Árvore", "Autor B", "9780132350884"));
        await repository.SaveAsync(SampleBook("Brasil", "Autor A"));
        var vm = new LibraryViewModel(repository, new Dialogs(), new Navigation()); await vm.LoadCommand.ExecuteAsync(null);
        Assert.Equal(3, vm.BookCount); Assert.Equal(2, vm.AuthorCount); Assert.Equal("Árvore", vm.Books[0].Title);
        vm.Search = "arvore"; Assert.Single(vm.Books);
        vm.Search = "Autor A"; Assert.Equal(2, vm.Books.Count);
        vm.Search = "978-0-13-235088-4"; Assert.Single(vm.Books);
        vm.Search = "---"; Assert.Empty(vm.Books);
        vm.Search = ""; vm.ToggleSortCommand.Execute(null); Assert.Equal("Zebra", vm.Books[0].Title);
    }

    [Fact] public async Task DeleteRequiresConfirmation()
    {
        var book = SampleBook(); await repository.SaveAsync(book); var dialogs = new Dialogs();
        var vm = new LibraryViewModel(repository, dialogs, new Navigation()); await vm.LoadCommand.ExecuteAsync(null);
        await vm.DeleteCommand.ExecuteAsync(book); Assert.Single(await repository.ListAsync());
        dialogs.Confirmed = true; await vm.DeleteCommand.ExecuteAsync(book); Assert.Empty(await repository.ListAsync());
        Assert.Equal("Livro excluído com sucesso.", vm.Message);
    }

    [Fact] public async Task FormShowsValidationThenSavesAndEdits()
    {
        var nav = new Navigation(); var vm = new BookFormViewModel(repository, new Dialogs(), nav);
        await vm.SaveCommand.ExecuteAsync(null); Assert.NotEmpty(vm.TitleError); Assert.NotEmpty(vm.EmailError); Assert.Empty(await repository.ListAsync());
        vm.Title = "Livro"; vm.Author = "Autor"; vm.AuthorEmail = "autor@example.com"; vm.Isbn = "9780132350884";
        await vm.SaveCommand.ExecuteAsync(null); Assert.True(nav.LibraryVisited);
        var book = Assert.Single(await repository.ListAsync()); await vm.LoadCommand.ExecuteAsync(book.Id); Assert.True(vm.IsEditing);
        vm.Title = "Livro editado"; await vm.SaveCommand.ExecuteAsync(null); Assert.Equal("Livro editado", (await repository.FindAsync(book.Id))!.Title);
    }

    [Theory] [InlineData(LocationState.PermissionDenied, "negado")] [InlineData(LocationState.Disabled, "desativada")]
    [InlineData(LocationState.Unavailable, "Não foi possível")] [InlineData(LocationState.Timeout, "demorou")]
    [InlineData(LocationState.Cancelled, "cancelada")]
    public async Task LocationFailureHasHonestFeedback(LocationState state, string expected)
    {
        var vm = new LocationViewModel(new LocationProvider(new DeviceLocation(state)));
        await vm.LocateCommand.ExecuteAsync(null); Assert.Contains(expected, vm.Message); Assert.Equal("—", vm.Latitude); Assert.False(vm.IsBusy);
    }

    [Fact] public async Task LocationSuccessDisplaysCoordinatesAndAccuracy()
    {
        var vm = new LocationViewModel(new LocationProvider(new DeviceLocation(LocationState.Success, -23.88, -46.42, 12)));
        await vm.LocateCommand.ExecuteAsync(null); Assert.Equal("-23.880000°", vm.Latitude); Assert.Equal("-46.420000°", vm.Longitude); Assert.Contains("12", vm.Accuracy);
    }
    // Test-only adapters isolate user interaction and the native GPS boundary. App DI uses native implementations.
    private class Dialogs : IUserDialogs
    {
        public bool Confirmed;
        public Task<bool> ConfirmDeleteAsync(string title) => Task.FromResult(Confirmed);
        public Task InformAsync(string title, string message) => Task.CompletedTask;
    }
    private class Navigation : IAppNavigation
    {
        public bool LibraryVisited;
        public Task EditBookAsync(int id) => Task.CompletedTask;
        public Task NewBookAsync() => Task.CompletedTask;
        public Task LibraryAsync() { LibraryVisited = true; return Task.CompletedTask; }
    }
    private class LocationProvider(DeviceLocation result) : IDeviceLocationService
    { public Task<DeviceLocation> GetCurrentAsync(CancellationToken cancellationToken) => Task.FromResult(result); }
}
