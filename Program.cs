namespace CSharp3 {
    internal class Program {
        static void Main(string[] args) {
            People employee = new Employee("John", 35, "Developer");
            /*
            ((Employee) employee).Print(); //Exception
            var a = employee as Employee;
            if (employee is Employee) {
                ((Employee)employee).Print();
            }
            */



            //People people = new Employee();
            //people.Position;

            Console.WriteLine("Hello, World!");
        }
    }
}
