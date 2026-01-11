namespace H8
{
    //1
    //public delegate double Calc(double a, double b);
    //public class Program
    //{
    //    public static double Add(double a, double b) => a + b;
    //    public static double Subtract(double a, double b) => a - b;
    //    public static double Multiply(double a, double b) => a * b;
    //    public static double Divide(double a, double b) => (b != 0) ? a / b : throw new Exception("Error: divide by zero.");
    //    static void Main(string[] args)
    //    {
    //        Calc calc = Subtract;
    //        CalculatorDisplay(Add, 20, 10);
    //        CalculatorDisplay(Subtract, 20, 10);
    //        CalculatorDisplay(Divide, 20, 10);
    //        CalculatorDisplay(Multiply, 20, 10);
    //    }
    //    public static void CalculatorDisplay(Calc calc, double a, double b) => Console.WriteLine($"Result: {calc(a, b)}");
    //}

    //2
    //public class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Func<int, bool> isEven = n => n % 2 == 0;
    //        Func<int, bool> moreThanTen = n => n > 10;
    //        Func<int, bool> divByThree = n => n % 3 == 0;

    //        Console.WriteLine("Even");
    //        Check(6, isEven);

    //        Console.WriteLine("More then ten");
    //        Check(9, moreThanTen);

    //        Console.WriteLine("Divide by three");
    //        Check(9, divByThree);
    //    }

    //    static void Check(int number, Func<int, bool> func)
    //    {
    //        if (func(number))
    //            Console.WriteLine($"Number {number} - true");
    //        else
    //            Console.WriteLine($"Number {number} - false");
    //    }
    //}

    //3
    //public class Program
    //{
    //    static void ToUpper(string s) => Console.WriteLine(s.ToUpper());
    //    static void Length(string s) => Console.WriteLine(s.Length);
    //    static void Stars(string s) => Console.WriteLine("*" + s + "*");

    //    static void Main(string[] args)
    //    {
    //        Action<string> a = ToUpper;
    //        Action<string> b = Length;
    //        Action<string> c = Stars;

    //        Action<string> all = a + b + c;

    //        all("cat");
    //    }
    //}

    //4
    //public class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Func<int, int> square = x => x * x;
    //        Func<int, int> multTwo = x => x * 2;
    //        Func<int, int> minusFive = x => x - 5;

    //        Console.WriteLine("Square");
    //        Console.WriteLine(square(5));
    //        Console.WriteLine("Multiply by two");
    //        Console.WriteLine(multTwo(5));
    //        Console.WriteLine("Minus five");
    //        Console.WriteLine(minusFive(5));
    //    }
    //}

    //5 
    public class Student
    {
        public string Name;
        public int Avg;

        public Student(string name, int avg)
        {
            Name = name;
            Avg = avg;
        }
    }

    public class Program
    {
        public delegate bool StudentCheck(Student s);
        static bool AvgMore75(Student s)
        {
            return s.Avg > 75;
        }
        static bool NameStartsWithA(Student s)
        {
            return s.Name[0] == 'A';
        }

        static void Main(string[] args)
        {
            Student s1 = new Student("Felix", 80);
            Student s2 = new Student("Alex", 71);

            StudentCheck check;

            check = AvgMore75;
            Show(s1, check);
            Show(s2, check);

            check = NameStartsWithA;
            Show(s1, check);
            Show(s2, check);
        }
        static void Show(Student s, StudentCheck check)
        {
            if (check(s))
                Console.WriteLine($"{s.Name} fits");
            else
                Console.WriteLine($"{s.Name} doesn`t fit");
        }
    }
}
