using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// Create a client transport for stdio
var clientTransport = new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "My.MCP.Client",
    Command = "dotnet",
    Arguments = ["run", "--project", "../My.MCP/My.MCP.csproj"],
});

try
{
    // Create and initialize the client
    await using var mcpClient = await McpClient.CreateAsync(clientTransport);

    Console.WriteLine("✅ Connected to My.MCP server\n");

    // List available tools
    var tools = await mcpClient.ListToolsAsync();
    Console.WriteLine($"📋 Available tools ({tools.Count}):");
    foreach (var tool in tools)
    {
        Console.WriteLine($"  • {tool.Name}: {tool.Description}");
    }
    Console.WriteLine();

    // Test math tools
    Console.WriteLine("🧮 Testing Math Tools:");
    Console.WriteLine("─────────────────────");

    // Test Add
    Console.WriteLine("\n1️⃣  Testing 'add' tool: 5 + 3");
    var addResult = await mcpClient.CallToolAsync("add", new Dictionary<string, object?>
    {
        { "a", 5.0 },
        { "b", 3.0 }
    });
    Console.WriteLine($"   Result: {GetResultText(addResult)}");

    // Test Subtract
    Console.WriteLine("\n2️⃣  Testing 'subtract' tool: 10 - 4");
    var subtractResult = await mcpClient.CallToolAsync("subtract", new Dictionary<string, object?>
    {
        { "a", 10.0 },
        { "b", 4.0 }
    });
    Console.WriteLine($"   Result: {GetResultText(subtractResult)}");

    // Test Multiply
    Console.WriteLine("\n3️⃣  Testing 'multiply' tool: 7 * 6");
    var multiplyResult = await mcpClient.CallToolAsync("multiply", new Dictionary<string, object?>
    {
        { "a", 7.0 },
        { "b", 6.0 }
    });
    Console.WriteLine($"   Result: {GetResultText(multiplyResult)}");

    // Test Divide
    Console.WriteLine("\n4️⃣  Testing 'divide' tool: 20 / 5");
    var divideResult = await mcpClient.CallToolAsync("divide", new Dictionary<string, object?>
    {
        { "a", 20.0 },
        { "b", 5.0 }
    });
    Console.WriteLine($"   Result: {GetResultText(divideResult)}");

    // Test Greeting tools
    Console.WriteLine("\n\n👋 Testing Greeting Tools:");
    Console.WriteLine("────────────────────────");

    // Test Greet
    Console.WriteLine("\n1️⃣  Testing 'greet' tool with 'Alice'");
    var greetResult = await mcpClient.CallToolAsync("greet", new Dictionary<string, object?>
    {
        { "name", "Alice" }
    });
    Console.WriteLine($"   Result: {GetResultText(greetResult)}");

    // Test FormalGreet
    Console.WriteLine("\n2️⃣  Testing 'formalGreet' tool with 'Bob'");
    var formalGreetResult = await mcpClient.CallToolAsync("formal_greet", new Dictionary<string, object?>
    {
        { "name", "Bob" }
    });
    Console.WriteLine($"   Result: {GetResultText(formalGreetResult)}");

    // Test error handling (divide by zero)
    Console.WriteLine("\n\n⚠️  Testing Error Handling:");
    Console.WriteLine("──────────────────────────");
    Console.WriteLine("\n1️⃣  Testing 'divide' with zero: 10 / 0");
    try
    {
        var errorResult = await mcpClient.CallToolAsync("divide", new Dictionary<string, object?>
        {
            { "a", 10.0 },
            { "b", 0.0 }
        });
        Console.WriteLine($"   Result: {GetResultText(errorResult)}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"   ❌ Error (as expected): {ex.Message}");
    }

    Console.WriteLine("\n\n✨ All tests completed successfully!");
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Error: {ex.Message}");
    Console.WriteLine($"Details: {ex}");
}

string GetResultText(CallToolResult result)
{
    if (result.IsError == true)
        return $"Error: {string.Join(", ", result.Content.Select(c => c.ToString()))}";
    
    var text = result.Content
        .OfType<TextContentBlock>()
        .FirstOrDefault()
        ?.Text;
    
    return text ?? "No result";
}
