using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP2B_2526_Constructors
{
    internal class Student
    {
        private int _ID = 0;
        private string[] _Name = new string[2];
        private string _Course = "";
        private int _Age = 0;
        private char _Gender = (char)32;
        private Random _rnd = new Random();

        public Student()
        {
            Console.WriteLine("The class is initialized using blank constructor.");
        }

        public Student(string fName, string lName, string course, int age, char gender)
        {
            _ID = _rnd.Next(1000000);
            _Name[0] = lName;
            _Name[1] = fName;
            _Course = course;
            _Age = age;
            _Gender = gender;

            Console.WriteLine($"Student {lName} profile has been created. ID is {_ID}");
        }

        public Student(int ID,string fName, string lName, string course, int age, char gender)
        {
            _ID = ID;
            _Name[0] = lName;
            _Name[1] = fName;
            _Course = course;
            _Age = age;
            _Gender = gender;

            Console.WriteLine($"Student {lName} profile has been recreated with ID {_ID}");
        }

        public string GetID()
        {
            string temp = _ID + "";
            while (temp.Length < 6)
                temp = "0" + temp;

            return temp;
        }
        
        public string GetFullName() { return _Name[0] + ", " + _Name[1]; }

        public int GetAge() { return _Age; }

        public string GetGender()
        {
            switch(_Gender)
            {
                case 'M':
                case 'm':
                    return "Male";
                case 'F':
                case 'f':
                    return "Female";
                case 'O':
                case 'o':
                    return "Other";
                case 'U':
                case 'u':
                    return "Undisclosed";
                default:
                    return "Unknown";
            }
        }
    }
}
