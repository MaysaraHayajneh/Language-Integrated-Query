

// =>ORDER BY 

using LINQ_Tutorial_04_Sorting;
using LINQ_Tutorial_04_Sorting.Repositort;

var employees = EmployeeReader.GetEmployees();

var orderedEmployee = employees.OrderBy((Employee emp) => emp.Name);

var orderedEmployee2 = employees.OrderBy((Employee emp) => emp.Name)
	.ThenBy(x => x.Salary);

// CUAATOM ORDERING BY IMPLEMETING CUSTOM COMPARER
var orderedEmployeeCustom = employees.OrderBy((Employee emp) => emp, new EmployeeNumberComparer());
foreach (var item in orderedEmployeeCustom)
{
	Console.WriteLine(item);
}