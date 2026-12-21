using CampusShare.Models;
using CampusShare.Services;

namespace CampusShare.Pages;

public partial class FeedPage : ContentPage
{
    private readonly IListingService _listings;
    private readonly DemoSettings _demo;
    private readonly List<CategoryChip> _chips;
    private CancellationTokenSource? _cts;
    private bool _suppressReload;

    public FeedPage(IListingService listings, DemoSettings demo)
    {
        InitializeComponent();
        _listings = listings;
        _demo = demo;

        _chips = new List<CategoryChip> { new(null, "Все") };
        _chips.AddRange(Catalog.Categories.Select(c => new CategoryChip(c.Id, c.Name)));

        _suppressReload = true;
        Chips.ItemsSource = _chips;
        Chips.SelectedItem = _chips[0];
        LocationPicker.ItemsSource = new[] { Catalog.AllLocations }.Concat(Catalog.Locations).ToList();
        LocationPicker.SelectedIndex = 0;
        _suppressReload = false;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _ = LoadAsync(showSpinner: true);
    }

    private ListingFilter CurrentFilter() => new(
        Search.Text,
        (Chips.SelectedItem as CategoryChip)?.Id,
        LocationPicker.SelectedIndex > 0 ? (string)LocationPicker.SelectedItem : null);

    private async Task LoadAsync(bool showSpinner, int debounceMs = 0)
    {
        _cts?.Cancel();
        var cts = _cts = new CancellationTokenSource();
        try
        {
            if (debounceMs > 0) await Task.Delay(debounceMs, cts.Token);

            ErrorView.IsVisible = false;
            if (showSpinner && !Refresh.IsRefreshing)
            {
                ListingsView.IsVisible = false;
                Loading.IsVisible = Loading.IsRunning = true;
            }

            var items = await _listings.SearchAsync(CurrentFilter(), cts.Token);
            ListingsView.ItemsSource = items;
            ListingsView.IsVisible = true;
        }
        catch (OperationCanceledException)
        {
            return; // запрос устарел — пришёл более новый
        }
        catch (FakeNetworkException ex)
        {
            ErrorText.Text = ex.Message;
            ErrorView.IsVisible = true;
            ListingsView.ItemsSource = null;
        }
        finally
        {
            if (cts == _cts)
            {
                Loading.IsVisible = Loading.IsRunning = false;
                Refresh.IsRefreshing = false;
            }
        }
    }

    private void OnSearchChanged(object? sender, TextChangedEventArgs e) => _ = LoadAsync(showSpinner: false, debounceMs: 300);

    private void OnCategoryChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (!_suppressReload) _ = LoadAsync(showSpinner: true);
    }

    private void OnLocationChanged(object? sender, EventArgs e)
    {
        if (!_suppressReload) _ = LoadAsync(showSpinner: true);
    }

    private void OnRefreshing(object? sender, EventArgs e) => _ = LoadAsync(showSpinner: false);

    private void OnRetryClicked(object? sender, EventArgs e)
    {
        // В демо «Повторить» восстанавливает сеть, как в прототипе
        _demo.SimulateNetworkError = false;
        _ = LoadAsync(showSpinner: true);
    }

    private void OnResetFiltersClicked(object? sender, EventArgs e)
    {
        _suppressReload = true;
        Search.Text = string.Empty;
        Chips.SelectedItem = _chips[0];
        LocationPicker.SelectedIndex = 0;
        _suppressReload = false;
        _ = LoadAsync(showSpinner: true);
    }

    private async void OnListingTapped(object? sender, TappedEventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is Listing listing)
            await Shell.Current.GoToAsync($"{AppShell.ListingRoute}?id={listing.Id}");
    }
}
