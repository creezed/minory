# План: «Интернет-магазин техники» — модульный монолит (ревизия 4, утверждена)

> Итоговая работа по WPF. Архитектура — модульный монолит с вертикальными срезами.
> Текущее покрытие и запуск описаны в [README.md](../README.md). Визуальные решения собраны в [DESIGN.md](../DESIGN.md).

## Контекст
Итоговая работа по WPF — «Интернет-магазин техники» (документ «Итоговая работа WPF.docx», 11 обязательных блоков 1.2.1–1.2.11). Архитектура — модульный монолит с вертикальными срезами; в каждом модуле свои Domain / Application / Infrastructure / UI отдельными сборками. В репозитории изначально был пустой шаблон `MainWindow` (net10.0-windows) — всё с нуля.

Решения, принятые с постановщиком:
- из допзаданий (п. 1.3) — отчёт в Excel (+ DI и тесты, импорт перетаскиванием, кэш курсов в БД);
- библиотеки на моё усмотрение, UI-библиотек (MahApps, WPF-UI) нет — шаблоны и стили свои;
- каркас главного окна — боковая панель;
- один `AppDbContext` на приложение;
- 4 сборки на модуль (слои — отдельные проекты);
- Building Blocks — только доменные паттерны; `Money`/`Currency` — не паттерны, а общий домен;
- Shared Kernel — `Money`, `Currency` и типизированные ID (`ProductId`, `CustomerId`);
- сквозные абстракции (`IClock`, `IAppLogger`, `OperationProgress`) — в Platform, не в Building Blocks.

## Факты, влияющие на план
- **Учебный сайт** отдаёт категории и пагинацию. Сетевой импорт проходит по страницам каталога, сохраняет товары с уникальными источниками и показывает фактические счётчики. Для офлайн-режима миграция добавляет 60 товаров.
- **cbr-xml-daily.ru/daily_json.js** — JSON, 54 валюты, у части номинал 10/100/1000 → курс = `Value / Nominal`. Ответ кэшируется в БД (CurrencyRate).
- **Инструментарий**: SDK .NET 10 только в `~/.dotnet` (в `PATH` — .NET 8), сборка и тесты через `~/.dotnet/dotnet.exe`; `dotnet-ef` 10.0.7 установлен. В пользовательском `NuGet.Config` нет источников → в корень решения кладётся `nuget.config` с nuget.org.
- **Работа без интернета** (защита в аудитории): товары и курсы есть в миграции, сеть только обогащает, любая ошибка сети — понятное сообщение, приложение продолжает работу.

## 1. Структура решения
```
OnlineElectronicsStore/
├─ OnlineElectronicsStore.sln, nuget.config, Directory.Build.props, .gitignore, README.md
├─ docs/                                  этот план и сопутствующие документы
├─ src/
│  ├─ host/
│  │  └─ OnlineElectronicsStore/                          WPF exe (composition root)
│  ├─ building-blocks/
│  │  └─ OnlineElectronicsStore.BuildingBlocks.Domain/    Entity, AggregateRoot, ValueObject, Result/Error, Guard
│  ├─ shared-kernel/
│  │  └─ OnlineElectronicsStore.SharedKernel/             Money, Currency, ProductId, CustomerId
│  ├─ platform/
│  │  ├─ OnlineElectronicsStore.Platform/                 контракты платформы
│  │  └─ OnlineElectronicsStore.Platform.Infrastructure/  EF Core, миграции, JSON, журнал, Excel
│  ├─ design-system/
│  │  └─ OnlineElectronicsStore.DesignSystem/             WPF UI-кит: темы, стили, контролы
│  └─ modules/
│     ├─ Catalog/     …Catalog.Domain / .Application / .Infrastructure / .UI
│     ├─ Orders/      те же 4 сборки
│     ├─ Customers/   те же 4 сборки
│     └─ Exchange/    те же 4 сборки
└─ tests/OnlineElectronicsStore.Tests/
```
Итого 22 проекта + тесты. Папки в `.sln` повторяют папки на диске. Шаблонные `bin/obj` удаляются, `.idea` не трогается, имя сборки хоста не меняется.

