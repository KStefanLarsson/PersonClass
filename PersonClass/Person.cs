using System;
using System.Collections.Generic;
using System.Text;

namespace PersonClass
{
    class Person
    {
        private int age;

        public string FirstName { get; set; }
        public string LasttName { get; set; }
        public int Age { get => age; set => age = value; }

    }
}
