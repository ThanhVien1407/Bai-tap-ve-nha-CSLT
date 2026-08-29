using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.VisualBasic;

internal class BaiTapTinhHuong
{
    static void Bai01()
    {

        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Nhập chỉ số điện cũ (kwh): ");

        int socu = int.Parse(Console.ReadLine()!);

        Console.Write("Nhập chỉ số điện mới (kwh): ");

        int somoi = int.Parse(Console.ReadLine()!);

        int sodien = somoi - socu;

        int sodienconlai = sodien;

        decimal tienchuathue = 0;

        if (sodienconlai > 0)
        {
            int kwh = Math.Min(sodienconlai, 50);
            tienchuathue += kwh * 1806m;
            sodienconlai -= kwh;
        }

        if (sodienconlai > 0)
        {
            int kwh = Math.Min(sodienconlai, 50);
            tienchuathue += kwh * 1866m;
            sodienconlai -= kwh;
        }

        if (sodienconlai > 0)
        {
            int kwh = Math.Min(sodienconlai, 100);
            tienchuathue += kwh * 2167m;
            sodienconlai -= kwh;
        }

        if (sodienconlai > 0)
        {
            int kwh = Math.Min(sodienconlai, 100);
            tienchuathue += kwh * 2729m;
            sodienconlai -= kwh;
        }

        if (sodienconlai > 0)
        {
            tienchuathue += sodienconlai * 3050m;
        }

        decimal thueVAT = tienchuathue * 0.08m;

        decimal tongthanhtoan = tienchuathue + thueVAT;

        Console.WriteLine("-----OUTPUT-----");

        Console.WriteLine($"Số điện tiêu thụ: {sodien} kwh");

        Console.WriteLine($"Tiền điện chưa thế: {tienchuathue:#,##0} VNĐ");

        Console.WriteLine($"Thuế VAT (8%): {thueVAT:#,##0} VNĐ");

        Console.WriteLine($"Tổng thanh toán: {tongthanhtoan:#,##0} VNĐ");
    }
    
    static void Bai02()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("--- INPUT ---");

        Console.Write("Chiều cao (m): ");

        double chieucao = double.Parse(Console.ReadLine()!);

        Console.Write("Cân nặng (kg): ");

        double cannang = double.Parse(Console.ReadLine()!);

        double BMI = cannang / Math.Pow(chieucao, 2);

        string phanloaisk = "";

        if (BMI < 18.5)
        {
            phanloaisk = "Gầy (Thiếu cân)";
        }
        else if (BMI < 23.0) 
        {
            phanloaisk = "Bình thường (Lý tưởng)";
        }
        else if (BMI < 25.0)
        {
            phanloaisk = "Thừa cân (Tiền béo phì)";
        }
        else 
        {
            phanloaisk = "Béo phì";
        }

        double min_cannang_lt = 18.5 * Math.Pow(chieucao, 2);

        double max_cannang_lt = 22.9 * Math.Pow(chieucao, 2);

        Console.WriteLine("--- OUTPUT ---");

        Console.WriteLine($"Chỉ số BMI của bạn: {BMI:F2}");

        Console.WriteLine($"Phân loại sức khỏe: {phanloaisk}");

