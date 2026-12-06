# Inlämning 2 – Grupparbete

# Recept-MVC

**Grupp:** Hells Kitchen  
**Gruppmedlemmar:** Raman Tajerian och Martin Bäcklund

Ett hushåll sparar recept med ingredienser, planerar veckans måltider, får en inköpslista och varnas när en kategori används för ofta under en vecka.

---

## Så kör du projektet

### Databas

Projektet använder MongoDB (`MongoDB.Driver`). Vid första start mot en tom databas skapas samlingarna automatiskt och exempeldata läggs in:

- Kategorier
- Kocken Kim
- Två recept

Starta MongoDB lokalt med Docker:

```bash
docker run -d -p 27017:27017 --name mongo mongo
```

### Anslutningssträng (User Secrets)

Anslutningssträngen sparas lokalt i User Secrets under nyckeln `DB_CONNECTION`. Den finns aldrig i koden, i repot eller i zip-filen.

```bash
dotnet user-secrets init --project Recept-Mvc
dotnet user-secrets set "DB_CONNECTION" "mongodb://localhost:27017" --project Recept-Mvc
```

`UserSecretsId` ligger redan i `Recept-Mvc.csproj`, så `init` behövs bara om det saknas.

Databasnamnet (`recept`) ligger i koden, i `MongoContext`.

### Starta programmet

Bygg projektet:

```bash
dotnet build Projekt.slnx
```

Starta programmet:

```bash
dotnet run --project Recept-Mvc
```

Öppna adressen som skrivs ut i terminalen, till exempel:

```text
http://localhost:5152
```

---

## Upplägg

| Mapp | Ansvar |
|---|---|
| `Controllers/`, `Views/` | Sidor och formulär. Inga databasanrop. |
| `ViewModels/` | Formulärdata och validering (`RecipeFormModel`). |
| `Models/` | Datamodeller: `Recipe`, `Ingredient`, `Chef`, `Category`, `PlannedMeal`. |
| `Services/` | Affärslogik och interface: `CategoryService`, `MealPlanService`, `RecipeCalculator`, `RecipeBuilder`, `LimitWarningObserver`, `WeekHelper`. |
| `Data/` | MongoDB-koppling: `MongoContext` och `Mongo*Repository`. |

### Teknikstack

- C#
- .NET 10
- ASP.NET Core MVC
- MongoDB
- MongoDB.Driver
- .NET User Secrets (`DB_CONNECTION`)

### Arkitektur

Koden är uppdelad i lager. Controllers pratar bara med interface, och endast repositories känner till MongoDB.

### Funktioner

- Lista recept.
- Visa recept.
- Lägga till recept.
- Ta bort recept med bekräftelse.
- Söka recept på ingrediens.
- Räkna om ingrediensmängder utifrån antal portioner.
- Hantera kockar.
- Hantera kategorier med veckogräns.
- Planera måltider per dag.
- Skapa inköpslista för en vecka.
- Summera samma ingrediens med samma enhet i inköpslistan.
- Varning när en kategori når 80 % respektive 100 % av sin veckogräns.

---

## Gränssnittsplan

Flödet visar vad användaren gör, sida för sida.

| Sida / funktion | Beskrivning |
|---|---|
| Startsida | Visar programmets meny. |
| Recept | Lista recept och sök på ingrediens. |
| Visa recept | Visa recept och välj antal portioner. |
| Lägg till recept | Ange namn, portioner, kategori, kock, anteckning och ingredienser. |
| Ta bort recept | Bekräftelse innan receptet tas bort. |
| Kockar | Lista och lägg till kockar med förnamn. |
| Kategorier | Lista och lägg till kategorier. |
| Veckogräns | Sätt en veckogräns för en kategori. |
| Ta bort kategori | Recepten flyttas till kategorin Övrigt. |
| Veckoplan | Visa vecka utifrån år och veckonummer. |
| Planera måltid | Välj recept och datum. |
| Gränsvarning | Meddelande vid 80 % eller 100 % av veckogränsen. |
| Felaktig inmatning | Felmeddelande visas och måltiden sparas inte. |
| Inköpslista | Visa inköpslista för den valda veckan. |

