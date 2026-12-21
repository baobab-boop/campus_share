using System.Text;
using CampusShare.Models;
using CampusShare.Services;

namespace CampusShare.Pages;

/// <summary>
/// Форма размещения объявления (анкета из ДЗ №1). Вся логика — в обработчиках code-behind.
/// </summary>
public partial class NewListingPage : ContentPage
{
    private readonly IListingService _listings;
    private string? _photoPath;
    private bool _resetting;

    public NewListingPage(IListingService listings)
    {
        InitializeComponent();
        _listings = listings;
        ApplyDateRange();
        UpdateDealDependentFields();
    }

    /// <summary>Диапазон дат «от сегодня до года вперёд», дата по умолчанию — через две недели.</summary>
    private void ApplyDateRange()
    {
        var today = DateTime.Today;
        UntilPicker.MaximumDate = today.AddYears(1);
        UntilPicker.MinimumDate = today;
        UntilPicker.Date = today.AddDays(14);
    }

    private DealType SelectedDeal =>
        FreeRadio.IsChecked ? DealType.Free : SaleRadio.IsChecked ? DealType.Sale : DealType.Rent;

    // ---------- Реакция на заполнение ----------

    private void OnFormChanged(object? sender, EventArgs e)
    {
        if (sender == TitleEntry) TitleError.IsVisible = false;
        if (sender == PriceEntry) PriceError.IsVisible = false;
        if (sender == LocationPicker) LocationError.IsVisible = false;
        InvalidateResult();
    }

    private void OnCategoryChanged(object? sender, EventArgs e)
    {
        CategoryError.IsVisible = false;
        // Пока фото не выбрано, показываем картинку категории
        if (_photoPath is null && Catalog.CategoryByName(CategoryPicker.SelectedItem as string) is { } cat)
            PhotoImage.Source = cat.ImageFile;
        InvalidateResult();
    }