## 2. Устав каждой группы
| Группа | Что там | Чего там не бывает |
|---|---|---|
| `building-blocks` | Тактические паттерны без бизнес-смысла: `Entity`, `AggregateRoot`, `ValueObject`, `Result`/`Error`, `Guard` | Знаний о магазине, времени, файлах, EF, WPF |
| `shared-kernel` | Осознанно общая часть домена между модулями: `Money`, `Currency`, `ProductId`, `CustomerId` | Паттернов, сервисов, того, что нужно только одному модулю |
| `platform` | Контракты сквозных сервисов (`IClock`, `IAppLogger`, `OperationProgress`, настройки, файлы, отчёты), контракты модульной системы (дескриптор, маршруты, навигация) и их реализация: EF Core с миграциями, JSON, журнал, Excel | Домена, бизнес-логики, UI |
| `design-system` | UI-кит: темы, токены, стили, иконки, контролы, диалоги | Домена, бизнес-логики, знаний о модулях |
| `modules` | Вертикальные срезы: по 4 сборки на модуль | Знаний о внутренностях других модулей |
| `host` | Composition root и оболочка: боковая панель, шапка, строка состояния, навигация, Главная, Настройки, «О программе» | Бизнес-логики; его не знает никто |

## 3. Правила ссылок
Их охраняет компилятор (нет ссылки на проект — нет доступа; транзитивные проектные ссылки отключены через `DisableTransitiveProjectReferences`) и дублирует тест на архитектуру.
- `BuildingBlocks.Domain` → ничего. `SharedKernel` → `BuildingBlocks.Domain`. `Platform` → ничего.
- `Platform.Infrastructure` → `Platform`, `BuildingBlocks.Domain`. `DesignSystem` → `Platform`.
- `M.Domain` → `BuildingBlocks.Domain`, `SharedKernel`.
- `M.Application` → `M.Domain`, `BuildingBlocks.Domain`, `SharedKernel`, `Platform`.
- `M.Infrastructure` → `M.Application`, собственный `M.Domain` для маппинга EF, `BuildingBlocks.Domain`, `SharedKernel`, `Platform.Infrastructure`.
- `M.UI` → `M.Application`, `BuildingBlocks.Domain` для обработки `Result`, `SharedKernel`, `Platform`, `DesignSystem`.
- **Между модулями** — только `*.Application` потребителя к `*.Application` поставщика, и видны в нём одни контракты: `Orders → Catalog, Customers, Exchange`; `Catalog → Exchange`; `Customers` и `Exchange` ни на кого не ссылаются. Циклов нет.
- `Host` → все; его не знает никто.
- Пакеты лежат там, где используются: EF Core, HtmlAgilityPack, Newtonsoft.Json — в `*.Infrastructure`; ClosedXML — в `Platform.Infrastructure`; CommunityToolkit.Mvvm — в `DesignSystem` и `*.UI`.

## 4. Видимость и связи
- Публично в модуле только: контракты (`Application/Contracts`), дескриптор модуля, методы регистрации DI, сущности.
- Всё остальное `internal`; «друзья» — только собственные Infrastructure и UI этого модуля и тесты.
- **Типизированные ID**: `ProductId` и `CustomerId` — в Shared Kernel (ими владелец и заказ пользуются вместе), остальные — в Domain своего модуля. EF конвертирует их автоматически одной настройкой в платформе.
- **Межмодульные связи таблиц** (Заказ → Покупатель, Позиция заказа → Товар) настраивает хост — единственное место, которое видит обе стороны. Модули сущности друг друга не подключают.
- Переход между страницами — по маршруту (`catalog/product/5`), а не по типу ViewModel из чужой сборки.
- Каждая сборка регистрирует в DI то, что содержит: `AddCatalogApplication()`, `AddCatalogInfrastructure()`, `AddCatalogUi()`.
- Сценарии возвращают `Result`: нарушение бизнес-правила — это `Error` с текстом для пользователя, а не исключение.

## 5. Анатомия модуля (Catalog)
```
modules/Catalog/
├─ …Catalog.Domain/            Product, Category, ProductFeature
├─ …Catalog.Application/
│    Contracts/ (публично: IProductsQuery + DTO), Services/, Abstractions/ (порты), DependencyInjection.cs
├─ …Catalog.Infrastructure/
│    Persistence/ (маппинги, сиды, репозитории), Scraping/, Files/, Images/, DependencyInjection.cs
└─ …Catalog.UI/
     ViewModels/, Views/ (Pages, Dialogs), Templates.xaml, CatalogModule.cs (дескриптор), DependencyInjection.cs
```
Хост подключает модуль двумя строками: `services.AddCatalogInfrastructure().AddCatalogUi();` и `shell.Use(CatalogModule.Descriptor)`. **Дескриптор** объявляет маршруты и их ViewModel, пункты боковой панели, блоки главной страницы, элементы шапки и строки состояния, pack-URI словаря шаблонов, пары «ViewModel → окно».

