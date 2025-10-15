using System;

namespace SRP_OCP
{
    public class Circle : IShape
    {
        public string ShapeName => "Circle";
        public double Radius { get; set; }
        public Circle(double radius)
        {
            Radius = radius;
        }
        public double Area()
        {
            return Math.PI * Radius * Radius;
        }
    }
}
