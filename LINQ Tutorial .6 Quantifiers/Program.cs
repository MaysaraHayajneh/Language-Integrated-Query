
using LINQ_Tutorial_04_Sorting.Repositort;

var employess = EmployeeReader.GetEmployees();

var resul = employess.All(e => e.Skills.Any(s => s == "c#"));

var resul2 = employess.Any(e => e.Skills.Length==1); // O(N) 


var resul3 = employess.All(e => e.Skills.Contains("c#")); // CONTAINS => O(1) IN SPECIAL CASE (HASHSET/DICTIONARY)