---

## UML-klassdiagram

Klassdiagrammet visar programmets datamodeller, interface, repositories och tjänster samt hur de relaterar till varandra.

```mermaid
classDiagram
    class Recipe {
        +int Id
        +string Name
        +int Servings
        +int? ChefId
        +int? CategoryId
        +string? Note
        +List~Ingredient~ Ingredients
    }

    class Ingredient {
        +string Name
        +decimal Amount
        +string Unit
    }

    class Chef {
        +int Id
        +string FirstName
    }

    class Category {
        +int Id
        +string Name
        +int? WeeklyLimit
    }

    class PlannedMeal {
        +int Id
        +DateOnly Date
        +int RecipeId
    }

    class ShoppingListItem

    class IRecipeRepository {
        <<interface>>
    }

    class IMealPlanRepository {
        <<interface>>
    }

    class IWarningRepository {
        <<interface>>
    }

    class ICategoryService {
        <<interface>>
    }

    class IMealPlanService {
        <<interface>>
    }

    class IRecipeCalculator {
        <<interface>>
    }

    class ILimitObserver {
        <<interface>>
    }

    class MongoContext
    class MongoRecipeRepository
    class MongoCategoryRepository
    class MongoMealPlanRepository
    class MongoWarningRepository
    class CategoryService
    class MealPlanService
    class RecipeCalculator
    class RecipeBuilder
    class LimitWarningObserver
    class WeekHelper

    Recipe "1" *-- "0..*" Ingredient : innehåller
    Recipe "0..*" --> "0..1" Chef : skapad av
    Recipe "0..*" --> "0..1" Category : tillhör
    PlannedMeal "0..*" --> "1" Recipe : planerar

    MongoRecipeRepository ..|> IRecipeRepository : implementerar
    MongoCategoryRepository ..|> ICategoryRepository : implementerar
    MongoMealPlanRepository ..|> IMealPlanRepository : implementerar
    MongoWarningRepository ..|> IWarningRepository : implementerar

    MongoRecipeRepository --> MongoContext : använder
    MongoCategoryRepository --> MongoContext : använder
    MongoMealPlanRepository --> MongoContext : använder
    MongoWarningRepository --> MongoContext : använder

    CategoryService ..|> ICategoryService : implementerar
    MealPlanService ..|> IMealPlanService : implementerar
    RecipeCalculator ..|> IRecipeCalculator : implementerar
    LimitWarningObserver ..|> ILimitObserver : implementerar

    MealPlanService --> "0..*" ILimitObserver : meddelar
    MealPlanService --> WeekHelper : använder
    MealPlanService ..> ShoppingListItem : skapar
    RecipeBuilder ..> Recipe : bygger
    RecipeCalculator ..> Recipe : beräknar
```

### Förklaring av klassdiagrammet

En klass är en ritning för ett objekt. Den beskriver vilka egenskaper (fält) och metoder objektet har. En relation visar hur klasser hör ihop.

- **Komposition (`*--`)** betyder att delen inte finns utan helheten. En `Ingredient` ligger inbäddad i sitt `Recipe` och har inget eget Id.
- **Association (`-->`)** betyder att en klass känner till en annan. Ett recept pekar på sin kock och kategori med `ChefId` och `CategoryId`.
- **Realisering (`..|>`)** betyder att en klass uppfyller ett interface.
- **Beroende (`..>`)** visar att en klass använder en annan klass.

Diagrammet har tre delar:

1. **Datamodellerna:** Längst upp ligger datamodellerna, som är det som sparas.
2. **Interface:** I mitten ligger interface (`<<interface>>`), som fungerar som kontrakt mellan lagren.
3. **Implementeringar:** Längst ner ligger klasserna som utför arbetet.

