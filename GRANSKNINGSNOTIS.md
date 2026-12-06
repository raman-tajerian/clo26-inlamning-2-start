# Granskningsnotis (F4)

**Grupp:** Hells Kitchen (Raman Tajerian och Martin Bäcklund)
**Datum:** 2026-12-06

---

## Vilket område?

> Klassen `Services/LimitWarningObserver.cs`, metoden `OnCategoryUsed`, och hur den hänger ihop med `PlanMeal` i `Services/MealPlanService.cs`.

```csharp
if (percent >= WarningPercent && !_warnings.HasBeenWarned(category.Id, monday))
{
    _warnings.MarkAsWarned(category.Id, monday);
    return $"{category.Name} är på {WarningPercent} % av gränsen";
}
```

## Vad är svagt?

> SRP: `OnCategoryUsed` gör tre saker: räknar ut procent, avgör om en varning ska visas, och sparar i databasen att varningen visats. Den bygger också texten som användaren ser. En observer borde bara reagera på händelsen, inte både fatta beslut och skriva till databasen.

> DRY: Regeln "gränsen är nådd" finns på två ställen. `PlanMeal` stoppar när `countBefore >= limit`, och observern varnar när `percent >= 100`. Ändrar vi regeln i den ena måste vi komma ihåg den andra.

> Testbarhet: Metoden kan inte testas utan en `IWarningRepository`, eftersom beslutet och sparandet sitter ihop. Ett test av "ger 80 % en varning?" måste alltså också hantera databasen.

## Vad skulle behöva ändras?

1. Flytta uträkningen till en egen ren metod, till exempel `LimitLevel GetLevel(int count, int limit)`, som returnerar `None`, `Warning` eller `Full`. Den behöver ingen databas och är lätt att testa.
2. Låt både `PlanMeal` och observern använda `GetLevel`, så att gränsregeln bara finns på ett ställe.
3. Låt observern bara anropa `GetLevel` och `IWarningRepository`, och flytta texterna till en egen metod eller konstanter.
4. Skriv ett enkelt test för `GetLevel` med 3 av 5, 4 av 5 och 5 av 5.
5. Testa i appen att varningen vid 80 % fortfarande bara visas en gång per kategori och vecka.

## Varför har ni inte ändrat det än?

> Tidsbrist och risk. Observern fungerar och är testad i appen, och varningarna har redan slutat fungera en gång när registreringen i `Program.cs` försvann (P5 i `peer_review_log.md`). Vi ville inte riskera att bryta dem igen precis före inlämningen. Klassen är liten, så svagheten märks inte än men den växer om fler regler läggs till.