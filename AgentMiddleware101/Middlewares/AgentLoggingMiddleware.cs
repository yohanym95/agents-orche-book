

using System.Diagnostics;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace AgentMiddleware101.Middlewares;

public static class AgentLoggingMiddleware
{
    public static async Task<AgentResponse> InvokeAsync(
        IEnumerable<ChatMessage> messages,
        AgentSession? session,
        AgentRunOptions? options,
        AIAgent innerAgent,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        Console.WriteLine();
        Console.WriteLine("[AGENT MIDDLEWARE]");
        Console.WriteLine("Agent execution started.");

        try
        {
            // Before agent execution
            foreach (var message in messages)
            {
                Console.WriteLine(
                    $"Input: {message.Text}");
            }

            // Continue to the actual agent
            var response = await innerAgent.RunAsync(
                messages,
                session,
                options,
                cancellationToken);

            // After agent execution
            Console.WriteLine("Agent execution completed.");

            Console.WriteLine(
                $"Response: {response}");

            return response;
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"Agent execution failed: {ex.Message}");

            throw;
        }
        finally
        {
            stopwatch.Stop();

            Console.WriteLine(
                $"Execution time: {stopwatch.ElapsedMilliseconds} ms");
        }
    }
}
