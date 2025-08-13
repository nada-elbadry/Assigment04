using Assigment04.Part01;
using Assigment04.Part02;
using System.Numerics;

class Program
{
   static void Main (string[] args)
    {
        #region Part 01
        #region Q1)
        Calculator calc = new Calculator();
        Console.WriteLine(calc.Add(2, 3));
        Console.WriteLine(calc.Add(1, 2, 3));
        Console.WriteLine(calc.Add(2.5, 3.5));
        #endregion

        #region Q2

        Rectangle r1 = new Rectangle();
        Rectangle r2 = new Rectangle(4, 5);
        Rectangle r3 = new Rectangle(7);
        Console.WriteLine(r1);
        Console.WriteLine(r2);
        Console.WriteLine(r3);

        #endregion

        #region Q3) 
        ComplexNumber c1 = new ComplexNumber { Real = 2, Img = 5 };
        ComplexNumber c2 = new ComplexNumber { Real = 4, Img = 3 };

        ComplexNumber sum = c1 + c2;
        ComplexNumber diff = c1 - c2;

        Console.WriteLine($"C1 = {c1}");
        Console.WriteLine($"C2 = {c2}");
        Console.WriteLine($"Sum = {sum}");
        Console.WriteLine($"Difference = {diff}");
        #endregion

        #region Q4)

        Employee emp = new Employee();
        emp.Work();
        Manager mgr = new Manager();
        mgr.Work();

        #endregion

        #region Q5)

        BaseClass b = new BaseClass();
        b.DisplayMessage();
        DerivedClass1 d1 = new DerivedClass1();
        d1.DisplayMessage();
        DerivedClass2 d2 = new DerivedClass2();
        d2.DisplayMessage();
        BaseClass b2 = new DerivedClass2();//Dynamic Binding
        b2.DisplayMessage();

        #endregion
        #endregion


        #region Part 02
        Duration D1a = new Duration(1, 10, 15);
        Console.WriteLine(D1a);

        Duration D1b = new Duration(3600);
        Console.WriteLine(D1b); // Hours: 1, Minutes :0, Seconds :0

        Duration D2 = new Duration(7800);
        Console.WriteLine(D2);  // Hours: 2, Minutes :10, Seconds :0

        Duration D3 = new Duration(666);
        Console.WriteLine(D3);  // Minutes :11, Seconds :6

        // تشغيل باقي العمليات كما في المطلوب
        Duration D1 = new Duration(1, 10, 15);
        Duration D4 = D1 + D2;
        Console.WriteLine(D4);

        Duration D5 = D1 + 7800;
        Console.WriteLine(D5);

        Duration D6 = 666 + D5;
        Console.WriteLine(D6);

        Duration D7 = ++D1;
        Console.WriteLine(D7);

        Duration D8 = --D2;
        Console.WriteLine(D8);

        D1 = D1 - D2;
        Console.WriteLine(D1);

        Console.WriteLine(D1 > D2);
        Console.WriteLine(D1 <= D2);

        if (D1) Console.WriteLine("D1 is positive");

        DateTime dt = (DateTime)D1;
        Console.WriteLine(dt);

        #endregion



    }
}