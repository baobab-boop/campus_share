using CampusShare.Models;

namespace CampusShare.Services;

// ---------- Контракты сервисов (в реальной версии — HTTP-клиенты к серверу) ----------

public interface IAuthService
{
    bool IsLoggedIn { get; }
    User CurrentUser { get; }
    Task<AuthResult> LoginAsync(string email, string password);
    void Logout();
}

public interface IListingService
{
    Task<IReadOnlyList<Listing>> SearchAsync(ListingFilter filter, CancellationToken ct = default);
    Task<Listing?> GetAsync(int id);
    Task<IReadOnlyList<Listing>> GetByOwnerAsync(string userId, bool includeDrafts);
    Task<Listing> PublishAsync(Listing draft);
}

public interface IChatService
{
    Task<IReadOnlyList<ChatThread>> GetThreadsAsync();
    Task<ChatThread?> GetThreadAsync(int id);
    Task<ChatThread> GetOrCreateForListingAsync(int listingId);
    Task SendAsync(int threadId, string text);
    /// <summary>Пришло новое входящее сообщение (имитация ответа собеседника).</summary>
    event EventHandler<int>? MessageReceived;
}

public interface IReviewService
{
    Task<IReadOnlyList<Review>> GetForUserAsync(string userId);
    Task<RatingSummary> GetRatingAsync(string userId);
    /// <summary>Мой отзыв по этому объявлению, если уже оставлял.</summary>
    Task<Review?> GetMineAsync(int listingId);
    /// <summary>Один отзыв на объявление: первый раз создаёт, дальше редактирует. true — создан новый.</summary>
    Task<bool> SaveAsync(string targetUserId, int listingId, int stars, string text);
}

public interface IUserService
{
    Task<User> GetAsync(string id);
}

public sealed record AuthResult(bool Success, string? EmailError = null, string? PasswordError = null);

/// <summary>Ошибка «сети», которую выдают фейковые сервисы в режиме демонстрации.</summary>
public sealed class FakeNetworkException : Exception
{
    public FakeNetworkException() : base("Нет соединения с сервером. Проверьте интернет и попробуйте ещё раз.") { }
}

/// <summary>Переключатели режима демонстрации (экран «Профиль»).</summary>
public sealed class DemoSettings
{
    /// <summary>Сервис объявлений отвечает ошибкой сети.</summary>
    public bool SimulateNetworkError { get; set; }

    /// <summary>Аккаунт без истории: нет своих чатов, объявлений и отзывов.</summary>
    public bool NewAccount { get; set; }

    public void Reset()
    {
        SimulateNetworkError = false;
        NewAccount = false;
    }
}

/// <summary>Общая задержка «сети» для фейков.</summary>
internal static class FakeLatency
{
    public static Task Short(CancellationToken ct = default) => Task.Delay(Random.Shared.Next(200, 400), ct);
    public static Task Long(CancellationToken ct = default) => Task.Delay(Random.Shared.Next(500, 800), ct);
}

// ---------- Фейковые реализации ----------

public sealed class FakeAuthService(FakeDatabase db) : IAuthService
{
    public const string DemoEmail = "student" + Catalog.UniversityDomain;
    public const string DemoPassword = "123456";

    public bool IsLoggedIn { get; private set; }
    public User CurrentUser => db.UserById(Catalog.MeId);

    public async Task<AuthResult> LoginAsync(string email, string password)
    {
        email = email.Trim();
        string? emailError = null, passwordError = null;

        if (string.IsNullOrEmpty(email))
            emailError = "Введите почту";
        else if (!System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@campus\.edu$",
                     System.Text.RegularExpressions.RegexOptions.IgnoreCase))
            emailError = $"Нужна почта вуза: …{Catalog.UniversityDomain}";

        if (string.IsNullOrEmpty(password))
            passwordError = "Введите пароль";
        else if (password.Length < 6)
            passwordError = "Пароль не короче 6 символов";

