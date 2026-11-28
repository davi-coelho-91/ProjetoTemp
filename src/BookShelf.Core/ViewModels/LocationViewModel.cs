using System.Globalization;
using BookShelf.Core.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace BookShelf.Core.ViewModels;
public partial class LocationViewModel(IDeviceLocationService service) : ObservableObject
{
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string latitude = "—";
    [ObservableProperty] private string longitude = "—";
    [ObservableProperty] private string accuracy = "Aguardando localização";
    [ObservableProperty] private string message = "Toque no botão para consultar a localização atual do aparelho.";
    [ObservableProperty] private string updatedAt = "Ainda não consultado";
    [RelayCommand(IncludeCancelCommand = true)] private async Task LocateAsync(CancellationToken cancellationToken)
    {
        IsBusy = true; Message = "Consultando a localização do dispositivo…";
        Latitude = Longitude = "—"; Accuracy = "Aguardando localização"; UpdatedAt = "Ainda não consultado";
        try
        {
            var result = await service.GetCurrentAsync(cancellationToken);
            if (result.State == LocationState.Success && result.Latitude.HasValue && result.Longitude.HasValue)
            {
                Latitude = result.Latitude.Value.ToString("F6", CultureInfo.InvariantCulture) + "°";
                Longitude = result.Longitude.Value.ToString("F6", CultureInfo.InvariantCulture) + "°";
                Accuracy = result.Accuracy.HasValue ? $"Precisão estimada: ± {result.Accuracy.Value:F0} m" : "Precisão não informada pelo dispositivo";
                UpdatedAt = $"Atualizado às {DateTime.Now:HH:mm:ss}";
                Message = "Localização obtida pelo serviço nativo do aparelho.";
            }
            else Message = result.State switch
            {
                LocationState.PermissionDenied => "Acesso à localização negado. Autorize a permissão nas configurações do aplicativo e tente novamente.",
                LocationState.Disabled => "A localização está desativada. Ative o GPS/localização do aparelho e tente novamente.",
                LocationState.Timeout => "A localização demorou a responder. Vá para uma área aberta e tente novamente.",
                LocationState.Cancelled => "Consulta cancelada. Você pode tentar novamente quando quiser.",
                _ => "Não foi possível obter uma posição. O dispositivo pode estar sem sinal ou não oferecer localização."
            };
        }
        catch (OperationCanceledException) { Message = "Consulta cancelada."; }
        catch { Message = "Não foi possível consultar a localização. Verifique o GPS e tente novamente."; }
        finally { IsBusy = false; }
    }
}
