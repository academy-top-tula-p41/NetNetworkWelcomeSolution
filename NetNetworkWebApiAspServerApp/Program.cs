
using NetNetworkWebApiAspServerApp;

int globalId = 0;

List<Employee> employees = new()
{
    new(){ Id = ++globalId, Name = "Sammy", BirthDate = new(1996, 6, 11) },
    new(){ Id = ++globalId, Name = "Bobby", BirthDate = new(1988, 11, 4) },
    new(){ Id = ++globalId, Name = "Mikky", BirthDate = new(2001, 3, 21) },
};

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/api/employees", () => employees);

app.MapGet("/api/employees/{id}", (int id) =>
{
    Employee? employee = employees.FirstOrDefault(e => e.Id == id);

    if (employee is null)
        return Results.NotFound(new { Message = "Employee not found" });

    return Results.Json(employee);
});

app.MapPost("/api/employees", (Employee employee) =>
{
    employee.Id = ++globalId;
    employees.Add(employee);
    return Results.Json(employee);
});

app.MapPut("/api/employees", (Employee employeeClient) =>
{
    Employee? employee = employees.FirstOrDefault(e => e.Id == employeeClient.Id);

    if (employee is null)
        return Results.NotFound(new { Message = "Employee not found" });

    employee.Name = employeeClient.Name;
    employee.BirthDate = employeeClient.BirthDate;
    employee.Salary = employeeClient.Salary;

    return Results.Json(employee);
});

app.MapDelete("/api/employees/{id}", (int id) =>
{
    Employee? employee = employees.FirstOrDefault(e => e.Id == id);

    if (employee is null)
        return Results.NotFound(new { Message = "Employee not found" });

    employees.Remove(employee);
    return Results.Json(employee);
});

app.Run();
