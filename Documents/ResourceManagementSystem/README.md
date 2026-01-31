# Resource Management System
System zarządzania zasobami - Aplikacja rozproszona w C#

## Autor
[Ewa Wilczek]
Data: 31 stycznia 2026

## Opis projektu
Aplikacja rozproszona do zarządzania zasobami firmowymi, obejmująca:
- Zarządzanie użytkownikami (rejestracja, logowanie, role)
- Zarządzanie zasobami (sprzęt, pomieszczenia, dane projektowe)
- Synchronizację danych w czasie rzeczywistym (SignalR)
- RESTful API z dokumentacją Swagger

## Architektura
- **ResourceManager.API** - Backend REST API (ASP.NET Core)
- **ResourceManager.Core** - Wspólne modele i logika biznesowa
- **ResourceManager.Sync** - Moduł synchronizacji danych (SignalR)
- **ResourceManager.UI** - Interfejs webowy (ASP.NET Core MVC)
- **ResourceManager.Tests** - Testy jednostkowe (xUnit)

## Technologie
- .NET 8.0
- ASP.NET Core Web API
- Entity Framework Core
- SignalR
- SQLite (baza danych)
- xUnit (testy)
- Swagger/OpenAPI

## Instalacja i uruchomienie

### Wymagania
- Visual Studio 2022
- .NET 8.0 SDK

### Krok 1: Sklonuj repozytorium
```
git clone <url-repozytorium>
cd ResourceManagementSystem
```

### Krok 2: Otwórz w Visual Studio
Otwórz plik ResourceManagementSystem.sln w Visual Studio 2022

### Krok 3: Uruchom migracje bazy danych
Otwórz Package Manager Console i wykonaj:
```
Update-Database
```

### Krok 4: Uruchom projekty
1. Ustaw Multiple Startup Projects (API i UI)
2. Naciśnij F5 lub Start

### Domyślne porty
- API: https://localhost:7001
- UI: https://localhost:7002
- Swagger: https://localhost:7001/swagger

## Funkcjonalności

### 1. Zarządzanie użytkownikami
- Rejestracja nowych użytkowników
- Logowanie
- Przydzielanie ról (Admin, Manager, User)
- Lista użytkowników

### 2. Zarządzanie zasobami
- Dodawanie nowych zasobów
- Edycja i usuwanie zasobów
- Przypisywanie zasobów do użytkowników
- Monitorowanie dostępności

### 3. Synchronizacja w czasie rzeczywistym
- Automatyczne powiadomienia o zmianach
- SignalR Hub dla komunikacji
- Aktualizacja danych bez odświeżania strony

## API Endpoints

### Users
- GET /api/users - Lista użytkowników
- GET /api/users/{id} - Szczegóły użytkownika
- POST /api/users - Tworzenie użytkownika
- PUT /api/users/{id} - Aktualizacja użytkownika
- DELETE /api/users/{id} - Usunięcie użytkownika

### Resources
- GET /api/resources - Lista zasobów
- GET /api/resources/{id} - Szczegóły zasobu
- POST /api/resources - Tworzenie zasobu
- PUT /api/resources/{id} - Aktualizacja zasobu
- DELETE /api/resources/{id} - Usunięcie zasobu

## Testowanie
Uruchom testy w Visual Studio:
```
Test > Run All Tests
```

Lub z konsoli:
```
dotnet test
```

## Git Workflow

### Gałęzie
- main - stabilna wersja produkcyjna
- develop - gałąź rozwojowa
- feature/* - nowe funkcjonalności

### Konwencja commitów
- feat: nowa funkcjonalność
- fix: poprawka błędu
- refactor: refaktoryzacja kodu
- docs: dokumentacja
- test: testy

Przykład:
```
git commit -m \"feat: dodanie kontrolera użytkowników\"
```

## CI/CD
Projekt wykorzystuje GitHub Actions do automatycznego:
- Budowania projektu
- Uruchamiania testów
- Walidacji kodu

## Struktura bazy danych

### Tabela Users
- Id (int, PK)
- Username (string)
- Email (string, unique)
- PasswordHash (string)
- Role (string)
- CreatedAt (datetime)

### Tabela Resources
- Id (int, PK)
- Name (string)
- Type (string)
- Description (string)
- IsAvailable (bool)
- AssignedToUserId (int, FK)
- LastModified (datetime)

## Troubleshooting

### Problem: Baza danych nie istnieje
Rozwiązanie: Uruchom Update-Database w Package Manager Console

### Problem: Port zajęty
Rozwiązanie: Zmień porty w launchSettings.json

### Problem: SignalR nie działa
Rozwiązanie: Sprawdź czy CORS jest poprawnie skonfigurowany
