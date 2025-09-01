using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pino_SimpleInheritance
{
    // Base class
    class Student
    {
        public string Name { get; set; }
        public string Program { get; set; }

        public void BasicInfo()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Program: {Program}");
        }
    }

    // Derived class RegularStudent
    class RegularStudent : Student
    {
        public string Section { get; set; }

        public void SectionEnrolled()
        {
            Console.WriteLine($"Section: {Section}");
        }
    }

    // Derived class IrregularStudent
    class IrregularStudent : Student
    {
        public int UnitsEnrolled { get; set; }

        public void EnrolledSemUnits()
        {
            Console.WriteLine($"Units Enrolled: {UnitsEnrolled}");
        }
    }
}
