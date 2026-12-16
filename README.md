# ТехноДом — учебный интернет-магазин

Учебный проект для зачёта: **ASP.NET Core MVC + ASP.NET Identity + EF Core (SQLite)**.

## Соответствие заданию

| Пункт задания | Где в проекте |
|---|---|
| 1. Сайт-интернет-магазин | весь проект |
| 2. Авторизация и регистрация + переопределение стандартных страниц | `Areas/Identity/Pages/Account` — Login, Register, Logout, AccessDenied написаны вручную (своя вёрстка и код вместо стандартных страниц Identity) |
| 3. Создание БД | `Data/AppDbContext.cs`, EF Core + SQLite, файл `shop.db` |
| 4. Миграция БД | `dotnet ef migrations add InitialCreate` и `dotnet ef database update` (см. ниже) |
| 5. Изменение пользователей | админка → «Пользователи»: смена e-mail, имени и роли, удаление |
| 6. Роли, закрытая админка | роли `Admin`/`User`, контроллер помечен `[Authorize(Roles = "Admin")]`, чужим — страница AccessDenied |
| 7. Добавление товаров | админка → «Товары» → «Добавить» (с загрузкой фото) |
| 8. Витрина товаров | главная страница с поиском и карточками товаров |
| 9. Дизайн | Bootstrap 5 + собственный `wwwroot/css/site.css` |

## Тестовые учётные записи

- **Админ:** `admin@shop.ru` / пароль `Admin123!`
- Обычный пользователь: зарегистрируйте любой e-mail на странице «Регистрация».

## Как запустить

1. Установить .NET SDK 8 (если не установлен). Без прав администратора можно поставить в домашнюю папку через официальный скрипт `dotnet-install.sh`.
2. В папке проекта выполнить:

```bash
dotnet restore
dotnet tool install --global dotnet-ef     # один раз
dotnet ef migrations add InitialCreate     # п.4 задания: миграция
dotnet ef database update                  # применение миграции — создаётся shop.db
dotnet run
```

3. Открыть адрес из консоли (обычно `http://localhost:5000`).

Если стоит другой SDK (9/10), поменяйте `<TargetFramework>net8.0</TargetFramework>` в `ShopApp.csproj` на вашу версию.

## Структура проекта

- `Models/` — модели данных: `Product`, `ApplicationUser`
- `Data/` — контекст БД `AppDbContext`
- `Controllers/` — `HomeController` (витрина, карточка) и `AdminController` (CRUD товаров и пользователей)
- `Areas/Identity/Pages/Account/` — переопределённые страницы входа, регистрации, выхода
- `Views/` — представления (Razor)
- `wwwroot/` — статика: CSS, картинки товаров

