using CampusShare.Models;
using CampusShare.Services;

namespace CampusShare.Pages;

public partial class ProfilePage : ContentPage
{
    private readonly IAuthService _auth;
    private readonly IListingService _listings;
    private readonly IReviewService _reviews;
    private readonly DemoSettings _demo;
    private readonly FakeDatabase _db;
    private bool _loading;

    public ProfilePage(IAuthService auth, IListingService listings, IReviewService reviews, DemoSettings demo, FakeDatabase db)
    {
        InitializeComponent();
        _auth = auth;
        _listings = listings;
        _reviews = reviews;
        _demo = demo;
        _db = db;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        _loading = true;
        NetworkSwitch.IsToggled = _demo.SimulateNetworkError;
        NewAccountSwitch.IsToggled = _demo.NewAccount;
        _loading = false;

        var me = _auth.CurrentUser;
        Avatar.BackgroundColor = me.AvatarColor;
        Initial.Text = me.Initial;
        NameLabel.Text = me.Name;
        SubtitleLabel.Text = me.Subtitle;

        var rating = await _reviews.GetRatingAsync(me.Id);
        StarsLabel.Text = rating.StarsText;
        RatingLabel.Text = rating.Text;

        BindableLayout.SetItemsSource(MyListings, await _listings.GetByOwnerAsync(me.Id, includeDrafts: true));
        BindableLayout.SetItemsSource(MyReviews, await _reviews.GetForUserAsync(me.Id));
    }

    private void OnNetworkToggled(object? sender, ToggledEventArgs e)
    {
        if (_loading) return;
        _demo.SimulateNetworkError = e.Value;
    }

    private async void OnNewAccountToggled(object? sender, ToggledEventArgs e)
    {
        if (_loading) return;
        _demo.NewAccount = e.Value;
        await LoadAsync();
    }

    private async void OnListingTapped(object? sender, TappedEventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is Listing l)
            await Shell.Current.GoToAsync($"{AppShell.ListingRoute}?id={l.Id}");
    }

    private async void OnAddClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("//main/add");

    private async void OnLogoutClicked(object? sender, EventArgs e)
    {
        if (!await DisplayAlert("Выйти из аккаунта?", "Демо-данные вернутся к исходному состоянию.", "Выйти", "Отмена"))
            return;
        _auth.Logout();
        _demo.Reset();
        _db.Reset();
        await Shell.Current.GoToAsync("//login");
    }
}
