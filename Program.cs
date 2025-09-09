namespace Assignment_10._2._2
{
    class Employees
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public int Salary { get; set; }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            List<Employees> employees = new List<Employees>
            {
                new Employees {Name = "James", Age = 38, Salary = 85000},
                new Employees {Name = "Jerome", Age = 37, Salary = 135000},
                new Employees {Name = "Rachel", Age = 28, Salary = 50000},
                new Employees {Name = "Jermey", Age = 27, Salary = 46000},
                new Employees {Name = "Sadio", Age = 27, Salary = 46000},
                new Employees {Name = "Shannon", Age = 21, Salary = 146000},
                new Employees {Name = "Gale", Age = 23, Salary = 52000}
            };

            var ageList = from employee in employees
                          where employee.Age < 30 && employee.Salary > 50000
                          select employee;
            Console.WriteLine("Employees that are under 30 years old and making more than $50,000 a year.");
            foreach (var employee in ageList) 
            {
                Console.WriteLine(employee.Name);
            }
        }
    }
}
