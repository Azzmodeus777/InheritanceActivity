using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pino_InheritanceWithConstructor
{
    // Base class
    class Student
    {
        // Fields instead of properties
        public string Name;
        public string Program;

        // Constructor for Student class
        public Student(string name, string program)
        {
            Name = name;
            Program = program;
        }

        public void BasicInfo()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Program: {Program}");
        }
    }

    // Derived class RegularStudent
    class RegularStudent : Student
    {
        public string Section;

        // Constructor for RegularStudent calls base constructor
        public RegularStudent(string name, string program, string section) : base(name, program)
        {
            Section = section;
        }

        public void SectionEnrolled()
        {
            Console.WriteLine($"Section: {Section}");
        }
    }

    // Derived class IrregularStudent
    class IrregularStudent : Student
    {
        public int UnitsEnrolled;

        // Constructor for IrregularStudent calls base constructor
        public IrregularStudent(string name, string program, int unitsEnrolled) : base(name, program)
        {
            UnitsEnrolled = unitsEnrolled;
        }

        public void EnrolledSemUnits()
        {
            Console.WriteLine($"Units Enrolled: {UnitsEnrolled}");
        }
    }

}
