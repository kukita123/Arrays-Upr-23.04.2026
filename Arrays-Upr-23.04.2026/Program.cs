using System;

namespace Arrays_Upr_23._04._2026
{
    class Program
    {
        public static void Ex1(int[] array)
        {
            int count = 0;
            int[]newArr = new int[array.Length];

            for (int i = 0; i < array.Length - 1; i++)
            {
                count = 1;
                for (int j = i+1; j < array.Length; j++)
                {
                    if (array[i] == array[j])
                        count++;
                }
                newArr[i] = count;
            }
            int max = newArr[0], index = 0;
            for (int i = 1; i < newArr.Length; i++)
            {
                if (newArr[i] > max)
                {
                    max = newArr[i];
                    index = i;
                }
            }
            Console.WriteLine("Most common number: {0}, counts: {1}", array[index], max);
        }
        public static void Ex2(char[]letters, string word)
        {
            for (int i = 0; i < word.Length; i++)
            {
                for (int j = 0; j < letters.Length; j++)
                {
                    if (word[i] == letters[j])
                    {
                        Console.WriteLine("{0} -> {1}", word[i], j);
                        break;
                    }
                }
            }
        }
        public static int ModifiedArray(int[] array)
        {
            while (array.Length > 1)
            {
                int[] sums = new int[array.Length - 1];
                for (int i = 0; i < sums.Length; i++)
                {
                    sums[i] = array[i] + array[i + 1];
                }
                array = sums;
            }
            return array[0];
        }
        static void Main(string[] args)
        {
            int[] array = { 1, 3, 3, 1, 2, 3, 14, 7, 1, 3, 7 };
            Ex1(array);

            char[] letters = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h','k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'z' };
            string word = "easter";
            Ex2(letters, word);
            int[] numbers = { 1, 10, 13, 3, 4, 6 };
            Console.WriteLine(ModifiedArray(numbers));
        }
    }
}
