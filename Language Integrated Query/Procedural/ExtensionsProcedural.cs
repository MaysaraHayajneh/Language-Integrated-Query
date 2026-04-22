using Language_Integrated_Query.Repositort;

namespace Language_Integrated_Query.Procedural
{
	internal static class ExtensionsProcedural
	{
		// ALL THESE ARE IMPURE FUNTION SINCE THEY ARE
		// 1. IMPERITIEV DESCRIPE HOW TO DO
		// 2. DEPEND ON EXTERNAL SOURCE 

		internal static IEnumerable<Employee> GetEmployeeFirstNameStartWith(string name)
		{
			var employee = EmployeeReader.GetEmployees();

			foreach (var emp in employee)
			{
				if (emp.Name.ToLowerInvariant() == name.ToLowerInvariant()) // IMPERITIVE CODE
				{
					yield return emp;
				}
			}
		}
		internal static IEnumerable<Employee> GetEmployeeWithSlaryGreaterThan(decimal target)
		{
			var employee = EmployeeReader.GetEmployees();

			foreach (var emp in employee)
			{
				if (emp.Salary > target)
				{
					yield return emp;
				}
			}
		}
		internal static IEnumerable<Employee> GetEmployeeWithSlaryLessThan(decimal target)
		{
			var employee = EmployeeReader.GetEmployees();

			foreach (var emp in employee)
			{
				if (emp.Salary < target)
				{
					yield return emp;
				} 
			}
		}

		internal static IEnumerable<Employee> GetEmployeeInDepartment(string dep)
		{
			var employee = EmployeeReader.GetEmployees();

			foreach (var emp in employee)
			{
				if (emp.Department.ToLowerInvariant() == dep.ToLowerInvariant())
				{
					yield return emp;
				}
			}
		}
	}
}
