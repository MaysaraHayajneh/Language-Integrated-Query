namespace LINQ_Tutorial_._5_Partion
{
	public static class Extensions
	{
		public static IEnumerable<T> Paginate<T>(this IEnumerable<T> source, int page = 1, int size = 10) where T : class
		{
			var pages = (int)Math.Ceiling((decimal)source.Count() / size);

			return source.Skip((page - 1) * size).Take(size);
		}
	}
}
