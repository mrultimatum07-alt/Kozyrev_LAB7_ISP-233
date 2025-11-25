using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab7
{
    class Student {
        public string name;
        public int age;
        public string group;

        public void PrintInfo() {
            Console.WriteLine($"Имя: {name}, возраст: {age},группа: {group}");
        }
        public bool IsAdult() {
            return age >= 18;
        }


    }
}
