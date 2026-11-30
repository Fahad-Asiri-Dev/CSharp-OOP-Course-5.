namespace Nested_Class
{





    internal class Program
    {
        static void Main(string[] args)
        {
            OuterClass outer1 = new OuterClass(42);

            OuterClass.InnerClass inner1 = new OuterClass.InnerClass(100);

            outer1.OuterMethod();
            inner1.InnerMethod();
            inner1.AccessOuterVariable(outer1);


        }
    }
}
