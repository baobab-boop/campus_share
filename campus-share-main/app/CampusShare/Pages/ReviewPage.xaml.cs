using CampusShare.Models;
using CampusShare.Services;

namespace CampusShare.Pages;

/// <summary>Оценка собеседника после сделки (вернул ли вещь, совпало ли с описанием).</summary>
public partial class ReviewPage : ContentPage, IQueryAttributable
{
    private static readonly string[] StarHints =
        { "Нажмите на звезду", "Очень плохо", "Плохо", "Нормально", "Хорошо", "Отлично" };

    private readonly IChatService _chats;
    private readonly IReviewService _reviews;
    private readonly IUserService _users;
    private ChatThread? _thread;
    private int _stars;

    public ReviewPage(IChatService chats, IReviewService reviews, IUserService users)
    {
        InitializeComponent();
        _chats = chats;
        _reviews = reviews;
        _users = users;
        PaintStars();
    }

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("chat", out var raw) || !int.TryParse(raw?.ToString(), out var id)) return;
        _thread = await _chats.GetThreadAsync(id);
        if (_thread is null) return;

        var user = await _users.GetAsync(_thread.OtherUserId);
        Avatar.BackgroundColor = user.AvatarColor;
        Initial.Text = user.Initial;
        NameLabel.Text = user.Name;
        QuestionLabel.Text = $"Как прошла сделка «{_thread.ListingTitle}»? Вернули вовремя, всё как в описании?";

        // Без сообщений с обеих сторон сделки не было — оценивать нечего
        var talked = _thread.Messages.Any(m => m.IsMine) && _thread.Messages.Any(m => !m.IsMine);
        BlockedLabel.IsVisible = !talked;
        FormPanel.IsVisible = talked;
        if (!talked) return;

        // Повторный заход редактирует уже оставленный отзыв, а не добавляет новый
        var mine = await _reviews.GetMineAsync(_thread.ListingId);
        if (mine is not null)
        {
            Title = "Изменить отзыв";
            _stars = mine.Stars;
            CommentEditor.Text = mine.Text == "Без комментария" ? string.Empty : mine.Text;
            SendButton.Text = "Сохранить изменения";
            PaintStars();
        }
    }

    private void OnStarClicked(object? sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: string p } && int.TryParse(p, out var stars))
        {
            _stars = stars;
            StarsError.IsVisible = false;
            PaintStars();
        }
    }

    private void PaintStars()
    {
        var i = 0;
        foreach (var child in StarsRow.Children.OfType<Button>())
        {
            i++;
            child.BackgroundColor = Colors.Transparent;
            child.TextColor = i <= _stars ? Color.FromArgb("#F59F00") : Color.FromArgb("#D9D3CD");
            child.FontSize = 34;
            child.Padding = new Thickness(4, 0);
        }
        StarsHint.Text = StarHints[_stars];
    }

    private async void OnSendClicked(object? sender, EventArgs e)
    {
        if (_thread is null) return;
        if (_stars == 0)
        {
            StarsError.IsVisible = true;
            return;
        }

        SendButton.IsEnabled = false;
        var created = await _reviews.SaveAsync(_thread.OtherUserId, _thread.ListingId, _stars, CommentEditor.Text ?? string.Empty);
        // Заменяем экран отзыва профилем собеседника — там виден отзыв и рейтинг
        await Shell.Current.GoToAsync($"../{AppShell.UserRoute}?id={_thread.OtherUserId}");
        await Toast(created ? "Спасибо! Отзыв опубликован" : "Отзыв обновлён");
    }

    private static Task Toast(string text) =>
        Shell.Current.CurrentPage.DisplayAlert("Готово", text, "OK");
}
