using System.Threading.Channels;

namespace Day_05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 10;
            float b = 20.5f;
            double c = 30.5000000;
            bool d = true;
           char e = 'A';
           string m = "Hello";
           Console.WriteLine( "c = {0:F2}", c);

            Console.WriteLine("Enter the number of rows:");
            int rows = int.Parse(Console.ReadLine());
            int[][] arr = new int[rows][];
            for (int i = 0; i < rows; i++)
            {
                Console.WriteLine($"Enter the elements count from Row:{i + 1}");
                int cols = int.Parse(Console.ReadLine());
                arr[i] = new int[cols];
                for (int j = 0; j < cols; j++)
                {
                    arr[i][j] = int.Parse(Console.ReadLine());
                }
            }
            for(int i = 0; i < rows; i++)
            {
                for (int j = 0; j < arr[i].Length; j++)
                {
                    Console.Write(arr[i][j] + " ");
                }
                Console.WriteLine();
            
            }
            Console.WriteLine(bool.MaxValue);   // throug error because bool is not a number
            Console.WriteLine(bool.MinValue);
            int program = 23;
            Console.WriteLine(program);
            int _program = 23;
            Console.WriteLine(_program);
            int @b = 34;       
            Console.WriteLine(@b);
            int pro_gram = 23;
            Console.WriteLine(pro_gram);
            int proGram = 23;
            Console.WriteLine(proGram);
            //Relational Operators
            int a = 10;
            int c = 20;
            Console.WriteLine((a>c));
            Console.WriteLine("a<c: "+(a<c));
            Console.WriteLine("a==c: " + (a == c));
            Console.WriteLine("a!=c: " + (a != c));
            Console.WriteLine("a<=c: " + (a <= c));
            Console.WriteLine("a>=c: " + (a >= c));
            //Logical Operators
            Console.WriteLine("a>c && a<c: " + (a > c && a < c));
            Console.WriteLine("a>c || a<c: " + (a > c || a < c));

            Console.WriteLine("enter the number");
            string num = Console.ReadLine();
            int number = int.Parse(num);
            Console.WriteLine("you entered: " + number);
            Arrays
            Console.WriteLine("Enter the size of an Array:");
            string? n = Console.ReadLine();
            int[] arr = new int[int.Parse(n)];
            Console.WriteLine("Enter the array Elements:");
            for (int i = 0; i < arr.Length; i++)
            {
               arr[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Array Elements:");
            Console.WriteLine("Array Elements are Reversed");
            for(int i=0;i<arr.Length;i++)
            { 
               Console.Write(" "+arr[i]); //Aarry Reverse
            }
            Console.WriteLine();
            Console.WriteLine("Maximum Array Element:"+arr.Max());
            Console.WriteLine("Minimum Array Element:"+arr.Min());
            Console.WriteLine("Sum of Array Elements"+arr.Sum());
            Console.WriteLine("===========================================================");
            Console.WriteLine("Array Sorting:");
            Array.Sort(arr);
            for (int i = 0; i < arr.Length; i++)
            {
               Console.Write(" " + arr[i]); //Aarry Reverse
            }

            for(int i = arr.Length - 1; i >= 0; i--)
            {
               Console.Write(" " + arr[i]); //Aarry Reverse logic way method
            }

            int max = arr[0];
            for (int i = 0; i < arr.Length; i++)
            {
               if (arr[i] > max)
               {
                   max = arr[i];
               }
            }
            Console.WriteLine("Maximum Element in Array: " + max); //logic way to find maximum element in array
        }
    }        
}
