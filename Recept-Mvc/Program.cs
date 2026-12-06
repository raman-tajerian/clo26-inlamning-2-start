using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Recept.Data;
using Recept.Infrastructure;
using Recept.Models;
using Recept.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<MongoContext>();

// Varningarna sparas i MongoDB, och observern skickar ut dem vid 80 % och 100 % av veckogränsen
builder.Services.AddSingleton<IWarningRepository, MongoWarningRepository>();
builder.Services.AddSingleton<ILimitObserver, LimitWarningObserver>();

builder.Services.AddSingleton<IMealPlanRepository>(sp =>
{
    MongoContext context = sp.GetRequiredService<MongoContext>();
    return new MongoMealPlanRepository(context.GetCollection<PlannedMeal>("mealplans"));
});

// Skapar ett delat repository med MongoDB-samlingar för recept och kockar
builder.Services.AddSingleton<IRecipeRepository>(sp =>
{
    MongoContext context = sp.GetRequiredService<MongoContext>();

    return new MongoRecipeRepository(
        context.GetCollection<Recipe>("recipes"),
        context.GetCollection<Chef>("chefs"));
});
// Kommer ihåg vilka 80 %-varningar som visats per kategori och vecka
builder.Services.AddSingleton<IWarningRepository, MongoWarningRepository>();

// Observer som meddelas när en kategori används i veckoplanen
builder.Services.AddSingleton<ILimitObserver, LimitWarningObserver>();

builder.Services.AddSingleton<ICategoryRepository>(sp =>
{
    MongoContext context = sp.GetRequiredService<MongoContext>();

    return new MongoCategoryRepository(
        context.GetCollection<Category>("categories"),
        context.GetCollection<Recipe>("recipes"));
});

// Registrerar tjänster som delas över hela appen
builder.Services.AddSingleton<ICategoryService, CategoryService>();
builder.Services.AddSingleton<IMealPlanService, MealPlanService>();
builder.Services.AddSingleton<IRecipeCalculator, RecipeCalculator>();

builder.Services.AddControllersWithViews(options =>
{
    SwedishValidationMessages.Apply(options.ModelBindingMessageProvider);

    // Tillåter både komma och punkt i decimaltal
    options.ModelBinderProviders.Insert(0, new FlexibleDecimalModelBinderProvider());

    options.ModelMetadataDetailsProviders.Add(new SwedishDisplayNames());

    // Gör att icke-nullbara strängar inte automatiskt krävs via modellbindning
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

var app = builder.Build();

// Använder svenskt format (t.ex. kommatecken i tal)
var swedish = new CultureInfo("sv-SE");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(swedish),
    SupportedCultures = [swedish],
    SupportedUICultures = [swedish],
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();