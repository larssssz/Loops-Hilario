using System;

class Program
{
    static void Main(string[] args)
    {
        /*#1*/

        Console.WriteLine("for loop:");
        for (int i = 10; i >= 1; i--)
        {
            Console.Write(i + " ");
        }
        Console.WriteLine("\n");


        Console.WriteLine("while loop:");
        int j = 10;
        while (j >= 1)
        {
            Console.Write(j + " ");
            j--;
        }
        Console.WriteLine("\n");


        Console.WriteLine("do-while loop:");
        int k = 10;
        do
        {
            Console.Write(k + " ");
            k--;
        } while (k >= 1);
        Console.WriteLine("\n");

        /*#2*/


        Console.WriteLine("for loop:");
        for (int i = 1; i <= 50; i++)
        {
            if (i % 2 != 0)
                Console.Write(i + " ");
        }
        Console.WriteLine("\n");


        Console.WriteLine("while loop:");
        int j = 1;
        while (j <= 50)
        {
            if (j % 2 != 0)
                Console.Write(j + " ");
            j++;
        }

        Console.WriteLine("\n");

        Console.WriteLine("do-while loop:");
        int k = 1;
        do
        {
            if (k % 2 != 0)
                Console.Write(k + " ");
            k++;
        } while (k <= 50);
        Console.WriteLine();


        /*#3 */

        Console.Write("Enter base number: ");
        int baseNum = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter exponent: ");
        int exponent = Convert.ToInt32(Console.ReadLine());


        int result = 1;
        for (int i = 1; i <= exponent; i++)
        {
            result *= baseNum;
        }
        Console.WriteLine($"for loop: {baseNum}^{exponent} = {result}");


        result = 1;
        int j = 1;
        while (j <= exponent)
        {
            result *= baseNum;
            j++;
        }
        Console.WriteLine($"while loop: {baseNum}^{exponent} = {result}");

        result = 1;
        int k = 1;
        do
        {
            result *= baseNum;
            k++;
        } while (k <= exponent);
        Console.WriteLine($"do-while loop: {baseNum}^{exponent} = {result}");

        /*#4*/

        int sum = 0;
        for (int i = 1; i <= 10; i++)
        {
            sum += i * i;
        }
        Console.WriteLine("for loop: " + sum);

        sum = 0;
        int j = 1;
        while (j <= 10)
        {
            sum += j * j;
            j++;
        }
        Console.WriteLine("while loop: " + sum);

        sum = 0;
        int k = 1;
        do
        {
            sum += k * k;
            k++;
        } while (k <= 10);
        Console.WriteLine("do-while loop: " + sum);

        /*#5*/

        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        int sumOdd = 0;
        string numStr = number.ToString();
        for (int i = 0; i < numStr.Length; i++)
        {
            int digit = numStr[i] - '0';
            if (digit % 2 != 0)
                sumOdd += digit;
        }
        Console.WriteLine("for loop: " + sumOdd);


        sumOdd = 0;
        int temp = number;
        while (temp > 0)
        {
            int digit = temp % 10;
            if (digit % 2 != 0)
                sumOdd += digit;
            temp /= 10;
        }
        Console.WriteLine("while loop: " + sumOdd);


        sumOdd = 0;
        temp = number;
        do
        {
            int digit = temp % 10;
            if (digit % 2 != 0)
                sumOdd += digit;
            temp /= 10;
        } while (temp > 0);
        Console.WriteLine("do-while loop: " + sumOdd);
    }
}
