using LINQ_Tutorial_04_Sorting.Repositort;

namespace LINQ_Tutorial_04_Sorting
{
	internal class EmployeeNumberComparer : IComparer<Employee>
	{


		public int Compare(Employee? x, Employee? y)
		{
			var str1 = x.EmployeeNo.Substring(x.EmployeeNo.Length - 1, 1);
			var ste2 = y.EmployeeNo.Substring(x.EmployeeNo.Length - 1, 1);
			return string.Compare(str1, ste2);

		}

	}
}
