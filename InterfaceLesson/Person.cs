namespace InterfaceLesson
{
    public abstract class Person : IPerson, ICommunicate
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public abstract void Introduce();
        public void SayGoodbye()
        {
            Console.WriteLine("Goodbye!");
        }
        public void Print()
        {
            Console.WriteLine("Hi I'm the print method");
        }
        public string To_String()
        {
            return "Hi this is the complete string....";
        }


        public void CallPhone()
        {
            Console.WriteLine("Calling Phone... :-)");
        }

        public void SendEmail(string Title, string Body)
        {
            Console.WriteLine("Email Sent :-)");
        }

        public void SendSMS(string Title, string Body)
        {
            Console.WriteLine("SMS Sent :-)");
        }

        public void SendFax(string Title, string Body)
        {
            Console.WriteLine("Fax Sent :-)");
        }
    }


}
