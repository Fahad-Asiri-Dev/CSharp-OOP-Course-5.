namespace InterfaceLesson
{

    public interface IPerson
    {
        string FirstName { get; set; }
        string LastName { get; set; }
        void Introduce();
        void Print();
        string To_String();
    }

    public interface ICommunicate
    {
        void CallPhone();

        void SendEmail(string Title, string Body);

        void SendSMS(string Title, string Body);

        void SendFax(string Title, string Body);
    }


}
