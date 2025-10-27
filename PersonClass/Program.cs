using System;
using System.Collections.Generic;

namespace PersonClass
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Person> personer = new List<Person>();

            for (int i = 0; i < 2; i++)
            {
                Console.Write("\n\tAnge ditt förnamn: ");
                string firstname = Console.ReadLine();

                Console.Write("\tAnge ditt efternamn: ");
                string lastname = Console.ReadLine();

                Console.Write("\tHur gammal är du? ");
                int age = Convert.ToInt32(Console.ReadLine());
                Person p = new Person();

                personer.Add(p);

                p.FirstName = firstname;
                p.LasttName = lastname;
                p.Age = age;

                
            }
            foreach (Person p in personer)
            {
                Console.WriteLine($"\n\tPersonens namn är {p.FirstName} {p.LasttName} och är {p.Age} år ");
            }
            Console.ReadKey();
        }
    }
}
