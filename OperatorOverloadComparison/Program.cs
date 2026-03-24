using System;

namespace OperatorOverloadingEx1
{
    public class Calculator
    {
        public int number { get; set; }

        // a) operator ++
        public static Calculator operator ++(Calculator c)
        {
            c.number++;
            return c;
        }

        // b) operator --
        public static Calculator operator --(Calculator c)
        {
            c.number--;
            return c;
        }

        // c) operator <
        public static bool operator <(Calculator c1, Calculator c2)
        {
            return c1.number < c2.number;
        }

        // d) operator >
        public static bool operator >(Calculator c1, Calculator c2)
        {
            return c1.number > c2.number;
        }

        // e) operator +
        public static Calculator operator +(Calculator c1, Calculator c2)
        {
            return new Calculator { number = c1.number + c2.number };
        }

        // f) operator -
        public static Calculator operator -(Calculator c1, Calculator c2)
        {
            return new Calculator { number = c1.number - c2.number };
        }

        static void Main(string[] args)
        {
            Random r = new Random();

            Calculator[] numbers = new Calculator[10];

            Console.Write("Original Numbers= ");
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = new Calculator();
                numbers[i].number = r.Next(1, 100);
                Console.Write(" " + numbers[i].number);
            }

            Console.WriteLine();

            // ++ and --
            Console.Write("New Numbers +1 or -1= ");
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i].number % 2 == 0)
                {
                    numbers[i]++;   // even → +1
                }
                else
                {
                    numbers[i]--;   // odd → -1
                }
                Console.Write(" " + numbers[i].number);
            }

            Console.WriteLine();

            // +
            Calculator numToAdd = new Calculator();
            numToAdd.number = r.Next(1, 20);

            Console.Write($"Numbers + {numToAdd.number} = ");
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = numbers[i] + numToAdd;
                Console.Write(" " + numbers[i].number);
            }

            Console.WriteLine();

            // -
            Calculator numToSub = new Calculator();
            numToSub.number = r.Next(1, 20);

            Console.Write($"Numbers - {numToSub.number}= ");
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = numbers[i] - numToSub;
                Console.Write(" " + numbers[i].number);
            }

            Console.WriteLine();

            // > and <
            Calculator numToCompare = new Calculator();
            numToCompare.number = r.Next(1, 100);

            Console.WriteLine($"Numbers above or below {numToCompare.number}");

            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] > numToCompare)
                {
                    Console.WriteLine($"{numbers[i].number} is higher.");
                }
                else if (numbers[i] < numToCompare)
                {
                    Console.WriteLine($"{numbers[i].number} is lower.");
                }
                else
                {
                    Console.WriteLine($"{numbers[i].number} is equal.");
                }
            }
        }
    }
}