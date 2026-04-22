


using LINQ_Tutorial_04_Sorting.Repositort;

ToLookup();

void RunGroupBy()
{
	var employees = EmployeeReader.GetEmployees();

	var emplPerDepartmaent = employees.GroupBy((Employee emp) => emp.Department); // defered execution 

	var hr = emplPerDepartmaent.FirstOrDefault(g => g.Key == "IT"); // must do search 
	foreach (var emp in emplPerDepartmaent)
	{
		Console.WriteLine($"{emp.Key} ................");
		foreach (var employee in emp)
		{
			Console.WriteLine($"{employee.Name}");

		}
	}

}
void PrintToFile()
{
	var employess = EmployeeReader.GetEmployees();

	var empDep = employess.GroupBy((Employee emp) => emp.Department);

	foreach (var emp in empDep) {

		using (FileStream stream =new FileStream(@"C:\Users\MSI\Desktop\Photoshop",FileMode.Create))
		{
			stream.Write(emp);
		}
	
	}
}
void ToLookup()
{
	var employees = EmployeeReader.GetEmployees();

	var emplPerDepartmaent = employees.ToLookup((Employee emp) => // immediate execution
	{
		return emp.Department;
	});

	var hrEmployee = emplPerDepartmaent["IT"]; //Instant Access
	foreach (var emp in emplPerDepartmaent)
	{
		Console.WriteLine($"{emp.Key} ................");
		foreach (var employee in emp)
		{
			Console.WriteLine($"{employee.Name}");

		}
	}

}