Repository-interfacen står mellan tjänsterna och MongoDB. Tjänsterna (`CategoryService`, `MealPlanService`) känner bara till interfacen, så databasen kan bytas utan att affärslogiken behöver ändras.

`ILimitObserver` är ett eget interface för Observer-mönstret. `MealPlanService` meddelar alla observers när en måltid planeras, utan att veta vad de gör.

---

## Fält och data

Varje fält i modellen vi fick av beställaren är utvärderat, även de fält vi har tagit bort.

Beställaren sa att förnamn räcker för en kock, och ingen funktion behöver något annat.

### Principerna bakom valen

- **Dataminimering:** Vi sparar bara det programmet behöver. Därför har `Chef` bara `FirstName`.
- **Ändamålsbegränsning:** En uppgift ska bara användas till det den samlades in för. Kockens namn används bara för att visa vem som skapat receptet.
- **Känsliga personuppgifter (GDPR artikel 9):** Religion och liknande uppgifter har extra skydd och ska inte samlas in utan tydligt skäl. Receptprogrammet har inget sådant skäl.
- **Testdata:** Seeden använder påhittade namn och innehåller ingen riktig persondata.

### Fält från den ursprungliga modellen

| Modell | Fält | Behålls / tas bort | Motivering |
|---|---|---|---|
| Recipe | Id | Behålls | Behövs för att hitta, visa, planera och ta bort ett recept. |
| Recipe | Name | Behålls | Visas i listor, veckoplan och inköpslista. |
| Recipe | Servings | Behålls | Behövs för att räkna om mängderna till andra portioner. |
| Ingredient | Name | Behålls | Används för visning, sökning på ingrediens och gruppering i inköpslistan. |
| Ingredient | Amount | Behålls | Behövs för omräkning av portioner och summering. Sparas som Decimal128, annars hamnar den som text i MongoDB. |
| Ingredient | Unit | Behålls | Bara ingredienser med samma enhet summeras. 1 dl och 100 ml slås exempelvis inte ihop. |
| Chef | Id | Behålls | Kopplar receptet till kocken. |
| Chef | FirstName | Behålls | Visar vem som skapat receptet. Beställaren sa att förnamn räcker. |
| Chef | LastName | Tas bort | Ingen funktion använder det (dataminimering). |
| Chef | BirthDate | Tas bort | Ingen funktion använder det, och det gör personen identifierbar. |
| Chef | HairColor | Tas bort | Ingen funktion använder det. |
| Chef | HeightCm | Tas bort | Ingen funktion använder det. |
| Chef | Religion | Tas bort | Känslig personuppgift (artikel 9) utan någon funktion i programmet. |

### Fält vi har lagt till

| Modell | Fält | Motivering |
|---|---|---|
| Recipe | CategoryId | Beställningen kräver kategori. Bara Id:t sparas, själva Category-objektet fylls i vid läsning (`[BsonIgnore]`). |
| Recipe | ChefId | Kopplar receptet till kocken enligt samma princip som CategoryId. |
| Recipe | Note | Beställningen kräver en valfri anteckning. |
| Category | Id, Name | Kategorilistan med Övrigt som alltid finns kvar. |
| Category | WeeklyLimit | Högsta antal gånger per vecka. `null` betyder ingen gräns, och då ges inga varningar. |
| PlannedMeal | Id, Date, RecipeId | Visar vilket recept som är planerat vilken dag. Veckan räknas ut från datumet. Portioner sparas inte i den ursprungliga modellen, utan inköpslistan använder receptets mängder. |
| ShownWarning | ObjectId, CategoryId, WeekStart | Minns att 80 %-varningen redan visats för en kategori och vecka, så att den inte upprepas (önskemål 4). |

---

## Designmönster

