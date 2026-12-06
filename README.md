# Practice2_Pashkov — Кінотеатр «Зоряний»

Навчальна практика 1 (ОК32), практикум 2 «Розроблення веб-застосунків на платформі ASP.NET Core Razor Pages».

- **Автор:** Пашков Богдан, група 731
- **Варіант:** 14 — сайт кінотеатру (сутності Hall, Screening)

## День 1 — статична сторінка
Папка `static/`: `index.html`, `screenings.html` (таблиця сеансів і форма додавання), `halls.html`, `about.html`, `site.css`.
Відкрити `static/index.html` у браузері.

## День 2 — проєкт ASP.NET Core Razor Pages
Рішення `CinemaSite/CinemaSite.sln`, проєкт `CinemaSite/CinemaSite` (.NET 9).

```
cd CinemaSite/CinemaSite
dotnet run --launch-profile http
```

### Карта сайту (заплановані сторінки)
| URL | Сторінка | Призначення |
|---|---|---|
| `/` | Pages/Index | Головна |
| `/Screenings` | Pages/Screenings/Index | Розклад сеансів (список) |
| `/Screenings/Details/{id}` | Pages/Screenings/Details | Деталі сеансу (день 4) |
| `/Screenings/Create`, `/Edit/{id}`, `/Delete/{id}` | Pages/Screenings/* | Додавання, редагування, видалення (дні 4–7) |
| `/Halls`, `/Halls/Info/{hall?}` | Pages/Halls/* | Зали кінотеатру |
| `/Archive/Year/{year}` | Pages/Archive/Year | Архів сеансів за рік (2000–2030) |
| `/About` | Pages/About | Про нас (час сервера) |
| `/Contacts` | Pages/Contacts | Контакти |
| `/ping` | `app.MapGet` | Перевірка роботи сервера |
| `/MyTickets` | Pages/MyTickets | Мої квитки (день 10) |
