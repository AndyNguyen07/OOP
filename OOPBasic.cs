namespace GeometryApp
{/* public static PhanSo operator +(PhanSo a, PhanSo b)
        {
            return new PhanSo(a._tu * b._mau + b._tu * a._mau, a._mau * b._mau);
        }

        public static PhanSo operator ++(PhanSo c)
        {
            c._tu += c._mau;
            return c;
        }*/
    public class Rectangle
    {
        private double Width { get; set; }
        private double Height { get; set; }

        public Rectangle() { }

        public Rectangle(double width, double height)
        {
            this.Width = width;
            this.Height = height;
        }

        public double CalculateArea()
        {
            return Width * Height;
        }

        public double CalculateParameter()
        {
            return 2 * (Width + Height);
        }

        public void Input()
        {
            Console.WriteLine("Enter Width: ");
            Width = double.Parse(Console.ReadLine());

            Console.WriteLine("Enter Height: ");
            Height = double.Parse(Console.ReadLine());
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Rectangle: {Width} x {Height}");
            Console.WriteLine($"Area: {CalculateArea()}");
            Console.WriteLine($"Perimeter: {CalculateParameter()}");
        }
    }
}