| Mönster | Var i koden | Vilket problem det löser |
|---|---|---|
| Repository | `Services/I*Repository.cs` och `Data/Mongo*Repository.cs` | Håller all MongoDB-kod på ett ställe. Controllers och tjänster pratar bara med interface, så databasen kan bytas utan att logiken ändras. |
| Builder | `Services/RecipeBuilder.cs`, används i `RecipeFormModel.ToRecipe()` | Ett recept har många delar och flera är valfria. Buildern bygger det steg för steg och trimmar indata på ett ställe. |
| Observer | `Services/ILimitObserver.cs` och `LimitWarningObserver.cs`, anropas från `MealPlanService.PlanMeal` | Veckogränsens varningar ligger utanför planeringslogiken. MealPlanService meddelar observers utan att veta vad de gör, och varningen sparas i `shown_warnings` så att den bara visas en gång per kategori och vecka. |

Vi har dessutom Dependency Injection (alla delar registreras i `Program.cs`) och interface för alla repositories och tjänster, vilket uppfyller kravet på minst ett interface.

### Mönster vi valde bort

- **Factory:** Ett repository väljs i `Program.cs`, så en fabriksklass hade varit onödig.
- **Unit of Work:** MongoDB utan replica set klarar inte transaktioner, och varje repository sparar för sig.

---

## Refactoring-logg

### 1. Kockens fält rensades (dataminimering)

**Problem:** Modellen `Chef` kom från beställarens gamla Excel-ark och innehöll fält som ingen funktion använder, bland annat religion.

**Före:**

```csharp
public class Chef
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime BirthDate { get; set; }
    public string HairColor { get; set; }
    public int HeightCm { get; set; }
    public string Religion { get; set; }
}
```

**Efter:**

```csharp
public class Chef
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
}
```

**Vad vi ändrade:** Vi tog bort fälten ur modellen och ur formuläret (`Views/Chefs/Create.cshtml`), listan (`Index.cshtml`), demodatan och `SwedishDisplayNames`.

**Varför det blev bättre:** Databasen sparar inga onödiga personuppgifter, och modellen visar bara det programmet faktiskt använder.

### 2. Kategorierna flyttades från demodata till CategoryService och repository

**Problem:** `CategoryService` hade en hårdkodad lista som inte sparades, och `Add`, `Delete` och `SetWeeklyLimit` kastade `NotImplementedException`. Då kunde ingen gräns sättas, så varningarna kunde aldrig utlösas.

**Före:**

```csharp
public List<Category> GetAll() =>
[
    new Category { Id = 1, Name = "Frukost" },
    // ...
];

public void Add(string name) => throw new NotImplementedException();
public void Delete(int categoryId) => throw new NotImplementedException();
```

**Efter:**

```csharp
public void Delete(int categoryId)
{
    Category category = _categories.GetById(categoryId)
        ?? throw new ArgumentException("Kategorin hittades inte.");

    if (!category.CanBeDeleted())
    {
        throw new ArgumentException($"Kategorin \"{Category.DefaultOtherName}\" kan inte tas bort.");
    }

    Category other = _categories.GetDefaultOther()
        ?? throw new InvalidOperationException("Standardkategorin saknas i databasen.");

    // MongoDB saknar främmande nycklar, så recepten flyttas först och kategorin tas bort sist
    _categories.ReassignRecipesCategory(category.Id, other.Id);
    _categories.Delete(category.Id);
}
```

**Vad vi ändrade:** Reglerna ligger i `CategoryService` och databasarbetet i `MongoCategoryRepository`. Övrigt kan inte tas bort, och recepten flyttas dit i stället för att försvinna (önskemål 3).

**Varför det blev bättre:** Affärsreglerna och lagringen är separerade (SRP), kategorierna överlever en omstart, och regeln om Övrigt finns på ett ställe.

### 3. RecipeCalculator räknar på riktigt

**Problem:** Metoderna returnerade originalmängderna och formaterade alltid med två decimaler (`2,50 dl`), vilket bröt mot önskemål 1.

**Före:**

```csharp
public List<Ingredient> ScaleIngredients(Recipe recipe, int servings) => recipe.Ingredients;

public string FormatAmount(decimal amount, string unit) => $"{amount:F2} {unit}";
```

**Efter:**

