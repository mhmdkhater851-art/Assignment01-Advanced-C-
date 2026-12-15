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
        public int Count
        {
            get { return values.Count; }
        }

        public static U FindMax<U>(Container<U> container) where U : IComparable<U>
        {
            if (container.Count == 0)
                throw new InvalidOperationException("Container is empty");

            U max = container.Get(0);
            for (int i = 1; i < container.Count; i++)
            {
                U current = container.Get(i);
                if (current.CompareTo(max) > 0)
                    max = current;
            }
            return max;
        }
    }
}
