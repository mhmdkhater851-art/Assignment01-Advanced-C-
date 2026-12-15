using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment01_Advanced_C_
{
    public class Container<T>
    {
        private List<T> values = new List<T>();
        public void Add(T value)
        {
            values.Add(value);
        }

        public T Get(int index)
        {
            return values[index];
        }
    }
}
