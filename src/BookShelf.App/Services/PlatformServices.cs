using BookShelf.Core.Services;
namespace BookShelf.App.Services;
public sealed class AppNavigation : IAppNavigation
{
    public Task EditBookAsync(int id) => Shell.Current.GoToAsync($"edit-book?id={id}");
    public Task NewBookAsync() => Shell.Current.GoToAsync("//cadastro");
    public async Task LibraryAsync()
    {
        if (Shell.Current.Navigation.NavigationStack.Count > 1) await Shell.Current.Navigation.PopToRootAsync(false);
        await Shell.Current.GoToAsync("//biblioteca");
    }
}
public sealed class UserDialogs : IUserDialogs
{
    public Task<bool> ConfirmDeleteAsync(string title) => Shell.Current.DisplayAlert("Excluir livro?", $"\"{title}\" será removido da sua biblioteca. Esta ação não pode ser desfeita.", "Excluir", "Cancelar");
    public Task InformAsync(string title, string message) => Shell.Current.DisplayAlert(title, message, "Entendi");
}
public sealed class DeviceLocationService : IDeviceLocationService
{
    public async Task<DeviceLocation> GetCurrentAsync(CancellationToken cancellationToken)
    {
        try
        {
            var permission = await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                var current = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
                return current == PermissionStatus.Granted ? current : await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            });
            if (permission != PermissionStatus.Granted) return new(LocationState.PermissionDenied);
            var request = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(20));
            var position = await Geolocation.Default.GetLocationAsync(request, cancellationToken);
            return position == null ? new(LocationState.Unavailable) : new(LocationState.Success, position.Latitude, position.Longitude, position.Accuracy);
        }
        catch (PermissionException) { return new(LocationState.PermissionDenied); }
        catch (FeatureNotEnabledException) { return new(LocationState.Disabled); }
        catch (FeatureNotSupportedException) { return new(LocationState.Unavailable); }
        catch (OperationCanceledException) { return new(cancellationToken.IsCancellationRequested ? LocationState.Cancelled : LocationState.Timeout); }
        catch { return new(LocationState.Unavailable); }
    }
}
