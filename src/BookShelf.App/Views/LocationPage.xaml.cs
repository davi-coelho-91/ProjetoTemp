using BookShelf.Core.ViewModels;
namespace BookShelf.App.Views;
public partial class LocationPage : ContentPage
{
    private readonly LocationViewModel viewModel;
    public LocationPage(LocationViewModel viewModel)
    {
        InitializeComponent(); BindingContext = this.viewModel = viewModel;
        EnvironmentLabel.Text = DeviceInfo.DeviceType == DeviceType.Virtual ? "Emulador: coordenadas fornecidas pelo dispositivo virtual; não representam uma medição física de GPS." : "Localização fornecida pelo serviço nativo deste dispositivo.";
    }
    protected override void OnDisappearing() { viewModel.LocateCancelCommand.Execute(null); base.OnDisappearing(); }
}
