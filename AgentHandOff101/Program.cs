
using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using OllamaSharp;

IChatClient chatClient = new OllamaApiClient(
    new Uri("http://localhost:11434"),
    "llama3.2");

// ------------------------------------------
// Travel Agent
// ------------------------------------------

ChatClientAgent travelAgent = chatClient.AsAIAgent(
    new ChatClientAgentOptions
    {
        Id = "travel-agent",
        Name = "travel_agent",
        Description = "Specialist agent for traveling questions",

        ChatOptions = new()
        {
            Instructions = """
                You are an experienced travel assistant.

                Your responsibility is to answer travel-related questions.

                When answering:
                - Understand what the user is asking.
                - Provide clear and detailed explanations.
                - Include practical suggestions and examples.
                - Break down estimated costs when relevant.
                - Explain important travel requirements.
                - Ask follow-up questions when necessary.

                Always answer the user's question directly.

                You do not have access to external functions or APIs.
                Do not invent function calls.
                Do not generate JSON instead of answering.
                """
        }
    });

// ------------------------------------------
// Finance Agent
// ------------------------------------------

ChatClientAgent financeAgent = chatClient.AsAIAgent(
    new ChatClientAgentOptions
    {
        Id = "finance-agent",
        Name = "finance_agent",
        Description = "Specialist agent for financial questions",

        ChatOptions = new()
        {
            Instructions = """
                You are a finance assistant.

                Help users calculate expenses,
                estimate budgets and manage travel costs.

                Explain calculations clearly.
                Show the calculation steps.
                Provide practical examples.

                Always answer in normal conversational text.
                Do not invent function calls.
                Do not generate JSON instead of answering.
                """
        }
    });

// ------------------------------------------
// Triage Agent
// ------------------------------------------

ChatClientAgent triageAgent = chatClient.AsAIAgent(
    new ChatClientAgentOptions
    {
        Id = "triage-agent",
        Name = "triage_agent",
        Description = "Routes messages to the appropriate specialist agent",

        ChatOptions = new()
        {
            Instructions = """
                You are a triage assistant responsible for routing user requests.

                You have access to the following specialist agents:

                1. travel_agent:
                   Handles travel-related questions, trip planning,
                   destination suggestions and travel requirements.

                2. finance_agent:
                   Handles financial questions, expense calculations,
                   budget estimation and travel cost calculations.

                Analyze the user's request and select the most appropriate
                specialist agent.

                You MUST hand off the request to the selected specialist agent.

                Do not answer the user's question yourself.
                Do not generate JSON responses.
                """
        }
    });

// ------------------------------------------
// Create Handoff Workflow
// ------------------------------------------

var workflow = AgentWorkflowBuilder
    .CreateHandoffBuilderWith(triageAgent)
    .WithHandoffs(triageAgent, [financeAgent, travelAgent])
    .WithHandoffs([financeAgent, travelAgent], triageAgent)
    .Build();

// ------------------------------------------
// Conversation History
// ------------------------------------------

var messages = new List<ChatMessage>();

while (true)
{
    Console.Write("\nYou: ");

    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
        continue;

    if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;

    messages.Add(new ChatMessage(ChatRole.User, input));

    await using var run =
        await InProcessExecution.RunStreamingAsync(
            workflow, messages);

    await run.TrySendMessageAsync(
        new TurnToken(emitEvents: true));

    string? lastExecutorId = null;

    List<ChatMessage> newMessages = new();

    // ------------------------------------------
    // Monitor Workflow Events
    // ------------------------------------------

    await foreach (var evt in run.WatchStreamAsync())
    {
        if (evt is AgentResponseUpdateEvent update)
        {
            if (update.ExecutorId != lastExecutorId)
            {
                lastExecutorId = update.ExecutorId;

                Console.WriteLine();
                Console.WriteLine($"[{update.ExecutorId}]");
            }

            // Display response text
            Console.Write(update.Update.Text);

            // Inspect function calls
            foreach (var call in update.Update.Contents
                .OfType<FunctionCallContent>())
            {
                Console.WriteLine();

                Console.WriteLine(
                    $"[Function Call: {call.Name}]");

                Console.WriteLine(
                    JsonSerializer.Serialize(call.Arguments));
            }
        }
        else if (evt is WorkflowOutputEvent outputEvt)
        {
            Console.WriteLine();

            newMessages =
                outputEvt.As<List<ChatMessage>>()!;

            break;
        }
        else if (evt is WorkflowErrorEvent workflowError)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine(
                workflowError.Exception?.ToString()
                ?? "Unknown workflow error occurred.");

            Console.ResetColor();
        }
        else if (evt is ExecutorFailedEvent executorFailed)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine(
                $"Executor failed: {executorFailed.ExecutorId}");

            Console.WriteLine(executorFailed.Data);

            Console.ResetColor();
        }
    }

    // Update conversation history
    messages.AddRange(newMessages.Skip(messages.Count));
}
