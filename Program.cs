using System;
using System.Collections.Generic;
using Microsoft.VisualBasic;
using WaterFiltrationSystem.Services;
using GeometryApp;
using MathManager;
using K2016;
using System.Globalization;
using System.Numerics;
using System.Security.AccessControl;
using System.Buffers;
using KHTN;
using System.IO.Pipelines;
using System.IO.Pipes;
using System.ComponentModel;
namespace K2016
{
    class Program
    {

        static void Main(string[] args)
        {
            /*var manager = new WaterFiltrationManager();

            manager.InputFilters();
            manager.InputLakeVolume();
            manager.DisplayResults();*/

            /*var rect = new Rectangle();

            rect.Input();
            rect.DisplayInfo();*/

            /*PhanSo a = new PhanSo(1, 3);
            PhanSo c;
            int b = -8;
            c = a + new PhanSo(b);
            Console.WriteLine($"c = {a} + {b} = {c}"); 
            ++c;
            Console.WriteLine(c);
            a += c;
            Console.WriteLine(a);
            b = a.ToInt();
            Console.WriteLine(b); */


            /*var numbers = new List<Number>();
            numbers.Add(new Integer {A = 100});
            numbers.Add(new Fraction {Nominator = 1, Denominator = 2});
            foreach (var number in numbers)
            {
                number.Print();
            }*/

            /*double x = 0;
            double y1 = Calculus.DeriveProduct(Sin.Instance, Cos.Instance, x);
            double y2 = Calculus.DeriveQuotient(Sin.Instance, Cos.Instance, x);
            double y3 = Calculus.DeriveSum(Sin.Instance, Cos.Instance, x);
            double y4 = Calculus.DeriveCompositeFunction(Sin.Instance, Cos.Instance, x);
            Console.WriteLine($"Product Derivative of {x} is : {y1}");
            Console.WriteLine($"Quotient Derivative of {x} is {y2}");
            Console.WriteLine($"Sum Derivative of {x} is {y3}");
            Console.WriteLine($"Composite Function Derivative of {x} is {y4}");*/

            /*Ellipse ellipse = new Ellipse(2.0f / 3.0f, 6.0f);
            Shape shape = ellipse;
            shape.Scale(1.0f / 2.0f);
            // shape.Scale (3, 1.0f/3.0f);
            if (shape is Ellipse ellipse1)
            {
                ellipse1.Scale(3.0f, 1.0f/3.0f);
            }
            Console.WriteLine("ellipse: ");
            Console.WriteLine(ellipse.Description());
            Console.WriteLine(ellipse.Area());
            Console.WriteLine(ellipse.InterfaceType().Name);
            Console.WriteLine(ellipse.ImplementationType().Name);

            Console.WriteLine("shape = &ellipse: ");
            Console.WriteLine(shape.Description());
            Console.WriteLine(shape.Area());
            Console.WriteLine(shape.InterfaceType().Name);
            Console.WriteLine(shape.ImplementationType().Name);

            //Shape ashape = new Shape();
            //Console.WriteLine(ashape.Description());
            Shape ashape = new Shape1();
            Console.WriteLine(ashape.Description());*/

            /*Manager A = new Manager();
            A.LoadFromFile("nhatky.txt");*/

            // Tạo mảng 2 phần tử
            /*MyFloat[] list = new MyFloat[3];

            // Nếu muốn cả 2 đều là số phức, phải khởi tạo là MyComplex
            list[0] = new MyFloat(0);
            list[1] = new MyComplex(0, 0);
            list[2] = PI.Instance;

            // Vòng lặp NHẬP
            Console.WriteLine("--- BUOC NHAP ---");
            foreach (var item in list)
            {
                item.Input(); // Đa hình sẽ tự gọi Input của MyComplex
            }

            // Vòng lặp XUẤT (Tách riêng ra để thấy kết quả cuối cùng)
            Console.WriteLine("\n--- KET QUA ---");
            foreach (var item in list)
            {
                Console.WriteLine(item.ToString()); // Sẽ in ra dạng "a + bi"
            }*/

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
        static void NhapNhanVien(List<NhanVien> list)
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

        static void ThietLapCapDuoi(List<NhanVien> list)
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
        static void OutPut(List<NhanVien> list)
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
    }
}
