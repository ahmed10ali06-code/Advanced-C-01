using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced_C_01
{
    internal interface IRepository<T>
    {
        //Generic interface any class that implements them must specify the type argument 
        public List<T> Itmes { get; set; }
        public void Add(T item);
        public void Delete(int id);







    }
}
