namespace Exceptions
{

    //public class Program
    //{
    //    public static double Exchange(Enum currencyEnum, double azn)
    //    {
    //        if (currencyEnum.GetType() != typeof(Currency))
    //        {
    //            throw new Exception("Enum Currency tipində deyil!");
    //        }

    //        Currency currency = (Currency)currencyEnum;

    //        switch (currency)
    //        {
    //            case Currency.Usd:
    //                return azn * 0.59;

    //            case Currency.Eur:
    //                return azn * 0.55;

    //            case Currency.Try:
    //                return azn * 19;

    //            default:
    //                throw new Exception("Tanımsız valyuta!");
    //        }
    //    }

    //    static void Main()
    //    {
    //        double r = Exchange(Currency.Usd, 2);
    //        Console.WriteLine(r); 
    //    }
    //}

    //Celsius c = new Celsius(0);
    //Kelvin k = c; 

    //Console.WriteLine(k.Degree); 




    //public class Program
    //{
    //    static void Main()
    //    {
    //        while (true)
    //        {
    //            Console.WriteLine("\n===== MENU =====");
    //            Console.WriteLine("1. Square");
    //            Console.WriteLine("2. Rectangular");
    //            Console.WriteLine("0. Quit");
    //            Console.Write("Seçiminiz: ");

    //            string choice = Console.ReadLine();

    //            switch (choice)
    //            {
    //                case "1":
    //                    Console.Write("Square side: ");
    //                    double side = Convert.ToDouble(Console.ReadLine());

    //                    Square s = new Square(side);
    //                    Console.WriteLine("Area: " + s.CalcArea());
    //                    break;

    //                case "2":
    //                    Console.Write("Width: ");
    //                    double width = Convert.ToDouble(Console.ReadLine());

    //                    Console.Write("Length: ");
    //                    double length = Convert.ToDouble(Console.ReadLine());

    //                    Rectangular r = new Rectangular(width, length);
    //                    Console.WriteLine("Area: " + r.CalcArea());
    //                    break;

    //                case "0":
    //                    return;

    //                default:
    //                    Console.WriteLine("Yanlış seçim!");
    //                    break;
    //            }
    //        }
    //    }
    //}


    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== USER YARADILIR ===");
            Console.Write("Fullname: ");
            string fullname = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            User user = new User(fullname, email, password);


            Console.WriteLine("\n=== MENU ===");
            Console.WriteLine("1. Show info");
            Console.WriteLine("2. Create new group");
            Console.Write("Seçim: ");
            string secim = Console.ReadLine();

            Group group = null;

            if (secim == "1")
            {
                user.ShowInfo();
            }
            else if (secim == "2")
            {
                Console.Write("GroupNo: ");
                string groupNo = Console.ReadLine();

                Console.Write("Student limit: ");
                int limit = Convert.ToInt32(Console.ReadLine());

                group = new Group(groupNo, limit);
                Console.WriteLine("Group yaradıldı!");
            }
            else
            {
                return;
            }

            while (true)
            {
                Console.WriteLine("\n=== GROUP MENU ===");
                Console.WriteLine("1. Show all students");
                Console.WriteLine("2. Get student by id");
                Console.WriteLine("3. Add student");
                Console.WriteLine("0. Quit");

                string ch = Console.ReadLine();

                switch (ch)
                {
                    case "1":
                        foreach (var st in group.GetAllStudents())
                            st.StudentInfo();
                        break;

                    case "2":
                        Console.Write("ID daxil edin: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        var res = group.GetStudent(id);
                        if (res == null)
                            Console.WriteLine("Tapılmadı!");
                        else
                            res.StudentInfo();
                        break;

                    case "3":
                        Console.Write("Student fullname: ");
                        string sname = Console.ReadLine();

                        Console.Write("Point: ");
                        int point = Convert.ToInt32(Console.ReadLine());

                        Student s = new Student(sname, point);
                        group.AddStudent(s);
                        break;

                    case "0":
                        return;
                }
            }
        }
    }


}
