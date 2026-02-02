using System.Collections;
using System.IO.Pipes;
using System.Reflection.Emit;
using Microsoft.VisualBasic;

namespace OOP.KHTN2016
{
    public static class KHTN2016
    {
        public static void Run()
        {
            Console.WriteLine("\nBài Tập KHTN 2016");

            //Bài 1: Bài tập Shape
            Ellipse ellipse = new Ellipse(2.0f / 3.0f, 6.0f);
            Shape shape = ellipse;
            shape.Scale(1.0f / 2.0f);
            
            if (shape is Ellipse ellipse1)
            {
                ellipse1.Scale(3.0f, 1.0f/3.0f);
            }
            
            Console.WriteLine($"Ellipse Description: {ellipse.Description()}");
            Console.WriteLine($"Area: {ellipse.Area()}");
            Console.WriteLine($"Implementation: {ellipse.ImplementationType().Name}");

            //Bài 2: Quản Lý Bệnh Nhân
            Console.WriteLine("\n 2. Quản lý viện phí bệnh nhân");
            Manager medicalManager = new Manager();
            medicalManager.LoadFromFile("nhatky.txt");
            Console.WriteLine("-------------------------------------------\n");
        }
    }
    // Câu 1
    public abstract class Shape
    {
        //Constructor
        public Shape()
        {
            Console.Error.WriteLine("construct Shape");
        }
        //Methods
        public virtual string Description()
        {
            return $"Shape(area= {this.Area()})";
        }
        public abstract float Area();

        public abstract void Scale(float scaleFactor);

        public Type InterfaceType()
        {
            return typeof(Shape);
        }
        public Type ImplementationType()
        {
            return this.GetType();
        }
    }
    // câu d
    public class Shape1 : Shape
    {
        public override float Area()
        {
            return 0;
        }

        public override void Scale(float scaleFactor)
        {}
    }

    public class Circle : Shape
    {
        private float radius;

        public Circle(float r)
        {
            r = radius;
            Console.Error.WriteLine("construct Circle");
        }

        public override string Description()
        {
            return $"Circle(r = {radius})";
        }

        public override float Area()
        {
            return (float)Math.PI * radius * radius;
        }

        public override void Scale(float scaleFactor)
        {
            radius *= scaleFactor;
        }

        public new Type InterfaceType()
        {
            return typeof(Circle);
        }
    }

    public class Ellipse : Shape
    {
        private float majorR, minorR;

        public Ellipse(float a, float b)
        {
            majorR = a;
            minorR = b;
            Console.Error.WriteLine("construct Ellipse");
        }

        public override string Description()
        {
            return $"Ellipse(a = {majorR}, b = {minorR})";
        }

        public override float Area()
        {
            return (float)Math.PI * majorR * minorR;
        }

        public override void Scale(float scaleFactor)
        {
            majorR *= scaleFactor;
            minorR *= scaleFactor;
        }

        public void Scale (float sa, float sb)
        {
            majorR  *= sa;
            minorR *= sb;
        }

        public new Type InterfaceType()
        {
            return typeof(Ellipse);
        }
    }

    // Câu 2
    public class LogHoatDong
    {

        public int Ngay { get; set; }
        public string LoaiHD { get; set; }
        public double Phi { get; set; }
        public string GhiChu { get; set; }


        public LogHoatDong(int ngay, string loaiHD, double phi = 0, string ghiChu = "")
        {
            Ngay = ngay;
            LoaiHD = loaiHD;
            Phi = phi;
            GhiChu = ghiChu;
        }
    }

    public abstract class BN
    {
        public int MSBN { get; set; }

        public BN(int msbn) => MSBN = msbn;

        public abstract double TongPhi(int ngayChotSo);

        public List<LogHoatDong> LichSuDieuTri { get; set; } = new List<LogHoatDong>();
    }

    public class BNNgoaiTru : BN
    {
        public BNNgoaiTru(int msbn) : base(msbn) { }

