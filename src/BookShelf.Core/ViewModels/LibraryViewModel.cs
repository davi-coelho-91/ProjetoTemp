using System.Collections.ObjectModel;
using System.Globalization;
using BookShelf.Core.Models;
using BookShelf.Core.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BookShelf.Core.ViewModels;
public partial class LibraryViewModel(IBookRepository repository, IUserDialogs dialogs, IAppNavigation navigation) : ObservableObject
{
    private List<Book> allBooks = [];
    public ObservableCollection<Book> Books { get; } = [];
    [ObservableProperty] private string search = "";
    [ObservableProperty] private bool descending;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string message = "";
    [ObservableProperty] private int bookCount;
    [ObservableProperty] private int authorCount;
    public string ResultLabel => $"{Books.Count} {(Books.Count == 1 ? "livro na seleção" : "livros na seleção")}";
    public string SortLabel => Descending ? "Z–A" : "A–Z";
    partial void OnSearchChanged(string value) => Filter();
    partial void OnDescendingChanged(bool value) { Filter(); OnPropertyChanged(nameof(SortLabel)); }
    private void Filter()
    {
        var filtered = allBooks.Where(b => Contains(b.Title, Search.Trim()) || Contains(b.Author, Search.Trim()) || Contains(b.Isbn, BookValidation.NormalizeIsbn(Search.Trim())));
        filtered = Descending ? filtered.OrderByDescending(b => b.Title, StringComparer.CurrentCultureIgnoreCase) : filtered.OrderBy(b => b.Title, StringComparer.CurrentCultureIgnoreCase);
        Books.Clear(); foreach (var book in filtered) Books.Add(book);
        OnPropertyChanged(nameof(ResultLabel));
    }
    private static bool Contains(string text, string query) => CultureInfo.CurrentCulture.CompareInfo.IndexOf(text, query, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
    [RelayCommand] private void ToggleSort() => Descending = !Descending;
    [RelayCommand] private Task NewBook() => navigation.NewBookAsync();
    [RelayCommand] private Task Edit(Book book) => navigation.EditBookAsync(book.Id);
    [RelayCommand] private async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true; Message = "";
        try { await RefreshAsync(); }
        catch { Message = "Não foi possível abrir a biblioteca. Tente atualizar novamente."; }
        finally { IsBusy = false; }
    }
    private async Task RefreshAsync()
    {
        allBooks = await repository.ListAsync(); BookCount = allBooks.Count;
        AuthorCount = allBooks.Select(b => b.Author.Trim()).Distinct(StringComparer.CurrentCultureIgnoreCase).Count(); Filter();
    }
    [RelayCommand] private async Task DeleteAsync(Book book)
    {
        if (IsBusy || !await dialogs.ConfirmDeleteAsync(book.Title)) return;
        IsBusy = true;
        try { await repository.DeleteAsync(book.Id); await RefreshAsync(); Message = "Livro excluído com sucesso."; }
        catch { Message = "Não foi possível excluir o livro. Atualize a lista e tente novamente."; }
        finally { IsBusy = false; }
    }
}
