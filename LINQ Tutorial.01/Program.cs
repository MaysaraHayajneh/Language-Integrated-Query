
using Language_Integrated_Query.FunctionalProgramming;
using Language_Integrated_Query.Repositort;

var employees = EmployeeReader.GetEmployees();


var employeeWithNameStrtWith = employees.Filter((Employee emp) => emp.Name.StartsWith("s", StringComparison.OrdinalIgnoreCase));
foreach (var employee in employeeWithNameStrtWith)
{
	Console.WriteLine(employee.Name);
}



var employeeWithNameStrtWith01 = employees.Where((Employee emp) => emp.Name.StartsWith("s", StringComparison.OrdinalIgnoreCase));

foreach (var employee in employeeWithNameStrtWith)
{
	Console.WriteLine(employee.Name);
}


