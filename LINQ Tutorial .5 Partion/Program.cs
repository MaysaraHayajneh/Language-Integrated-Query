


using LINQ_Tutorial_04_Sorting.Repositort;

var employees = EmployeeReader.GetEmployees();

// => SKIP NUMER OF RECORDS
var emps = employees.Skip(10);

// => SKIPWILE SKIP IF CONDITION HAPPEN 
var emos = employees.SkipWhile(x => x.Salary != 1000);

// => SKIP LAST NUMER OF RECORDS
var empsSkipLast = employees.SkipLast(10);


/////////////////////////////////////////// Take ////////////////////////////////////////////////////

// => TAKE NUMER OF RECORDS
var empsTake = employees.Take(10);

// => TAKEWhILE SKIP IF CONDITION HAPPEN 
var empsTakeWhile = employees.TakeWhile(x => x.Salary != 1000);

// => SKIP LAST NUMER OF RECORDS
var empsTakeLast = employees.TakeLast(10);


/////////////////////////////////////////// Chunk ////////////////////////////////////////////////////

var chunkEmployee = employees.Chunk(3);

foreach (var employee in chunkEmployee) // take teh first employee from each chunk
{
	Console.WriteLine(employee[0].Name);
}