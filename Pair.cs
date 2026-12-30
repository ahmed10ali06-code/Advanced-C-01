using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced_C_01
{
    internal class Pair<TKey,TValue>
    {
        // multiple type parameters it's a generic class has more than one placeholder type in the case has two (TKey,TValue).
        public TKey key { get; set; }
        public TValue Value { get; set; }
        public Pair(TKey key, TValue value)
        {
            this.key = key;
            Value = value;
        }

        public void print()
        {
            Console.WriteLine($"{key} , {Value}");
        }
        public override string ToString()
        {
            return $"({key} , {Value})";
        }

    }
}
