# Интерфейс магазина

Светлая тема следует [спецификации MES](docs/mes-design/mes-design/index.md). Тёмная тема использует те же роли и компоненты. Шрифт интерфейса — Raleway, он включён в сборку. Название в шапке набрано текстом.

## Каркас

Шапка высотой 64 содержит поиск по активному разделу, валюту и тему. Боковое меню переключается между 264 и 72 px. Белые плашки на сером фоне отделяют таблицу и карточку. В тёмной теме эти роли сохраняются.

## Таблицы и редакторы

У строки единое выделение, а клавиатурный фокус отмечается контуром. Сортируемое поле показывает направление. Двойной щелчок и Enter открывают подробности товара, у покупателей Enter и F2 открывают редактор. Карточка и затемнение редактора используют короткие переходы с учётом настройки анимации Windows.

Таблицы используют стандартную высоту строки 72 px или компактную 56 px. Когда выбор пуст, таблица разворачивается на место боковой карточки вместе с её разделителем. Поля, списки, флажки, календарь и разделители используют общие шаблоны, состояния и роли цвета.

Редакторы и подтверждения открываются в `DialogWindow` с общим заголовком, полем 24 px, радиусом 16 px и затемнением окна-владельца. При удалении Enter по умолчанию активирует «Отмена». Выбор папки и файлов открывается в диалогах Windows.

## Прокрутка

`Scrolling.xaml` задаёт вертикальную и горизонтальную полосы с областью захвата 14 px. Шаблон использует стандартные команды WPF, поэтому щелчок по дорожке, клавиатура и перетаскивание работают с обычными контейнерами прокрутки. Цвета дорожки и бегунка меняются вместе с темой. Таблицы сохраняют управляемую WPF прокрутку строк.

## Общие компоненты

- `SearchBox` с подсказкой и событием отправки поиска.
- `GlyphButton` для действий, обозначенных иконкой.
- `MetricTile` для показателей на главной.
- `StatusBadge` для наличия товара и статуса заказа.
- `OperationIndicator` для хода записи, загрузки и обновления курсов.

Ресурсы и шаблоны находятся в `src/design-system/OnlineElectronicsStore.DesignSystem/Themes`. Сетки страниц опираются на шаг 4 px, плашки используют отступ и радиус 16 px.

## Фото каталога

Для демонстрационных товаров используется один студийный кадр на категорию. Фотографии созданы встроенным ImageGen и хранятся в `src/modules/Catalog/OnlineElectronicsStore.Catalog.Infrastructure/Images`.

<details>
<summary>Промпты ImageGen</summary>

Общая часть промпта

> Use case: product-mockup. Final image for a desktop electronics catalog thumbnail. Create one genuine-looking high-end studio product photograph, horizontal landscape 3:2 composition. Seamless matte cool off-white background and floor (#F3F4F5 look), softly diffused softbox from upper left, subtle natural contact shadow, neutral white balance, graphite and brushed slate materials. The product is centered both ways with ample clean margins, fully visible including stand, antennas, and corners; it occupies roughly 66–74% of the available frame along its largest axis. Favor real manufactured details and believable scale, but keep the silhouette instantly readable at thumbnail size. Calibrated modest contrast, not glossy advertising. A single device, no props, no walls or horizon line, no circles or pedestals, no people, no logos, no packaging, no lettering or watermarks, no illustration or stylized render.

| Категория | Файл | Дополнение к промпту |
|---|---|---|
| Ноутбуки | `catalog-01.png` | An open 14-inch graphite aluminum laptop, screen visible, a restrained blue-gray wallpaper on the display, realistic keyboard and trackpad. Near-front three-quarter angle, raised screen balanced above the keyboard. |
| Смартфоны | `catalog-02.png` | One graphite smartphone standing upright in a physically plausible, almost straight-on three-quarter view. Slim black bezel, clean cool-gray glass with a subtle indigo wallpaper, no screen UI, no prominent camera hole. |
| Мониторы | `catalog-03.png` | A standalone thin-bezel 27-inch desktop monitor on one centered graphite metal pedestal stand, near-front three-quarter view. Subtle dark blue-gray wallpaper, no graphics or text on the display. |
| Наушники | `catalog-04.png` | One pair of closed-back over-ear wireless headphones standing upright, graphite headband and matte metal yokes with clean black textile ear cushions. Front three-quarter view, recognizable silhouette. |
| Камеры | `catalog-05.png` | One compact graphite mirrorless digital camera with one short mounted 35mm prime lens, three-quarter front view. Real knurled focus ring and optical glass; product body has no marks or lettering. |
| Планшеты | `catalog-06.png` | One large landscape-oriented tablet, front three-quarter view, slightly tilted back as if on a discreet unseen studio mount. Thin slate aluminum sides, dark blue-gray glass display and muted indigo wallpaper. One tablet only, without keyboard or stylus. |
| Клавиатуры | `catalog-07.png` | One charcoal 75-percent compact desktop keyboard seen at a shallow overhead three-quarter angle. Matte textured keys and subtle gray accents. Clean blank keycaps, no RGB lighting, no separate accessories. |
| Роутеры | `catalog-08.png` | One horizontal matte graphite home Wi-Fi router seen from a near-front three-quarter angle. Low rectangular body with neat ventilation and two modest antennas attached to the rear, subtle neutral status LEDs. |
| Накопители | `catalog-09.png` | One slim portable external SSD drive, compact graphite anodized aluminum rectangle with visibly rounded corners and a small recessed USB-C port. Alone on the surface, slight overhead three-quarter angle with clearly visible physical thickness, no cable, no markings. |
| Колонки | `catalog-10.png` | One compact horizontal graphite Bluetooth speaker with a dark tightly woven textile grille, softly rounded body, photographed at near-front three-quarter angle. No marks or lettering, no extra speaker. |

</details>
