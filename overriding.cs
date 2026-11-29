
using System;
using System.Diagnostics.CodeAnalysis;

namespace c_
{
    class base_class
    {
        public virtual void ShowOverride()
        {
            Console.WriteLine("this is the base class");
        }

        class Derived_class : base_class
        {
            public override void ShowOverride()
            {
                Console.WriteLine("this is the child class");
            }
        }
    internal class Program
    {
        //int add(int a)
        //{
        //    return a;
        //}
        //int add(float a,int b)
        //{
        //    return (int)(a + b);
        //}
       
        //public void studname( string name, int id)
        //{
        //    Console.WriteLine("Name: " + name);
        //    Console.WriteLine("id: " + id);
        //}
        //public void studname(int id , string name)
        //{
        //    Console.WriteLine("Name: " + name);
        //    Console.WriteLine("id: " + id);
        //}
        
        }
        static void Main(string[] args)
        {
            //Program obj = new Program();
            //int add1 = obj.add(200);
            //Console.WriteLine(add1);

            //int add2 = obj.add(200, 300);
            //Console.WriteLine(add2);

            //obj.studname("yab the quantum computer",1);

            base_class b = new base_class();
            b.ShowOverride();
            //Derived_class
            b = new Derived_class();
            b.ShowOverride();


        }

        
    }
}
