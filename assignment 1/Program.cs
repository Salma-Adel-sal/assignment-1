namespace assignment_1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region 1
            //foreach(WeekDays day in Enum.GetValues(typeof(WeekDays)))
            //{
            //    Console.WriteLine(day);
            //} 
            #endregion

            #region 2
            //Person[] people = new Person[3];

            //people[0] = new Person("salma" , 21);
            //people[1] = new Person("sara ", 32);
            //people[2] = new Person("sameh", 22);

            //foreach (Person person in people)
            //{
            //    Console.WriteLine(person.Name);
            //    Console.WriteLine(person.Age);
            //} 
            #endregion

            #region 3
            //Console.WriteLine("enter a season : ");



            //Enum.TryParse(Console.ReadLine(), out Seas_on season);

            //if (season == Seas_on.spring)
            //{
            //    Console.WriteLine("spring : march to may ");
            //}

            //else if (season == Seas_on.summer)
            //{
            //    Console.WriteLine("summer : june to august");
            //}

            //else if (season == Seas_on.autumn)
            //{
            //    Console.WriteLine("autumn : september to november");
            //}

            //else if (season == Seas_on.winter) 
            //{
            //    Console.WriteLine("winter : december to february");
            //}
            #endregion

            #region 4
            //permissions permissions = new permissions();

            //permissions = (permissions)10;
            ////Console.WriteLine (permissions); // write - execute

            //permissions ^= permissions.delete;
            ////Console.WriteLine(permissions); // write, delete, execute

            //permissions ^= permissions.delete;
            //Console.WriteLine(permissions); // write - execute

            //if ((permissions & permissions.execute) == permissions.execute)
            //    Console.WriteLine("user has execute");

            //else
            //  permissions ^= permissions.execute;
            #endregion

            #region 5
            //bool isparsed;
            //Console.WriteLine("enter a color : ");
            //isparsed= Enum.TryParse(Console.ReadLine(), out Colors colors);

            //if (isparsed)
            //    Console.WriteLine($"{colors} is a primary color");

            //else
            //    Console.WriteLine("it is not primary color");
            #endregion

            #region 6
            //Console.WriteLine("enter x first point");
            //double.TryParse(Console.ReadLine(), out double x1);

            //Console.WriteLine("enter y first point");
            //double.TryParse(Console.ReadLine(), out double y1);

            //Point p1 = new Point(x1, y1);

            //Console.WriteLine("enter x for second point");
            //double.TryParse(Console.ReadLine(), out double x2);

            //Console.WriteLine(" enter y second point");
            //double.TryParse(Console.ReadLine(), out double y2);

            //Point p2 = new Point(x2, y2);

            //double dx = p2.X - p1.X;
            //double dy = p2.Y - p1.Y;

            //double distance = dx * dx + dy * dy;

            //Console.WriteLine(distance);


            #endregion

            #region 7
            //Console.WriteLine("enter first name : ");
            //string name1 = Console.ReadLine();

            //Console.WriteLine("enter first age");
            //int.TryParse(Console.ReadLine(), out int age1);

            //Person p1 = new Person(name1,age1);

            //Console.WriteLine("enter second name : ");
            //string name2 = Console.ReadLine();

            //Console.WriteLine("enter second age");
            //int.TryParse(Console.ReadLine(), out int age2);

            //Person p2 = new Person(name2,age2);

            //Console.WriteLine("enter third name : ");
            //string name3 = Console.ReadLine();

            //Console.WriteLine("enter third age");
            //int.TryParse(Console.ReadLine(), out int age3);

            //Person p3 = new Person(name3,age3);

            //Console.Clear();
            //Console.WriteLine("the oldest age");

            //if (p1.Age >= p2.Age && p1.Age >= p3.Age)
            //{
            //    Console.WriteLine(p1.Name);
            //    Console.WriteLine(p1.Age);
            //}

            //else if (p2.Age >= p1.Age && p2.Age >= p3.Age)
            //{
            //    Console.WriteLine(p2.Name)
            //        ; Console.WriteLine(p2.Age);
            //}
            //else
            //{
            //    Console.WriteLine(p3.Name);
            //    Console.WriteLine(p3.Age);
            //}


            #endregion





        }
    }
}
