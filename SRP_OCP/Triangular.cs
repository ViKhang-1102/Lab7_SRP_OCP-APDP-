using System;

namespace SRP_OCP
{
    public class Triangular : IShape
    {
        public string ShapeName => "Triangular";
        public double Base { get; set; }
        public double Height { get; set; }
        public Triangular(double baselength, double height)
        {
            Base = baselength;
            Height = height;
        }
        public double Area()
        {
            return 0.5 * Base * Height;
        }
    }
}