using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using System.Xml.Serialization;


public class Car
{
    public int id { get; set; }
    public string brand { get; set; }
    public decimal price { get; set; }

    public Car()
    {
        Console.WriteLine("the new car is created..");
        id = 1;
        brand = "toyta" ;
        price =20000000 ;
    }

    public Car(int id)
    {
       this.id=id;
        Console.WriteLine($"id is ={id}");
    }
    public Car(int id ,string brand )
    {
        this.id=id; 
        this.brand=brand;
        Console.WriteLine($"id is = {id},brand is {brand}");
    }

    public Car(int id, string brand,decimal price)
    {
        this.id = id;
        this.brand = brand;
        this.price = price;
        Console.WriteLine($"id is = {id},brand is {brand},price is ={price}");
    }


}  //1
 public class Calculator 
{
    static public int sum(int x, int y)
    {
        Console.WriteLine($"add two integer {x}+{y}={x + y}");
        return x + y;
    }
    static public int sum(int x, int y, int z)
    {
        Console.WriteLine($"add three integer {x}+{y}+{z}={x + y + z}");
        return x + y + z;
    }
    static public double sum(double b, double a)
    {
        Console.WriteLine($"add  two double {b}+{a} ={b + a}");
        return a + b;
    }


}//2
public class Animal
{
    public string animalName{ get; set; }
    public string animalColor { get; set; }
    public Animal(string nameanimal ,string coloranimal)
    {
        animalName = nameanimal;
        animalColor = coloranimal;
    }

} //3
public class Dog:Animal
{
    public int ageDog  { get; set; }
 
    public Dog(string nameanimal, string coloranimal,int dogage):base(nameanimal,coloranimal)
    {
        ageDog = dogage;  
    }
}//3

public class Proudctnum
{
    public virtual int  prouduct(int x,int y)
    { return x * y; }
}//4
public class Proudctnum2:Proudctnum
{
    public new int prouduct(int x, int y)
    { return x * y *2; }
}//4

public class parent
{
    public int X { get; set; }
    public int Y { get; set; }

    public parent(int x,int y)
    {
             X = x; 
             Y = y; 
    }
    public override string ToString()
    {
        return $"({X},{Y})";
    }

}//5
public class Child:parent
{
 
     public int Z { get; set; }

    public Child(int x,int y,int z):base(x,y)
    {
         
         Z = z;    
    }

    public  override string ToString( )
    {
        return $"({X},{Y},{Z})";
    }

}//5

public class Manager 
{
    public string Name { get; set; }
    public int  Salary { get; set; }
    public Manager(string name,int salary)
    {
        Name = name;
        Salary=salary;
    }
    public Manager(Manager other)
    {
        Name = other.Name;
        Salary = other.Salary;
         
    }




}  //copy constructor

interface Ishape
{
    double Area { get; }
    void Draw();
    void PrintDetalis();
}//6,7

class Rectangle : Ishape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double w,double h)
    {
        Width = w; Height = h;
    }
    public double Area  { get { return Width*Height; }  }
    void PrintDetalis() { Console.WriteLine(""); }


    public void Draw()
    {
        Console.WriteLine("drawing rectangle");
    }

    void Ishape.PrintDetalis()
    {
        PrintDetalis();
    }
}//6
class Circle : Ishape
{
    public double Width { get; set; }
    public double Height { get; set; }

    double P = 3.14;
    double R;

    public Circle(double r)
    {
        R = r;
    }

    void Draw()
    {
        Console.WriteLine("Draw Circle");
    }

    public double Area { get { return 2 * P * R * R; } }
    void PrintDetalis()
    {
        Console.WriteLine();
    }

    void Ishape.Draw()
    {
        Draw();
    }

    void Ishape.PrintDetalis()
    {
        PrintDetalis();
    }
}
 
public interface IMoveable
{
    void Move();
}
class Car1:IMoveable
{
    public void Move() {
        Console.WriteLine("the Car is Move");
    
    }
}



public interface IReadable
{
    public void Read();

 }
public interface IWritable
{
   public void Write();

}

public class File:IWritable, IReadable
{
    public void Write()
    {
        Console.WriteLine("the method of Write..");
    }
  public void Read()
    {
        Console.WriteLine("the method of Read..");
    }
}

public abstract class Shape
{
    public virtual void Draw() { Console.WriteLine("Drawing shape"); }

    public abstract int  CalcArae();

}


public class React:Shape
{
    public int Highet { get; set; }
    public int Width { get; set; }

    public React(int h,int w)
    {
        Highet=h; Width=w;
    }

    public override void Draw() { Console.WriteLine("Draw Reactangle"); }
    public override  int  CalcArae()
    {
       return Highet*Width;
         
    }
}




