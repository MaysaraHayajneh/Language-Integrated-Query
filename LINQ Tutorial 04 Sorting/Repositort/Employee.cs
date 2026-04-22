namespace LINQ_Tutorial_04_Sorting.Repositort
{
	public class Employee
	{
		public string EmployeeNo { get; set; } 
		public string Name { get; set; }
		public decimal Salary { get; set; }
		public string Department { get; set; }
		public string Localtion { get; set; }
		public bool HasPension { get; set; }
		public char Gender { get; set; }
		public decimal Years { get; set; }
		public decimal Pension { get; set; }

		public string[] Skills { get; set; }

	

		public override string ToString()
		{
			return $"Name: {Name}, Salary: {Salary}, Department: " +
				$"{Department}, Location: {Localtion}, Years: {Years}, " +
				$"Pension: {Pension}, HasPension: {HasPension}, " +
				$"Gender: {Gender}, Skills: {string.Join(", ", Skills ?? Array.Empty<string>())}";
		}

	}
}
