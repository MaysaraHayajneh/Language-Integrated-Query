namespace LINQ_Tutotrial_._9_Join.Repositort
{
	public static class DepartmentReader
	{
		public static IEnumerable<Department> GetDepartments()
		{
			return new List<Department>
			{
				new Department { Id = 1, Name = "IT" },
				new Department { Id = 2, Name = "HR" },
				new Department { Id = 3, Name = "Finance" },
				new Department { Id = 4, Name = "Support" }
			};
		}
	}
}