namespace csharp7
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //-----1-------------------------------------------------------
            //Car c1 = new Car();
            //Car c2 = new Car(20);
            //Car c3 = new Car(30, "toyta");
            //Car c4 = new Car(40, "honda", 2000000);

            //-----------------------------------------------------------
            // Question: Why does defining a custom constructor suppress the default constructor in C#?

            // In C#, the compiler automatically creates a default (parameterless)
            // constructor only if no constructors are defined in the class.

            // If we define any custom constructor,
            // the compiler will NOT generate the default constructor.

            // This happens because the developer is now responsible
            // for controlling how objects are initialized.

            // It also prevents creating objects without required data.

            // If we still want a default constructor,
            // we must explicitly define it.

            //--------2--------------------------------------------------------------------------------------

            //Console.WriteLine(Calculator.sum(3,4));
            //Console.WriteLine(Calculator.sum(3,4,5));
            //Console.WriteLine(Calculator.sum(500,778));

            //----------------------------------------------------------------------------------------------

            //Question: How does method overloading improve code readability and reusability? 

            // Method overloading improves readability because
            // we use the same method name for related operations.
            // This makes the code easier to understand and use.

            // It improves reusability by allowing the same method
            // to handle different types or numbers of parameters
            // without creating new method names.

            //--------3------------------------------------------------------------------------------------------

            //   Dog dog = new Dog("Geraman","black",4);
            //Console.WriteLine(dog.animalName);
            //Console.WriteLine(dog.animalColor);

            //------------------------------------------------------------------------------------------------
            // Question: What is the purpose of constructor chaining in inheritance?

            // Constructor chaining in inheritance is used to ensure that
            // the base class constructor is called before the derived class constructor.
            // It also helps in reusing the base class constructor code
            // instead of duplicating initialization logic in the child class.

            //--------4----------------------------------------------------------------------------------------

            //Proudctnum p1 = new Proudctnum2();
            //Console.WriteLine(p1.prouduct(3, 3));

            //-------------------------------------------------------------------------------------------------
            //Question: How does new differ from override in method overriding? 

            // عند استخدام new:
            // يتم تنفيذ الدالة بناءً على نوع المرجع وليس نوع الكائن الحقيقي.
            // إذا كان المرجع من نوع Parent، فسيتم تنفيذ دالة Parent.

            // عند استخدام override:
            // يتم تنفيذ الدالة بناءً على نوع الكائن الحقيقي.
            // حتى لو كان المرجع من نوع Parent، سيتم تنفيذ دالة Child.

            //---------5----------------------------------------------------------------------------------------

            //parent pa= new parent(9, 7);

            // Console.WriteLine(pa.ToString()); // (9,7)

            //parent ch= new Child(9, 7,3);

            //Console.WriteLine(ch.ToString()); // (9,7,3)

            //-------------------------------------------------------------------------------------------------------
            //  Question: Why is ToString() often overridden in custom classes? 

            // عرض بيانات الكائن بشكل واضح – مثل عرض قيم الخصائص X و Y و Z
            // تسهيل عملية التصحيح (Debugging) والتسجيل (Logging) – بحيث تظهر معلومات مفيدة عند طباعة الكائنات
            // دعم السلوك متعدد الأشكال (Polymorphism) – حيث يمكن للكلاسات المشتقة تقديم تمثيلها الخاص للكائن

            //-----------------------------------------------------------------------------------------------------
            //copy Constructor

            //Manager m1 = new Manager("ahmed", 3000);
            //Console.WriteLine($"name1={m1.Name}  salary1={m1.Salary}");
            //Manager m2 =new Manager(m1);
            //Console.WriteLine();
            //m2.Name = "khaled";
            //m2.Salary = 5000; 
            //Console.WriteLine($"name2={m2.Name}  salary2={m2.Salary}");

            //---------------6---------------------------------------------------------------------------------------

            //Ishape shape = new Rectangle(50, 90);
            //shape.Draw();
            //Console.WriteLine(shape.Area);

            //--------------------------------------------------------------------------------------------------
            // Question: Why can't you create an instance of an interface directly? 

            // You cannot create an instance of an interface directly because it has no implementation
            // An interface only defines a contract (method and property signatures) without logic

            //-----------------------------------------------------------------------------------------
            //IMoveable moveable = new Car1();  
            //moveable.Move();

            //--------------------------------------------------------------------------------
            // Using an interface reference to access class methods is useful because:
            // - It enables polymorphism
            // - It reduces coupling between classes (loose coupling)
            // - It allows the program to work with objects through the interface, not the concrete class
            // - It makes the code easier to extend and maintain


            //----------------------------------------------------------------------------------
            //File myfile = new File();
            //myfile.Write();
            //myfile.Read();
            //or

            //IWritable w = new File();
            //w.Write();
            //IReadable r=new File();
            //r.Read();

            //-----------------------------------------------------------------------------
             Shape shape = new React(5,3);
            shape.Draw();
            Console.WriteLine($"Area is ={shape.CalcArae()}");

           
 
            Console.ReadLine();
        }
    }
}