        if (emailError is not null || passwordError is not null)
            return new AuthResult(false, emailError, passwordError);

        await FakeLatency.Long();

        if (password != DemoPassword)
            return new AuthResult(false, PasswordError: $"Неверный пароль. Для демо: {DemoPassword}");

        IsLoggedIn = true;
        return new AuthResult(true);
    }

    public void Logout() => IsLoggedIn = false;
}

public sealed class FakeUserService(FakeDatabase db) : IUserService
{
    public async Task<User> GetAsync(string id)
    {
        await FakeLatency.Short();
        return db.UserById(id);
    }
}

public sealed class FakeReviewService(FakeDatabase db, DemoSettings demo) : IReviewService
{
    private IEnumerable<Review> Visible(string userId) =>
        db.Reviews.Where(r => r.TargetUserId == userId)
                  // У «нового аккаунта» нет старых отзывов о нём
                  .Where(r => !(demo.NewAccount && userId == Catalog.MeId));

    public async Task<IReadOnlyList<Review>> GetForUserAsync(string userId)
    {
        await FakeLatency.Short();
        var list = Visible(userId).OrderByDescending(r => r.CreatedAt).ToList();
        foreach (var r in list)
        {
            var author = db.UserById(r.AuthorId);
            r.AuthorName = author.Name;
            r.AuthorColor = author.AvatarColor;
        }
        return list;
    }

    public Task<RatingSummary> GetRatingAsync(string userId) => Task.FromResult(Rating(userId));

    internal RatingSummary Rating(string userId)
    {
        var list = Visible(userId).ToList();
        return list.Count == 0 ? new RatingSummary(0, 0) : new RatingSummary(list.Average(r => r.Stars), list.Count);
    }

    public async Task<Review?> GetMineAsync(int listingId)
    {
        await FakeLatency.Short();
        return Mine(listingId);
    }

    private Review? Mine(int listingId) =>
        db.Reviews.FirstOrDefault(r => r.AuthorId == Catalog.MeId && r.ListingId == listingId);

    public async Task<bool> SaveAsync(string targetUserId, int listingId, int stars, string text)
    {
        if (stars is < 1 or > 5) throw new ArgumentOutOfRangeException(nameof(stars), "Оценка от 1 до 5");
        await FakeLatency.Long();
        var comment = string.IsNullOrWhiteSpace(text) ? "Без комментария" : text.Trim();

        var existing = Mine(listingId);
        if (existing is not null)
        {
            existing.Stars = stars;
            existing.Text = comment;
            existing.CreatedAt = DateTime.Now;
            return false;
        }

        db.Reviews.Add(new Review
        {
            AuthorId = Catalog.MeId,
            TargetUserId = targetUserId,
            ListingId = listingId,
            Stars = stars,
            Text = comment,
        });
        return true;
    }
}