## 6. Модули
| Модуль | Domain | Application | Infrastructure | UI |
|---|---|---|---|---|
| **Catalog** | Product, Category, ProductFeature | ProductService, CategoryService, CatalogScraperService, импорт/экспорт; контракт `IProductsQuery` | маппинги и сиды, репозитории, `WebscraperIoCatalog` (HtmlAgilityPack, XPath), CSV/JSON, изображения, построение отчёта | Каталог (таблица/плитки), карточка товара, редактор, Категории и их редактор |
| **Orders** | Order, OrderItem, OrderStatus, правила переходов и суммы | OrderService; контракт `IOrdersQuery` | маппинги, сиды, репозиторий | Заказы, карточка заказа, редактор с выбором покупателя и товаров |
| **Customers** | Customer | CustomerService; контракт `ICustomersQuery` | маппинги, сиды, репозиторий | Покупатели, карточка, редактор |
| **Exchange** | CurrencyRate, CurrencyConverter | CurrencyRateService, CurrencyAutoRefreshService (PeriodicTimer); контракт `IDisplayCurrency` | `CbrDailyRatesApi` (Newtonsoft.Json, `JsonConverter<Currency>`), маппинги, снимок курсов | селектор валюты в шапке, плашки курсов, индикатор в строке состояния |

