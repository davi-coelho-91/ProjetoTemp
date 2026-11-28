using BookShelf.Core.ViewModels;
namespace BookShelf.App.Views;
public partial class BookFormPage : ContentPage, IQueryAttributable
{
    private readonly BookFormViewModel viewModel;
    private bool editingRoute;
    public BookFormPage(BookFormViewModel viewModel) { InitializeComponent(); BindingContext = this.viewModel = viewModel; }
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out var value) && int.TryParse(value.ToString(), out var id) && id > 0)
        { editingRoute = true; viewModel.LoadCommand.Execute(id); }
    }
    protected override void OnAppearing() { base.OnAppearing(); if (!editingRoute) viewModel.ResetCommand.Execute(null); }
}
