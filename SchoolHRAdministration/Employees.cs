
using HRAdministrationAPI;

public class Teacher : EmployeeBase
{
    public override decimal Salary { get => base.Salary + (base.Salary * 0.02m); }
}

public class HeadOfDepartment : EmployeeBase
{
    public override decimal Salary { get => base.Salary + (base.Salary * 0.03m); }
}

public class DeputyHeadMaster : EmployeeBase
{
    public override decimal Salary { get => base.Salary + (base.Salary * 0.04m); }
}

public class HeadMaster : EmployeeBase
{
    public override decimal Salary { get => base.Salary + (base.Salary * 0.05m); }
}


public class EmployeeFactory
{
    public static IEmployee CreateEmployeeInstance(int id, string firstName, string lastName, decimal salary, EmployeeType type)
    {
        IEmployee employee = type switch
        {
            EmployeeType.Teacher => FactoryPattern<IEmployee, Teacher>.CreateInstance(),
            EmployeeType.HeadOfDepartment => FactoryPattern<IEmployee, HeadOfDepartment>.CreateInstance(),
            EmployeeType.DeputyHeadMaster => FactoryPattern<IEmployee, DeputyHeadMaster>.CreateInstance(),
            EmployeeType.HeadMaster => FactoryPattern<IEmployee, HeadMaster>.CreateInstance(),
            _ => throw new ArgumentException("Invalid employee type")
        };

        employee.Id = id;
        employee.FirstName = firstName;
        employee.LastName = lastName;
        employee.Salary = salary;

        return employee;
    }
}
