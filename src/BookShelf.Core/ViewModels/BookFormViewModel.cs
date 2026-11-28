using BookShelf.Core.Models;
using BookShelf.Core.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BookShelf.Core.ViewModels;
public partial class BookFormViewModel(IBookRepository repository, IUserDialogs dialogs, IAppNavigation navigation) : ObservableObject
{
    private int id;
    [ObservableProperty] private string title = "";
    [ObservableProperty] private string author = "";
    [ObservableProperty] private string authorEmail = "";
    [ObservableProperty] private string isbn = "";
    [ObservableProperty] private string titleError = "";
    [ObservableProperty] private string authorError = "";
    [ObservableProperty] private string emailError = "";
    [ObservableProperty] private string isbnError = "";
    [ObservableProperty] private string error = "";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(PageTitle)), NotifyPropertyChangedFor(nameof(SubmitLabel))] private bool isEditing;
    [ObservableProperty] private bool isBusy;
    public string PageTitle => IsEditing ? "Uma história, atualizada." : "Espaço para uma nova história.";
    public string SubmitLabel => IsEditing ? "Salvar alterações" : "Adicionar à biblioteca";
    private void ClearErrors() => TitleError = AuthorError = EmailError = IsbnError = Error = "";
    [RelayCommand] public void Reset()
    {
        id = 0; Title = Author = AuthorEmail = Isbn = ""; IsEditing = false; ClearErrors();
    }
    [RelayCommand] private async Task LoadAsync(int bookId)
    {
        IsBusy = true; ClearErrors();
        try
        {
            var book = await repository.FindAsync(bookId);
            if (book == null) { Error = "O livro não foi encontrado. Volte à biblioteca."; return; }
            id = book.Id; Title = book.Title; Author = book.Author; AuthorEmail = book.AuthorEmail; Isbn = book.Isbn; IsEditing = true;
        }
        catch { Error = "Não foi possível carregar o livro. Tente novamente."; }
        finally { IsBusy = false; }
    }
    [RelayCommand] private async Task SaveAsync()
    {
        if (IsBusy) return;
        ClearErrors();
        var book = new Book { Id = id, Title = Title, Author = Author, AuthorEmail = AuthorEmail, Isbn = Isbn };
        var errors = BookValidation.Validate(book);
        TitleError = errors.GetValueOrDefault(nameof(Book.Title), ""); AuthorError = errors.GetValueOrDefault(nameof(Book.Author), "");
        EmailError = errors.GetValueOrDefault(nameof(Book.AuthorEmail), ""); IsbnError = errors.GetValueOrDefault(nameof(Book.Isbn), "");
        if (errors.Count > 0) { Error = "Revise os campos destacados para continuar."; return; }
        IsBusy = true;
        try
        {
            await repository.SaveAsync(book);
            await dialogs.InformAsync("Tudo certo!", IsEditing ? "Livro atualizado com sucesso." : "Livro adicionado à sua biblioteca.");
            Reset(); await navigation.LibraryAsync();
        }
        catch { Error = "Não foi possível salvar o livro. Seus dados continuam no formulário para tentar novamente."; }
        finally { IsBusy = false; }
    }
    [RelayCommand] private Task CancelAsync() => navigation.LibraryAsync();
}
