using HRAdministrationAPI;

List<IEmployee> employees = new List<IEmployee>();

SeedData(employees);

Console.WriteLine($"Total Salary of all employees: {employees.Sum(e => e.Salary)}");


/** 
 * SeedData method to populate the list with initial employee data
 * * @param employees List of IEmployee to be populated
 */
static void SeedData(List<IEmployee> employees)
{
    IEmployee teacher1 = EmployeeFactory.CreateEmployeeInstance(1, "Minerva", "McGonagall", 40000, EmployeeType.Teacher);
    employees.Add( teacher1 );

    IEmployee teacher2 = EmployeeFactory.CreateEmployeeInstance(2, "Severus", "Snape", 45000, EmployeeType.HeadOfDepartment);
    employees.Add(teacher2);

        IEmployee teacher3 = EmployeeFactory.CreateEmployeeInstance(3, "Albus", "Dumbledore", 50000, EmployeeType.DeputyHeadMaster);
    employees.Add(teacher3);

    IEmployee teacher4 = EmployeeFactory.CreateEmployeeInstance(4, "Sybill", "Trelawney", 30000, EmployeeType.HeadMaster);
    employees.Add(teacher4);

    IEmployee teacher5 = EmployeeFactory.CreateEmployeeInstance(5, "Rubeus", "Hagrid", 35000, EmployeeType.Teacher);
    employees.Add(teacher5);

}

