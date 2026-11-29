namespace AbstractLesson
{
    public abstract class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public abstract void Introduce();

        public void SayGoodBye()
        {
            Console.WriteLine("Goodbye!");
        }
    }

    public class Employee : Person
    {
        public int EmployeeId { get; set; }

        public override void Introduce()
        {
            Console.WriteLine($"Hi, My name is {FirstName} {LastName}," +
                $" and my employee ID is {EmployeeId}. ");

        }
    }









}