## 7. База данных и данные
- **Один тип `AppDbContext`** в `Platform.Infrastructure`. Модули вносят конфигурации и сиды через `IModelBuilderContributor`. Для каждой операции фабрика создаёт отдельный экземпляр контекста. Миграции хранятся в платформе, фабрика design-time для `dotnet ef` находится в хосте.
- `InitialCreate` создаёт таблицы покупателей и курсов и добавляет 20 покупателей и 6 учебных курсов. `AddCatalog` добавляет 10 категорий и 60 товаров. `AddOrders` добавляет 30 связанных заказов с позициями. Миграции курсов хранят признак источника и время обновления.
- **Product** (основная сущность): Id, Sku, Name, Category, Brand, Description, Price (Money), Rating (double), ReviewCount, StockQuantity, ReleaseDate (DateOnly), UpdatedAt (DateTime), ImagePath, SourceUrl, Origin (enum) — 12 свойств разных типов, включая дату, дробное число и изображение (в базе — путь к файлу).
- Каталоги: `%LocalAppData%\OnlineElectronicsStore\` (база, `Images\`, `Logs\`); настройки — `%AppData%\OnlineElectronicsStore\settings.json` (Environment.SpecialFolder.ApplicationData, как в задании). Настройки секционные: общие (тема, валюта, папка экспорта) + секции модулей (`CatalogOptions`, `ExchangeOptions`).
- Демонстрационные товары используют сгенерированные студийные фотографии по категориям. `Catalog.Infrastructure` разворачивает и обновляет встроенные файлы при запуске. В базе хранится путь к изображению.

## 8. UI/UX (режим «работа», каркас — боковая панель)
- **Оболочка**: свой заголовок окна, слева панель с 6 разделами (Главная, Каталог, Категории, Заказы, Покупатели, Настройки), сверху поиск + выбор валюты + переключатель темы, внизу строка состояния (время обновления курсов, прогресс с отменой). Разделы и элементы хост получает из дескрипторов модулей.
- **Фирменный момент**: переключение валюты в шапке одной кнопкой пересчитывает все цены приложения — каталог, итоги, заказы, главную — по курсам ЦБ.
- **Каталог**: тулбар с фильтрами → `DataGrid` (группировка, сортировка) `| GridSplitter |` панель предпросмотра → нижняя строка «Показано N из M, средняя цена, сумма»; вид «таблица / плитки».
- **Страницы**: Главная (плашки показателей, курсы, последние заказы, популярные товары), подробности товара/заказа/покупателя с изображением и связанными данными, модальные окна добавления/редактирования с валидацией, подтверждение удаления, Настройки, «О программе».
- **Дизайн-система своя**: токены (цвета, типографика, отступы), `Light.xaml` / `Dark.xaml` с одинаковыми ключами через `DynamicResource`, иконки как Path-геометрии, ControlTemplate кнопки с иконкой и текстом, триггерами IsMouseOver/IsPressed/IsEnabled и Storyboard. Контролы — с DependencyProperty, у части PropertyChangedCallback, у `SearchBox` — routed-событие `SearchSubmitted`; каждый используется минимум в двух местах.
- Визуальное направление выбирает постановщик на отдельной странице решений после согласования плана.

## 9. Покрытие требований
| Пункт | Реализация |
|---|---|
| 1.2.1 | БД/сеть/файлы — в `*.Infrastructure` и `Platform.Infrastructure`, за интерфейсами Application; везде async/await, без `.Result`/`.Wait()` (проверяется поиском) |
| 1.2.2 | EF Core + SQLite, миграции, начальные данные; связи 1:N (Категория→Товар, Покупатель→Заказ) и M:N (Заказ↔Товар через позицию); 60 товаров; 12 свойств разных типов |
| 1.2.3 | Боковая панель + `ContentControl` с шаблонами по типу ViewModel; 6 разделов; модальные окна; подтверждение удаления; страницы подробностей по двойному щелчку/кнопке; Настройки; «О программе» |
| 1.2.4 | Grid + GridSplitter, DockPanel, StackPanel, WrapPanel, UniformGrid, Canvas, ScrollViewer, Border, TabControl, Expander, GroupBox, ItemsControl + ItemsPanel, Viewbox; MinWidth/MinHeight |
| 1.2.5 | DataGrid с сортировкой; фильтры (подстрока, категория, диапазон цены, наличие) через `ICollectionView` без обращений к БД; группировка с числом записей; счётчик и итоги внизу |
| 1.2.6 | Пять своих контролов с DependencyProperty, PropertyChangedCallback и собственным событием |
| 1.2.7 | Стили в словарях ресурсов, в разметке нет цветов и размеров шрифтов (проверяется поиском); шаблон кнопки с триггерами и Storyboard; стили DataGrid/полей/списков; две темы, переключение на лету заменой словаря, тема сохраняется |
| 1.2.8 | Один HttpClient (User-Agent, тайм-аут); HtmlAgilityPack + XPath (главная → категории → карточки → товары); дубли по SourceUrl; Newtonsoft.Json + `JsonConverter<T>`; ошибки сети и разметки — понятным сообщением |
| 1.2.9 | `IProgress<T>`, отмена по CancellationToken (записи сохраняются по одной, показывается «обработано X из Y»); PeriodicTimer, вкл/выкл в настройках; время обновления в строке состояния; конфликтующие команды недоступны |
| 1.2.10 | CSV и JSON экспорт/импорт со стандартными диалогами, валидация, отсев дублей, счётчики; изображение копируется в папку приложения; настройки JSON; журнал ошибок |
| 1.2.11 | `DispatcherUnhandledException`, `TaskScheduler.UnobservedTaskException` → журнал + сообщение, приложение продолжает работу |
| 1.3 | Excel-отчёт по отфильтрованной таблице (фон, отмена); DI + тесты; импорт перетаскиванием; кэш курсов в БД |

## 10. Порядок работы (вертикальные срезы, не слои)
1. **Каркас решения**: папки шести групп, 22 проекта + тесты, `nuget.config`, правила ссылок, пустые входы модулей, тест на архитектуру — сборка зелёная.
2. **PRODUCT.md** и выбор визуального направления.
3. **Сквозная часть**: Building Blocks, Shared Kernel, Platform с базой и миграциями, Design System, оболочка хоста.
4. **Ходячий скелет**: Exchange без сети (валюты, курсы из сида, `IDisplayCurrency`, селектор в шапке, индикатор в строке состояния) + Customers насквозь — сид → список → карточка → редактор. Проверяет всю связку «модуль ↔ платформа ↔ хост» на самых маленьких модулях.
5. **Catalog**: основной срез — 60 товаров, фильтры, группировка, итоги, изображения, парсинг, импорт/экспорт, Excel-отчёт.
6. **Orders**: заказы с позициями, статусы, выручка, межмодульные связи таблиц в хосте.
7. **Exchange и сеть**: клиент CBR, `JsonConverter`, автообновление, плашки курсов.
8. **Хост**: Главная, Настройки, «О программе», глобальная обработка ошибок.
9. **Финиш**: тесты, скриншоты в обеих темах при MinWidth и развёрнутом, README с таблицей «пункт задания → где реализовано», DESIGN.md.

После каждого шага приложение собирается и запускается.

## 11. Проверка
- `~/.dotnet/dotnet.exe build` и `dotnet test`: правила ссылок между всеми 22 сборками; доменные правила; валидация импорта; CSV/JSON-разбор; CBR-ответ с конвертером; XPath на сохранённых HTML-страницах; пересчёт валют; маппинг EF и согласованность сидов.
- Поиск по коду: нет `.Result`/`.Wait()`, в XAML страниц нет цветов и `FontSize`.
- Запуск приложения: первый запуск создаёт базу, тема сохраняется, повторный парсинг пропускает ранее добавленные товары. Проверяются обновление курсов, отмена, экспорт и обратный импорт, Excel, выбор изображения, ошибка сети и раскладка окна в обеих темах.

## Замечания
- `PRODUCT.md` и `DESIGN.md` ведёт навык impeccable (дизайн-процесс); при отказе от них — убрать.
- Для «О программе» и README поле автора остаётся пустым до получения ФИО и группы.
- Тесты — один проект с папками по группам и модулям; при желании легко разрезать на проект на модуль.
