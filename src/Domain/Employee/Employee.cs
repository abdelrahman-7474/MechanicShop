using Domain.Comman.Result;
using Domain.Identity;


namespace Domain.Employee;

public class Employee : AuditableEntity
{
    public string FirstName { get; }
    public string LastName { get; }
    public Role Role { get; }
    public string FullName => $"{FirstName} {LastName}";

    private Employee(Guid id , string firstName, string lastName, Role role) : base(id)
    {
        FirstName = firstName;
        LastName = lastName;
        Role = role;
    }

    private Employee() { }

    public static Result<Employee> Create(Guid id, string firstName, string lastName, Role role)
    {
        if(id == Guid.Empty)
            return EmployeeErrors.IdRequired;

        if(String.IsNullOrEmpty(firstName))
            return EmployeeErrors.FirstNameRequired;

        if (String.IsNullOrEmpty(lastName))
            return EmployeeErrors.LastNameRequired;

        if(Enum.IsDefined(typeof(Role), role))
            return EmployeeErrors.RoleRequired;

        return new Employee(id, firstName.Trim(), lastName.Trim(), role);
    }
}
