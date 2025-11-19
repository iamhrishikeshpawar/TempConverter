using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;


namespace TempConverter
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome ! Please enter 'c' to use the currency converter or anything else to use the temperature converter");
            string answer = Console.ReadLine();

            if (answer =="c")
            {
                Console.WriteLine("You have selected the currency converter");
                Console.WriteLine("pls enter 'a' to convert from Rupees or anything else to convert from dollars");
                string choice = Console.ReadLine();

                if ( choice == "a")
                {
                    Console.WriteLine("Pls enter your amount in Indian Rupees");
                    float Rupees = float.Parse(Console.ReadLine());
                    float Dollars = Rupees / 86f;
                    Console.WriteLine("The amount in dollars is " + Dollars.ToString("0.00"));
                }
                else
                {
                    Console.WriteLine("Please enter your amount in dollars.");
                    float Dollars = float.Parse(Console.ReadLine());
                    float Rupees = Dollars * 86f;
                    Console.WriteLine("The amount in Rupees is : " +Rupees.ToString("0.00"));

                }
            }
            else 
            {
                Console.WriteLine("Welcome to the temperature converter!");
                Console.WriteLine("Please enter 'a' to convert farhenit to degrees and any other key for degrees to farenhit");
                string input = Console.ReadLine();

                if(input == "a")
                {
                    Console.WriteLine("Please enter the farenhit : ");
                    float farenhit = float.Parse(Console.ReadLine());
                    float degrees = (farenhit - 32) * 5 / 9;
                    Console.WriteLine(" Temperature is {0} degrees celcius", degrees.ToString("0.00"));

                }
                else
                {
                    Console.WriteLine(" Please enter the degrees : ");
                    float degrees = float.Parse(Console.ReadLine());
                    float farenhit = (degrees * 9 / 5) + 32;
                    Console.WriteLine(" Temperature is {0} farenhit",farenhit);
                }

            }
        }
    }
}