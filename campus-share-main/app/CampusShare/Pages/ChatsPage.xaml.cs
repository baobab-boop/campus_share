using CampusShare.Models;
using CampusShare.Services;

namespace CampusShare.Pages;

public partial class ChatsPage : ContentPage
{
    private readonly IChatService _chats;

    public ChatsPage(IChatService chats)
    {
        InitializeComponent();
        _chats = chats;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _chats.MessageReceived += OnMessageReceived;
        await Reload();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _chats.MessageReceived -= OnMessageReceived;
    }

    // Ответ пришёл, пока открыт список, — обновляем последнее сообщение и счётчик непрочитанных
    private async void OnMessageReceived(object? sender, int threadId) => await Reload();

    private async Task Reload()
    {
        ThreadsView.ItemsSource = await _chats.GetThreadsAsync();
        Loading.IsVisible = Loading.IsRunning = false;
        ThreadsView.IsVisible = true;
    }

    private async void OnThreadTapped(object? sender, TappedEventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is ChatThread t)
            await Shell.Current.GoToAsync($"{AppShell.ChatRoute}?id={t.Id}");
    }

    private async void OnGoToFeedClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("//main/feed");
}
