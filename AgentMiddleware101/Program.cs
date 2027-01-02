using AgentMiddleware101.Middlewares;
using AgentMiddleware101.Tools;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;

IChatClient chatClient = new OllamaApiClient(
    new Uri("http://localhost:11434"),
    "llama3.2");

var employeeTools = new EmployeeTools();


IChatClient middlewareChatClient = chatClient
    .AsBuilder()
    .Use(
        getResponseFunc:
            ChatLoggingMiddleware.InvokeAsync,
        getStreamingResponseFunc: null)
    .Build();


AIAgent baseAgent = middlewareChatClient.AsAIAgent(
    name: "EmployeeAssistant",
    instructions: """
        You are an employee information assistant.

        When the user asks about an employee,
        use the GetEmployeeDetails function.

        Never invent employee information.
        """,
    tools:
    [
        AIFunctionFactory.Create(
            employeeTools.GetEmployeeDetails)
    ]);


AIAgent agent = baseAgent
    .AsBuilder()

    // Intercept complete agent execution
    .Use(
        runFunc: AgentLoggingMiddleware.InvokeAsync,
        runStreamingFunc: null)

    // Intercept function calls
    .Use(FunctionLoggingMiddleware.InvokeAsync)

    .Build();


Console.WriteLine("Employee Assistant Started");

Console.WriteLine(
    "Ask something about an employee:");

var userInput = Console.ReadLine();

if (!string.IsNullOrWhiteSpace(userInput))
{
    var response = await agent.RunAsync(userInput);

    Console.WriteLine();
    Console.WriteLine("FINAL RESPONSE");
    Console.WriteLine(response);
}