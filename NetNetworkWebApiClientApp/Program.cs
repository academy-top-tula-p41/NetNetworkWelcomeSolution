// Web Api Client

using NetNetworkDataLibrary;
using Spectre.Console;
using System.Net;
using System.Net.Http.Json;


string localUri = $"https://localhost:7073/api/employees";
using HttpClient client = new();

string[] menu = new string[]
{
    "Show All Employees", // 0 
    "Show One Employee",  // 1
    "Add New Employee",   // 2
    "Update Employee",    // 3
    "Delete Employee",    // 4
    "Exit"                // 5
};

while(true)
{
    AnsiConsole.Clear();
    var menuPrompt = new SelectionPrompt<string>()
        .Title("Main Menu")
        .AddChoices(menu);
    var selectedItem = AnsiConsole.Prompt(menuPrompt);

    if (selectedItem.ToLower() == "exit")
        break;
    
    List<Employee>? employees = null;
    switch(selectedItem)
    {
        case "Show All Employees":
            employees = await GetAllEmployees();

            if (employees is null) break;

            Table employeesTable = new Table()
                                    .AddColumns("Id", "Name", "Birth Date", "Salary");
            foreach (var e in employees)
                employeesTable.AddRow(
                    e.Id.ToString(), 
                    e.Name.ToString(), 
                    e.BirthDate.ToLongDateString(), 
                    e.Salary.ToString());
            AnsiConsole.Write(employeesTable);
            break;

        case "Show One Employee":
            employees = await GetAllEmployees();

            if (employees is null) break;

            var namesPrompt = new SelectionPrompt<string>()
                                 .Title("Employees List");

            foreach (var e in employees)
                namesPrompt.AddChoice(e.Name);

            var name = AnsiConsole.Prompt(namesPrompt);
            var id = employees.FirstOrDefault(e => e.Name == name)!.Id;

            var ee = await GetOneEmployee(id);

            if(ee is not null)
            {
                Table employeeTable = new Table()
                                     .AddColumns("Id", "Name", "Birth Date", "Salary");
                employeeTable.AddRow(
                    ee.Id.ToString(),
                    ee.Name,
                    ee.BirthDate.ToLongDateString(),
                    ee.Salary.ToString());

                AnsiConsole.Write(employeeTable);
            }

            

            break;

        case "Add New Employee":
            AnsiConsole.MarkupLine("[blue]Input New Emplyee[/]");
            var nameNew = AnsiConsole.Ask<string>("[magenta]Input Name: [/]");
            var dayNew = AnsiConsole.Ask<int>("[lime]Input Day of Birth Date: [/]");
            var monthNew = AnsiConsole.Ask<int>("[lime]Input Month of Birth Date: [/]");
            var yearNew = AnsiConsole.Ask<int>("[lime]Input Year of Birth Date: [/]");
            var salaryNew = AnsiConsole.Ask<decimal>("[magenta]Input Salary: [/]");

            var employeeNew = new Employee()
            {
                Name = nameNew,
                BirthDate = new(yearNew, monthNew, dayNew),
                Salary = salaryNew
            };

            
            employeeNew = await AddNewEmployee(employeeNew);

            AnsiConsole.MarkupLine($"[red]Add New Employee To Server[/]");
            AnsiConsole.MarkupLine($"[cyan]{employeeNew}[/]");

            break;

        case "Update Employee":
            employees = await GetAllEmployees();

            if (employees is null) break;

            var namesEditPrompt = new SelectionPrompt<string>()
                                 .Title("Employees List");

            foreach (var e in employees)
                namesEditPrompt.AddChoice(e.Name);

            var nameEdit = AnsiConsole.Prompt(namesEditPrompt);
            var idEdit = employees.FirstOrDefault(e => e.Name == nameEdit)!.Id;

            var eEdit = await GetOneEmployee(idEdit);

            if(eEdit is null)
            {
                AnsiConsole.MarkupLine($"[red]Employee Not Found[/]");
            }

            AnsiConsole.MarkupLine("[blue]Edit Emplyee[/]");

            nameEdit = AnsiConsole.Ask<string>($"[magenta]Input Name[/][cyan]<{eEdit.Name}>[/]: ", eEdit.Name);
            var dayEdit = AnsiConsole.Ask<int>($"[lime]Input Day of Birth Date[/][cyan]<{eEdit.BirthDate.Day}>[/]:", eEdit.BirthDate.Day);
            var monthEdit = AnsiConsole.Ask<int>($"[lime]Input Month of Birth Date[/][cyan]<{eEdit.BirthDate.Month}>[/]:", eEdit.BirthDate.Month);
            var yearEdit = AnsiConsole.Ask<int>($"[lime]Input Year of Birth Date[/][cyan]<{eEdit.BirthDate.Year}>[/]:", eEdit.BirthDate.Year);
            var salaryEdit = AnsiConsole.Ask<decimal>($"[magenta]Input Salary[/][cyan]<{eEdit.Salary}>[/]:", eEdit.Salary);

            eEdit.Name = nameEdit;
            eEdit.BirthDate = new(yearEdit, monthEdit, dayEdit);
            eEdit.Salary = salaryEdit;

            eEdit = await EditOldEmployee(eEdit);

            if(eEdit is not null)
            {
                AnsiConsole.MarkupLine($"[red]Edit Employee To Server[/]");
                AnsiConsole.MarkupLine($"[cyan]{eEdit}[/]");
            }

            break;

        case "Delete Employee":
            employees = await GetAllEmployees();

            if (employees is null) break;

            var namesDeletePrompt = new SelectionPrompt<string>()
                                 .Title("Employees List");

            foreach (var e in employees)
                namesDeletePrompt.AddChoice(e.Name);

            var nameDelete = AnsiConsole.Prompt(namesDeletePrompt);
            var idDelete = employees.FirstOrDefault(e => e.Name == nameDelete)!.Id;

            var eDelete = await DeleteOldEmployee(idDelete);

            if(eDelete is not null)
            {
                AnsiConsole.MarkupLine($"[red]Delete Employee To Server[/]");
                AnsiConsole.MarkupLine($"[cyan]{eDelete}[/]");
            }
            

            break;
    }

    AnsiConsole.MarkupLine($"\n[green]Press any key...[/]");
    Console.ReadKey();
}



