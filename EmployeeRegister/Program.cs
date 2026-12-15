namespace EmployeeRegister
{



    internal class Employees
    {

        class Employee
        {
            public string Name { get; set; } = "";
            public int Salary { get; set; } = 0;
        }




        static void Main()
        {
            // Create a list of employees

            List<Employee> employees = new List<Employee>();



            bool isRunning = true;

            while (isRunning)
            {

                // Create a object of the Employee class

                Employee newEmployee = new Employee();



                //Fill in name and salary for the employee object

                Console.WriteLine("Write your name:");

                string? nameInput = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(nameInput))

                {
                    newEmployee.Name = nameInput;
                }

                // Read and validate the employee's salary

                Console.WriteLine("Add your salary:");

                bool isSalaryParsed = int.TryParse(Console.ReadLine(), out int salary);

                if (isSalaryParsed && salary > 0)
                {
                    newEmployee.Salary = salary;
                }


                // Add the employee object to the list of employees if the name and salary are valid

                if (isSalaryParsed && salary > 0 && nameInput != null && nameInput.Trim() != "")
                {

                    employees.Add(newEmployee);
                }


                // Ask the user whether to continue

                Console.WriteLine("Add another employee? (y/n)");

                string? continueInput = Console.ReadLine();

                if (continueInput != "y")
                {
                    isRunning = false;

                }


            }

            // Check whether the employee register is empty

            if (employees.Count == 0)
            {
                Console.WriteLine("No employees were added.");
            }
            else
            {
                Console.WriteLine("Employees added:");
            }

            // Print all registered employees

            foreach (Employee employee in employees)
            {
                Console.WriteLine(employee.Name + ": " + employee.Salary);
            }





        }

    }
}