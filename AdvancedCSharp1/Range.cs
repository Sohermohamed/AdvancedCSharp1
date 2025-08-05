using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCSharp1
{
    class Range<T> where T : IComparable<T>
    {
        public T Min { get; set; }
        public T Max { get; set; }

        public Range(T _min, T _max)
        {
            Min = _min;
            Max = _max;
        }

        public bool IsInRange(T value)
        {
            return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;

        }

        public T Length()
        {
            dynamic min = Min;
            dynamic max = Max;
            return max - min;
        }
    }
}
