using CampusShare.Models;

namespace CampusShare.Services;

/// <summary>
/// Фейковая «база данных» в памяти. Заменяет сервер и БД: объявления, пользователи,
/// чаты и отзывы. Данные пересоздаются при выходе из аккаунта.
/// </summary>
public sealed class FakeDatabase
{
    public List<User> Users { get; } = new();
    public List<Listing> Listings { get; } = new();
    public List<ChatThread> Chats { get; } = new();
    public List<Review> Reviews { get; } = new();

    public FakeDatabase() => Seed();

    public User UserById(string id) => Users.First(u => u.Id == id);

    public void Reset()
    {
        Users.Clear();
        Listings.Clear();
        Chats.Clear();
        Reviews.Clear();
        Seed();
    }

    private void Seed()
    {
        var today = DateTime.Today;
        DateTime In(int days) => today.AddDays(days);

        Users.AddRange(new[]
        {
            new User { Id = Catalog.MeId, Name = "Алексей Смирнов", Group = "ИВТ-41", Location = "Общежитие №2", ColorHex = "#EE5A24" },
            new User { Id = "u2", Name = "Мария Ковалёва", Group = "ЭК-32", Location = "Общежитие №1", ColorHex = "#D6336C" },
            new User { Id = "u3", Name = "Никита Орлов", Group = "ЮР-21", Location = "Корпус Б", ColorHex = "#1C7ED6" },
            new User { Id = "u4", Name = "Анна Белова", Group = "МТ-41", Location = "Общежитие №2", ColorHex = "#2F9E44" },
            new User { Id = "u5", Name = "Игорь Петров", Group = "ФИЗ-31", Location = "Корпус А (главный)", ColorHex = "#5F3DC4" },
        });

        Listings.AddRange(new[]
        {
            new Listing { Id = 1, Title = "Дрель-шуруповёрт Bosch", CategoryId = "tools", Deal = DealType.Rent, Price = 150, MaxDays = 3,
                Location = "Общежитие №1", OwnerId = "u2", Condition = 4, NeedsDeposit = true, AvailableUntil = In(30), CreatedAt = In(-2),
                Description = "Аккумуляторная, два аккумулятора и набор бит. Отдам на выходные или на пару дней." },
            new Listing { Id = 2, Title = "Деловой костюм, размер 48", CategoryId = "clothes", Deal = DealType.Rent, Price = 300, MaxDays = 2,
                Location = "Корпус Б", OwnerId = "u3", Condition = 5, NeedsDeposit = true, AvailableUntil = In(60), CreatedAt = In(-3),
                Description = "Тёмно-синий, надевал один раз на защиту. Подойдёт для собеседования или конференции." },
            new Listing { Id = 3, Title = "Фихтенгольц, мат. анализ, том 1", CategoryId = "books", Deal = DealType.Sale, Price = 400,
                Location = "Общежитие №2", OwnerId = "u4", Condition = 4, AvailableUntil = In(90), CreatedAt = In(-4),
                Description = "Без пометок, обложка немного потёрта." },
            new Listing { Id = 4, Title = "Проектор Epson EB-X06", CategoryId = "tech", Deal = DealType.Rent, Price = 500, MaxDays = 2,
                Location = "Корпус А (главный)", OwnerId = "u5", Condition = 4, NeedsDeposit = true, AvailableUntil = In(45), CreatedAt = In(-5),
                Description = "Для презентаций и кино в общаге. В комплекте HDMI-кабель и пульт." },
            new Listing { Id = 5, Title = "Палатка трёхместная", CategoryId = "sport", Deal = DealType.Rent, Price = 200, MaxDays = 7,
                Location = "Общежитие №3", OwnerId = "u2", Condition = 3, NeedsDeposit = true, AvailableUntil = In(120), CreatedAt = In(-6),
                Description = "Лёгкая, ставится за 10 минут. Отдаю чистой, жду такой же." },
            new Listing { Id = 6, Title = "Утюг Philips", CategoryId = "home", Deal = DealType.Free, Price = 0,
                Location = "Общежитие №2", OwnerId = "u4", Condition = 3, PickupToday = true, AvailableUntil = In(7), CreatedAt = In(-1),
                Description = "Работает, купила новый. Заберите сегодня-завтра." },
            new Listing { Id = 7, Title = "Графический калькулятор Casio", CategoryId = "tech", Deal = DealType.Sale, Price = 1500,
                Location = "Корпус В", OwnerId = "u3", Condition = 5, AvailableUntil = In(60), CreatedAt = In(-7),
                Description = "fx-9860GII, нужен был для одного курса." },
            new Listing { Id = 8, Title = "Набор отвёрток, 24 предмета", CategoryId = "tools", Deal = DealType.Rent, Price = 50, MaxDays = 5,
                Location = "Общежитие №2", OwnerId = "u5", Condition = 4, AvailableUntil = In(90), CreatedAt = In(-8),
                Description = "Есть шестигранники и торкс." },
            new Listing { Id = 9, Title = "Демидович, сборник задач", CategoryId = "books", Deal = DealType.Free, Price = 0,
                Location = "Корпус А (главный)", OwnerId = "u3", Condition = 3, AvailableUntil = In(30), CreatedAt = In(-9),
                Description = "Отдам бесплатно, решения не вписаны." },
        });

        var now = DateTime.Now;
        var chat1 = new ChatThread { Id = 1, ListingId = 1, OtherUserId = "u2", Unread = 1 };
        chat1.Messages.AddRange(new[]
        {
            new ChatMessage { FromUserId = "u2", Text = "Привет! Дрель свободна на эти выходные", SentAt = now.AddMinutes(-50) },
            new ChatMessage { FromUserId = Catalog.MeId, Text = "Супер, могу забрать в пятницу вечером?", SentAt = now.AddMinutes(-48) },
            new ChatMessage { FromUserId = "u2", Text = "Да, после 18:00 в 214 комнате", SentAt = now.AddMinutes(-47) },
        });
        var chat2 = new ChatThread { Id = 2, ListingId = 3, OtherUserId = "u4" };
        chat2.Messages.AddRange(new[]
        {
            new ChatMessage { FromUserId = Catalog.MeId, Text = "Учебник ещё актуален?", SentAt = now.AddMinutes(-30) },
            new ChatMessage { FromUserId = "u4", Text = "Да, можно забрать завтра", SentAt = now.AddMinutes(-20) },
        });
        Chats.AddRange(new[] { chat1, chat2 });

        Reviews.AddRange(new[]
        {
            new Review { AuthorId = "u3", TargetUserId = "u2", ListingId = 5, Stars = 5, Text = "Палатка в отличном состоянии, всё объяснила.", CreatedAt = In(-12) },
            new Review { AuthorId = "u5", TargetUserId = "u2", ListingId = 1, Stars = 5, Text = "Быстро договорились, спасибо!", CreatedAt = In(-30) },
            new Review { AuthorId = "u2", TargetUserId = Catalog.MeId, ListingId = 1, Stars = 5, Text = "Вернул дрель вовремя и с заряженными аккумуляторами.", CreatedAt = In(-20) },
            new Review { AuthorId = "u4", TargetUserId = Catalog.MeId, ListingId = 3, Stars = 4, Text = "Всё хорошо, немного опоздал к встрече.", CreatedAt = In(-40) },
            new Review { AuthorId = "u2", TargetUserId = "u3", ListingId = 2, Stars = 4, Text = "Костюм отличный.", CreatedAt = In(-15) },
            new Review { AuthorId = Catalog.MeId, TargetUserId = "u5", ListingId = 4, Stars = 5, Text = "Проектор работал без проблем.", CreatedAt = In(-22) },
        });
    }
}
