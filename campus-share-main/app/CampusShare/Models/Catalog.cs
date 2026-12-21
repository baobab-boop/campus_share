using System.Globalization;

namespace CampusShare.Models;

/// <summary>Справочники приложения: категории, корпуса и общежития, типы сделок.</summary>
public static class Catalog
{
    public const string MeId = "me";
    public const string UniversityDomain = "@campus.edu";

    public static readonly CultureInfo Ru = new("ru-RU");

    public static readonly IReadOnlyList<Category> Categories = new[]
    {
        new Category("tools", "Инструменты", "#F08C00"),
        new Category("clothes", "Одежда и костюмы", "#D6336C"),
        new Category("books", "Учебники", "#1C7ED6"),
        new Category("tech", "Техника", "#5F3DC4"),
        new Category("sport", "Спорт и отдых", "#2F9E44"),
        new Category("home", "Для дома", "#0C8599"),
        new Category("other", "Другое", "#868E96"),
    };

    public static readonly IReadOnlyList<string> Locations = new[]
    {
        "Корпус А (главный)",
        "Корпус Б",
        "Корпус В",
        "Общежитие №1",
        "Общежитие №2",
        "Общежитие №3",
    };

    public const string AllLocations = "Все корпуса и общежития";

    public static Category CategoryById(string id) =>
        Categories.FirstOrDefault(c => c.Id == id) ?? Categories[^1];

    public static Category? CategoryByName(string? name) =>
        Categories.FirstOrDefault(c => c.Name == name);

    public static string DealName(DealType deal) => deal switch
    {
        DealType.Rent => "На время",
        DealType.Sale => "Продам",
        _ => "Отдам бесплатно"
    };

    public static string Stars(int count)
    {
        count = Math.Clamp(count, 0, 5);
        return new string('★', count) + new string('☆', 5 - count);
    }

    /// <summary>«1 отзыв», «3 отзыва», «7 отзывов».</summary>
    public static string ReviewsWord(int n)
    {
        var mod10 = n % 10;
        var mod100 = n % 100;
        var word = mod10 == 1 && mod100 != 11 ? "отзыв"
            : mod10 is >= 2 and <= 4 && mod100 is < 12 or > 14 ? "отзыва"
            : "отзывов";
        return $"{n} {word}";
    }
}
