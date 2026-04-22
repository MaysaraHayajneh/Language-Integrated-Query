using Language_Integrated_Query.Repositort;

namespace Language_Integrated_Query.FunctionalProgramming
{
	public static class ExtemsionsFunctional
	{
		// THIS IS PURE FUNCTION SINCE 
		// 1. WE NOT HAVE HIDDEN DEPENDENCY ON EXTERNAL SOURCE
		// 2. IT IS USING DECLARITIVE CODE (DESCRIBING WHAT)
		// 3.NO SIDE EFFECT
		public static IEnumerable<Employee> Filter(this IEnumerable<Employee> employees, Predicate<Employee> predicate)
		{
			ArgumentNullException.ThrowIfNull(predicate);

			foreach (Employee employee in employees)
			{
				if (predicate.Invoke(employee))
				{
					yield return employee;
				}
			}
		}
	}
}
