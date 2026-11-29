namespace InterfaceLesson
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee employee = new Employee();
            employee.FirstName = "Fahad";
            employee.LastName = "Asiri";
            employee.EmployeeId = 1123;
            employee.Introduce();
            employee.SayGoodbye();
            employee.Print();
            employee.CallPhone();
            employee.SendEmail("hi", "Body");
            employee.SendSMS("hi", "Body");
            employee.SendFax("hi", "Body");

        }
    }
}
