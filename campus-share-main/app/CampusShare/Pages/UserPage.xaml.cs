using CampusShare.Models;
using CampusShare.Services;

namespace CampusShare.Pages;

/// <summary>Профиль другого студента: рейтинг, отзывы и его вещи.</summary>
public partial class UserPage : ContentPage, IQueryAttributable
{
    private readonly IUserService _users;
    private readonly IReviewService _reviews;
    private readonly IListingService _listings;

    public UserPage(IUserService users, IReviewService reviews, IListingService listings)
    {
        InitializeComponent();
        _users = users;
        _reviews = reviews;
        _listings = listings;
    }

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("id", out var raw) || raw?.ToString() is not { } id) return;

        var user = await _users.GetAsync(id);
        var rating = await _reviews.GetRatingAsync(id);
        Title = user.Name;
        Avatar.BackgroundColor = user.AvatarColor;
        Initial.Text = user.Initial;
        NameLabel.Text = user.Name;
        SubtitleLabel.Text = user.Subtitle;
        StarsLabel.Text = rating.StarsText;
        RatingLabel.Text = rating.Text;

        BindableLayout.SetItemsSource(ReviewsList, await _reviews.GetForUserAsync(id));
        BindableLayout.SetItemsSource(ListingsList, await _listings.GetByOwnerAsync(id, includeDrafts: false));
    }

    private async void OnListingTapped(object? sender, TappedEventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is Listing l)
            await Shell.Current.GoToAsync($"{AppShell.ListingRoute}?id={l.Id}");
    }
}