        Console.WriteLine($"Khuyên dùng: Cân nặng lý tưởng của bạn nên từ {min_cannang_lt:F2} kg đến {max_cannang_lt:F2} kg.");

    }

    enum CurrencyType
    {
        USD = 1,
        EUR = 2,
        JPY = 3,
        GBP = 4
    }

    static void Bai03()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        const decimal rate_USD = 25400m;

        const decimal rate_EUR = 27200m;

        const decimal rate_JPY = 165m;

        const decimal rate_GBP = 32100m;


        Console.WriteLine("--- INPUT ---");

        Console.Write("Nhập số tiền VNĐ: ");

        decimal sotien = decimal.Parse(Console.ReadLine()!);

        Console.Write("Chọn ngoại tệ (1-USD, 2-EUR, 3-JPY, 4-GBP):");

        int luachon = int.Parse(Console.ReadLine()!);

        CurrencyType loaitien = (CurrencyType)luachon;

        decimal phidichvu = sotien * 0.005m;

        decimal tienthucte = sotien - phidichvu;

        decimal tienngoaite = 0m;

        switch (loaitien)
        {
            case CurrencyType.USD:

                tienngoaite = tienthucte / rate_USD;

                break;

            case CurrencyType.EUR:

                tienngoaite = tienthucte / rate_EUR;

                break;

            case CurrencyType.JPY:

                tienngoaite = tienthucte / rate_JPY;

                break;

            case CurrencyType.GBP:

                tienngoaite = tienthucte / rate_GBP;

                break;

            default:

                Console.WriteLine("Lỗi: Lựa chọn ngoại tệ không hợp lệ!");

                return;

        }

        Console.Write("--- OUTPUT ---");

        Console.WriteLine($"Phí dịch vụ  (0.5%): {phidichvu:#,##0} VNĐ");

        Console.WriteLine($"Số tiền VNĐ tính đổi : {sotien:#,##0} VNĐ");

        Console.WriteLine($"Số tiền {loaitien} nhận được: {tienngoaite:F2} {loaitien}");

    }

    static void Bai04()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("--- OUTPUT ---");

        DateTime ngaysinh;

        do
        {
            Console.Write("Nhập ngày sinh (dd/MM/yyyy): ");

            string input = Console.ReadLine()!;

            bool ketqua = DateTime.TryParseExact(input,"dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out ngaysinh);

            if (ketqua == true)
            {
                break;

            } else
            {
                Console.WriteLine("Bạn nhập sai rồi! Vui lòng nhập đúng định dạng (VD: 14/07/2007)");
            }

        } while (true);

        DateTime ngayhientai = DateTime.Now.Date;

        int tuoi = ngayhientai.Year - ngaysinh.Year;

        if (ngayhientai < ngaysinh.AddYears(tuoi))
        {
            tuoi--;
        }

        TimeSpan tongsongay = ngayhientai - ngaysinh;

        int thoigiansong = (int)tongsongay.TotalDays;

        DateTime sinhhattieptheo = ngaysinh.AddYears(tuoi);

        if (ngayhientai > sinhhattieptheo)
        {
            sinhhattieptheo = ngaysinh.AddYears(tuoi + 1);
        }

        int ngayconlai = (int)(sinhhattieptheo - ngayhientai).TotalDays;
        

        Console.Write("--- OUTPUT ---");

        Console.WriteLine($"Tuổi hiện tại: {tuoi} tuổi");

        Console.WriteLine($"Bạn đã sống tổng công: {thoigiansong:#,##0} ngày");

        Console.WriteLine($"Sinh nhật tiếp theo còn: {ngayconlai} ngày");

    }

    static void Bai05()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("--- INPUT ---");

        Console.Write("C# (4 TC): ");

        double CSharp = double.Parse(Console.ReadLine()!);

        Console.Write("Toán (3 TC): ");

        double Toan = double.Parse(Console.ReadLine()!);

        Console.Write("Tiếng Anh (2 TC): ");

        double TiengAnh = double.Parse(Console.ReadLine()!);

        double diemtbthang4 = 0;

        double diemtbthang10 = (CSharp * 4.0 + Toan * 3.0 + TiengAnh * 2.0) / (4 + 3 + 2);

        string diemhocluc = "";

        string diemchu = "";

        if (diemtbthang10 >= 8.5)
        {
            diemchu = "A";

            diemhocluc = "Xuất sắc / Giỏi";

            diemtbthang4 = 4.0;

        } else if (diemtbthang10 >= 7.0) 
        {

            diemchu = "B";

            diemhocluc = "Khá";

            diemtbthang4 = 3.0;

        } else if (diemtbthang10 >= 5.5)
        {
            diemchu = "C";

            diemhocluc = "Trung Bình";

            diemtbthang4 = 2.0;

        } else if (diemtbthang10 >= 4.0)
        {
            diemchu = "D";

            diemhocluc = "Yếu";

            diemtbthang4 = 1.0;

        } else {

            diemchu = "F";

            diemhocluc = "Kém (Trượt)";

            diemtbthang4 = 0.0;

        }


        Console.WriteLine("--- OUTPUT ---");

        Console.WriteLine($"Điểm TB Thang 10: {diemtbthang10:F2}");

        Console.WriteLine($"Điểm Chữ Quy Đổi: {diemchu}");

        Console.WriteLine($"Điểm GPA Thang 4: {diemtbthang4:F1}");

        Console.WriteLine($"Xếp Loại Học lực: {diemhocluc}");

    }

    static string locdau(string str)
    {
        string[] VietNameseSign = new string[]
        {
            "aAeEoOuUiIdDyY",
            "áàạảãâấầậẩẫăắằặẳẵ",
            "ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ",
            "éèẹẻẽêếềệểễ",
            "ÉÈẸẺẼÊẾỀỆỂỄ",
            "óòọỏõôốồộổỗơớờợởỡ",
            "ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠ",
            "úùụủũưứừựửữ",
            "ÚÙỤỦŨƯỨỪỰỬỮ",
            "íìịỉĩ",
            "ÍÌỊỈĨ",
            "đ",
            "Đ",
            "ýỳỵỷỹ",
            "ÝỲỴỶỸ"
        };

        for (int i = 1; i < VietNameseSign.Length; i++)
        {
            for (int j = 0; j < VietNameseSign[i].Length; j++)
            {
                str = str.Replace(VietNameseSign[i][j], VietNameseSign[0][i - 1]);
            }
        }

        return str;
    }

    static void Bai06()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("--- INPUT ---");

        Console.Write("Nhập họ tên thô: ");

        string input = Console.ReadLine()!;

        string[] mangtu = input.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        string hotenchuan = "";
        
        foreach (string tu in mangtu)
        {
            string chudau = tu.Substring(0, 1).ToUpper();

            string phansau = tu.Substring(1).ToLower();

            hotenchuan += chudau + phansau + " ";
        }

        hotenchuan = hotenchuan.Trim();

        string[] hoten = hotenchuan.Split(new char[] { ' ' });

        string ho = hoten[0];

        string tendem = "";

        string ten = hoten[hoten.Length - 1];

        if (hoten.Length > 2)
        {
            for (int i = 1; i < hoten.Length - 1; i++)
            {
                tendem += hoten[i] + " ";
            }
        }

        tendem = tendem.Trim();

        string usernametho = ho + "." + tendem + ten;

        string username = locdau(usernametho).ToLower().Replace(" ","");

        Console.WriteLine("--- OUTPUT ---");

        Console.WriteLine($"Họ tên chuẩn hóa: {hotenchuan}");

        Console.WriteLine($"Họ: {ho} | Tên đệm: {tendem} | Tên: {ten}");

        Console.WriteLine($"Username tạo tự động: {username}");

        Console.WriteLine($"Email cấp phát: {username}@company.edu.vn");

    }

    static void Bai07()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("--- INPUT ---");

        Console.Write("Quãng đường (km): ");

        double s = double.Parse(Console.ReadLine()!);

        Console.Write("Mức tiêu hao (L/100km): ");

        double tieuhao = double.Parse(Console.ReadLine()!);

        Console.Write("Giá xăng: ");

        decimal giaxang = decimal.Parse(Console.ReadLine()!);

        Console.Write("Số người đi: ");

        int songuoi = int.Parse(Console.ReadLine()!);

        double tonglitxang = (s / 100.0) * tieuhao;

        decimal tongtienxang = (decimal)tonglitxang * giaxang;

        decimal tienchiadeu = tongtienxang / (decimal)songuoi;

        decimal tienmoinguoi = Math.Ceiling(tienchiadeu / 1000m) * 1000m;

        Console.WriteLine("--- OUTPUT ---");

        Console.WriteLine($"Tổng nhiên liệu tiêu thụ: {tonglitxang:F2} Lít");

        Console.WriteLine($"Tổng chi phí xăng dầu: {tongtienxang:#,##0} VNĐ");

        Console.WriteLine($"Chi phí mỗi người: {tienmoinguoi:#,##0} VNĐ");

    }

    static void Bai08()
    {
        Console.InputEncoding = Encoding.UTF8;

        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("--- INPUT ---");

        string maOTP = "839201";

        DateTime thoigiantao = DateTime.Now;

        Console.Write("Mã OTP nhận được: ");

        string inputOTP = Console.ReadLine()!;

        DateTime thoigiannhap = DateTime.Now;

        TimeSpan thoigiantroi = thoigiannhap - thoigiantao;

        Console.WriteLine($"Thời gian trôi qua {thoigiantroi.Minutes} phút {thoigiantroi.Seconds} giây");

        Console.WriteLine("--- OUTPUT ---");

        string trangthai = "";

        int so;

        bool sohople = int.TryParse(inputOTP, out so);

        if (sohople == false || inputOTP.Length != 6)
        {
            trangthai = "Định dạng không hợp lệ";

        } else if (inputOTP != maOTP) {

            trangthai = "Mã sai";

        } else if (thoigiantroi.TotalSeconds > 300)
        {
            trangthai = "Hết hạn OTP";
        } else
        {
            trangthai = "THÀNH CÔNG - Giao dịch đã được phê duyệt.";
        }

        Console.WriteLine($"Trạng thái xác thực: {trangthai}");

    }

    static void Bai09()
    {
        Console.InputEncoding = Encoding.UTF8;

        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("--- INPUT ---");

        Console.Write("Lương Gross: ");

        decimal luong = decimal.Parse(Console.ReadLine()!);

        Console.Write("Số người phụ thuộc: ");

        int songuoi = int.Parse(Console.ReadLine()!);

        decimal BHXH = luong * 0.08m;

        decimal BHYT = luong * 0.015m;

        decimal BHTN = luong * 0.01m;

        decimal tongBH = BHXH + BHTN + BHYT;

        decimal thunhapchiuthue = luong - tongBH - 11000000m - (songuoi * 4400000m);

        if (thunhapchiuthue < 0)
        {
            thunhapchiuthue = 0;
        }

        decimal thueTNCT = 0;

        if (thunhapchiuthue > 0)
        {
            if (thunhapchiuthue <= 5000000)
            {
                thueTNCT = thunhapchiuthue * 0.05m;

            } else if (thunhapchiuthue <= 10000000)
            {
                thueTNCT = (5000000 * 0.05m) + ((thunhapchiuthue - 5000000) * 0.1m);

            } else if (thunhapchiuthue <= 18000000)
            {
                thueTNCT = (5000000 * 0.05m) + (5000000 * 0.01m) + ((thunhapchiuthue - 10000000) * 0.15m);

            }

        }

        decimal luongNET = luong - tongBH - thueTNCT;

        Console.WriteLine("--- OUTPUT ---");

        Console.WriteLine($"Giảm trừ Bảo hiểm  (10.5%): {tongBH:#,##0} VNĐ");

        Console.WriteLine($"Thu nhập chịu thuế: {thunhapchiuthue:#,##0} VNĐ");

        Console.WriteLine($"Thuế TNCN phải nộp: {thueTNCT:#,##0} VNĐ");

        Console.WriteLine($"LƯƠNG NET THỰC NHẬN: {luongNET:#,##0} VNĐ");
    }

    enum Trangthaikho
    {
        OutOfStock,
        LowStock,
        InStock,
        Discontinued
    }
    static void Bai10()
    {
        Console.InputEncoding = Encoding.UTF8;

        Console.OutputEncoding = Encoding.UTF8;

        string maSP = "KB-09";

        string tenSP = "Bàn phím Cơ Akko";

        int? quantity = null;

        int minThreshold = 10;

        DateTime? restockDate = null;

        Console.WriteLine("--- INPUT / DATA ---");

        Console.WriteLine($"Sản phẩm: {tenSP} (Mã: {maSP})");

        Console.WriteLine($"Số lượng tồn kho: {(quantity == null ? "null (Chưa kiểm kê)" : quantity.ToString())}");

        Console.WriteLine($"Restock Date: {(restockDate == null ? "null" : restockDate?.ToString("dd/MM/yyyy"))}");

        int qty = quantity ?? 0;

        string canhbao = (quantity == null) ? "(Cảnh báo: Dữ liệu trống)" : "" ;

        Trangthaikho status;

        if (quantity == null || qty == 0)
        {
            status = Trangthaikho.OutOfStock;
        }
        else if (qty < minThreshold)
        {
            status = Trangthaikho.LowStock;
        }
        else
        {
            status = Trangthaikho.InStock;
        }

        string statusText = "";
        
        switch (status)
        {
            case Trangthaikho.OutOfStock: statusText = "OutOfStock (Hết hàng)"; break;

            case Trangthaikho.LowStock: statusText = "LowStock (Sắp hết hàng)"; break;

            case Trangthaikho.InStock: statusText = "InStock (Còn hàng)"; break;

            case Trangthaikho.Discontinued: statusText = "Discontinued (Ngừng kinh doanh)"; break;
        }

        string ngayNhapHang = restockDate?.ToString("dd/MM/yyyy") ?? "Chưa có lịch nhập hàng";

        Console.WriteLine("--- OUTPUT ---");

        Console.WriteLine($"Số lượng hiển thị: {qty}{canhbao}");

        Console.WriteLine($"Trạng thái kho: {statusText}");

        Console.WriteLine($"Dự kiến nhập hàng: {ngayNhapHang}");
    }

    private static void Main(string[] args)
    {
        //Bai01();

        //Bai02();

        //Bai03();

        //Bai04(); 

        //Bai05();

        //Bai06();

        //Bai07();

        //Bai08();

        //Bai09();

        //Bai10();
    }
}