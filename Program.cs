// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentRegistrationnamespace;

namespace StudentRegistration
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var welcomeMessage = "Welcome  to .NET Employment";
            Console.WriteLine(welcomeMessage);

            // enter students name
            Console.WriteLine("Student name: ");
            String? rawName = Console.ReadLine(); 

            // ensuring a name is entered
            String name = (String.IsNullOrEmpty(rawName)? " Anonymous user" :  rawName);
            name = name.Trim();

            // Preffered programming language
            Console.WriteLine("Preferred Programming Language: ");
            String? rawPPL = Console.ReadLine();

            String PPL = (String.IsNullOrEmpty(rawPPL) ? " Programming Language" :  rawPPL);
            String namePPL = name.Trim();

            // string manipulation
            //cleanname cleans up the code
            String nameUpper = name.ToUpper();

            var studentRegistration = $@"
                                        *****************************************
                                        STUDENT REGISTRATION
                                        *****************************************
                                        NAME: {nameUpper}
                                        PREFERED PROGRAMMING LANGUAGE: {PPL}
                                        *****************************************";

            Console.WriteLine(studentRegistration);


                }
    }
}