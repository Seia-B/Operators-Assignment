namespace EmployeeComparison
{
    internal class Program
    {
        static void Main(string[] args)
        // Create the First Employee object with Id=1, FirstName="Thomas", LastName="Morry"
        {
            Employee employee1 = new Employee()
            { Id = 1, FirstName = "Thomas", LastName = "Morry" };

            // Create the Second Employee object with Id=2, FirstName="Marie", LastName="Blane"
            Employee employee2 = new Employee()
            { Id = 2, FirstName = "Marie", LastName = "Blane" };

            // Display the details of Both Employees
            Console.WriteLine("Employee 1: " + employee1.Id + ", " + employee1.FirstName + " " + employee1.LastName);
            Console.WriteLine("Employee 2: " + employee2.Id + ", " + employee2.FirstName + " " + employee2.LastName);
            Console.WriteLine();
            // Compare the two Employee objects using the overloaded "==" operator
            if (employee1 == employee2)
            {
                Console.WriteLine("Employee 1 is equal to Employee 2 because they have the same ID.");
            }
            else
            {
                Console.WriteLine("Employee 1 is NOT equal to Employee 2 because they have different IDs.");
            }
            // using the overloaded "!=" operator
            if (employee1 != employee2)
            {
                Console.WriteLine("Employee 1 is NOT equal to Employee 2 because they have different IDs.");
            }
            else
            {
                Console.WriteLine("Employee 1 is equal to Employee 2 because they have the same ID.");
            }
            Console.WriteLine("Press any key to exit...");
            Console.ReadLine();


        }
    }
}