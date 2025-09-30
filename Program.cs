using System;

namespace ConsoleApp19
{
    class Program
    {
        static void Main(string[] args)
        {
            Car firstCar = new Car();
            Console.WriteLine("brand=toyota", firstCar.Brand);
            Console.WriteLine("colour=skyblue", firstCar.Colour);
            Console.WriteLine("licenseplate=1234", firstCar.Licenseplate);
            ;
        }
    }
    class Car
    {
        private double brand;
        private double colour;
        private double licenseplate;
        public Car()
        {
            brand = 0.0;
            colour = 0.0;
            licenseplate = 0.0;
        }
        public Car(double toyota, double skyblue, double a156)
        {
            brand = toyota;
            colour = skyblue;
            licenseplate = a156;
        }
        public double Brand
        {
            get
            {
                return brand;
            }
            set
            {
                brand = value;
            }
        }
        public double Colour
        {
            get
            {
                return colour;
            }
            set
            {
                colour = value;
            }
        }
        public double Licenseplate
        {
            get
            {
                return licenseplate;
            }
            set
            {
                licenseplate = value;
            }
        }
    }   
}
