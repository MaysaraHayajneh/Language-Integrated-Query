using Language_Integrated_Query.FunctionalProgramming;
using Language_Integrated_Query.Repositort;

Console.WriteLine("Hello, World!");

var employees = EmployeeReader.GetEmployees().ToList();
var result = ExtemsionsFunctional.Filter(employees, (emp) => emp.Salary > 100);
 employees.Add(new Employee() { Name = "ttttt", Salary = 300m });

foreach (var employee in result)
{
	Console.WriteLine(employee.Name);

}

// FUNCTIONAL PROGRAMMING
var employees2 = EmployeeReader.GetEmployees().ToList();
var result2 = employees2.Filter((emp) => emp.Salary > 100);
 employees2.Add(new Employee() { Name = "ttttt", Salary = 300m });

foreach (var employee in result2)
{
	Console.WriteLine(employee.Name);

}
