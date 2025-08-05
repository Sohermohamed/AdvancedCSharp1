using System.Collections;

namespace AdvancedCSharp1
{
    internal class Program
    {
        #region Q2
        public static void ReverseArrayList(ArrayList list)
        {
            int left = 0;
            int right = list.Count - 1;
            while (left < right)
            {
                object temp = list[left];
                list[left] = list[right];
                list[right] = temp;

                left++;
                right--;
            }
        }
        #endregion

        #region Q3
        public static List<int> GetEvenNumbers(List<int> arr)
        {
            List<int> evennumber = new List<int>();
            foreach (var item in arr)
            {
                if (item % 2 == 0)
                {
                    evennumber.Add(item);
                }
            }
            return evennumber;
        }
        #endregion

        #region Q5
        static int FirstNonRepeatedCharIndex(string input)
        {
            Dictionary<char, int> charCount = new Dictionary<char, int>();

            foreach (char c in input)
            {
                if (charCount.ContainsKey(c))
                    charCount[c]++;
                else
                    charCount[c] = 1;
            }
            for (int i = 0; i < input.Length; i++)
            {
                if (charCount[input[i]] == 1)
                    return i;
            }

            return -1;
        } 
        #endregion
        static void Main(string[] args)
        {
            #region Q1
            var rangee = new Range<int>(40, 50);
            Console.WriteLine(rangee.Min);
            Console.WriteLine(rangee.Max);
            Console.WriteLine(rangee.IsInRange(45));
            Console.WriteLine(rangee.Length());
            #endregion

            #region Q2
             ArrayList mylist =new ArrayList() { 10, 20, 30, 40, 50, 60, 70, 80, 90 ,100};
            
            Console.WriteLine("arrlist before reverse");
            foreach (var i in mylist)
                Console.Write(i+" ");
                Console.WriteLine();

            ReverseArrayList(mylist);

            Console.WriteLine("arrlist after reverse");
            foreach (var i in mylist)
              Console.Write(i + " ");
              Console.WriteLine();

            #endregion

            #region Q3

            List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            List<int> evenNumbers = GetEvenNumbers(numbers);
            foreach (var number in evenNumbers)
            {
                Console.Write(number+" ");
            }

            #endregion

            #region Q4
            
            FixedSizeList<int> fixedSizeList = new FixedSizeList<int>(5);
            fixedSizeList.add(5);
            fixedSizeList.add(10);
            fixedSizeList.add(15);
            fixedSizeList.add(20);
            fixedSizeList.add(25);
            Console.WriteLine(fixedSizeList.Count);
            Console.WriteLine(fixedSizeList.Get(2));
            // fixedSizeList.add(30); // This will throw an exception since the list is full
            #endregion

            #region Q5
            string test = "Soherr";
            int index = FirstNonRepeatedCharIndex(test);
            Console.WriteLine($"First non-repeated character index: {index}"); // first non-repeated character is 'S' at index 0
            #endregion




        }
    }
}
