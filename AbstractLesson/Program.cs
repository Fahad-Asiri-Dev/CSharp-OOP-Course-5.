namespace AbstractLesson
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee employee = new Employee();
            employee.FirstName = "Fahad";
            employee.LastName = "Asiri";
            employee.EmployeeId = 201711199;
            employee.Introduce();
            employee.SayGoodBye();

        }
    }
}
