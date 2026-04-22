var numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8 };


IEnumerable<int> evenNum = numbers.Where(static x => x % 2 == 0); // DEFERED EXECUTION


IEnumerable<int> evenNumQuerySyntax =
	from n in numbers
	where n % 2 == 0
	select n;

numbers.Add(10);
numbers.Add(20);
foreach (var number in evenNum)
{
	Console.WriteLine(number);
}
