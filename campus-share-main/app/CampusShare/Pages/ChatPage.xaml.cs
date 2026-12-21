using System.Collections.ObjectModel;
using CampusShare.Models;
using CampusShare.Services;

namespace CampusShare.Pages;

public partial class ChatPage : ContentPage, IQueryAttributable
{
    private readonly IChatService _chats;
    private readonly IListingService _listings;
    private readonly ObservableCollection<ChatMessage> _messages = new();
    private ChatThread? _thread;

    public ChatPage(IChatService chats, IListingService listings)
    {
        InitializeComponent();
        _chats = chats;
        _listings = listings;
        MessagesView.ItemsSource = _messages;
    }

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("id", out var raw) || !int.TryParse(raw?.ToString(), out var id)) return;
        _thread = await _chats.GetThreadAsync(id);
        if (_thread is null) return;

        Title = _thread.OtherUserName;
        var listing = await _listings.GetAsync(_thread.ListingId);
        if (listing is not null)
        {
            ListingImage.Source = listing.Photo;
            ListingTitle.Text = listing.Title;
            ListingPrice.Text = listing.PriceText;
        }
        SyncMessages();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _chats.MessageReceived += OnMessageReceived;
        // Пока экран был скрыт (например, открыт отзыв), могли прийти ответы — догружаем их
        if (_thread is not null)
        {
            _thread.Unread = 0;
            SyncMessages();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _chats.MessageReceived -= OnMessageReceived;
    }

    private void OnMessageReceived(object? sender, int threadId)
    {
        if (_thread?.Id != threadId) return;
        _thread.Unread = 0;
        SyncMessages();
    }

    private void SyncMessages()
    {
        if (_thread is null) return;
        var added = false;
        for (var i = _messages.Count; i < _thread.Messages.Count; i++)
        {
            _messages.Add(_thread.Messages[i]);
            added = true;
        }
        if (added)
            MessagesView.ScrollTo(_messages.Count - 1, position: ScrollToPosition.End, animate: true);
    }

    private void OnMessageChanged(object? sender, TextChangedEventArgs e) =>
        SendButton.IsEnabled = !string.IsNullOrWhiteSpace(e.NewTextValue);

    private async void OnSendClicked(object? sender, EventArgs e)
    {
        var text = MessageEntry.Text?.Trim();
        if (_thread is null || string.IsNullOrEmpty(text)) return;
        MessageEntry.Text = string.Empty;
        var send = _chats.SendAsync(_thread.Id, text);
        SyncMessages(); // своё сообщение показываем сразу
        await send;
    }

    private async void OnReviewClicked(object? sender, EventArgs e)
    {
        if (_thread is not null)
            await Shell.Current.GoToAsync($"{AppShell.ReviewRoute}?chat={_thread.Id}");
    }

    private async void OnListingTapped(object? sender, TappedEventArgs e)
    {
        if (_thread is not null)
            await Shell.Current.GoToAsync($"{AppShell.ListingRoute}?id={_thread.ListingId}");
    }
}
