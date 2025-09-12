using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pino_InheritanceUserInput
{
    // Base class representing a generic Shoe
    class Shoe
    {
        protected string brand;   // Brand name of the shoe
        protected double size;    // Shoe size

        // Constructor initializes brand and size
        public Shoe(string brand, double size)
        {
            this.brand = brand;
            this.size = (size > 0) ? size : 0;  // Validate size (must be > 0)
        }

        // Virtual method so derived classes can override it
        public virtual void DisplayDetails()
        {
            Console.WriteLine("\nShoe Details:");
            Console.WriteLine("Brand: " + brand);
            Console.WriteLine("Size: " + size);
        }
    }

    // Derived class for Running Shoes
    class RunningShoes : Shoe
    {
        private string cushioning;  // Cushioning type
        private string traction;    // Traction level

        // Constructor calls base (Shoe) constructor
        public RunningShoes(string brand, double size, string cushioning, string traction) : base(brand, size)
        {
            this.cushioning = cushioning;
            this.traction = traction;
        }

        // Override to add more details
        public override void DisplayDetails()
        {
            base.DisplayDetails();  // Show common details
            Console.WriteLine("Cushioning: " + cushioning);
            Console.WriteLine("Traction: " + traction);
        }
    }

    // Derived class for Formal Shoes
    class FormalShoes : Shoe
    {
        private string material;  // Material type
        private string style;     // Shoe style

        // Constructor calls base (Shoe) constructor
        public FormalShoes(string brand, double size, string material, string style) : base(brand, size)
        {
            this.material = material;
            this.style = style;
        }

        // Override to add more details
        public override void DisplayDetails() 
        {
            base.DisplayDetails();  // Show common details
            Console.WriteLine("Material: " + material);
            Console.WriteLine("Style: " + style);
        }
    }

}
