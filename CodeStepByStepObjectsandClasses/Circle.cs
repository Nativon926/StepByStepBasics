using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepObjectsandClasses
{
    internal class Circle
    {

        public static void Main()
        {
            Circle circle = new Circle(2);
            Console.WriteLine(circle.ToString());
        }

        private double area;
        private double circumference;
        private double radius;

        public Circle(double r)
        {
            this.radius = r;
            area = Math.PI * Math.Pow(r, 2);
            circumference = 2 * Math.PI * radius;
        }

        public double Area {
            get { return area; }
        }

        public double Circumference
        {
            get { return circumference; }
        }

        public double Radius
        {
            get { return radius; }
            set { radius = value; }
        }

        public override string ToString()
        {
            return "Circle(r=" + radius.ToString("F2");
        }
    }
}
