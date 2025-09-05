using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pino_InheritanceWithConstructor
{
    // Khein Retsel B. Pno
    // BSIT-301
    // EXER_07: Simple Inheritance with Constructor    
    class Program
    {
        static void Main(string[] args)
        {
            // Hardcoded data for Regular Student
            RegularStudent regStudent = new RegularStudent("Khein", "Information Technology", "Section A");

            // Hardcoded data for Irregular Student
            IrregularStudent irregStudent = new IrregularStudent("Krystel", "Information Technology", 15);

            // Display Results
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("--- Regular Student Information ---");
            regStudent.BasicInfo();
            regStudent.SectionEnrolled();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n--- Irregular Student Information ---");
            irregStudent.BasicInfo();
            irregStudent.EnrolledSemUnits();

            Console.ReadLine(); 
        }
    }
}


