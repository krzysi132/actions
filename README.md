# MyApp

## Continuous Integration

- **Projekt:** `src/MyApp/MyApp.csproj`
- **Testy:** `tests/MyApp.Tests/MyApp.Tests.csproj`
- **Wersja .NET:** 10.0.x
- **Zdarzenia:** ręcznie (`workflow_dispatch`), push do `main`, pull request do `main`

### Kontrole

- `format` – sprawdza formatowanie (`dotnet format --verify-no-changes`)
- `build` – restore, kompilacja i uruchomienie aplikacji
- `test` – testy xUnit, startuje dopiero po sukcesie `build`

Wszystkie trzy kontrole są wymagane do merge'a do `main`.
Nowy push anuluje starsze, trwające uruchomienie dla tej samej gałęzi lub PR-a.

### Wyniki testów

- **Artefakt:** `test-results` (plik `test-results.trx`)
- **Retencja:** 7 dni
- Artefakt powstaje także wtedy, gdy testy się nie powiodą.

### Logi

Zakładka **Actions** → workflow **CI** → wybrane uruchomienie → job → krok.
Artefakt jest na dole strony uruchomienia, w sekcji **Artifacts**.