    private void OnDealChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (!e.Value) return; // событие приходит и для снятой кнопки
        UpdateDealDependentFields();
        InvalidateResult();
    }

    /// <summary>Для «Отдам бесплатно» цена не нужна — поле выключается (IsEnabled).</summary>
    private void UpdateDealDependentFields()
    {
        var deal = SelectedDeal;
        PriceEntry.IsEnabled = deal != DealType.Free;
        PriceCaption.Text = deal switch
        {
            DealType.Rent => "Цена за день, ₽ *",
            DealType.Sale => "Цена, ₽ *",
            _ => "Цена: бесплатно"
        };
        if (deal == DealType.Free)
        {
            PriceEntry.Text = string.Empty;
            PriceError.IsVisible = false;
        }
    }

    private void OnNumberChanged(object? sender, ValueChangedEventArgs e) => InvalidateResult();

    private void OnConditionChanged(object? sender, ValueChangedEventArgs e)
    {
        // Слайдер «щёлкает» по целым значениям 1…5
        var rounded = Math.Round(e.NewValue);
        if (Math.Abs(ConditionSlider.Value - rounded) > double.Epsilon) ConditionSlider.Value = rounded;
        InvalidateResult();
    }

    private void OnDateSelected(object? sender, DateChangedEventArgs e) => InvalidateResult();
    private void OnCheckChanged(object? sender, CheckedChangedEventArgs e) => InvalidateResult();

    private void OnPublishToggled(object? sender, ToggledEventArgs e)
    {
        PublishButton.Text = e.Value ? "Опубликовать" : "Сохранить черновик";
        InvalidateResult();
    }

    /// <summary>Любое изменение после проверки снова требует «Показать результат».</summary>
    private void InvalidateResult()
    {
        if (_resetting) return;
        SummaryFrame.IsVisible = false;
        PublishButton.IsEnabled = false;
    }

    // ---------- Фото ----------

    private async void OnPickPhotoClicked(object? sender, EventArgs e)
    {
        try
        {
            var file = await MediaPicker.Default.PickPhotoAsync(new MediaPickerOptions { Title = "Фото вещи" });
            if (file is null) return; // пользователь передумал

            var target = Path.Combine(FileSystem.AppDataDirectory, $"photo_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(file.FileName)}");
            await using (var src = await file.OpenReadAsync())
            await using (var dst = File.Create(target))
                await src.CopyToAsync(dst);

            _photoPath = target;
            PhotoImage.Source = ImageSource.FromFile(target);
            PickPhotoButton.Text = "Заменить фото";
            InvalidateResult();
        }
        catch (PermissionException)
        {
            await DisplayAlert("Нет доступа к фото", "Разрешите доступ к галерее в настройках телефона.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Не удалось выбрать фото", ex.Message, "OK");
        }
    }

    // ---------- «Показать результат» ----------

    private void OnShowResultClicked(object? sender, EventArgs e)
    {
        var deal = SelectedDeal;
        var title = TitleEntry.Text?.Trim() ?? string.Empty;
        var priceOk = int.TryParse(PriceEntry.Text, out var price) && price > 0;

        // Проверяем обязательные поля
        TitleError.IsVisible = title.Length == 0;
        CategoryError.IsVisible = CategoryPicker.SelectedIndex < 0;
        LocationError.IsVisible = LocationPicker.SelectedIndex < 0;
        PriceError.IsVisible = deal != DealType.Free && !priceOk;

        var valid = !TitleError.IsVisible && !CategoryError.IsVisible && !LocationError.IsVisible && !PriceError.IsVisible;
        if (!valid)
        {
            SummaryFrame.IsVisible = false;
            PublishButton.IsEnabled = false;
            _ = DisplayAlert("Заполните обязательные поля", "Поля с ошибками отмечены красным.", "OK");
            return;
        }

        // Сводка всех ответов
        var sb = new StringBuilder();
        sb.AppendLine($"Фото: {(_photoPath is null ? "картинка категории" : "выбрано")}");
        sb.AppendLine($"Название: {title}");
        sb.AppendLine($"Категория: {CategoryPicker.SelectedItem}");
        sb.AppendLine($"Тип сделки: {Catalog.DealName(deal)}");
        sb.AppendLine(deal switch
        {
            DealType.Rent => $"Цена: {price} ₽ в день, срок до {DaysStepper.Value:0} дн.",
            DealType.Sale => $"Цена: {price} ₽",
            _ => "Цена: бесплатно"
        });
        sb.AppendLine($"Состояние: {ConditionSlider.Value:0} из 5");
        sb.AppendLine($"Где забрать: {LocationPicker.SelectedItem}");
        sb.AppendLine($"Доступно до: {UntilPicker.Date:dd.MM.yyyy}");
        sb.AppendLine($"Описание: {(string.IsNullOrWhiteSpace(DescriptionEditor.Text) ? "—" : DescriptionEditor.Text.Trim())}");
        sb.AppendLine($"Телефон: {(string.IsNullOrWhiteSpace(PhoneEntry.Text) ? "не указан" : PhoneEntry.Text.Trim())}");
        sb.AppendLine($"Залог: {(DepositCheckBox.IsChecked ? "нужен" : "не нужен")}");
        sb.AppendLine($"Забрать сегодня: {(TodayCheckBox.IsChecked ? "можно" : "нет")}");
        sb.Append($"Публикация: {(PublishSwitch.IsToggled ? "сразу в ленту" : "черновик")}");

        SummaryLabel.Text = sb.ToString();
        SummaryFrame.IsVisible = true;
        PublishButton.IsEnabled = true;
        _ = FormScroll.ScrollToAsync(SummaryFrame, ScrollToPosition.Center, true);
    }

    // ---------- «Опубликовать» ----------

    private async void OnPublishClicked(object? sender, EventArgs e)
    {
        var category = Catalog.CategoryByName(CategoryPicker.SelectedItem as string);
        if (category is null || LocationPicker.SelectedItem is not string location) return;

        var deal = SelectedDeal;
        int.TryParse(PriceEntry.Text, out var price);
        var draft = new Listing
        {
            Title = TitleEntry.Text!.Trim(),
            Description = string.IsNullOrWhiteSpace(DescriptionEditor.Text) ? "Без описания" : DescriptionEditor.Text.Trim(),
            CategoryId = category.Id,
            Deal = deal,
            Price = deal == DealType.Free ? 0 : price,
            MaxDays = (int)DaysStepper.Value,
            Location = location,
            OwnerId = Catalog.MeId,
            Condition = (int)ConditionSlider.Value,
            NeedsDeposit = DepositCheckBox.IsChecked,
            PickupToday = TodayCheckBox.IsChecked,
            Phone = string.IsNullOrWhiteSpace(PhoneEntry.Text) ? null : PhoneEntry.Text.Trim(),
            AvailableUntil = UntilPicker.Date,
            IsPublished = PublishSwitch.IsToggled,
            PhotoPath = _photoPath,
        };

        PublishButton.IsEnabled = false;
        Busy.IsVisible = Busy.IsRunning = true;
        var saved = await _listings.PublishAsync(draft);
        Busy.IsVisible = Busy.IsRunning = false;

        ResetForm();
        await Shell.Current.GoToAsync($"{AppShell.PublishedRoute}?id={saved.Id}");
    }

    // ---------- «Очистить» ----------

    private void OnClearClicked(object? sender, EventArgs e) => ResetForm();

    /// <summary>Возвращает все поля и результат в исходное состояние.</summary>
    private void ResetForm()
    {
        _resetting = true;

        _photoPath = null;
        PhotoImage.Source = "photo_placeholder.png";
        PickPhotoButton.Text = "Выбрать фото";
        TitleEntry.Text = string.Empty;
        CategoryPicker.SelectedIndex = -1;
        RentRadio.IsChecked = true;
        PriceEntry.Text = string.Empty;
        DaysStepper.Value = 3;
        ConditionSlider.Value = 4;
        LocationPicker.SelectedIndex = -1;
        ApplyDateRange();
        DescriptionEditor.Text = string.Empty;
        PhoneEntry.Text = string.Empty;
        DepositCheckBox.IsChecked = false;
        TodayCheckBox.IsChecked = false;
        PublishSwitch.IsToggled = true;

        foreach (var error in new[] { TitleError, CategoryError, PriceError, LocationError })
            error.IsVisible = false;

        SummaryLabel.Text = string.Empty;
        _resetting = false;

        UpdateDealDependentFields();
        InvalidateResult();
        _ = FormScroll.ScrollToAsync(0, 0, true);
    }
}
