using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Internal_access_modifer
{
    class MyClass
    {
        internal int a;
        public  MyClass()
        {
            a = 77;
        }
        public void Display()
        {
            Console.WriteLine("Value of a is: " + a);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            MyClass obj = new MyClass();
            obj.Display();
        }
    }
}
