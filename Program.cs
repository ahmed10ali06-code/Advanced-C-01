namespace Advanced_C_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Container<int> container = new Container<int>();
            container.Add(5);
            container.Add(78);
            container.Add(6);
            container.Add(2);
            container.Add(4);
        }
    }

    #region Q1
    //Generic class is a class can take any type of parameter by declaring with a type parameter (T) which is replaced by the type
    //Generic class has more security, better preformence and code reuseability means you have to write it once and it will applay on every type
    #endregion
}
