using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace AgentMiddleware101.Middlewares;

public static class FunctionLoggingMiddleware
{
    public static async ValueTask<object?> InvokeAsync(
        AIAgent agent,
        FunctionInvocationContext context,
        Func<
            FunctionInvocationContext,
            CancellationToken,
            ValueTask<object?>> next,
        CancellationToken cancellationToken)
    {
        Console.WriteLine();
        Console.WriteLine("[FUNCTION MIDDLEWARE]");

        Console.WriteLine(
            $"Function: {context.Function.Name}");

        Console.WriteLine(
            $"Arguments: {context.Arguments}");

        // Example security validation
        if (context.Function.Name == "GetEmployeeDetails"
            && context.Arguments.TryGetValue(
                "employeeId", out var employeeId))
        {
            if (!int.TryParse(
                    employeeId?.ToString(),
                    out var id) || id <= 0)
            {
                throw new InvalidOperationException(
                    "Invalid employee ID.");
            }
        }

        // Allow actual function execution
        var result = await next(
            context,
            cancellationToken);

        Console.WriteLine(
            $"Function result: {result}");

        return result;
    }
}