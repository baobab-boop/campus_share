using CampusShare.Pages;
using CampusShare.Services;
using Microsoft.Extensions.Logging;

namespace CampusShare;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        // Фейковые сервисы: данные и ответы «сервера» имитируются в памяти
        builder.Services.AddSingleton<FakeDatabase>();
        builder.Services.AddSingleton<DemoSettings>();
        builder.Services.AddSingleton<IAuthService, FakeAuthService>();
        builder.Services.AddSingleton<IUserService, FakeUserService>();
        builder.Services.AddSingleton<FakeReviewService>();
        builder.Services.AddSingleton<IReviewService>(sp => sp.GetRequiredService<FakeReviewService>());
        builder.Services.AddSingleton<IListingService, FakeListingService>();
        builder.Services.AddSingleton<IChatService, FakeChatService>();

        // Экраны (создаются Shell через DI)
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<FeedPage>();
        builder.Services.AddTransient<ListingDetailsPage>();
        builder.Services.AddTransient<NewListingPage>();
        builder.Services.AddTransient<PublishedPage>();
        builder.Services.AddTransient<ChatsPage>();
        builder.Services.AddTransient<ChatPage>();
        builder.Services.AddTransient<ProfilePage>();
        builder.Services.AddTransient<UserPage>();
        builder.Services.AddTransient<ReviewPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
