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
            int x = 20, y = 50;
            Console.WriteLine(FindMax(x,y));
            Console.WriteLine(FindMax("Ahmed", "Omar"));
            Console.WriteLine(FindMax("Ahmed", "ziad"));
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
    }

    #region Q1
    //Generic class is a class can take any type of parameter by declaring with a type parameter (T) which is replaced by the type
    //Generic class has more security, better preformence and code reuseability means you have to write it once and it will applay on every type
    #endregion
}
