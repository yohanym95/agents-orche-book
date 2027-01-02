
using System.ComponentModel;

namespace AgentMiddleware101.Tools;

public class EmployeeTools
{
    [Description("Find an employee using their employee ID.")]
    public string GetEmployeeDetails(
        [Description("The employee ID")]
        int employeeId)
    {
        Console.WriteLine(
            $"[TOOL] Looking up employee {employeeId}");

        if (employeeId == 101)
        {
            return """
            {
                "id": 101,
                "name": "John Smith",
                "department": "Engineering",
                "position": "Software Engineer"
            }
            """;
        }

        return "Employee not found.";
    }
}