```csharp
decimal factor = (decimal)servings / recipe.Servings;

return recipe.Ingredients
    .Select(i => new Ingredient
    {
        Name = i.Name,
        Amount = i.Amount * factor,
        Unit = i.Unit
    })
    .ToList();

// FormatAmount
string formatted = amount.ToString("0.##");
return string.IsNullOrWhiteSpace(unit) ? formatted : $"{formatted} {unit}";
```

**Vad vi ändrade:** Mängderna skalas med kvoten mellan önskade och receptets portioner, och formatet `0.##` tar bort onödiga nollor.

**Varför det blev bättre:** 2,5 dl för 4 portioner blir 1,25 dl för 2 portioner, och mängder visas som 1,5 dl i stället för 1,50 dl. Skalningen skapar nya `Ingredient`-objekt, så originalreceptet ändras inte.

### 4. ToRecipe använder RecipeBuilder

**Problem:** Formuläret skapade `Recipe` med en lång objektinitialiserare. När kategori, kock och anteckning lades till blev den svårläst, och det fanns inget ställe för trimning och valfria fält.

**Före:**

```csharp
public Recipe ToRecipe() => new()
{
    Name = Name.Trim(),
    Servings = Servings,
    Ingredients = Ingredients
        .Where(row => !row.IsEmpty)
        .Select(row => new Ingredient
        {
            Name = row.Name!.Trim(),
            Amount = row.Amount!.Value,
            Unit = row.Unit!.Trim()
        })
        .ToList(),
};
```

**Efter:**

```csharp
public Recipe ToRecipe()
{
    RecipeBuilder builder = new RecipeBuilder()
        .WithName(Name)
        .WithServings(Servings)
        .WithCategory(CategoryId)
        .WithChef(ChefId)
        .WithNote(Note);

    foreach (IngredientRow row in Ingredients.Where(r => !r.IsEmpty))
    {
        builder.WithIngredient(row.Name!, row.Amount!.Value, row.Unit!);
    }

    return builder.Build();
}
```

**Vad vi ändrade:** Uppbyggnaden flyttades till `RecipeBuilder`, som trimmar texter och gör anteckningen `null` när den är tom.

**Varför det blev bättre:** Varje del av receptet har ett eget steg, regler för trimning finns på ett ställe, och Builder-mönstret går att peka ut i koden.

---

## Granskning

- **Granskningsnotis:** `GRANSKNINGSNOTIS.md`
- **Testlogg och peer review:** `peer_review_log.md`

---

## AI-deklaration

| Verktyg | Vad användes det till | Vilka filer / delar | Vad ändrades efter granskning |
|---|---|---|---|
| Claude (kodkontrollen) | Kodgranskning med `KODKONTROLL_PROMPT.md` i startrepot. | Hela projektet. | Vi rättade de punkter vi höll med om och lät resten vara. |
| Claude (chatt) | Förklarade begrepp (MongoDB, decimal-attribut, Builder, Observer), föreslog kod och hjälpte med Git Bash-kommandon, Docker och pull requests. Skrev utkast till MongoContext, MongoRecipeRepository (inklusive seed), RecipeBuilder, rullgardinerna för kategori och kock i Create.cshtml och RecipesController, samt registreringarna i Program.cs. Hjälpte med UML, gränssnittsplan och texten i denna README. | `Data/MongoContext.cs`, `Data/MongoRecipeRepository.cs`, `Services/RecipeBuilder.cs`, `ViewModels/RecipeFormModel.cs`, `Controllers/RecipesController.cs`, `Views/Recipes/Create.cshtml`, `Program.cs`, `README.md`. | Vi byggde och körde allt mot en tom MongoDB, rättade fel som kompilatorn visade (till exempel `[BsonIgnore]` på fel fält) och testade veckogränsen för hand. Förslag som inte passade vår kod valde vi bort. |

Vi har själva avgjort designen (inbäddade ingredienser, `int` som Id, vilka fält som tas bort) och läst och testat all kod vi lämnar in.

---

