using BookShelf.App.Views;
namespace BookShelf.App;
public partial class AppShell : Shell
{
    public AppShell(LibraryPage library, BookFormPage form, LocationPage location, CreditsPage credits)
    {
        InitializeComponent();
        LibraryContent.Content = library; FormContent.Content = form; LocationContent.Content = location; CreditsContent.Content = credits;
        Routing.RegisterRoute("edit-book", typeof(BookFormPage));
    }
}
