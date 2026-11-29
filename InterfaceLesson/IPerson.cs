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



}
