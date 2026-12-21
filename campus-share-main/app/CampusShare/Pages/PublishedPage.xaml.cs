using CampusShare.Services;

namespace CampusShare.Pages;

public partial class PublishedPage : ContentPage, IQueryAttributable
{
    private readonly IListingService _listings;
    private int _id;

    public PublishedPage(IListingService listings)
    {
        InitializeComponent();
        _listings = listings;
    }

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("id", out var raw) || !int.TryParse(raw?.ToString(), out _id)) return;
        var l = await _listings.GetAsync(_id);
        if (l is null) return;

        TitleLabel.Text = l.IsPublished ? "Объявление опубликовано" : "Черновик сохранён";
        TextLabel.Text = l.IsPublished
            ? "Соседи по кампусу уже видят его в ленте. Когда кто-то напишет, сообщение появится в «Чатах»."
            : "Черновик виден только вам — в разделе «Профиль».";
    }

    private async void OnOpenClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync($"../{AppShell.ListingRoute}?id={_id}");

    private async void OnFeedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.Navigation.PopToRootAsync(false);
        await Shell.Current.GoToAsync("//main/feed");
    }
}
