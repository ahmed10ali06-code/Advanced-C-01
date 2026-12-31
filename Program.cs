using System.Numerics;

namespace Advanced_C_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1-3

            //Container<int> container = new Container<int>();
            //container.Add(5);
            //container.Add(78);
            //container.Add(6);
            //container.Add(2);
            //container.Add(4);
            //Pair<string, int> pair1 = new Pair<string, int>("Ahmed", 20);
            //Pair<int, string> pair2 = new Pair<int, string>(30, "Omar");
            //Pair<Pair<int, string>, int> pair3 = new Pair<Pair<int, string>, int>(new Pair<int, string>(50, "Amr"), 60);
            //pair1.print();
            //pair2.print();
            //pair3.print();
            #endregion
            #region Q4
            //Generic method is a method that takes T type parametar and then replace it with the actual type when it called
            //int x = 10, y = 20;
            //Console.WriteLine($"x = {x}, y ={y}");
            //Swap(ref x,ref y);

            //Console.WriteLine($"x = {x}, y ={y}");
            #endregion
            #region Q5
            //int x = 20, y = 50;
            //Console.WriteLine(FindMax(x,y));
            //Console.WriteLine(FindMax("Ahmed", "Omar"));
            //Console.WriteLine(FindMax("Ahmed", "ziad"));
            #endregion
            #region Q13
            SafeList<int> safe = new SafeList<int>();
            SafeList<string> safe1 = new SafeList<string>();
            safe.Add(5);
            safe.Add(4);
            safe.Add(64);
            safe.Add(23);
            safe.Add(12);
            Console.WriteLine(safe.Get(5));
            Console.WriteLine(safe.Get(-5));
            Console.WriteLine(safe.Get(10));
            Console.WriteLine(safe.Get(2));
            Console.WriteLine("------------------");
            safe1.Add("Ahmed");
            safe1.Add("Omer");
            safe1.Add("Ali");
            Console.WriteLine(safe1.Get(2));
            Console.WriteLine(safe1.Get(3));
            Console.WriteLine(safe1.Get(0));
            Console.WriteLine(safe1.Get(-5));
            #endregion
            #region Q18
            //static members have the same behavior but it will separate each type and deal with them individually
            //if we have static counter and we count with int to 5
            //and add another counter but we used string itt will start count from 0 not 5
            //you will have 2 separate counters
            #endregion
            #region Q19
            //generic class can inherit from another class by passing its own type parametar to the parent if the child is generic also
            //but if the child isn't gereic it pass it's own type
            //and When overriding a generic method the override must also be generic

            #endregion
        }

        public static void Swap<T>(ref T x,ref  T y)
        {
            T temp = x;
            x = y;
            y = temp;

        }
        public static T FindMax<T>(T x, T y) where T : IComparable<T>
        {
            if(x.CompareTo(y) >0)
            {
                return x;
            }
            return y;
        }
        #region Q7
        //'struct' constraint is way to say this Generic method or class will only take value types like int, double, struct, short
        public static void FindMaxstruct<T>(T x, T y) where T : struct
        {
            Console.WriteLine("only takes value type");

        }
        #endregion
        #region Q8
        //'class' constraint means this Generic will only take a reference types
        public static void FindMaxClass<T>(T x, T y) where T : class
        {
            Console.WriteLine("only takes reference type");
        }
        #endregion
        #region Q9
        //'new()' constraint means this Generic will allow the creation of new T() inside this Generic, the type will have parameterless constructor
        public static T FindMaxNew<T>(T x, T y) where T :new()
        {
            return new T();
        }
        #endregion
        #region Q10
        // interface constraint: means T must implement interface
        public static T FindMaxInterface<T>(T x, T y) where T : IComparable<T>
        {
            return x.CompareTo(y) > 0 ? x : y;
        }
        #endregion
        #region Q11
        // base class constraint: T must inherite from class
        public static void FindNamebaseClass<T>(T x, T y) where T : Container<T>
        {
            Console.WriteLine(x.Name);
            
        }
        #endregion
        #region Q12
        public static T FindMaxMix<T>(T x, T y) where T : Container<T>, IComparable<T> , new()
        {
            if (x.CompareTo(y) > 0)
            {
                return new T();
            }
            else return x.Name;
        }

        #endregion
        #region Q13
        //default Keyword gives the default value to T
        //if int or double set it to 1
        //string or class set it to Null
        //bool set it false

        #endregion
    }

    #region Q1
    //Generic class is a class can take any type of parameter by declaring with a type parameter (T) which is replaced by the type
    //Generic class has more security, better preformence and code reuseability means you have to write it once and it will applay on every type
    #endregion
}
