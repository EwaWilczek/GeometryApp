# System Zarządzania Zasobami - Resource Manager

## Opis projektu

System zarządzania zasobami (Resource Manager) to rozproszona aplikacja w C# umożliwiająca zarządzanie zasobami firmowymi (sprzęt, pomieszczenia, dane projektowe) oraz użytkownikami z różnymi rolami i uprawnieniami.

## Architektura

Aplikacja składa się z trzech głównych modułów:

### 1. ResourceManager.API
- **Technologia**: ASP.NET Core Web API
- **Port**: https://localhost:7001
- **Funkcje**:
  - REST API z kontrolerami CRUD dla użytkowników i zasobów
  - Baza danych SQLite z Entity Framework Core
  - Dokumentacja Swagger/OpenAPI
  - SignalR Hub do synchronizacji w czasie rzeczywistym

### 2. ResourceManager.UI
- **Technologia**: ASP.NET Core MVC
- **Port**: https://localhost:7002
- **Funkcje**:
  - Interfejs webowy do zarządzania zasobami
  - Formularze dodawania, edycji i usuwania
  - Integracja z SignalR (automatyczne odświeżanie)
  - Responsywny design (Bootstrap 5)

### 3. ResourceManager.Core
- **Technologia**: .NET Class Library
- **Funkcje**:
  - Wspólne modele danych (User, Resource)
  - Współdzielone interfejsy

### 4. ResourceManager.Tests
- **Technologia**: xUnit
- **Funkcje**:
  - Testy jednostkowe kontrolerów
  - Testy integracyjne z In-Memory Database

## Wymagania systemowe

- .NET 8.0 SDK lub nowszy
- Visual Studio 2022 (opcjonalnie)
- Windows 10/11
- Git

## Instalacja i uruchomienie

### Krok 1: Przywrócenie pakietów NuGet

Terminal
cd C:\Users\wilcz\Documents\ResourceManagementSystem
dotnet restore
`

### Krok 2: Budowanie projektu

Terminal
dotnet build
`

### Krok 3: Uruchomienie API

Otwórz **nowe** okno terminala:

Terminal
cd C:\Users\wilcz\Documents\ResourceManagementSystem\src\ResourceManager.API
dotnet run
`

API będzie dostępne pod adresem:
- https://localhost:7001/swagger - Dokumentacja Swagger
- https://localhost:7001/api - Endpointy API

### Krok 4: Uruchomienie UI

Otwórz **drugie** okno terminala:

Terminal
cd C:\Users\wilcz\Documents\ResourceManagementSystem\src\ResourceManager.UI
dotnet run
`

UI będzie dostępny pod adresem:
- https://localhost:7002

### Krok 5: Uruchomienie testów

Terminal
cd C:\Users\wilcz\Documents\ResourceManagementSystem
dotnet test
`

## Funkcjonalności

### Zarządzanie użytkownikami
- Dodawanie użytkowników z rolami (Admin, Manager, User)
- Edycja danych użytkowników
- Usuwanie użytkowników
- Lista wszystkich użytkowników

### Zarządzanie zasobami
- Dodawanie zasobów (Sprzęt, Pomieszczenia, Dane projektowe)
- Edycja zasobów
- Przypisywanie zasobów do użytkowników
- Oznaczanie dostępności zasobów
- Usuwanie zasobów

### Synchronizacja w czasie rzeczywistym
- Automatyczne odświeżanie danych przy zmianach
- SignalR WebSocket dla komunikacji real-time
- Powiadomienia o aktualizacjach zasobów i użytkowników

## Struktura bazy danych

### Tabela Users
- Id (int, klucz główny)
- Username (string)
- Email (string, unikalny)
- PasswordHash (string)
- Role (string)
- CreatedAt (DateTime)

### Tabela Resources
- Id (int, klucz główny)
- Name (string)
- Type (string)
- Description (string)
- IsAvailable (bool)
- AssignedToUserId (int?, klucz obcy)
- LastModified (DateTime)

## API Endpoints

### Users
- GET /api/users - Lista wszystkich użytkowników
- GET /api/users/{id} - Szczegóły użytkownika
- POST /api/users - Dodanie użytkownika
- PUT /api/users/{id} - Aktualizacja użytkownika
- DELETE /api/users/{id} - Usunięcie użytkownika

### Resources
- GET /api/resources - Lista wszystkich zasobów
- GET /api/resources/{id} - Szczegóły zasobu
- POST /api/resources - Dodanie zasobu
- PUT /api/resources/{id} - Aktualizacja zasobu
- DELETE /api/resources/{id} - Usunięcie zasobu

## Praca z Git

### Struktura gałęzi
- main - produkcyjna wersja
- develop - rozwojowa wersja
- eature/* - nowe funkcjonalności

### Konwencja commitów
- eat: - nowa funkcjonalność
- ix: - naprawa błędu
- 
efactor: - refaktoryzacja kodu
- docs: - dokumentacja
- 	est: - testy

Przykład:
Terminal
git add .
git commit -m "feat: dodanie kontrolera zasobów"
git push origin feature/nazwa-funkcji
`

## CI/CD

Projekt wykorzystuje GitHub Actions do automatycznego:
- Budowania projektu
- Uruchamiania testów
- Publikacji artefaktów

Workflow uruchamia się przy każdym push lub pull request do gałęzi main lub develop.

## Testowanie

Projekt zawiera testy jednostkowe dla:
- Kontrolerów Users (CRUD)
- Kontrolerów Resources (CRUD)
- Operacji bazodanowych

Uruchomienie testów:
Terminal
dotnet test --logger "console;verbosity=detailed"
`

## Technologie

- **Backend**: ASP.NET Core 8.0, Entity Framework Core, SignalR
- **Frontend**: ASP.NET Core MVC, Bootstrap 5, JavaScript
- **Baza danych**: SQLite
- **Testy**: xUnit, InMemory Database
- **CI/CD**: GitHub Actions
- **Dokumentacja API**: Swagger/OpenAPI

## Autor

Projekt studencki - System zarządzania zasobami
Data: 2025

## Licencja

Projekt edukacyjny
