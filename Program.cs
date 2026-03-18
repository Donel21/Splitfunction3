using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace Splitfunction3
{
    internal class Program
    {
        static void Main(string[] args) //cant call static into a non static
        {
            string[] keywords = { "software", "web", "array", "oop", "debugging" };

            string[] reponce = {"Software development is the process of designing, building, testing, and maintaining software applications.",
                "Web development focuses on building websites and web applications using technologies like HTML, CSS, JavaScript, and backend languages.",
                "An array is a data structure that stores multiple values of the same type in a single variable.",
                "OOP stands for Object-Oriented Programming. It uses concepts like classes, objects, inheritance, polymorphism, abstraction, and encapsulation.",
                "Debugging is the process of identifying and fixing errors or bugs in a program."};

            while (true)
            {
                WriteLine("ask any related to software develop");
                string questions = ReadLine().ToLower();

                if (questions == "exit")
                {
                    WriteLine("good bye");
                    break;
                }

                string[] splitted = questions.Split(' ');

                bool found = false;

                foreach (string s in splitted) 
                {
                    for (int i = 0; i < keywords.Length; i++) 
                    
                    {
                     if(s == keywords[i])

                        {
                            WriteLine($"chatbot: {reponce[i]}");
                        }
                    }

                    /*if (! found) 
                    
                    {
                        WriteLine("Rephrase or ask related software development question");
                    }*/ 
                }
            }
        }
    }
}
