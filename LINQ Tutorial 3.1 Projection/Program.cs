

using LINQ_Tutorial_3._1_Projection;
using LINQ_Tutorial_3._1_Projection.Repositort;

var array = new string[] { "i", "love", "asp", "net", "core" };

var result = array.Select(x => x.ToUpperInvariant());

Console.WriteLine(string.Join(" ", result));


// projection from type to type

var employess = EmployeeReader.GetEmployees();

var empDto = employess.Select(x => new EmployeeDto()
{
	Dep = x.Department,
	Name = x.Name

});

// select many 
var words = new string[]
{
	 "i love maysara",
	 "since i was",
	 "i love in amman"
};

var res = words.SelectMany(x => x);
var res3 = words.SelectMany(x => x);


var skills = employess.SelectMany(x => x.Skills);

var skillsQuery =
	from emp in employess
	from skill in emp.Skills
	select skill;

// ZIP

var emplpyees2 = EmployeeReader.GetEmployees().ToArray();

var firstThreeEmployee = emplpyees2[..3]; 
var lastThreeEmployee = emplpyees2[^3..];

var compine = firstThreeEmployee.Zip(lastThreeEmployee, (first, last) =>
{
	return $"{first} {last}";
});