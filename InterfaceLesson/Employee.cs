namespace InterfaceLesson
{
    public class Employee : Person
    {
        public int EmployeeId { get; set; }
        public override void Introduce()
        {
            Console.WriteLine($"Hi, my name is {FirstName} {LastName}, and my employee ID is {EmployeeId}.");
        }


    }
}
