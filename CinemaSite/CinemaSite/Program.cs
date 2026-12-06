using System.Globalization;
using CinemaSite.Data;
using Microsoft.AspNetCore.Identity;
using CinemaSite.Options;
using CinemaSite.Services;
using Microsoft.EntityFrameworkCore;

// Українські формати чисел і дат: N2 → «1 234,50», дата → «06.12.2026»
var culture = new CultureInfo("uk-UA");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

// Створюємо будівельник застосунку: він читає конфігурацію (appsettings.json, змінні середовища)
// і містить колекцію сервісів для впровадження залежностей.
var builder = WebApplication.CreateBuilder(args);

// Під час запуску з вихідного коду (dotnet run) у Production статичні файли бібліотек беруться
// з маніфесту збірки; без цього виклику сторінки були б без стилів. Після dotnet publish – не впливає.
builder.WebHost.UseStaticWebAssets();

// Реєструємо сервіси Razor Pages (пошук сторінок у папці Pages, тег-хелпери, прив'язка моделей).
// Неявну перевірку [Required] для non-nullable рядків вимикаємо: правила задаємо самі (українською).
// Identity: користувачі й ролі зберігаються в тій самій базі (AppDbContext)
builder.Services.AddDefaultIdentity<IdentityUser>(o =>
    {
        o.SignIn.RequireConfirmedAccount = false;           // без підтвердження e-mail (навчальний проєкт)
        o.Password.RequiredLength = 8;                      // вимоги до пароля
        o.Password.RequireDigit = true;
        o.Password.RequireUppercase = true;
        o.Password.RequireLowercase = true;
        o.Password.RequireNonAlphanumeric = false;
        o.Lockout.MaxFailedAccessAttempts = 5;              // блокування після 5 невдалих спроб
        o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        o.User.RequireUniqueEmail = true;
    })
    .AddRoles<IdentityRole>()
    .AddErrorDescriber<CinemaSite.Infrastructure.UkrainianIdentityErrorDescriber>()
    .AddEntityFrameworkStores<AppDbContext>();

// Політика: лише адміністратор
builder.Services.AddAuthorization(o =>
    o.AddPolicy("AdminOnly", p => p.RequireRole("Admin")));

builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/Identity/Account/Login";
    o.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

builder.Services.AddRazorPages(o =>
    {
        // Конвенції авторизації: доступ задаємо в одному місці, а не атрибутами на кожній сторінці
        o.Conventions.AuthorizeFolder("/Admin", "AdminOnly");
        o.Conventions.AuthorizePage("/Screenings/Create", "AdminOnly");
        o.Conventions.AuthorizePage("/Screenings/Edit", "AdminOnly");
        o.Conventions.AuthorizePage("/Screenings/Delete", "AdminOnly");
        o.Conventions.AuthorizePage("/Halls/Create", "AdminOnly");
        o.Conventions.AuthorizePage("/Halls/Edit", "AdminOnly");
        o.Conventions.AuthorizePage("/Halls/Delete", "AdminOnly");
        o.Conventions.AuthorizePage("/MyTickets");          // будь-який користувач, що увійшов
    })
    .AddMvcOptions(o =>
    {
        o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
        // Повідомлення прив'язки моделі українською (наприклад, якщо в числове поле введено текст)
        var m = o.ModelBindingMessageProvider;
        m.SetValueMustNotBeNullAccessor(_ => "Поле обов'язкове.");
        m.SetAttemptedValueIsInvalidAccessor((v, f) => $"Значення «{v}» некоректне для поля «{f}».");
        m.SetValueIsInvalidAccessor(v => $"Значення «{v}» некоректне.");
        m.SetValueMustBeANumberAccessor(f => $"Поле «{f}» має бути числом.");
        m.SetMissingBindRequiredValueAccessor(f => $"Не передано значення для «{f}».");
    });

