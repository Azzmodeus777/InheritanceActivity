using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pino_SimpleInheritance
{
    // Khein Retsel B. Pino
    // Section: BSIT-301
    // Exercise Title: EXER_06: Simple Inheritance

    class Program
    {
        static void Main(string[] args)
        {
            // Instantiate RegularStudent
            RegularStudent regStudent = new RegularStudent()
            {
                Name = "Khein Pino",
                Program = "BS Information Technology",
                Section = "Section A"
            };

            // Instantiate IrregularStudent
            IrregularStudent irregStudent = new IrregularStudent()
            {
                Name = "Krystel Reyes",
                Program = "BS Information Technology",
                UnitsEnrolled = 21
            };

            Console.WriteLine("Regular Student Information:");
            regStudent.BasicInfo();
            regStudent.SectionEnrolled();

            Console.WriteLine("\nIrregular Student Information:");
            irregStudent.BasicInfo();
            irregStudent.EnrolledSemUnits();

            Console.ReadLine();
        }
    }
}


