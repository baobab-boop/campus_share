# Кампус-Шеринг (Campus Share)

Android-приложение для обмена вещами между студентами одного вуза и общежития: дрель, костюм,
учебник, проектор — взять на время у соседа, а не покупать на один раз.

## Структура репозитория

| Папка | Что внутри |
|---|---|
| [app/CampusShare](app/CampusShare) | Приложение на .NET MAUI (Android) с фейковыми сервисами |
| [docs/passport](docs/passport) | Паспорт проекта — презентация |
| [docs/prototype](docs/prototype) | Кликабельный прототип (один HTML-файл, открывается в браузере) |
| [docs/screenshots](docs/screenshots) | Скриншоты приложения с эмулятора |
| [docs/apk](docs/apk) | Готовая сборка `CampusShare.apk` для установки на телефон (Android 6.0+) |

## Как запустить приложение

Быстрый способ — установить готовый [docs/apk/CampusShare.apk](docs/apk/CampusShare.apk)
(на телефоне разрешить установку из неизвестных источников или `adb install docs/apk/CampusShare.apk`).
Собрать самому:

Нужно: .NET 8 SDK, workload `maui-android`, Android SDK с платформой API 34, **JDK 17 или 21**
(JDK 24+ сборка Android для .NET 8 не принимает) и эмулятор или телефон.

Приложение собирается против Android 14 (API 34), а запускается на **Android 6.0 (API 23) и новее**.

```bash
dotnet workload install maui-android
cd app/CampusShare
# один раз: доставить Android API 34 и build-tools
dotnet build -t:InstallAndroidDependencies -f net8.0-android -p:AcceptAndroidSDKLicenses=True \
  -p:AndroidSdkDirectory="<путь к Android SDK>" -p:JavaSdkDirectory="<путь к JDK 17>"
# сборка и запуск на запущенном эмуляторе / подключённом телефоне (Release стартует в разы быстрее Debug)
dotnet build -t:Run -c Release -f net8.0-android -p:RuntimeIdentifier=android-x64 \
  -p:AndroidSdkDirectory="<путь к Android SDK>" -p:JavaSdkDirectory="<путь к JDK 17>"
```

Для телефона вместо `android-x64` укажите `android-arm64`. Debug-сборка на медленном эмуляторе
стартует 15–20 секунд и может получить системное «Приложение не отвечает» при первом запуске.

Скриншоты работающего приложения — в [docs/screenshots](docs/screenshots).

Демо-вход: **student@campus.edu**, пароль **123456** (или кнопка «Заполнить демо-аккаунт»).

## Экраны и навигация

```
Вход ──► Лента ─┬─► Карточка вещи ─┬─► Профиль владельца (отзывы, вещи)
  ▲             │                  └─► Чат ──► Отзыв ──► Профиль владельца
  │             ├─ Добавить (форма) ──► Опубликовано ──► Карточка / Лента
  │             ├─ Чаты ──► Чат
  └─ Выйти ◄────┴─ Профиль (мои вещи, отзывы обо мне, режим демонстрации)
```

Нижние вкладки: **Лента · Добавить · Чаты · Профиль**. Остальные экраны открываются поверх
вкладок, назад — системной кнопкой или стрелкой в шапке (Shell-навигация).

## Фейки вместо сервера

Все данные живут в памяти ([FakeDatabase.cs](app/CampusShare/Services/FakeDatabase.cs)),
сервисы ([Services.cs](app/CampusShare/Services/Services.cs)) имитируют задержку сети 0,2–0,8 с.
Интерфейсы `IAuthService`, `IListingService`, `IChatService`, `IReviewService`, `IUserService`
подключены через DI в [MauiProgram.cs](app/CampusShare/MauiProgram.cs) — для реального сервера
достаточно заменить реализации.

Состояния для демонстрации (вкладка «Профиль → Режим демонстрации»):
- **Имитировать сбой сети** — лента показывает ошибку и кнопку «Повторить»;
- **Новый аккаунт** — пустые «Чаты», «Мои объявления» и «Отзывы обо мне».

Собеседник в чате «отвечает» через 1,5 секунды.

## Соответствие требованиям анкеты (ДЗ №1)

Все обязательные контролы собраны на экране «Добавить» —
[NewListingPage.xaml](app/CampusShare/Pages/NewListingPage.xaml), логика —
в [NewListingPage.xaml.cs](app/CampusShare/Pages/NewListingPage.xaml.cs).

| Требование | Где выполнено |
|---|---|
| Label ×2: Text, FontSize, FontAttributes | `HeaderLabel` (Bold), `HintLabel` (Italic) |
| Entry ×2: Placeholder, Keyboard, MaxLength | `TitleEntry` (Text), `PriceEntry` (Numeric), `PhoneEntry` (Telephone) |
| Editor: Placeholder, AutoSize, MaxLength | `DescriptionEditor` (AutoSize=TextChanges, 500) |
| Picker: Title, ≥3 варианта | `CategoryPicker` (7 в ItemsSource), `LocationPicker` (6 в Items) |
| RadioButton ×3 в группе: Content, GroupName, Value | `RentRadio`, `SaleRadio`, `FreeRadio`, группа `DealType` |
| CheckBox ×2: IsChecked, Color | `DepositCheckBox`, `TodayCheckBox` |
| Switch: IsToggled, OnColor | `PublishSwitch` |
| DatePicker: Format, Date, MinimumDate, MaximumDate | `UntilPicker` (dd.MM.yyyy, дата внутри диапазона) |
| Slider / Stepper | `DaysStepper` (1–30, 3, шаг 1), `ConditionSlider` (1–5, 4) |
| Image: Source, Aspect, HeightRequest | `PhotoImage` (AspectFill, 180) |
| Button ×2: Text, Clicked | «Выбрать фото», «Показать результат», «Очистить», «Опубликовать» |
| Grid с Row/ColumnDefinitions, Grid.Row/Column | `PriceGrid`, `OptionsGrid` |
| Stack layout со Spacing | `FormStack` (Spacing=10), `ActionsRow` (Spacing=10), `DealGroup` |
| Margin у элементов, Padding у контейнера | `FormStack.Padding`, `Margin` у `HintLabel`, `OptionsGrid`, `ActionsRow` и др. |
| ScrollView | `FormScroll` — форма прокручивается на маленьком экране |
| x:Name у элементов для кода и привязок | у всех элементов формы |
| Привязка x:Reference с Path и Mode | `DaysCaption.Text` ← `DaysStepper.Value`; `ConditionCaption.Text` ← `ConditionSlider.Value`; `IsVisible` срока ← `RentRadio.IsChecked` |
| IsVisible / IsEnabled от заполнения | срок аренды виден только для «На время»; цена выключена для «Бесплатно»; «Опубликовать» включается после проверки; сводка видна после проверки |
| «Показать результат» проверяет ≥2 обязательных поля и выводит сводку | проверка названия, категории, места и цены; сводка всех 14 ответов |
| «Очистить» возвращает всё в исходное состояние | `ResetForm()` |
| Логика в code-behind | обработчики в `NewListingPage.xaml.cs` |

## Технологии

- .NET 8, .NET MAUI, C#, XAML; целевая платформа — Android (API 23+).
- Shell-навигация (вкладки + маршруты с параметрами), DI (`Microsoft.Extensions.DependencyInjection`).
- `MediaPicker` — выбор фото из галереи.
- Данные: модели `User`, `Listing`, `ChatThread`/`ChatMessage`, `Review`; хранение — в памяти (фейк БД).
