using CampusShare.Models;
using CampusShare.Services;

namespace CampusShare.Pages;

public partial class ListingDetailsPage : ContentPage, IQueryAttributable
{
    private readonly IListingService _listings;
    private readonly IUserService _users;
    private readonly IReviewService _reviews;
    private readonly IChatService _chats;
    private Listing? _listing;

    public ListingDetailsPage(IListingService listings, IUserService users, IReviewService reviews, IChatService chats)
    {
        InitializeComponent();
        _listings = listings;
        _users = users;
        _reviews = reviews;
        _chats = chats;
    }

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("id", out var raw) || !int.TryParse(raw?.ToString(), out var id)) return;

        _listing = await _listings.GetAsync(id);
        if (_listing is null)
        {
            await DisplayAlert("Объявление не найдено", "Возможно, его уже сняли с публикации.", "OK");
            await Shell.Current.GoToAsync("..");
            return;
        }

        var l = _listing;
        Title = l.Title;
        PhotoImage.Source = l.Photo;
        if (string.IsNullOrEmpty(l.PhotoPath))
        {
            // Иллюстрация категории — целиком на фоне цвета категории
            PhotoFrame.BackgroundColor = Color.FromArgb(l.Category.ColorHex);
            PhotoImage.Aspect = Aspect.AspectFit;
        }
        DealTag.BackgroundColor = l.DealBackground;
        DealLabel.Text = l.DealText;
        DealLabel.TextColor = l.DealForeground;
        TitleLabel.Text = l.Title;
        PriceLabel.Text = l.Deal == DealType.Rent ? $"{l.PriceText}, до {l.MaxDays} дн." : l.PriceText;
        DescriptionLabel.Text = l.Description;
        CategoryLabel.Text = l.CategoryName;
        LocationLabel.Text = l.Location;
        ConditionLabel.Text = l.ConditionText;
        UntilLabel.Text = l.AvailableUntilText;
        DepositLabel.Text = l.NeedsDeposit ? "Нужен" : "Не нужен";
        TodayLabel.Text = l.PickupToday ? "Можно" : "По договорённости";
        PhoneCaption.IsVisible = PhoneLabel.IsVisible = !string.IsNullOrEmpty(l.Phone);
        PhoneLabel.Text = l.Phone;

        var owner = await _users.GetAsync(l.OwnerId);
        var rating = await _reviews.GetRatingAsync(owner.Id);
        var mine = owner.Id == Catalog.MeId;
        OwnerAvatar.BackgroundColor = owner.AvatarColor;
        OwnerInitial.Text = owner.Initial;
        OwnerName.Text = mine ? $"{owner.Name} (вы)" : owner.Name;
        OwnerStars.Text = rating.StarsText;
        OwnerRating.Text = rating.Text;
        WriteButton.IsVisible = !mine;
        MineLabel.IsVisible = mine;

        Loading.IsVisible = Loading.IsRunning = false;
        ContentScroll.IsVisible = true;
    }

    private async void OnOwnerTapped(object? sender, TappedEventArgs e)
    {
        if (_listing is null) return;
        if (_listing.OwnerId == Catalog.MeId)
            await Shell.Current.GoToAsync("//main/profile");
        else
            await Shell.Current.GoToAsync($"{AppShell.UserRoute}?id={_listing.OwnerId}");
    }

    private void OnPhoneTapped(object? sender, TappedEventArgs e)
    {
        if (string.IsNullOrEmpty(_listing?.Phone) || !PhoneDialer.Default.IsSupported) return;
        try { PhoneDialer.Default.Open(_listing.Phone); }
        catch (Exception) { /* нет приложения-звонилки — номер и так виден на экране */ }
    }

    private async void OnWriteClicked(object? sender, EventArgs e)
    {
        if (_listing is null) return;
        WriteButton.IsEnabled = false;
        var thread = await _chats.GetOrCreateForListingAsync(_listing.Id);
        WriteButton.IsEnabled = true;
        await Shell.Current.GoToAsync($"{AppShell.ChatRoute}?id={thread.Id}");
    }
}
