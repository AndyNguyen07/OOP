namespace OOP.KHTN2017
{
    public static class KHTN2017
    {
        public static void Run()
        {
            Console.WriteLine("Bài Tập KHTN 2017");
            //Bài 1: MYFLOAT, MYCOMPLEX, PI
            Console.WriteLine("1. Kiểm tra Số thực & Số phức");
            MyFloat[] listNumbers = new MyFloat[3];
            listNumbers[0] = new MyFloat(0);
            listNumbers[1] = new MyComplex(0, 0);
            listNumbers[2] = PI.Instance;

            foreach (var item in listNumbers)
            {
                item.Input();
            }

            Console.WriteLine("Kết quả nhập số:");
            foreach (var item in listNumbers)
            {
                Console.WriteLine(item.ToString());
            }

            //Bài 2: Quản Lý Nhân Viên
            Console.WriteLine("2.Quản lí Nhân Viên");
            var companyA = new List<NhanVien>();
            NhapNhanVien(companyA);

            bool temp = true;
            while (temp)
            {
                ThietLapCapDuoi(companyA);
                Console.Write("Bạn có muốn thiết lập thêm quan hệ quản lý không? (y/n): ");
                temp = Console.ReadLine()?.ToLower() == "y";
            }
            OutPut(companyA);
        }
        private static void NhapNhanVien(List<NhanVien> list)
        {
            Console.Write("Nhập số lượng nhân viên: ");
            if (!int.TryParse(Console.ReadLine(), out int n)) return;

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Nhân viên {i + 1}");
                Console.WriteLine("Chọn (1: Manager, 2: Programmer, 3: Desinger, 4: Tester): ");
                string choice = Console.ReadLine();

                NhanVien nv = choice switch
                {
                    "1" => new Manager1(),
                    "2" => new Programmer(),
                    "3" => new Designer(),
                    "4" => new Tester(),
                    _ => null
                };
                if (nv != null)
                {
                    nv.Nhap();
                    list.Add(nv);
                }
            }
        }
        private static void ThietLapCapDuoi(List<NhanVien> list)
        {
            Console.WriteLine("\n--- THIẾT LẬP QUAN HỆ QUẢN LÝ ---");
            Console.Write("Nhập Mã NV người quản lý: ");
            string maQL = Console.ReadLine();
            Console.Write("Nhập Mã NV người cấp dưới: ");
            string maCD = Console.ReadLine();

            Manager1 manager = null;
            NhanVien staff = null;

            foreach (var nv in list)
            {

                if (nv.MaNV == maQL && nv is Manager1 m)
                {
                    manager = m;
                }

                if (nv.MaNV == maCD)
                {
                    staff = nv;
                }
            }

            if (manager != null && staff != null)
            {
                if (manager == staff)
                {
                    Console.WriteLine("Lỗi: Không thể tự quản lý chính mình!");
                    return;
                }
                // Thêm vào danh sách cấp dưới
                manager.CapDuoi.Add(staff);
                Console.WriteLine($"Đã xếp {staff.HoTen} làm cấp dưới của {manager.HoTen}");
            }
            else
            {
                Console.WriteLine("Lỗi: Không tìm thấy mã NV hoặc người quản lý không đúng chức vụ!");
            }
        }
        private static void OutPut(List<NhanVien> list)
        {
            double tongLuongCongTy = 0;
            int soManagerVIP = 0;

            foreach (var nv in list)
            {
                double luong = nv.TinhLuong();
                tongLuongCongTy += luong;
                Console.WriteLine($"{nv.HoTen} | Lương {luong:N0} VND");

                if (nv is Manager1 m)
                {
                    if (m.DemCapDuoi() > 10)
                    {
                        soManagerVIP++;
                    }
                }
            }
            Console.WriteLine($"Tổng Lương công ty phải trả {tongLuongCongTy:N0} VND");
            Console.WriteLine($"Số Manager VIP quản lí trên 10 người {soManagerVIP}");
        }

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
            private PI() : base(3.1415926535897931f) { }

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
            public string MaNV { get; set; }
            public string HoTen { get; set; }
            public double LuongCoBan { get; set; }
            public double HeSoLuong { get; set; }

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
            public List<NhanVien> CapDuoi { get; set; } = new List<NhanVien>();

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
            public double Overtime { get; set; }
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
            public double Bonus { get; set; }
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
            public int ErrorCount { get; set; }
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
}
