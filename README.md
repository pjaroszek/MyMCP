# My.MCP - Model Context Protocol Server w C# .NET 9

Implementacja serwera Model Context Protocol (MCP) w C# z .NET 9, zawierająca narzędzia matematyczne i funkcje powitania.

## 📋 Przegląd

Ten projekt zawiera dwa komponenty:

1. **My.MCP** - Serwer MCP udostępniający następujące narzędzia:
   - `add` - Dodawanie dwóch liczb
   - `subtract` - Odejmowanie dwóch liczb
   - `multiply` - Mnożenie dwóch liczb
   - `divide` - Dzielenie dwóch liczb
   - `greet` - Generowanie spersonalizowanego powitania

2. **My.MCP.Client** - Klient testowy demonstrujący komunikację z serwerem

## 🔧 Wymagania

- .NET 9 SDK lub nowsze
- Visual Studio Code (zalecane)
- Git (opcjonalnie)

## 🚀 Uruchomienie w VS Code

### 1. Otwórz projekt
```bash
code .
```

### 2. Zainstaluj rozszerzenia (opcjonalne)
- C# Dev Kit
- .NET Runtime Installer

### 3. Uruchomienie serwera MCP

Uruchom serwer za pomocą terminala VS Code (Ctrl + `):

```bash
cd My.MCP
dotnet run
```

Serwer będzie nasłuchiwać wiadomości MCP na stdin/stdout.

### 4. Uruchomienie klienta testowego

W osobnym terminale:

```bash
cd My.MCP.Client
dotnet run
```

Klient połączy się z serwerem i przetestuje wszystkie dostępne narzędzia.

## 📝 Zadania w VS Code

Możesz również używać Tasks w VS Code. Naciśnij `Ctrl+Shift+B` lub przejdź do Terminal > Run Task:

- **build** - Kompilacja projektu
- **run-server** - Uruchomienie serwera MCP
- **run-client** - Uruchomienie klienta testowego

## 🔌 Konfiguracja dla Claude/MCP Clients

Aby używać tego serwera z Claude lub innymi klientami MCP, dodaj konfigurację do `.vscode/settings.json`:

```json
{
  "mcpServers": {
    "my-mcp": {
      "type": "stdio",
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "${workspaceFolder}/My.MCP/My.MCP.csproj"
      ]
    }
  }
}
```

## 📦 Struktura projektu

```
MyMcp/
├── My.MCP/                 # Serwer MCP
│   ├── Program.cs          # Główna logika serwera
│   ├── My.MCP.csproj       # Plik projektu
│   └── bin/                # Skompilowane pliki
├── My.MCP.Client/          # Klient testowy
│   ├── Program.cs          # Logika klienta
│   ├── My.MCP.Client.csproj
│   └── bin/                # Skompilowane pliki
├── MyMcp.sln               # Solution file
└── README.md               # Ten plik
```

## 🛠️ Budowanie i testowanie

### Restore zależności
```bash
dotnet restore
```

### Budowanie
```bash
dotnet build
```

### Czyszczenie
```bash
dotnet clean
```

## 📚 Więcej informacji

- [Model Context Protocol Documentation](https://modelcontextprotocol.io/)
- [.NET 9 Documentation](https://learn.microsoft.com/en-us/dotnet/)
- [C# Language Reference](https://learn.microsoft.com/en-us/dotnet/csharp/)

## 📝 Licencja

MIT

## 👤 Autor

Projekt demo MCP Server w C#
