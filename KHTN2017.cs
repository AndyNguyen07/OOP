namespace KHTN
{
    public class MyFloat
    {
        protected string mData;

        public MyFloat(float v)
        {
            mData = v.ToString("G");
        }

        public static implicit operator string(MyFloat mf)
        {
            return mf.mData;
        }

        public static MyFloat ValueOf(float value)
        {
            return new MyFloat(value);
        }

        //Câu B 
        public override string ToString()
        {
            string result = mData;
            return result;
        }

        public virtual void Input()
        {
            Console.WriteLine("Nhập phần thực: ");
            string input = Console.ReadLine() ?? "0";

            if (float.TryParse(input, out float result))
            {
                this.mData = result.ToString("G");
            }
        }
    }
    class MyComplex : MyFloat
    {
        private string mImaginary;

        public MyComplex(float real, float imaginary) : base(real)
        {
            mImaginary = imaginary.ToString("G");
        }

        public void Assign(MyComplex other)
        {
            if (other == null) return;
            this.mData = other.mData;
            this.mImaginary = other.mImaginary;
        }

        public override string ToString()
        {
            string realPart = base.ToString();
            string imPart = mImaginary;
            return $"{realPart} + {imPart}i";
        }

        public override void Input()
        {
            base.Input();
            Console.WriteLine("Nhập phần ảo: ");
            string temp = Console.ReadLine() ?? "0";
            if (float.TryParse(temp, out float result))
            {
                this.mImaginary = result.ToString("G");
            }
        }
    }
    public class PI : MyFloat
    {
        private static readonly PI _instance = new PI();
        private PI() : base(3.1415926535897931f) {}

        public static PI Instance => _instance;
        public override void Input()
        {
            Console.WriteLine("PI: const");
        }

        public override string ToString()
        {
            return $"PI = {mData}";
        }
    }

    // Bài 2
    public abstract class NhanVien
    {
        public string MaNV {get; set; }
        public string HoTen{get; set; }
        public double LuongCoBan{get; set; }
        public double HeSoLuong{get; set; }

        public virtual void Nhap()
        {
            Console.Write("Nhập mã nhân viên: "); 
            MaNV = Console.ReadLine();
            Console.Write("Nhập họ và tên: ");
            HoTen = Console.ReadLine();
            Console.Write("Nhập lương cơ bản: ");
            LuongCoBan = double.Parse(Console.ReadLine());
            Console.Write("Nhập hệ số lương: ");
            HeSoLuong = double.Parse(Console.ReadLine());
        }

        public abstract double TinhLuong();
    }

    public class Manager1 : NhanVien
    {
        public List<NhanVien> CapDuoi {get; set; } = new List<NhanVien>();

        public override double TinhLuong()
        {
            double temp = 0;
            temp = LuongCoBan * HeSoLuong;
            return temp;
        }

        public int DemCapDuoi()
        {
            int count = CapDuoi.Count;
            foreach (var nv in CapDuoi)
            {
                if (nv is Manager1 m)
                {
                    count += m.DemCapDuoi();
                }
            }
            return count;
        }
    }

    public class Programmer : NhanVien
    {
        public double Overtime {get; set; }
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhập overtime: ");
            Overtime = double.Parse(Console.ReadLine());
        }

        public override double TinhLuong()
        {
            double temp = 0;
            temp = (LuongCoBan * HeSoLuong) + Overtime;
            return temp;
        }
    }

    public class Designer : NhanVien
    {
        public double Bonus {get; set; }
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhập tiền Bonus: ");
            Bonus = double.Parse(Console.ReadLine());
        }
        public override double TinhLuong()
        {
            double temp = 0;
            temp = (LuongCoBan * HeSoLuong) + Bonus;
            return temp;
        }
    }
    public class Tester : NhanVien
    {
        public int ErrorCount {get; set; }
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhập số lỗi tìm được: ");
            ErrorCount = int.Parse(Console.ReadLine());
        }

        public override double TinhLuong()
        {
            double temp = 0;
            temp = (LuongCoBan * HeSoLuong) + ErrorCount * 200000;
            return temp;
        }
    }
}