public sealed class FakeListingService(FakeDatabase db, DemoSettings demo, FakeReviewService reviews) : IListingService
{
    public async Task<IReadOnlyList<Listing>> SearchAsync(ListingFilter filter, CancellationToken ct = default)
    {
        await FakeLatency.Long(ct);
        if (demo.SimulateNetworkError) throw new FakeNetworkException();

        var q = filter.Query?.Trim();
        var result = db.Listings
            .Where(l => l.IsPublished)
            .Where(l => filter.CategoryId is null || l.CategoryId == filter.CategoryId)
            .Where(l => filter.Location is null || l.Location == filter.Location)
            .Where(l => string.IsNullOrEmpty(q)
                        || l.Title.Contains(q, StringComparison.OrdinalIgnoreCase)
                        || l.Description.Contains(q, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(l => l.CreatedAt)
            .ToList();

        foreach (var l in result) l.OwnerRatingText = reviews.Rating(l.OwnerId).AverageText;
        return result;
    }

    public async Task<Listing?> GetAsync(int id)
    {
        await FakeLatency.Short();
        return db.Listings.FirstOrDefault(l => l.Id == id);
    }

    public async Task<IReadOnlyList<Listing>> GetByOwnerAsync(string userId, bool includeDrafts)
    {
        await FakeLatency.Short();
        return db.Listings
            .Where(l => l.OwnerId == userId && (includeDrafts || l.IsPublished))
            // У «нового аккаунта» видны только объявления, созданные в этом сеансе
            .Where(l => !(demo.NewAccount && userId == Catalog.MeId) || l.CreatedAt > SessionStart)
            .OrderByDescending(l => l.CreatedAt)
            .ToList();
    }

    public async Task<Listing> PublishAsync(Listing draft)
    {
        await FakeLatency.Long();
        draft.Id = db.Listings.Count == 0 ? 1 : db.Listings.Max(l => l.Id) + 1;
        draft.OwnerId = Catalog.MeId;
        draft.CreatedAt = DateTime.Now;
        db.Listings.Insert(0, draft);
        return draft;
    }

    private static readonly DateTime SessionStart = DateTime.Now;
}

public sealed class FakeChatService(FakeDatabase db, DemoSettings demo) : IChatService
{
    private static readonly string[] Replies =
    {
        "Да, вещь свободна. Когда удобно забрать?",
        "Отлично, договорились!",
        "Хорошо, напишу ближе к вечеру",
    };

    public event EventHandler<int>? MessageReceived;

    private void Fill(ChatThread t)
    {
        var listing = db.Listings.First(l => l.Id == t.ListingId);
        t.OtherUserName = db.UserById(t.OtherUserId).Name;
        t.ListingTitle = listing.Title;
        t.ListingPhoto = listing.Photo;
    }

    public async Task<IReadOnlyList<ChatThread>> GetThreadsAsync()
    {
        await FakeLatency.Short();
        var list = db.Chats
            .Where(c => !demo.NewAccount || c.StartedByMe)
            .OrderByDescending(c => c.Messages.LastOrDefault()?.SentAt ?? DateTime.MinValue)
            .ToList();
        list.ForEach(Fill);
        return list;
    }

    public async Task<ChatThread?> GetThreadAsync(int id)
    {
        await FakeLatency.Short();
        var t = db.Chats.FirstOrDefault(c => c.Id == id);
        if (t is not null)
        {
            Fill(t);
            t.Unread = 0;
        }
        return t;
    }

    public async Task<ChatThread> GetOrCreateForListingAsync(int listingId)
    {
        await FakeLatency.Short();
        var listing = db.Listings.First(l => l.Id == listingId);
        var t = db.Chats.FirstOrDefault(c => c.ListingId == listingId);
        if (t is null)
        {
            t = new ChatThread
            {
                Id = db.Chats.Count == 0 ? 1 : db.Chats.Max(c => c.Id) + 1,
                ListingId = listingId,
                OtherUserId = listing.OwnerId,
            };
            db.Chats.Insert(0, t);
        }
        t.StartedByMe = true;
        Fill(t);
        return t;
    }

    public async Task SendAsync(int threadId, string text)
    {
        var t = db.Chats.First(c => c.Id == threadId);
        t.Messages.Add(new ChatMessage { FromUserId = Catalog.MeId, Text = text.Trim() });
        await FakeLatency.Short();

        // Имитация ответа собеседника через пару секунд
        _ = Task.Run(async () =>
        {
            await Task.Delay(1500);
            var reply = Replies[t.Messages.Count % Replies.Length];
            MainThread.BeginInvokeOnMainThread(() =>
            {
                t.Messages.Add(new ChatMessage { FromUserId = t.OtherUserId, Text = reply });
                t.Unread++; // открытый экран чата сам сбросит счётчик в обработчике события
                MessageReceived?.Invoke(this, threadId);
            });
        });
    }
}
