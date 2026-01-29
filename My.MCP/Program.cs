using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System.ComponentModel;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<MathTools>()
    .WithTools<GreetingTools>();

builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Information;
});

await builder.Build().RunAsync();

// Math tools
[McpServerToolType]
file class MathTools
{
    [McpServerTool, Description("Add two numbers together")]
    public static double Add(
        [Description("First number")] double a,
        [Description("Second number")] double b)
    {
        return a + b;
    }

    [McpServerTool, Description("Subtract two numbers")]
    public static double Subtract(
        [Description("First number")] double a,
        [Description("Second number")] double b)
    {
        return a - b;
    }

    [McpServerTool, Description("Multiply two numbers")]
    public static double Multiply(
        [Description("First number")] double a,
        [Description("Second number")] double b)
    {
        return a * b;
    }

    [McpServerTool, Description("Divide two numbers")]
    public static double Divide(
        [Description("First number")] double a,
        [Description("Second number")] double b)
    {
        if (b == 0)
            throw new ArgumentException("Cannot divide by zero");
        return a / b;
    }
}

// Greeting tools
[McpServerToolType]
file class GreetingTools
{
    [McpServerTool, Description("Generate a personalized greeting")]
    public static string Greet([Description("Name to greet")] string name)
    {
        return $"Hello, {name}! Welcome to My.MCP server.";
    }

    [McpServerTool, Description("Generate a formal greeting")]
    public static string FormalGreet([Description("Name to greet")] string name)
    {
        return $"Good day, {name}. It is a pleasure to meet you.";
    }
}
