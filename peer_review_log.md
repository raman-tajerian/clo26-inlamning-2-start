# Peer review-logg

> Den här filen ligger i **gruppens** repo och uppdateras under hela testningen och granskningen.
> Allt som krånglar ska in här, även det som verkar litet: glitchar, quirks, buggar, verktygsproblem och allt som tog tid att lösa.
> Den som hittar något skriver in det. Den som fixar det skriver in hur det lösts. Ingen fix är klar förrän den står här.

---

## Granskning

| Fält | Värde |
|------|-------|
| Granskad grupp (ni) | |
| Granskare (grupp, personer) | |
| Datum för granskningen | |
| Granskaren har bjudits in som medarbetare (ja/nej) | |
| Granskningen klar och godkänd av den granskade gruppen (ja/nej, datum) | |

**Regel:** en annan grupp måste granska det slutliga resultatet. Två grupper får inte granska varandra.

---

## Ärenden

Ett ärende per problem. Ett nytt ärende för varje nytt problem. Numrera i ordning: `P1`, `P2`, `P3` och så vidare.

| ID | Datum | Typ | Vem hittade | Vad hände (steg för steg) | Förväntat | Status | Hur löstes det |
|----|-------|-----|-------------|---------------------------|-----------|--------|----------------|
| P1 | 2026-11-27 | bugg | Martin | Fält togs bort ur `Chef`. Seed och vyer använde fortfarande fälten, så bygget misslyckades. | Projektet bygger. | löst | Tog bort referenserna i seed och vyer i en egen branch. Raman granskade i en pull request (PR #26). |
| P2 | 2026-11-27 | krångel | Martin | Skapade en PR. GitHub valde Marcus originalrepo som base, så PR:en hamnade där. | PR mot gruppens fork. | löst | Stängde PR:en direkt. Skapade en ny via compare-sidan på forken, med rätt base-repo. |
| P3 | 2026-11-29 | krångel | Martin | Commitade direkt till `main`. Det bryter mot vår regel om branch och PR. | All kod går via branch och PR. | accepterat | Historiken skrivs inte om. Vi skapar alltid en branch först. |
| P4 | 2026-12-03 | krångel | Martin | En PR skapades ännu en gång mot Marcus repo. | PR mot gruppens fork. | löst | Stängde PR:en direkt och skapade en ny mot vår egen fork. |
| P5 | 2026-12-04 | bugg | Martin | Varningarna vid 80 % och 100 % slutade visas. | Varning vid 80 % och 100 %. | löst | Registrerade dem igen i `Program.cs`, PR #34. |
| P6 | 2026-12-04 | quirk | Martin | Testraden `CategoryId = 4, //Test` låg kvar i `InMemoryRecipeRepository`. | Ingen testkod i main. | löst | Tog bort raden i en commit, PR #34. |

**Typer:**
- **Glitch:** något som bara händer ibland.
- **Quirk:** något som fungerar men oväntat, eller som inte borde vara så.
- **Bugg:** något som är fel enligt kraven.
- **Krångel:** verktyg, installation, inloggning, Git, databas, miljö. Även sådant som inte är kodens fel men tog tid.


---

## Detaljer per ärende

Kopiera blocket nedan för varje ärende. Fyll i så mycket som ni kan. Ett kort svar är bättre än ingen logg.

### P1: rubrik

- **Typ:**
- **Hittad av:**
- **Datum:**
- **Steg för att återskapa:**
- **Förväntat:**
- **Faktiskt:**
- **Fel-meddelande (om något):**
- **Orsak (om ni vet den):**
- **Åtgärd:** vad ni ändrade, och i vilken commit (hash eller länk).
- **Verifierad av:** vem som kontrollerade att det fungerar, och hur.
- **Status:** öppen / löst / accepterat (och varför, om accepterat).

---

## Sammanfattning

- Antal ärenden totalt: 6
- Antal lösta: 6
- Antal accepterade (kvar, med motivering):
- Vad tog längst tid, och vad skulle ni göra annorlunda nästa gång: Mest tig gick till Git och Github: PR mot fel repo och branchbyten. Nästa gång bör vi alltid skapa en branch först. Sen extra viktigt för Martin blir att kolla en extra gång vilket repo han kör en PR mot.