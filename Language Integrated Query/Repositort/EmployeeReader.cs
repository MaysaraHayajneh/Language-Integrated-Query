namespace Language_Integrated_Query.Repositort
{
	public static class EmployeeReader
	{

		public static IEnumerable<Employee> GetEmployees()
		{
			return new List<Employee>
	{
		new Employee
		{
			Name = "Ahmad Ali",
			Salary = 1200m,
			Department = "IT",
			Localtion = "Amman",
			Years = 3,
			Pension = 100
		},
		new Employee
		{
			Name = "Sara Khaled",
			Salary = 1500m,
			Department = "HR",
			Localtion = "Zarqa",
			Years = 5,
			Pension = 200
		},
		new Employee
		{
			Name = "Omar Hassan",
			Salary = 2000m,
			Department = "Finance",
			Localtion = "Irbid",
			Years = 7,
			Pension = 300
		},
		new Employee
		{
			Name = "Lina Samir",
			Salary = 1800m,
			Department = "IT",
			Localtion = "Amman",
			Years = 4,
			Pension = 250
		},
		new Employee
		{
			Name = "Yousef Nasser",
			Salary = 1000m,
			Department = "Support",
			Localtion = "Aqaba",
			Years = 2,
			Pension = 80
		}
	};
		}
	}
}