        public override double TongPhi(int ngayChotSo)
        {
            double sum = 0;
            foreach (var DieuTri in LichSuDieuTri)
            {
                if (DieuTri.LoaiHD == "KB")
                {
                    sum += DieuTri.Phi;
                }
            }
            return sum;
        }
    }

    public class BNNoiTru : BN
    {
        public BNNoiTru(int msbn) : base(msbn) { }

        public override double TongPhi(int ngayChotSo)
        {
            double sum = 0;
            int ngayVao = 0;
            double phiKhamMoiNgay = 0;
            double giaPhong = 0;
            bool isXV = false;

            foreach (var DieuTri in LichSuDieuTri)
            {
                if (DieuTri.LoaiHD == "NV")
                {
                    ngayVao = DieuTri.Ngay;
                    phiKhamMoiNgay = DieuTri.Phi;
                    giaPhong = LayGiaPhong(DieuTri.GhiChu);
                }

                if (DieuTri.LoaiHD == "XV")
                {
                    int soNgay = DieuTri.Ngay - ngayVao;
                    sum += soNgay * (phiKhamMoiNgay + giaPhong);
                    isXV = true;
                }
            }

            if (!isXV && ngayVao > 0)
            {
                sum += (ngayChotSo - ngayVao) * (phiKhamMoiNgay + giaPhong);
            }
            return sum;
        }

        private static double LayGiaPhong(string loai)
        {
            switch (loai)
            {
                case "A":
                    return 1400000;
                case "B":
                    return 900000;
                case "C":
                    return 600000;
                default:
                    return 0;
            }
        }
    }

    public class Manager
    {
        private Dictionary<int, BN> listBN = new Dictionary<int, BN>();

        public void LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("EC EC");
                return;
            }
            string[] logs = File.ReadAllLines(filePath);
            foreach (var line in logs)
            {
                string[] parts = line.Split(' ');

                int ngay = int.Parse(parts[0]);
                int msbn = int.Parse(parts[1]);
                string loaiHD = parts[2];

                if (loaiHD == "TKVP")
                {
                    this.TongKetVienPhi(ngay);
                    break;
                }

                double temp = (parts.Length > 3) ? double.Parse(parts[3]) : 0;
                string ghiChu = (parts.Length > 4) ? parts[4] : "";


                this.LogHandle(msbn, ngay, loaiHD, temp, ghiChu);
            }
        }
        public void LogHandle(int msbn, int ngay, string loaiHD, double temp = 0, string ghiChu = "")
        {
            if (msbn == -1)
            {
                return;
            }
            if (!listBN.ContainsKey(msbn))
            {
                if (loaiHD == "KB")
                {
                    listBN[msbn] = new BNNgoaiTru(msbn);
                }
                if (loaiHD == "NV")
                {
                    listBN[msbn] = new BNNoiTru(msbn);
                }
            }

            if (listBN.TryGetValue(msbn, out var bn))
            {
                bn.LichSuDieuTri.Add(new LogHoatDong(ngay, loaiHD, temp, ghiChu));
            }
        }

        public void TongKetVienPhi(int ngayChotSo)
        {
            double total = 0;
            int noiTru = 0;
            int ngoaiTru = 0;
            foreach (var bn in listBN.Values)
            {
                if (bn is BNNgoaiTru) ngoaiTru++;
                if (bn is BNNoiTru) noiTru++;
                double phi = bn.TongPhi(ngayChotSo);
                Console.WriteLine($"BN[MSBN = {bn.MSBN:D3}]: {phi:N0} VND");
                total += phi;
            }
            Console.WriteLine($"Số lượng bệnh nhân nội trú: {noiTru}");
            Console.WriteLine($"Số lượng bệnh nhân ngoại trú: {ngoaiTru}");
            Console.WriteLine($"TKVP: {total} VND");
        }
    }
}
