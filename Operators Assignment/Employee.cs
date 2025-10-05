namespace EmployeeComparison // 1. Create an Employee class with Id, FirstName, LastName properties.
{
    public class Employee // Define the Employee class
    {
        public int Id { get; set; } // Employee ID property , stores the Employee Id
        public string FirstName { get; set; } // Employee First Name property, stores the Employee First Name
        public string LastName { get; set; } // Employee Last Name property, stores the Employee Last Name

        //2. Overload the "==" operator to compare two Employee objects based on their Id property.
        public static bool operator ==(Employee emp1, Employee emp2)
        {
            if (ReferenceEquals(emp1, emp2)) //If both Objects is null, return true.
                return true;
            if (ReferenceEquals(emp1, null) || ReferenceEquals(emp2, null)) //If one of the Objects is null, return false.
                return false;
            return emp1.Id == emp2.Id; // Return true only if both Employee Ids values match.
        }
        //2. Overload the "!=" operator to compare two Employee objects based on their Id property. ( must be paired with "==").
        public static bool operator !=(Employee emp1, Employee emp2)
        {
            return !(emp1 == emp2); // Return the negation of the "==" operator result.
        }



    }
}

