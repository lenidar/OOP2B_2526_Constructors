using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP2B_2526_Constructors
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student sample = new Student();
            sample = new Student("Hero", "Urtal", "BSIT", 20, '!');
            sample = new Student(123456, "Hero", "Urtal", "BSIT", 20, '!');
            Console.WriteLine($"ID : {sample.GetID()}");
            Console.WriteLine($"Full Name : {sample.GetFullName()}");
            Console.WriteLine($"Age : {sample.GetAge()}");
            Console.WriteLine($"Gender : {sample.GetGender()}");

            Student sample2 = new Student(456, "Jersey", "Tajo", "BSIT", 20, '!');
            Console.WriteLine($"ID : {sample2.GetID()}");
            Console.WriteLine($"Full Name : {sample2.GetFullName()}");
            Console.WriteLine($"Age : {sample2.GetAge()}");
            Console.WriteLine($"Gender : {sample2.GetGender()}");
        }
    }
}
