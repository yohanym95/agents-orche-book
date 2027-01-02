using System.Diagnostics;
using Microsoft.Extensions.AI;

namespace AgentMiddleware101.Middlewares;

public static class ChatLoggingMiddleware
{
    public static async Task<ChatResponse> InvokeAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options,
        IChatClient innerChatClient,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        Console.WriteLine();
        Console.WriteLine("[CHAT CLIENT MIDDLEWARE]");

        Console.WriteLine(
            "Sending request to Ollama...");

        Console.WriteLine(
            $"Message count: {messages.Count()}");

        try
        {
            var response =
                await innerChatClient.GetResponseAsync(
                    messages,
                    options,
                    cancellationToken);

            Console.WriteLine(
                "Response received from Ollama.");

            Console.WriteLine(
                $"Model response: {response}");

            return response;
        }
        finally
        {
            stopwatch.Stop();

            Console.WriteLine(
                $"Model execution time: " +
                $"{stopwatch.ElapsedMilliseconds} ms");
        }
    }
}
