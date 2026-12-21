namespace CampusShare.Models;

/// <summary>Тип сделки по объявлению.</summary>
public enum DealType
{
    Rent,   // Отдам на время
    Sale,   // Продам
    Free    // Отдам бесплатно
}

public sealed record Category(string Id, string Name, string ColorHex)
{
    public string ImageFile => $"cat_{Id}.png";
}

public sealed class User
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Group { get; init; }
    public required string Location { get; init; }
    public required string ColorHex { get; init; }

    public string Initial => Name[..1];
    public Color AvatarColor => Color.FromArgb(ColorHex);
    public string Subtitle => $"{Group} · {Location}";
}

public sealed class Listing
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string CategoryId { get; set; }
    public DealType Deal { get; set; }
    /// <summary>Цена: за день для аренды, итоговая для продажи, 0 — бесплатно.</summary>
    public int Price { get; set; }
    public int MaxDays { get; set; } = 3;
    public required string Location { get; set; }
    public required string OwnerId { get; set; }
    public int Condition { get; set; } = 4;
    public bool NeedsDeposit { get; set; }
    public bool PickupToday { get; set; }
    public string? Phone { get; set; }
    public DateTime AvailableUntil { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public bool IsPublished { get; set; } = true;
    /// <summary>Путь к фото, выбранному пользователем. Если пусто — картинка категории.</summary>
    public string? PhotoPath { get; set; }

    // Свойства для отображения
    public Category Category => Catalog.CategoryById(CategoryId);
    public string CategoryName => Category.Name;
    public ImageSource Photo => string.IsNullOrEmpty(PhotoPath)
        ? ImageSource.FromFile(Category.ImageFile)
        : ImageSource.FromFile(PhotoPath);

    public string DealText => Catalog.DealName(Deal);

    public string PriceText => Deal switch
    {
        DealType.Free => "Бесплатно",
        DealType.Rent => $"{Price} ₽ / день",
        _ => $"{Price} ₽"
    };

    public Color DealBackground => Deal switch
    {
        DealType.Rent => Color.FromArgb("#FFE3D6"),
        DealType.Sale => Color.FromArgb("#DBE8FF"),
        _ => Color.FromArgb("#D8F3E4")
    };

    public Color DealForeground => Deal switch
    {
        DealType.Rent => Color.FromArgb("#A63A10"),
        DealType.Sale => Color.FromArgb("#1C4FA8"),
        _ => Color.FromArgb("#11693D")
    };

    public string ConditionText => $"{Condition} из 5";
    public string DepositText => NeedsDeposit ? "Нужен" : "Не нужен";
    public string AvailableUntilText => AvailableUntil.ToString("d MMMM", Catalog.Ru);
    public string StatusText => IsPublished ? string.Empty : "Черновик";
    public bool IsDraft => !IsPublished;

    /// <summary>Заполняется сервисом для карточек ленты.</summary>
    public string OwnerRatingText { get; set; } = string.Empty;
    public string MetaText => $"{Location} · ★ {OwnerRatingText}";
}

public sealed class ChatMessage
{
    public required string FromUserId { get; init; }
    public required string Text { get; init; }
    public DateTime SentAt { get; init; } = DateTime.Now;

    public bool IsMine => FromUserId == Catalog.MeId;
    public bool IsIncoming => !IsMine;
    public string TimeText => SentAt.ToString("HH:mm");
}

public sealed class ChatThread
{
    public int Id { get; init; }
    public int ListingId { get; init; }
    public required string OtherUserId { get; init; }
    public List<ChatMessage> Messages { get; } = new();
    public int Unread { get; set; }
    /// <summary>Диалог начат в текущем сеансе (виден и в режиме «новый аккаунт»).</summary>
    public bool StartedByMe { get; set; }

    // Заполняются сервисом для списка чатов
    public string OtherUserName { get; set; } = string.Empty;
    public string ListingTitle { get; set; } = string.Empty;
    public ImageSource? ListingPhoto { get; set; }
    public string LastMessageText
    {
        get
        {
            var last = Messages.LastOrDefault();
            if (last is null) return "Нет сообщений";
            return (last.IsMine ? "Вы: " : string.Empty) + last.Text;
        }
    }
    public bool HasUnread => Unread > 0;
}

public sealed class Review
{
    public required string AuthorId { get; init; }
    public required string TargetUserId { get; init; }
    public int ListingId { get; init; }
    // Оценку и текст можно поменять: повторный отзыв на ту же сделку редактирует старый
    public int Stars { get; set; }
    public required string Text { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Для отображения
    public string AuthorName { get; set; } = string.Empty;
    public Color AuthorColor { get; set; } = Colors.Gray;
    public string AuthorInitial => string.IsNullOrEmpty(AuthorName) ? "?" : AuthorName[..1];
    public string StarsText => Catalog.Stars(Stars);
    public string DateText => CreatedAt.ToString("d MMMM", Catalog.Ru);
}

public sealed record RatingSummary(double Average, int Count)
{
    public string AverageText => Count == 0 ? "—" : Average.ToString("0.0", Catalog.Ru);
    public string StarsText => Count == 0 ? string.Empty : Catalog.Stars((int)Math.Round(Average));
    public string Text => Count == 0 ? "Пока нет оценок" : $"{AverageText} · {Catalog.ReviewsWord(Count)}";
}

/// <summary>Параметры поиска в ленте.</summary>
public sealed record ListingFilter(string? Query, string? CategoryId, string? Location);

/// <summary>Чип категории в ленте.</summary>
public sealed record CategoryChip(string? Id, string Name);
