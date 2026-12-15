namespace Assignment01_Advanced_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            // What is a generic class? Why use generics?
            // A generic class is a clss defined with a type parameter like ==> Box<T> so the actual type is specified when you create the object
            // We use generics for type safty, code reuse, and better performance since we avoid casting and boxing / unboxing
            #endregion

            #region Q03
            // What are multiple type parameters?
            // Multiple type parameters let generic class work with more than one type at the same time 
            #endregion

            #region Q04
            // What is a generic method? 
            // A generic method is a method with its own type so it can work with any type like Swap<T> which swaps values of the same type
            #endregion

            #region Q06
            // What is a generic interface?
            // A generic interface is an interface with a type parameter, like IRepository<T>
            // It defines a contract that can work with any type and the implementation class specifies the actual type
            #endregion

            #region Q07
            // What is the 'struct' constraint? Write an example.
            // The struct constraint where T : struct, restricts the type parameter to non-nullable value types such as int, double, and custom structs.
            // Example :
            /*
             * public class Box<T> where T : struct
             * {
             *    public T Value { get; set; }
             *    public Box(T value)
             *    {
             *       Value = value;
             *    }
             *  }  
             */
            #endregion

            #region Q08
            // What is the 'class' constraint? Write an example
            // The class constraint, where T : class, restricts the type parameter to reference types, so it can be assigned null
            // Example :
            /*
             *   public class Student
             *   {
             *     public string Name { get; set; }
             *   }
             *   public class Holder<T> where T : class
             *   {
             *       public T Item { get; set; }
             *       
             *       public void Clear()
             *       {
             *           Item = null;
             *       }
             *       public bool IsEmpty()
             *       {
             *            return Item == null;
             *       }
             *   }
             *   
             */
            #endregion

            #region Q09
            // What is the 'new()' constraint? Write an example.
            // The new() constraint requires the type argument to have a public parameterless constructor, so we can create instances of T inside the generic class.
            // Example:
            /*
             * public class Person
             * {
             *    public string Name { get; set; }
             * }
             * public class Factory<T> where T : new()
             * {
             *    public T Create()
             *    {
             *        return new T();
             *    }
             * } 
             */
            #endregion

            #region Q10
            // What is the interface constraint? Write an example
            // The interface constraint, where T : IPrintable, requires the type argument to implement the specified interface, so we can call its members on T
            // Example:
            /*
             * public interface IPrintable
             * {
             *    void Print();
             * }
             * public class Person : IPrintable
             * {
             *    public string Name { get; set; }
             *    
             *    public void Print()
             *    {
             *        Console.WriteLine($"Person: {Name}");
             *    }
             * }
             * public class Car
             * {
             *   public string Model { get; set; }
             * }
             * public class Printer<T> where T : IPrintable
             * {
             *   public void PrintItem(T item)
             *   {
             *      item.Print();
             *   }
             * }
             * ==> In Main :
             *   Printer<Person> p = new Printer<Person>();
             *    p.PrintItem(new Person { Name = "Ahmed" }); ==>  Person: Ahmed
             *    
             *    Printer<Car> c = new Printer<Car>(); ==> Compile time error
             */
            #endregion

            #region Q11
            // What is the base class constraint? Write an example.
            // The base class constraint, where T : Person, requires the type argument to be Person or a class derived from it, so we can access Person's members on T
            /*
             * public class Person
             * {
             *    public string Name { get; set; }
             * }
             * public class Student : Person
             * {
             *    public int Grade { get; set; }
             * }
             * public class Car
             * {
             *    public string Model { get; set; }
             * }
             * public class Printer<T> where T : Person
             * {
             *    public void ShowName(T item)
             *    {
             *       Console.WriteLine(item.Name);
             *    }
             * }
             * 
             * ==> In Main:
             * Printer<Person> p1 = new Printer<Person>();
             * p1.ShowName(new Person { Name = "Ahmed" }); ==> output : Ahmed  
             * Printer<Student> p2 = new Printer<Student>();
             * p2.ShowName(new Student { Name = "Mohamed", Grade = 90 }); ==> Output: Mohamed
             * 
             * Printer<Car> p3 = new Printer<Car>(); ==> Invalid
             * 
             */
            #endregion

            #region Q12
            // How do you apply multiple constraints? Write an example.
            // Multiple constraints are applied by listing them after the where keyword, separated by commas, and the type argument must satisfy all of them.
            /*
             * public interface IPrintable
             * {
             *   void Print();
             * }
             * public class Person : IPrintable
             * {
             *    public string Name { get; set; } = "Unknown";
             *    
             *     public void Print()
             *     {
             *        Console.WriteLine($"Person: {Name}");
             *     }
             * }
             * public class Manager<T> where T : class, IPrintable, new()
             * {
             *    public T CreateAndPrint()
             *    {
             *     T item = new T();
             *     item.Print();
             *     return item;
             *    }
             * }
             * 
             * ==> In Main :
             * Manager<Person> m = new Manager<Person>();
             * m.CreateAndPrint(); ==> Output: Person: Unknown
             */
            #endregion

            #region Q13
            // What does the 'default' keyword do in generics?
            // The default keyword returns the default value of type T: null for reference types, and zero (or false) for value types
            #endregion

            #region Q14
            // Write a SafeList<T> that returns default when the index is  invalid

            T SafeGet<T>(List<T> list, int index)
            {
                if (index < 0 || index >= list.Count)
                    return default(T);

                return list[index];
            }

            List<int> numbers = new List<int> { 10, 20 };
            Console.WriteLine(SafeGet(numbers, 1));    // Output: 20
            Console.WriteLine(SafeGet(numbers, 5));    // Output: 0
            Console.WriteLine(SafeGet(numbers, -1));   // Output: 0

            List<string> names = new List<string> { "Ahmed" };
            Console.WriteLine(SafeGet(names, 0));          // Output: Ahmed
            Console.WriteLine(SafeGet(names, 3) == null);  // Output: True

            #endregion
        }
    }
}
