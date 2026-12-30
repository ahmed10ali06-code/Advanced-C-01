using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced_C_01
{
    internal class Container<T>
    {
        public List<T> Items = new List<T>();
        public string Name { get; set; }

        public void Add(T item)
        {
            Items.Add(item);
        }
        public T Get(int number)
        {
            return Items[number];
        }
    }
}
