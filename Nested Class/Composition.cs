namespace Nested_Class
{
    class clsA
    {
        public int x;
        public int y;

        public void Method1()
        {
            Console.WriteLine("Method 1 of class A");
        }

        public void Method2()
        {
            Console.WriteLine("Method 2 of class A ");
            Console.WriteLine("Now i will call methid 1 of class b");

            clsB ObjB = new clsB();
            ObjB.Method1();

        }
    }

    class clsB
    {
        public void Method1()
        {
            Console.WriteLine("Method1 of class b is called");
        }
    }


}
