# Практическое задание №6 — Система управления товарами интернет-магазина

Клиент-серверное приложение на **Blazor WebAssembly** + **ASP.NET Core** с использованием **Entity Framework Core** и базой данных **SQLite**.

---

## Структура проекта

```
pkskr5/
├── BlazorServer/               # ASP.NET Core Web API (бэкенд)
│   ├── Controllers/
│   │   └── ProductsController.cs   # REST API контроллер
│   ├── Data/
│   │   └── AppDbContext.cs         # Контекст EF Core
│   ├── Models/
│   │   └── Product.cs              # Модель товара
│   ├── Migrations/                 # Миграции EF Core
│   └── Program.cs                  # Точка входа, DI, CORS
│
├── BlazorClient/               # Blazor WebAssembly (фронтенд)
│   ├── Pages/
│   │   └── Home.razor              # Главная страница со списком товаров
│   ├── Layout/
│   │   ├── MainLayout.razor        # Основной макет + переключатель темы
│   │   └── NavMenu.razor           # Боковое меню
│   ├── Models/
│   │   └── Product.cs              # Клиентская модель товара
│   ├── Services/
│   │   ├── ProductService.cs       # HTTP-клиент для работы с API
│   │   └── ThemeService.cs         # Сервис переключения темы
│   ├── wwwroot/
│   │   └── css/app.css             # Стили: светлая/тёмная тема
│   └── Program.cs                  # Точка входа, регистрация сервисов
│
├── ShopSolution.sln            # Файл решения
├── run.sh                      # Скрипт запуска обоих проектов
└── README.md
```

---

## Технологии

| Компонент | Технология |
|---|---|
| Фронтенд | Blazor WebAssembly (.NET 9) |
| Бэкенд | ASP.NET Core Web API (.NET 9) |
| База данных | SQLite |
| ORM | Entity Framework Core 9 |
| UI-фреймворк | Bootstrap 5 |

---

## API — эндпоинты

Базовый URL: `http://localhost:5000`

| Метод | URL | Описание |
|---|---|---|
| GET | `/api/products` | Получить список всех товаров |
| GET | `/api/products/{id}` | Получить товар по ID |
| POST | `/api/products` | Добавить новый товар |
| PUT | `/api/products/{id}` | Обновить товар |
| DELETE | `/api/products/{id}` | Удалить товар |

### Пример тела запроса (POST / PUT)

```json
{
  "id": 0,
  "name": "Ноутбук",
  "description": "Intel Core i5, 8GB RAM",
  "price": 65000,
  "quantity": 10,
  "category": "Электроника"
}
```

---

## Модель товара (Product)

| Поле | Тип | Описание |
|---|---|---|
| `Id` | int | Уникальный идентификатор (автоинкремент) |
| `Name` | string | Название товара |
| `Description` | string | Описание |
| `Price` | decimal | Цена в рублях |
| `Quantity` | int | Количество на складе |
| `Category` | string | Категория (Электроника, Мебель и т.д.) |

---

## Функциональность клиента

- **Список товаров** — таблица со всеми товарами из базы данных
- **Добавление товара** — модальная форма с валидацией полей
- **Редактирование товара** — модальная форма, заполненная текущими данными
- **Удаление товара** — с диалогом подтверждения (нельзя случайно удалить)
- **Переключатель темы** — кнопка в шапке переключает светлую/тёмную тему

---

## Запуск на macOS

### Быстрый запуск (оба проекта одной командой)

```bash
./run.sh
```

После запуска:
- **Клиент**: http://localhost:5001
- **API**: http://localhost:5000/api/products

### Запуск вручную (в двух отдельных терминалах)

**Терминал 1 — сервер:**
```bash
cd BlazorServer
dotnet run --urls="http://localhost:5000"
```

**Терминал 2 — клиент:**
```bash
cd BlazorClient
dotnet run --urls="http://localhost:5001"
```

> **Важно:** сервер должен быть запущен **до** клиента. База данных `shop.db` создаётся автоматически при первом запуске сервера, и сразу добавляются три тестовых товара.

---

## База данных

- Используется **SQLite** — файл `BlazorServer/shop.db` создаётся автоматически
- Миграции применяются при старте сервера (`db.Database.Migrate()`)
- При первом запуске добавляются тестовые товары (seed data):
  - Ноутбук ASUS — 65 000 ₽
  - Смартфон Samsung — 45 000 ₽
  - Кресло офисное — 18 000 ₽

---

## Архитектура

```
Браузер (Blazor WASM)
        │  HTTP запросы (JSON)
        ▼
ASP.NET Core API (BlazorServer)
        │  Entity Framework Core
        ▼
     SQLite (shop.db)
```

Blazor WebAssembly работает полностью в браузере. При загрузке страницы скачивается .NET runtime и скомпилированный код. Все данные получаются через HTTP-запросы к API на стороне сервера. Сервер хранит данные в SQLite через EF Core.
