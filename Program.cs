namespace lab7 {
    internal class Program() {
        static void Main(string[] args) {
            Console.WriteLine("Введите количество карт для выбора: ");
            string? line = Console.ReadLine();
            if (int.TryParse(line,out int numberOfCards)) {
                foreach (string card in CardPicker.PickSomeCards(numberOfCards))
                {
                    Console.WriteLine(card);
                }

            }
            else
            {
                Console.WriteLine("Введите корректное число.");
            }
            //Person bob = new(68);
            //bob.CheckAge();
            //Person tom = new(37);
            //tom.CheckAge();
            //Console.WriteLine(Person.retirementAge);
            //Person.retirementAge = 67;
            //TV tv = new();
            //tv.SetVolume(60);
            //tv.SetVolume(1000);
            //Person.Print()
            //Student student = new();
            //student.PrintInfo();
            //Student student1 = new("Олег");
            //Student student2 = new("Олег",18);
            //Student student3 = new("Олег",18,"ИСП-233");
            

        }




        //class Person {
        //    static public void Print() {
        //        Console.WriteLine("Hello");
        //    }
        //}


        //    player player = new();
        //    Console.WriteLine(player.GetHealth());
        //    player.TakeDamage(66);
        //    Console.WriteLine(player.GetHealth());
        //}
        //    {
        //        int number = 10;
        //        Student denis = new Student();
        //        Student denis2 = new();
        //        Console.WriteLine(denis);
        //        denis.name = "Denis";
        //        denis.age = 9586;
        //        denis.group = "ISP-233";
        //        denis.PrintInfo();
        //    }
        //}
        //class Student {
        //    public string name;
        //    public int age;
        //    public string group;
        //    public Student() {
        //        Console.WriteLine("Создание студента");
        //        name = "Неизвестно";
        //        age = 18;
        //        group = "Неизвестно";

        //    }
        //    public Student(string name) {
        //        this.name = name;
        //        age = 18;
        //        group = "Неизвестно";
        //    }
        //    public Student(string name,int age) {
        //        this.name = name;
        //        this.age = age;
        //        group = "Неизвестно";
        //    }
        //    public Student(string name, int age,string group) {
        //        this.name = name;
        //        this.age = age;
        //        this.group = group;
        //    }

        //    public void PrintInfo() {
        //        Console.WriteLine($"Имя: {name}, возраст: {age},группа: {group}");
        //    }
        //    public bool IsAdult() {
        //        return age >= 18;

        //    }

        //}
    }
}


