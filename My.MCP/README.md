# My.MCP - C# Model Context Protocol Server

A simple MCP server implementation in C# with .NET 9.

## Overview

This MCP server exposes the following tools:

- **add** - Add two numbers together
- **greet** - Generate a personalized greeting message

## Prerequisites

- .NET 9 SDK
- Visual Studio Code (optional)

## Installation

1. Navigate to the project directory:
   ```bash
   cd My.MCP
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

## Running the Server

Run the server using stdio transport:

```bash
dotnet run
```

The server will start and listen for MCP protocol messages on stdin/stdout.

## Configuration

The server can be configured in `.vscode/mcp.json` for use with Claude or other MCP clients.

Example configuration:
```json
{
  "servers": {
    "my-mcp": {
      "type": "stdio",
      "command": "dotnet",
      "args": ["run", "--project", "My.MCP.csproj"]
    }
  }
}
```

## Building

```bash
dotnet build
```

## Publishing

To create a self-contained executable:

```bash
dotnet publish -c Release -o ./publish
```

## License

MIT
