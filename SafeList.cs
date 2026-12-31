using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced_C_01
{
    internal class SafeList<T>
    {
        public List<T> Item = new List<T>();

        public void Add(T item)
        {
            Item.Add(item);
        }
        public T Get(int index)
        {
            if(index < 0 || index >= Item.Count)
            {
                return default;
            }
            return Item[index];

        }
    }
}