async Task<List<Employee>?> GetAllEmployees()
{
    return await client.GetFromJsonAsync<List<Employee>>(localUri);
}

async Task<Employee?> GetOneEmployee(int id)
{
    var response = await client.GetAsync($"{localUri}/{id}");
    if(response.StatusCode == HttpStatusCode.OK)
        return await response.Content.ReadFromJsonAsync<Employee>();
    else
    {
        var error = await response.Content.ReadFromJsonAsync<Error>();
        AnsiConsole.MarkupLine($"{ error!.Message }");
        return null;
    }
}

async Task<Employee?> AddNewEmployee(Employee employee)
{
    using var response = await client.PostAsJsonAsync(localUri, employee);
    if (response.StatusCode == HttpStatusCode.OK)
        return await response.Content.ReadFromJsonAsync<Employee>();
    else
    {
        var error = await response.Content.ReadFromJsonAsync<Error>();
        AnsiConsole.MarkupLine($"{error!.Message}");
        return null;
    }
}

async Task<Employee?> EditOldEmployee(Employee employee)
{
    using var response = await client.PutAsJsonAsync<Employee>(localUri, employee);
    if (response.StatusCode == HttpStatusCode.OK)
        return await response.Content.ReadFromJsonAsync<Employee>();
    else
    {
        var error = await response.Content.ReadFromJsonAsync<Error>();
        AnsiConsole.MarkupLine($"{error!.Message}");
        return null;
    }
}

async Task<Employee?> DeleteOldEmployee(int id)
{
    var response = await client.DeleteAsync($"{localUri}/{id}");
    return await response.Content.ReadFromJsonAsync<Employee>();
}



class Error
{
    public string Message { get; set; }
}