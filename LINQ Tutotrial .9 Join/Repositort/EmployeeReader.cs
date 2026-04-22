namespace LINQ_Tutotrial_._9_Join.Repositort
{
	public static class EmployeeReader
	{
		public static IEnumerable<Employee> GetEmployees()
		{
			return new List<Employee>
			{
				new Employee
				{
					EmployeeNo = "E001",
					Name = "Ahmad Ali",
					Salary = 1200m,
					DepartmentId = 1, // IT
                    Localtion = "Amman",
					HasPension = true,
					Gender = 'M',
					Years = 3,
					Pension = 100m,
					Skills = new[] { "C#", "SQL", "ASP.NET" }
				},
				new Employee
				{
					EmployeeNo = "E002",
					Name = "Sara Khaled",
					Salary = 1500m,
					DepartmentId = 2, // HR
                    Localtion = "Zarqa",
					HasPension = true,
					Gender = 'F',
					Years = 5,
					Pension = 200m,
					Skills = new[] { "Recruitment", "Excel", "Communication" }
				},
				new Employee
				{
					EmployeeNo = "E003",
					Name = "Omar Hassan",
					Salary = 2000m,
					DepartmentId = 3, // Finance
                    Localtion = "Irbid",
					HasPension = true,
					Gender = 'M',
					Years = 7,
					Pension = 300m,
					Skills = new[] { "Accounting", "Analysis", "Excel" }
				},
				new Employee
				{
					EmployeeNo = "E004",
					Name = "Lina Samir",
					Salary = 1800m,
					DepartmentId = 1, // IT
                    Localtion = "Amman",
					HasPension = false,
					Gender = 'F',
					Years = 4,
					Pension = 0m,
					Skills = new[] { "Angular", "TypeScript", "C#" }
				},
				new Employee
				{
					EmployeeNo = "E005",
					Name = "Yousef Nasser",
					Salary = 1000m,
					DepartmentId = 4, // Support
                    Localtion = "Aqaba",
					HasPension = false,
					Gender = 'M',
					Years = 2,
					Pension = 0m,
					Skills = new[] { "Customer Support", "Troubleshooting" }
				},
				new Employee
				{
					EmployeeNo = "E006",
					Name = "Mona Salem",
					Salary = 2200m,
					DepartmentId = 1, // IT
                    Localtion = "Amman",
					HasPension = true,
					Gender = 'F',
					Years = 6,
					Pension = 350m,
					Skills = new[] { "Microservices", "Docker", "C#" }
				},
				new Employee
				{
					EmployeeNo = "E007",
					Name = "Khaled Jaber",
					Salary = 900m,
					DepartmentId = 4, // Support
                    Localtion = "Zarqa",
					HasPension = false,
					Gender = 'M',
					Years = 1,
					Pension = 0m,
					Skills = new[] { "Helpdesk", "Networking Basics" }
				},
				new Employee
				{
					EmployeeNo = "E008",
					Name = "Rana Fares",
					Salary = 1700m,
					DepartmentId = 3, // Finance
                    Localtion = "Amman",
					HasPension = true,
					Gender = 'F',
					Years = 4,
					Pension = 220m,
					Skills = new[] { "Budgeting", "Excel", "Forecasting" }
				}
			};
		}
	}
}