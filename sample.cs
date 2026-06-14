using System;

namespace HelloDotnet
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, .NET Developer!");

            Console.Write("What is your name? ");
            string name = Console.ReadLine();

            Console.WriteLine($"Welcome to Week 1, {name}!");
        }
    }
}
