using CampusShare.Pages;

namespace CampusShare;

public partial class AppShell : Shell
{
    // Маршруты экранов, которые открываются поверх вкладок
    public const string ListingRoute = "listing";
    public const string UserRoute = "user";
    public const string ChatRoute = "chat";
    public const string ReviewRoute = "review";
    public const string PublishedRoute = "published";

    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(ListingRoute, typeof(ListingDetailsPage));
        Routing.RegisterRoute(UserRoute, typeof(UserPage));
        Routing.RegisterRoute(ChatRoute, typeof(ChatPage));
        Routing.RegisterRoute(ReviewRoute, typeof(ReviewPage));
        Routing.RegisterRoute(PublishedRoute, typeof(PublishedPage));
    }

    private ShellSection? _leftSection;

    protected override void OnNavigating(ShellNavigatingEventArgs args)
    {
        base.OnNavigating(args);
        // Запоминаем вкладку, с которой уходим
        _leftSection = args.Source == ShellNavigationSource.ShellSectionChanged ? CurrentItem?.CurrentItem : null;
    }

    protected override async void OnNavigated(ShellNavigatedEventArgs args)
    {
        base.OnNavigated(args);
        // Как в прототипе: вкладка, которую покинули, при возврате открывается с корня
        if (_leftSection is { } left && left != CurrentItem?.CurrentItem && left.Navigation.NavigationStack.Count > 1)
            await left.Navigation.PopToRootAsync(false);
        _leftSection = null;
    }
}
