using Domain.Comman.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Employee
{
    public static class EmployeeErrors
    {
        public static readonly Error IdRequired = Error.Validation("Employee.Id.Required", "Employee Id is required.");

        public static readonly Error FirstNameRequired = Error.Validation("Employee.FirstName.Required", "Employee FirstName is required.");

        public static readonly Error LastNameRequired = Error.Validation("Employee.LastName.Required", "Employee LastName is required.");

        public static readonly Error RoleRequired = Error.Validation("Employee.Role.Required", "Invalid role assigned to employee.");

    }
}
