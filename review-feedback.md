# Peer review

**Reviewed by:** David Billfeldt
**Approved by:** Hells Kitchen (Raman Tajerian och Martin Bäcklund)
**Granskad grupp:** Hells Kitchen (Raman Tajerian och Martin Bäcklund)

## Styrkor (tre, med exempel från koden)

1. **Projektet bygger rent.** `dotnet build` ger 0 fel och 0 varningar. `MongoContext` samlar databasinställningarna på ett ställe och ger ett tydligt meddelande om `DB_CONNECTION` saknas. Snyggt!
2. **Veckoplanen och inköpslistan fungerar fint.** En måltid på söndagen hamnar i rätt vecka, och inköpslistan summerar ingredienserna på ett tydligt sätt. Kommentarerna är på svenska och förklarar varför, vilket gör koden lätt att följa.
3. **Observer-mönstret är bra gjort.** `MealPlanService` meddelar `LimitWarningObserver`, och 80 %-varningen visas bara en gång per vecka. Ni har också en tydlig git-historik med små commits och pull requests.

## Förbättringsförslag (tre, med konkret förslag)

1. **Lägga till recept.** När jag försökte spara ett nytt recept fick jag "Välj en kategori" och "Välj en kock", men formuläret har inga fält för dem. Förslag: lägg till två rullistor för kategori och kock i formuläret.
   **Åtgärdat:** Rullistor för kategori och kock lades till i skapavyn (`Views/Recipes/Create.cshtml`) och kopplades via formulär, controller och `RecipeBuilder`.
2. **Kategorier.** Att lägga till en kategori eller sätta en gräns per vecka visar "Inte implementerat ännu", eftersom `CategoryService` fortfarande är startkoden. Förslag: spara kategorierna i databasen och bygg `Add`, `Delete` och `SetWeeklyLimit`. Då börjar även er varning att synas.
   **Åtgärdat:** `ICategoryRepository` och `MongoCategoryRepository` skapades med seed av standardkategorier (inklusive `Övrigt`) och flytt av recept vid borttagning, och `CategoryService` uppdaterades så att `Add`, `Delete` och `SetWeeklyLimit` sparas i databasen och triggar varningar.
3. **En liten städning i `Program.cs`.** På rad 11 läses `DB_CONNECTION` in till variabeln `connectionString`, men den används aldrig, eftersom `MongoContext` redan läser den själv. Förslag: ta bort raden, så blir det tydligt att anslutningen bara hanteras på ett ställe.
   **Åtgärdat:** Den oanvända lokala variabeln `connectionString` togs bort eftersom `MongoContext` redan hämtar `DB_CONNECTION` själv.

## Beslut

- [x] Godkänd
- [ ] Ändring begärd (punktlista ovan)