// Реєструємо контекст бази даних EF Core (SQL Server LocalDB, рядок підключення з appsettings.json).
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Налаштування з appsettings.json → строго типізовані класи (IOptions<T>).
builder.Services.Configure<PagingOptions>(builder.Configuration.GetSection(PagingOptions.Section));
builder.Services.Configure<CinemaOptions>(builder.Configuration.GetSection(CinemaOptions.Section));

// Годинник як сервіс: у тестах його можна підмінити (продаж квитків залежить від часу).
builder.Services.AddSingleton(TimeProvider.System);

// Сервісний шар. Scoped – один екземпляр на HTTP-запит, як і в AppDbContext, який вони використовують.
builder.Services.AddScoped<IScreeningService, ScreeningService>();
builder.Services.AddScoped<IHallService, HallService>();
builder.Services.AddScoped<IBookingService, BookingService>();

// Демонстрація трьох часів життя сервісів (сторінка /Lifetime).
builder.Services.AddTransient<ITransientOperation, Operation>();   // новий екземпляр щоразу
builder.Services.AddScoped<IScopedOperation, Operation>();         // один на запит
builder.Services.AddSingleton<ISingletonOperation, Operation>();   // один на весь застосунок
builder.Services.AddTransient<OperationReporter>();

// Будуємо застосунок. Після цього рядка сервіси змінювати не можна – далі налаштовуємо конвеєр.
var app = builder.Build();

// Застосовуємо міграції та заповнюємо базу демонстраційними даними, якщо вона порожня.
using (var scope = app.Services.CreateScope())
{
    DbInitializer.Seed(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    // Ролі Admin/User та адміністратор із секретів користувача (не з Git)
    await DbInitializer.SeedIdentityAsync(scope.ServiceProvider, app.Configuration, app.Logger);
}

// Власний middleware: вимірює час обробки кожного запиту і пише в журнал метод, шлях і код стану.
app.Use(async (context, next) =>
{
    // Запускаємо секундомір до передавання запиту далі по конвеєру.
    var sw = System.Diagnostics.Stopwatch.StartNew();
    // Передаємо запит наступному компоненту (сторінки, статичні файли тощо).
    await next(context);
    // Після повернення відповіді записуємо результат у журнал.
    app.Logger.LogInformation("{Method} {Path} -> {Status} ({Ms} мс)",
        context.Request.Method, context.Request.Path,
        context.Response.StatusCode, sw.ElapsedMilliseconds);
});

// Поза середовищем розробки (Production) показуємо дружню сторінку помилки /Error
if (!app.Environment.IsDevelopment())
{
    // Перехоплює винятки і повторно виконує запит до сторінки /Error.
    app.UseExceptionHandler("/Error");
    // Додає заголовок HSTS: браузер надалі звертатиметься до сайту лише по HTTPS.
    app.UseHsts();
}

// Для відповідей 400–599 без тіла (наприклад, 404) повторно виконуємо запит до /StatusCode/{код}:
// користувач бачить сторінку в стилі сайту, а код відповіді залишається справжнім (404, а не 200).
app.UseStatusCodePagesWithReExecute("/StatusCode/{0}");

// Перенаправляє запити з http:// на https:// (код 307 у розробці).
app.UseHttpsRedirection();

// Вмикає маршрутизацію: визначає, яка кінцева точка (сторінка) відповідає URL.
app.UseRouting();

// Визначає, хто користувач (cookie Identity) …
app.UseAuthentication();
// … і чи має він право на сторінку (політика AdminOnly, конвенції AuthorizePage).
app.UseAuthorization();

// Віддає статичні файли з wwwroot (CSS, JS, бібліотеки) з підтримкою кешування.
app.MapStaticAssets();

// Підключає всі сторінки Razor як кінцеві точки маршрутизації.
app.MapRazorPages()
   .WithStaticAssets();

// Проста кінцева точка без сторінки: перевірка, що сервер працює.
app.MapGet("/ping", () => $"pong {DateTime.Now:HH:mm:ss}");

// Запускаємо веб-сервер Kestrel і починаємо обробляти запити.
app.Run();
