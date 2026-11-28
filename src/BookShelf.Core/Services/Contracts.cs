using BookShelf.Core.Models;
namespace BookShelf.Core.Services;
public interface IBookRepository
{
    Task<List<Book>> ListAsync();
    Task<Book?> FindAsync(int id);
    Task SaveAsync(Book book);
    Task DeleteAsync(int id);
}
public interface IUserDialogs
{
    Task<bool> ConfirmDeleteAsync(string title);
    Task InformAsync(string title, string message);
}
public interface IAppNavigation
{
    Task EditBookAsync(int id);
    Task NewBookAsync();
    Task LibraryAsync();
}
public enum LocationState { Success, PermissionDenied, Disabled, Unavailable, Timeout, Cancelled }
public record DeviceLocation(LocationState State, double? Latitude = null, double? Longitude = null, double? Accuracy = null);
public interface IDeviceLocationService { Task<DeviceLocation> GetCurrentAsync(CancellationToken cancellationToken); }
