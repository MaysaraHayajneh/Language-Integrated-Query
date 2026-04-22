

using LINQ_Tutotrial_._9_Join;
using LINQ_Tutotrial_._9_Join.Repositort;

RunJoin();


void RunJoin()
{
	var employees = EmployeeReader.GetEmployees();

	var department = DepartmentReader.GetDepartments();


	var joinedData = employees.Join(department,
		(emp) => emp.DepartmentId,
		(dep) => dep.Id, (emp, dep) => new EmployeeDto()
		{
			DepName = dep.Name,
			EmpName = emp.Name,
		});

	var joinQuerySyntax =
		from emp in employees
		join dep in department
		on emp.DepartmentId equals dep.Id
		select new EmployeeDto() { DepName = dep.Name, EmpName = emp.Name };
}