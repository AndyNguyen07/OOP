namespace OOP.KHTN2012
{
    public static class KHTN2012
    {
        public static void Run()
        {
            Console.WriteLine("Bài Tập OOP KHTN 2012");

            //Bài 1 : Phân Số
            Console.WriteLine("\nBÀI TẬP PHÂN SỐ");
            PhanSo a = new PhanSo(1, 3);
            PhanSo c;
            int b = -8;
            c = a + new PhanSo(b);
            Console.WriteLine($"c = {a} + {b} = {c}"); 
            ++c;
            Console.WriteLine($"Sau khi ++c: {c}");

            //Bài 2: Number
            Console.WriteLine("\nBÀI TẬP LỚP NUMBER");
            var numbers = new List<Number>();
            numbers.Add(new Integer {A = 100});
            numbers.Add(new Fraction {Nominator = 1, Denominator = 2});
            foreach (var number in numbers)
            {
                number.Print();
            }

            //Bài 3: Calculus
            Console.WriteLine("\nBÀI TẬP ĐẠO HÀM");
            double x = 0;
            double y1 = Calculus.DeriveProduct(Sin.Instance, Cos.Instance, x);
            double y2 = Calculus.DeriveQuotient(Sin.Instance, Cos.Instance, x);
            double y3 = Calculus.DeriveSum(Sin.Instance, Cos.Instance, x);
            double y4 = Calculus.DeriveCompositeFunction(Sin.Instance, Cos.Instance, x);

            Console.WriteLine($"Product Derivative of {x} is : {y1}");
            Console.WriteLine($"Quotient Derivative of {x} is {y2}");
            Console.WriteLine($"Sum Derivative of {x} is {y3}");
            Console.WriteLine($"Composite Function Derivative of {x} is {y4}");
        }
    }
    public class PhanSo
    {
        private int _tu;
        private int _mau;
        public int Tu {get; set; }
        public int Mau {get; set; }

        public PhanSo(int Tu = 0, int Mau = 1)
        {
            _tu = Tu;
            if (Mau == 0)
            {
                throw new ArgumentException("Denominator cannot be zero.");
            }
            else
            {
                _mau = Mau;
            }
            if (Mau < 0)
            {
                _tu = -_tu;
                _mau = -_mau;
            }
            RutGon();
        }

        private void RutGon()
        {
            int temp = TimUCLN(Math.Abs(_tu), Math.Abs(_mau));
            _tu /= temp;
            _mau /= temp;
        }

        private int TimUCLN(int x, int y)
        {
            while (x != 0 && y != 0)
            {
                if (x > y)
                {
                    x %= y;
                }
                else
                {
                    y %= x;
                }
            }
            return x + y;
        }

        public static PhanSo operator +(PhanSo a, PhanSo b)
        {
            return new PhanSo(a._tu * b._mau + b._tu * a._mau, a._mau * b._mau);
        }

        public static PhanSo operator ++(PhanSo c)
        {
            c._tu += c._mau;
            return c;
        }
        public int ToInt()
        {
            return _tu / _mau;
        }

        public override string ToString()
        {
            if (_mau == 1)
            {
                return $"{_tu}";
            }
            else
            {
                return $"{_tu} / {_mau}";
            }
        }
    }

    public abstract class Number
    {
        public abstract void Print();
    }

    public class Integer : Number
    {
        public int A {get; set; }
        public override void Print()
        {
            Console.WriteLine($"Integer: {A}");
        }
    }

    public class Fraction : Number
    {
        public int Nominator {get; set; }
        public int Denominator {get; set; }
        public override void Print()
        {
            Console.WriteLine($"Fraction: {Nominator}/{Denominator}");
        }
    }

    public abstract class Function
    {
        public abstract double Value(double x);
        public abstract double Derive(double x);
    }

    public class Sin : Function
    {
        public static readonly Sin Instance = new Sin();
        private Sin() {}
        public override double Value(double x)
        {
            return Math.Sin(x);
        }
        public override double Derive(double x)
        {
            return Math.Cos(x);
        }
    }
    // Câu B
    public class Cos : Function
    {
        public static readonly Cos Instance = new Cos();
        private Cos() {}
        public override double Value(double x)
        {
            return Math.Cos(x);
        }
        public override double Derive(double x)
        {
            return -Math.Sin(x);
        }
    }
    // Câu c
    public static class Calculus
    {
        public static double DeriveProduct (Function f, Function g, double x)
        {
            if (f != null && g != null)
            {
                return Math.Round(f.Derive(x) * g.Value(x) + f.Value(x) * g.Derive(x),12);
            } 
            return 0;
        }

        public static double DeriveSum(Function f, Function g, double x)
        {
            if (f != null && g != null)
            {
                return Math.Round(f.Derive(x) + g.Derive(x), 12);
            }
            return 0;
        }

        public static double DeriveQuotient(Function f, Function g, double x)
        {
            if (f !=null && g != null && Math.Round(g.Value(x),12) != 0)
            {
                return Math.Round((f.Derive(x) * g.Value(x) - f.Value(x) * g.Derive(x)) / (g.Value(x) * g.Value(x)), 12);
            }
            return 0;
        }

        public static double DeriveCompositeFunction(Function f, Function g, double x)
        {
            if (f != null && g != null)
            {
                return Math.Round(f.Derive(g.Value(x)) * g.Derive(x),12);
            }
            return 0;
        } 
    }
}