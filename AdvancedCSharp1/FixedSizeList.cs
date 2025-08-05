using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCSharp1
{
    class FixedSizeList<T>
    {
        private T[] items;
        private int count=0;
        private int capacity;

        public int Count => count;
        public int Capacity => capacity;


        public FixedSizeList(int capacity)
        {
            this.capacity = capacity;
            items = new T[capacity];
        }

        public void add(T item)
        {
            if (count >= capacity)
            {
                throw new InvalidOperationException("List is full");
            }
            items[count]=item;
            count++;
        }
        public T Get(int index)
        {
            if (index < 0 || index >= count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range");
            }
            
            return items[index];

        }

    }
}
