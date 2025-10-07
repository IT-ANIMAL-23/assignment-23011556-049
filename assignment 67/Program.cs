using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23011556_049
{
    internal class 1
    {
        public void Run()
    {
        Console.WriteLine("\n --- Exercise 01 - Even/Odd ---");
        // Enter the number to be checked
        Console.WriteLine("\nEnter a number: ");
        int num = Convert.ToInt32(Console.ReadLine());

        // If num is multiple of 2 then display Even
        if (num % 2 == 0)
        {
            Console.WriteLine("Number is Even");
        }

        // If not then display Odd
        else
        {
            Console.WriteLine("Number is Odd");
        }
    }
}
}




using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23011556_049
{
    internal class 2
    {
        public void Run()
    {
        //Input two numbers from the user
        Console.WriteLine("\n --- Exercise02 - Calculator ---");
        Console.WriteLine("\nEnter first number: ");
        int num1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter second number");
        int num2 = Convert.ToInt32(Console.ReadLine());

        //Input Operator from the user
        Console.WriteLine("Enter the operator(+,-,*,/): ");
        char op = Console.ReadLine()[0];


        switch (op)
        {
            case '+':
                Console.WriteLine("\n Addition of Two Numbers = " + num1 + num2);
                break;

            case '-':
                Console.WriteLine("\n Subtraction of Two Numbers = " + (num1 - num2));
                break;

            case '*':
                Console.WriteLine("\n Multiplication of Two Numbers = " + num1 * num2);
                break;

            case '/':
                Console.WriteLine("\n Division of Two Numbers = " + num1 / num2);
                break;

        }



    }
}
}



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23011556_049
{
    internal class 3
    {
        public void Run()
    {
        Console.WriteLine("\n --- Exercise03 - Grade Evaluator ---");

        //Input marks from user
        Console.WriteLine("\nEnter your marks: ");
        int num = Convert.ToInt32(Console.ReadLine());

        //Using else-if ladder for evaluationg grades
        if (num >= 85)
        {
            Console.WriteLine("\nGrade = A");
        }
        else if (num >= 70 && num <= 84)
        {
            Console.WriteLine("\nGrade = B");
        }
        else if (num >= 55 && num <= 69)
        {
            Console.WriteLine("\nGrade = C");
        }
        else if (num >= 40 && num <= 54)
        {
            Console.WriteLine("\nGrade = D");
        }
        else if (num < 40)
        {
            Console.WriteLine("\nGrade = F");
        }
        else
        {
            Console.WriteLine("Invalid!");
        }
    }
}
}



using System;

namespace _23011556_049
{
    internal class 4
    {
        public void Run()
    {
        int n, sum = 0;
        Console.Write("Enter number: ");
        n = Convert.ToInt32(Console.ReadLine());
        for (int i = 0; i <= n; i++)
        {
            sum = sum + i;
        }
        Console.WriteLine("Sum of numbers from 1 to " + n + " is " + sum);
    }
}
}



using System;
namespace _23011556_049
{
    internal class 5
    {
        public void Run()
    {
        Console.Write("Enter a number: ");
        int n = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"{n} * {i} = {n * i}");
        }
    }
}
}


using System;

namespace _23011556_049
{
    internal class 6
    {
        public void Run()
    {
        int n, fact = 1, i = 1;
        Console.Write("Enter number: ");
        n = Convert.ToInt32(Console.ReadLine());

        while (i <= n)
        {
            fact = fact * i;
            i++;
        }

        Console.WriteLine("Factorial of " + n + " is: " + fact);
    }
}
}


using System;

namespace _23011556_049
{
    internal class 7
    {
        public void Run()
    {
        int num, reverse = 0, remainder;

        Console.Write("Enter number: ");
        num = Convert.ToInt32(Console.ReadLine());

        while (num > 0)
        {
            remainder = num % 10;            // get last digit
            reverse = reverse * 10 + remainder; // add to reverse
            num = num / 10;                  // remove last digit
        }

        Console.WriteLine("Reverse is: " + reverse);
    }
}
}


using System;

namespace _23011556_049
{
    internal class 8
    {
        public void Run()
    {
        int[] arr = new int[10];
        int max, min;

        Console.WriteLine("Enter 10 numbers:");
        for (int i = 0; i < 10; i++)
        {
            Console.Write("Number " + (i + 1) + ": ");
            arr[i] = Convert.ToInt32(Console.ReadLine());
        }

        max = arr[0];
        min = arr[0];

        for (int i = 1; i < 10; i++)
        {
            if (arr[i] > max)
                max = arr[i];

            if (arr[i] < min)
                min = arr[i];
        }

        Console.WriteLine("Maximum number: " + max);
        Console.WriteLine("Minimum number: " + min);
    }
}
}



using System;

namespace _23011556_049
{
    internal class 9
    {
        public void Run()
    {
        int[] arr = new int[10];
        int evenCount = 0, oddCount = 0;

        Console.WriteLine("Enter 10 numbers:");

        for (int i = 0; i < 10; i++)
        {
            Console.Write("Number " + (i + 1) + ": ");
            arr[i] = Convert.ToInt32(Console.ReadLine());
        }

        for (int i = 0; i < 10; i++)
        {
            if (arr[i] % 2 == 0)
                evenCount++;
            else
                oddCount++;
        }

        Console.WriteLine("Total even numbers: " + evenCount);
        Console.WriteLine("Total odd numbers: " + oddCount);
    }
}
}


using System;

namespace _23011556_049
{
    internal class 10
    {
        public void Run()
    {
        int[] arr = new int[10];
        int searchNum;
        bool found = false;

        Console.WriteLine("Enter 10 numbers:");
        for (int i = 0; i < 10; i++)
        {
            Console.Write("Number " + (i + 1) + ": ");
            arr[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.Write("\nEnter a number to search: ");
        searchNum = Convert.ToInt32(Console.ReadLine());

        for (int i = 0; i < 10; i++)
        {
            if (arr[i] == searchNum)
            {
                found = true;
                break;
            }
        }

        if (found)
            Console.WriteLine("Number " + searchNum + " is found in the array.");
        else
            Console.WriteLine("Number " + searchNum + " is NOT found in the array.");
    }
}
}