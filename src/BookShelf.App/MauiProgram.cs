using BookShelf.App.Services;
using BookShelf.App.Views;
using BookShelf.Core.Services;
using BookShelf.Core.ViewModels;
using Microsoft.Extensions.Logging;
namespace BookShelf.App;
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder().UseMauiApp<App>();
        builder.Services.AddSingleton<IBookRepository>(_ => new BookRepository(Path.Combine(FileSystem.AppDataDirectory, "bookshelf.db3")));
        builder.Services.AddSingleton<IUserDialogs, UserDialogs>();
        builder.Services.AddSingleton<IAppNavigation, AppNavigation>();
        builder.Services.AddSingleton<IDeviceLocationService, DeviceLocationService>();
        builder.Services.AddSingleton<LibraryViewModel>(); builder.Services.AddSingleton<LibraryPage>();
        builder.Services.AddTransient<BookFormViewModel>(); builder.Services.AddTransient<BookFormPage>();
        builder.Services.AddSingleton<LocationViewModel>(); builder.Services.AddSingleton<LocationPage>();
        builder.Services.AddSingleton<CreditsPage>(); builder.Services.AddSingleton<AppShell>();
#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
