using BaoLai.Client;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Text.Json.Nodes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

internal static class GuideCapture
{
    const BindingFlags NonPub = BindingFlags.Instance | BindingFlags.NonPublic;

    static T Field<T>(object target, string name) => (T)target.GetType().GetField(name, NonPub)!.GetValue(target)!;
    static object? Invoke(object target, string name, params object[] args) => target.GetType().GetMethod(name, NonPub)!.Invoke(target, args);
    static Task Call(object target, string name, params object[] args) => (Task)Invoke(target, name, args)!;

    public static async Task RunAsync(string tempFolder, string outputDir)
    {
        Directory.CreateDirectory(outputDir);
        var localDir = Path.Combine(tempFolder, "guide-demo");
        Directory.CreateDirectory(localDir);
        var configPath = Path.Combine(localDir, "client.json");
        Environment.SetEnvironmentVariable("BAOLAI_CLIENT_CONFIG", configPath);

        var main = new MainWindow { ShowInTaskbar = false };
        var storageModeType = typeof(MainWindow).Assembly.GetType("BaoLai.Client.StorageMode")!;
        await Call(main, "SelectStorage", Enum.Parse(storageModeType, "Local"));

        // 01. Login screen (Offline mode hero)
        await CaptureWindow(main, Path.Combine(outputDir, "01-dang-nhap.png"), 1280, 780);

        // First-time local admin setup (isolated temp DB, never persisted)
        await Call(main, "LoginOffline", "admin", "LiteGuide-2026!");

        Task<JsonNode> Api(string path, HttpMethod? method = null, JsonNode? body = null) =>
            CallResult(main, "Api", path, method!, body!);

        var today = DateTime.Today;
        string Iso(DateTime d) => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var monthStart = Iso(new DateTime(today.Year, today.Month, 1));
        string BdayThisMonth(int year, int day) => Iso(new DateTime(year, today.Month, Math.Min(day, DateTime.DaysInMonth(year, today.Month))));

        // Seed realistic Vietnamese HR dataset across 5 departments
        async Task<string> AddEmp(string code, string name, string dept, string pos, string status, string joinDate,
            string gender, string birthDate, string? managerId = null, string level = "Chuyên viên",
            string jobType = "Toàn thời gian", string email = "", string phone = "", string idNumber = "",
            string idDate = "", string idExpiry = "", string taxCode = "", string bhxh = "",
            string education = "Đại học", string school = "Đại học Kinh tế Quốc dân", string major = "Quản trị nhân lực",
            string bank = "Vietcombank", string bankAcc = "", string address = "Quận Cầu Giấy, Hà Nội",
            string probationStart = "", string probationEnd = "")
        {
            var body = new JsonObject
            {
                ["code"] = code, ["name"] = name, ["department"] = dept, ["position"] = pos,
                ["status"] = status, ["joinDate"] = joinDate, ["gender"] = gender, ["birthDate"] = birthDate,
                ["level"] = level, ["jobType"] = jobType, ["source"] = "LinkedIn / Nội bộ",
                ["workEmail"] = email, ["phone"] = phone, ["idNumber"] = idNumber,
                ["idDate"] = idDate, ["idExpiryDate"] = idExpiry, ["taxCode"] = taxCode,
                ["socialInsuranceNo"] = bhxh, ["education"] = education, ["school"] = school,
                ["major"] = major, ["graduationYear"] = "2018", ["classification"] = "Giỏi",
                ["bank"] = bank, ["bankAccount"] = bankAcc, ["address"] = address,
                ["nationality"] = "Việt Nam", ["ethnicity"] = "Kinh"
            };
            if (!string.IsNullOrEmpty(managerId)) body["managerId"] = managerId;
            if (!string.IsNullOrEmpty(probationStart)) body["probationStart"] = probationStart;
            if (!string.IsNullOrEmpty(probationEnd)) body["probationEnd"] = probationEnd;
            var res = (await Api("records/employees", HttpMethod.Post, body)).AsObject();
            return res["id"]!.ToString();
        }

        var idCeo = await AddEmp("NV-0001", "Nguyễn Minh Quân", "Ban Giám đốc", "Giám đốc điều hành", "Đang làm", "2020-03-10", "Nam", BdayThisMonth(1985, 14),
            level: "Ban lãnh đạo", email: "quan.nm@congty.vn", phone: "0903 118 229", idNumber: "001085012345", idDate: "2021-06-15", idExpiry: "2035-06-15", taxCode: "8012345001", bhxh: "0120112233", bankAcc: "0011002345678", school: "Đại học Ngoại thương", major: "Quản trị kinh doanh");

        var idHrMgr = await AddEmp("NV-0002", "Trần Thu Hà", "Hành chính Nhân sự", "Trưởng phòng HCNS", "Đang làm", "2021-05-12", "Nữ", "1991-08-22", idCeo,
            level: "Quản lý", email: "ha.tt@congty.vn", phone: "0912 456 789", idNumber: "001191045678", idDate: "2021-08-10", idExpiry: "2031-08-10", taxCode: "8012345002", bhxh: "0121445566", bankAcc: "0011009876543", school: "Đại học Kinh tế Quốc dân", major: "Quản trị nhân lực");

        var idTechMgr = await AddEmp("NV-0003", "Lê Hoàng Nam", "Kỹ thuật & Công nghệ", "Trưởng phòng Kỹ thuật", "Đang làm", "2021-08-01", "Nam", "1989-11-05", idCeo,
            level: "Quản lý", email: "nam.lh@congty.vn", phone: "0988 234 567", idNumber: "001089077889", idDate: "2021-09-01", idExpiry: "2031-09-01", taxCode: "8012345003", bhxh: "0121778899", bankAcc: "19034567890011", bank: "Techcombank", school: "ĐH Bách khoa Hà Nội", major: "Khoa học máy tính");

        var idSalesMgr = await AddEmp("NV-0004", "Phạm Thị Lan Anh", "Kinh doanh", "Trưởng phòng Kinh doanh", "Đang làm", "2022-01-15", "Nữ", "1992-04-18", idCeo,
            level: "Quản lý", email: "anh.ptl@congty.vn", phone: "0977 345 678", idNumber: "001192055443", idDate: "2022-02-01", idExpiry: "2032-02-01", taxCode: "8012345004", bhxh: "0122334455", bankAcc: "0021005566778", school: "Đại học Thương mại", major: "Kinh doanh quốc tế");

        var idFinMgr = await AddEmp("NV-0005", "Đỗ Quang Huy", "Tài chính Kế toán", "Kế toán trưởng", "Đang làm", "2022-04-01", "Nam", "1988-07-09", idCeo,
            level: "Quản lý", email: "huy.dq@congty.vn", phone: "0904 567 890", idNumber: "001088033221", idDate: "2021-10-12", idExpiry: "2031-10-12", taxCode: "8012345005", bhxh: "0122667788", bankAcc: "101234567890", bank: "BIDV", school: "Học viện Tài chính", major: "Kế toán kiểm toán");

        var idHrRec = await AddEmp("NV-0006", "Vũ Ngọc Mai", "Hành chính Nhân sự", "Chuyên viên Tuyển dụng", "Đang làm", "2023-06-15", "Nữ", BdayThisMonth(1996, 21), idHrMgr,
            email: "mai.vn@congty.vn", phone: "0936 778 899", idNumber: "001196088991", idDate: "2022-05-20", idExpiry: "2036-05-20", taxCode: "8012345006", bhxh: "0123889900", bankAcc: "0011005544332");

        var idDev1 = await AddEmp("NV-0007", "Ngô Đức Thịnh", "Kỹ thuật & Công nghệ", "Kỹ sư Phần mềm Senior", "Đang làm", "2023-09-01", "Nam", "1995-03-19", idTechMgr,
            level: "Senior", email: "thinh.nd@congty.vn", phone: "0965 443 221", idNumber: "001095044332", idDate: "2022-01-15", idExpiry: "2035-01-15", taxCode: "8012345007", bhxh: "0123556677", bankAcc: "19036677889900", bank: "Techcombank", school: "ĐH Công nghệ - ĐHQGHN", major: "Kỹ thuật phần mềm");

        var idQa = await AddEmp("NV-0008", "Bùi Thanh Thảo", "Kỹ thuật & Công nghệ", "Chuyên viên Kiểm thử (QA)", "Đang làm", "2024-03-10", "Nữ", "1997-09-12", idTechMgr,
            email: "thao.bt@congty.vn", phone: "0981 223 344", idNumber: "001197022334", idDate: "2022-07-01", idExpiry: "2037-07-01", taxCode: "8012345008", bhxh: "0124112233", bankAcc: "0011007788991");

        var idDev2 = await AddEmp("NV-0009", "Hoàng Tuấn Kiệt", "Kỹ thuật & Công nghệ", "Kỹ sư DevOps", "Thử việc", monthStart, "Nam", "1998-06-25", idTechMgr,
            email: "kiet.ht@congty.vn", phone: "0909 887 766", idNumber: "001098099887",
            probationStart: monthStart, probationEnd: Iso(today.AddDays(22)));

        var idSales1 = await AddEmp("NV-0010", "Đặng Phương Linh", "Kinh doanh", "Chuyên viên Kinh doanh B2B", "Đang làm", "2024-07-01", "Nữ", "1996-10-03", idSalesMgr,
            email: "linh.dp@congty.vn", phone: "0945 667 788", idNumber: "001196066778", idDate: "2022-03-01", idExpiry: "2036-03-01", taxCode: "8012345010", bhxh: "0124556677", bankAcc: "0021008899001");

        var idSales2 = await AddEmp("NV-0011", "Trịnh Văn Hùng", "Kinh doanh", "Chuyên viên Chăm sóc KH", "Đang làm", "2025-02-15", "Nam", "1997-01-28", idSalesMgr,
            email: "hung.tv@congty.vn", phone: "0932 554 433", idNumber: "001097055443");

        var idSales3 = await AddEmp("NV-0012", "Phan Hải Yến", "Kinh doanh", "Chuyên viên Kinh doanh B2B", "Thử việc", monthStart, "Nữ", "1999-05-16", idSalesMgr,
            email: "yen.ph@congty.vn", phone: "0918 334 455",
            probationStart: monthStart, probationEnd: Iso(today.AddDays(35)));

        var idAcc = await AddEmp("NV-0013", "Lý Quốc Bảo", "Tài chính Kế toán", "Kế toán Tổng hợp", "Đang làm", "2023-11-01", "Nam", BdayThisMonth(1994, 27), idFinMgr,
            email: "bao.lq@congty.vn", phone: "0972 119 988", idNumber: "001094011998", idDate: "2021-11-01", idExpiry: "2034-11-01", taxCode: "8012345013", bhxh: "0123998877", bankAcc: "101998877665", bank: "BIDV");

        var idLeave = await AddEmp("NV-0014", "Nguyễn Hồng Nhung", "Hành chính Nhân sự", "Chuyên viên Hành chính", "Tạm nghỉ", "2024-08-20", "Nữ", "1995-02-11", idHrMgr,
            email: "nhung.nh@congty.vn", phone: "0961 776 655", idNumber: "001195077665", idDate: "2022-04-01", idExpiry: "2035-04-01");

        // Standardize Organization Catalog and assign department heads
        await Api("organization/adopt", HttpMethod.Post, new JsonObject());
        var org = (await Api("organization")).AsObject();
        var mgrByDept = new Dictionary<string, string>
        {
            ["Ban Giám đốc"] = idCeo,
            ["Hành chính Nhân sự"] = idHrMgr,
            ["Kỹ thuật & Công nghệ"] = idTechMgr,
            ["Kinh doanh"] = idSalesMgr,
            ["Tài chính Kế toán"] = idFinMgr
        };
        foreach (var dept in org["departments"]!.AsArray().OfType<JsonObject>())
        {
            var dName = dept["name"]!.ToString();
            if (mgrByDept.TryGetValue(dName, out var mId))
            {
                var upd = (JsonObject)dept.DeepClone();
                upd["managerId"] = mId;
                await Api("organization/departments", HttpMethod.Post, upd);
            }
        }

        async Task RunFlow(string empId, string operation, JsonObject data)
        {
            var dos = (await Api("employees/" + empId + "/dossier")).AsObject();
            await Api("workflows", HttpMethod.Post, new JsonObject
            {
                ["operation"] = operation,
                ["requestId"] = Guid.NewGuid().ToString(),
                ["employeeId"] = empId,
                ["expectedEmployeeVersion"] = dos["employee"]!["version"]!.DeepClone(),
                ["data"] = data
            });
        }

        // Seed Contracts (Indefinite, Fixed-term, Expiring soon, Probation)
        await RunFlow(idCeo, "contract", new JsonObject { ["number"] = "HĐLĐ-2020/001", ["type"] = "Không xác định thời hạn", ["signed"] = "Đã ký", ["signedDate"] = "2020-03-10", ["startDate"] = "2020-03-10", ["baseSalary"] = "45000000", ["syncWork"] = "Không" });
        await RunFlow(idHrMgr, "contract", new JsonObject { ["number"] = "HĐLĐ-2021/012", ["type"] = "Xác định thời hạn", ["signed"] = "Đã ký", ["signedDate"] = "2021-05-12", ["startDate"] = "2021-05-12", ["endDate"] = "2023-05-11", ["baseSalary"] = "18000000", ["syncWork"] = "Không" });
        await RunFlow(idHrMgr, "contract", new JsonObject { ["number"] = "HĐLĐ-2023/045", ["type"] = "Không xác định thời hạn", ["signed"] = "Đã ký", ["signedDate"] = "2023-05-12", ["startDate"] = "2023-05-12", ["baseSalary"] = "26000000", ["syncWork"] = "Không" });
        await RunFlow(idTechMgr, "contract", new JsonObject { ["number"] = "HĐLĐ-2023/058", ["type"] = "Không xác định thời hạn", ["signed"] = "Đã ký", ["signedDate"] = "2023-08-01", ["startDate"] = "2023-08-01", ["baseSalary"] = "32000000", ["syncWork"] = "Không" });
        await RunFlow(idSalesMgr, "contract", new JsonObject { ["number"] = "HĐLĐ-2024/009", ["type"] = "Không xác định thời hạn", ["signed"] = "Đã ký", ["signedDate"] = "2024-01-15", ["startDate"] = "2024-01-15", ["baseSalary"] = "28000000", ["syncWork"] = "Không" });
        await RunFlow(idFinMgr, "contract", new JsonObject { ["number"] = "HĐLĐ-2024/021", ["type"] = "Không xác định thời hạn", ["signed"] = "Đã ký", ["signedDate"] = "2024-04-01", ["startDate"] = "2024-04-01", ["baseSalary"] = "27000000", ["syncWork"] = "Không" });
        await RunFlow(idHrRec, "contract", new JsonObject { ["number"] = "HĐLĐ-2025/033", ["type"] = "Xác định thời hạn", ["signed"] = "Đã ký", ["signedDate"] = "2025-06-15", ["startDate"] = "2025-06-15", ["endDate"] = Iso(today.AddMonths(8)), ["baseSalary"] = "16000000", ["syncWork"] = "Không" });
        await RunFlow(idDev1, "contract", new JsonObject { ["number"] = "HĐLĐ-2025/041", ["type"] = "Xác định thời hạn", ["signed"] = "Đã ký", ["signedDate"] = "2025-09-01", ["startDate"] = "2025-09-01", ["endDate"] = Iso(today.AddMonths(10)), ["baseSalary"] = "25000000", ["syncWork"] = "Không" });
        await RunFlow(idQa, "contract", new JsonObject { ["number"] = "HĐLĐ-2025/018", ["type"] = "Xác định thời hạn", ["signed"] = "Đã ký", ["signedDate"] = "2025-03-10", ["startDate"] = "2025-03-10", ["endDate"] = Iso(today.AddDays(25)), ["baseSalary"] = "17500000", ["syncWork"] = "Không" });
        await RunFlow(idDev2, "contract", new JsonObject { ["number"] = "HĐTV-2026/088", ["type"] = "Thử việc", ["signed"] = "Đã ký", ["signedDate"] = monthStart, ["startDate"] = monthStart, ["endDate"] = Iso(today.AddDays(22)), ["baseSalary"] = "18000000", ["syncWork"] = "Không" });
        await RunFlow(idSales1, "contract", new JsonObject { ["number"] = "HĐLĐ-2025/062", ["type"] = "Xác định thời hạn", ["signed"] = "Đã ký", ["signedDate"] = "2025-07-01", ["startDate"] = "2025-07-01", ["endDate"] = Iso(today.AddDays(18)), ["baseSalary"] = "15500000", ["syncWork"] = "Không" });
        await RunFlow(idSales2, "contract", new JsonObject { ["number"] = "HĐLĐ-2026/014", ["type"] = "Xác định thời hạn", ["signed"] = "Đã ký", ["signedDate"] = "2026-02-15", ["startDate"] = "2026-02-15", ["endDate"] = Iso(today.AddMonths(7)), ["baseSalary"] = "14000000", ["syncWork"] = "Không" });
        await RunFlow(idAcc, "contract", new JsonObject { ["number"] = "HĐLĐ-2025/079", ["type"] = "Xác định thời hạn", ["signed"] = "Đã ký", ["signedDate"] = "2025-11-01", ["startDate"] = "2025-11-01", ["endDate"] = Iso(today.AddMonths(11)), ["baseSalary"] = "18500000", ["syncWork"] = "Không" });
        await RunFlow(idLeave, "contract", new JsonObject { ["number"] = "HĐLĐ-2025/066", ["type"] = "Xác định thời hạn", ["signed"] = "Đã ký", ["signedDate"] = "2025-08-20", ["startDate"] = "2025-08-20", ["endDate"] = Iso(today.AddMonths(9)), ["baseSalary"] = "13500000", ["syncWork"] = "Không" });

        // Seed Work History (Transfers / Promotions)
        await RunFlow(idHrMgr, "transfer", new JsonObject { ["eventType"] = "Tiếp nhận chính thức", ["effectiveDate"] = "2021-07-12", ["number"] = "QĐ-TN-2021/18", ["status"] = "Đang làm", ["department"] = "Hành chính Nhân sự", ["position"] = "Chuyên viên Tuyển dụng", ["reason"] = "Hoàn thành tốt kỳ thử việc" });
        await RunFlow(idHrMgr, "transfer", new JsonObject { ["eventType"] = "Bổ nhiệm", ["effectiveDate"] = "2023-05-12", ["number"] = "QĐ-BN-2023/09", ["status"] = "Đang làm", ["department"] = "Hành chính Nhân sự", ["position"] = "Trưởng phòng HCNS", ["reason"] = "Bổ nhiệm quản lý khối Hành chính Nhân sự" });
        await RunFlow(idDev1, "transfer", new JsonObject { ["eventType"] = "Bổ nhiệm", ["effectiveDate"] = "2025-09-01", ["number"] = "QĐ-BN-2025/22", ["status"] = "Đang làm", ["department"] = "Kỹ thuật & Công nghệ", ["position"] = "Kỹ sư Phần mềm Senior", ["reason"] = "Thăng bậc chuyên môn xuất sắc" });
        await RunFlow(idSalesMgr, "transfer", new JsonObject { ["eventType"] = "Bổ nhiệm", ["effectiveDate"] = "2024-01-15", ["number"] = "QĐ-BN-2024/03", ["status"] = "Đang làm", ["department"] = "Kinh doanh", ["position"] = "Trưởng phòng Kinh doanh", ["reason"] = "Hoàn thành vượt 135% chỉ tiêu doanh số" });
        await RunFlow(idLeave, "transfer", new JsonObject { ["eventType"] = "Tạm nghỉ", ["effectiveDate"] = Iso(today.AddDays(-15)), ["number"] = "QĐ-TN-2026/41", ["status"] = "Tạm nghỉ", ["department"] = "Hành chính Nhân sự", ["position"] = "Chuyên viên Hành chính", ["reason"] = "Nghỉ chế độ thai sản theo quy định" });

        // Seed Rewards & Discipline
        await RunFlow(idHrMgr, "discipline", new JsonObject { ["recordType"] = "Khen thưởng", ["title"] = "Nhân sự quản lý tiêu biểu năm — Chuẩn hóa hệ thống hồ sơ 360°", ["eventDate"] = Iso(today.AddMonths(-2)), ["number"] = "QĐ-KT-2026/15", ["measure"] = "Bằng khen & Thưởng tiền mặt", ["rewardAmount"] = "5000000", ["handler"] = "Nguyễn Minh Quân", ["caseStatus"] = "Đã hoàn tất" });
        await RunFlow(idDev1, "discipline", new JsonObject { ["recordType"] = "Khen thưởng", ["title"] = "Sáng kiến tối ưu hiệu năng hệ thống nội bộ", ["eventDate"] = Iso(today.AddDays(-20)), ["number"] = "QĐ-KT-2026/28", ["measure"] = "Thưởng nóng dự án", ["rewardAmount"] = "3000000", ["handler"] = "Lê Hoàng Nam", ["caseStatus"] = "Đã hoàn tất" });
        await RunFlow(idSales1, "discipline", new JsonObject { ["recordType"] = "Khen thưởng", ["title"] = "Đạt Top 1 doanh số B2B quý", ["eventDate"] = Iso(today.AddDays(-12)), ["number"] = "QĐ-KT-2026/31", ["measure"] = "Thưởng thành tích", ["rewardAmount"] = "4000000", ["handler"] = "Phạm Thị Lan Anh", ["caseStatus"] = "Đã hoàn tất" });
        await RunFlow(idSales2, "discipline", new JsonObject { ["recordType"] = "Kỷ luật / Sự cố", ["title"] = "Chậm nộp báo cáo khách hàng định kỳ 2 lần liên tiếp", ["eventDate"] = Iso(today.AddDays(-5)), ["number"] = "BB-KL-2026/04", ["measure"] = "Nhắc nhở bằng văn bản", ["rewardAmount"] = "0", ["handler"] = "Trần Thu Hà", ["caseStatus"] = "Đang xác minh" });

        // Seed Recruitment Candidates across funnel stages (positions aligned with org catalog)
        foreach (var cand in new JsonObject[]
        {
            new() { ["fullName"] = "Nguyễn Gia Huy", ["department"] = "Kỹ thuật & Công nghệ", ["position"] = "Kỹ sư Phần mềm Senior", ["phone"] = "0908 112 233", ["email"] = "huy.ng@email.vn", ["source"] = "TopCV", ["appliedDate"] = Iso(today.AddDays(-12)), ["interviewScore"] = "91", ["offerSalary"] = "24000000", ["expectedJoinDate"] = Iso(today.AddDays(10)), ["stage"] = "Đề nghị nhận việc (Offer)" },
            new() { ["fullName"] = "Lê Bảo Trâm", ["department"] = "Kinh doanh", ["position"] = "Chuyên viên Kinh doanh B2B", ["phone"] = "0914 223 344", ["email"] = "tram.lb@email.vn", ["source"] = "LinkedIn", ["appliedDate"] = Iso(today.AddDays(-9)), ["interviewScore"] = "85", ["offerSalary"] = "16500000", ["stage"] = "Phỏng vấn vòng 2" },
            new() { ["fullName"] = "Trần Đức Mạnh", ["department"] = "Kỹ thuật & Công nghệ", ["position"] = "Chuyên viên Kiểm thử (QA)", ["phone"] = "0975 334 455", ["email"] = "manh.td@email.vn", ["source"] = "VietnamWorks", ["appliedDate"] = Iso(today.AddDays(-6)), ["interviewScore"] = "82", ["stage"] = "Phỏng vấn vòng 1" },
            new() { ["fullName"] = "Phạm Khánh Linh", ["department"] = "Hành chính Nhân sự", ["position"] = "Chuyên viên Tuyển dụng", ["phone"] = "0934 445 566", ["email"] = "linh.pk@email.vn", ["source"] = "Giới thiệu nội bộ", ["appliedDate"] = Iso(today.AddDays(-4)), ["stage"] = "Sàng lọc hồ sơ" },
            new() { ["fullName"] = "Đoàn Minh Khôi", ["department"] = "Tài chính Kế toán", ["position"] = "Kế toán Tổng hợp", ["phone"] = "0968 556 677", ["email"] = "khoi.dm@email.vn", ["source"] = "TopCV", ["appliedDate"] = Iso(today.AddDays(-2)), ["stage"] = "Mới ứng tuyển" },
            new() { ["fullName"] = "Hoàng Tuấn Kiệt", ["department"] = "Kỹ thuật & Công nghệ", ["position"] = "Kỹ sư DevOps", ["phone"] = "0909 887 766", ["email"] = "kiet.ht@congty.vn", ["source"] = "LinkedIn", ["appliedDate"] = Iso(today.AddDays(-25)), ["interviewScore"] = "89", ["offerSalary"] = "22000000", ["stage"] = "Đã nhận việc", ["convertedEmployeeCode"] = "NV-0009" }
        })
        {
            await Api("records/candidates", HttpMethod.Post, cand);
        }

        // 02. Executive Dashboard Lite (tall capture showing KPIs, 6-module Command Center, Bar + Donut charts, Insights)
        await Call(main, "Load", "dashboard");
        await CaptureWindow(main, Path.Combine(outputDir, "02-tong-quan-dashboard.png"), 1360, 960);

        // 03. Employees List View
        await Call(main, "Load", "employees");
        var table = Field<DataGrid>(main, "table");
        if (table.Items.Count > 1) table.SelectedIndex = 1;
        await CaptureWindow(main, Path.Combine(outputDir, "03-ho-so-danh-sach.png"), 1360, 800);

        // 04. Employees Quick View Drawer (side-by-side preview + PDF button + completeness bar)
        Field<Button>(main, "employeeQuickButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        if (table.Items.Count > 1) table.SelectedIndex = 1;
        await CaptureWindow(main, Path.Combine(outputDir, "04-ho-so-xem-nhanh.png"), 1360, 800);
        Field<Button>(main, "employeeListButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

        // 05. Employee 360° Profile Window (Trần Thu Hà — rich full dossier)
        var profile = new EmployeeProfileWindow(idHrMgr, "admin", new JsonObject(), Api, (_, _) => Task.CompletedTask, _ => Task.CompletedTask) { ShowInTaskbar = false };
        await profile.Reload();
        await CaptureWindow(profile, Path.Combine(outputDir, "05-ho-so-360-chi-tiet.png"), 1280, 820);
        profile.Close();

        // 06. Recruitment (Tuyển dụng)
        await Call(main, "Load", "candidates");
        await CaptureWindow(main, Path.Combine(outputDir, "06-tuyen-dung.png"), 1360, 800);

        // 07. Contracts (Hợp đồng lao động)
        await Call(main, "Load", "contracts");
        await CaptureWindow(main, Path.Combine(outputDir, "07-hop-dong.png"), 1360, 800);

        // 08. Work History (Quá trình công tác)
        await Call(main, "Load", "statuses");
        await CaptureWindow(main, Path.Combine(outputDir, "08-qua-trinh-cong-tac.png"), 1360, 800);

        // 09. Rewards & Discipline (Khen thưởng / Kỷ luật)
        await Call(main, "Load", "discipline");
        await CaptureWindow(main, Path.Combine(outputDir, "09-khen-thuong-ky-luat.png"), 1360, 800);

        // 10. Organization Chart Window (Tab 2: Org Chart by Department + Direct Reporting Tree)
        var orgWin = new OrganizationWindow("admin", Api) { ShowInTaskbar = false };
        await orgWin.Reload();
        SelectOrgChartTab(orgWin);
        await CaptureWindow(orgWin, Path.Combine(outputDir, "10-co-cau-to-chuc.png"), 1280, 820);
        orgWin.Close();

        // 11. AI Assistant Window
        var dashJson = (await Api("workspace")).AsObject();
        var staffJson = (await Api("records/employees")).AsArray().OfType<JsonObject>().ToList();
        var aiDir = Path.Combine(tempFolder, "guide-ai");
        Directory.CreateDirectory(aiDir);
        var aiWin = new AiChatWindow("admin", "admin", "Demo Quản lý nhân sự Lite", aiDir, dashJson, staffJson, "Tổng quan điều hành") { ShowInTaskbar = false };
        await CaptureWindow(aiWin, Path.Combine(outputDir, "11-tro-ly-ai.png"), 1080, 720);
        aiWin.Close();

        // 12. Real A4 Employee Profile PDF rendered via QuestPDF (Segoe UI on Windows)
        var hrDossier = (await Api("employees/" + idHrMgr + "/dossier")).AsObject();
        var pages = EmployeeProfilePdf.RenderPreviewImages(hrDossier, "Demo Quản lý nhân sự Lite", privileged: true).ToList();
        if (pages.Count > 0)
            File.WriteAllBytes(Path.Combine(outputDir, "12-ho-so-pdf-a4.png"), pages[0]);

        main.Close();
        Console.WriteLine($"Captured {Directory.GetFiles(outputDir, "*.png").Length} real Lite guide screenshots to {outputDir}");
    }

    static void SelectOrgChartTab(OrganizationWindow window)
    {
        if (window.Content is not DependencyObject root) return;
        foreach (var tab in FindDescendants<TabControl>(root))
        {
            if (tab.Items.Count > 1) tab.SelectedIndex = 1;
        }
    }

    static IEnumerable<T> FindDescendants<T>(DependencyObject parent) where T : DependencyObject
    {
        foreach (var child in LogicalTreeHelper.GetChildren(parent).OfType<DependencyObject>())
        {
            if (child is T match) yield return match;
            foreach (var nested in FindDescendants<T>(child)) yield return nested;
        }
    }

    static async Task<JsonNode> CallResult(object target, string name, params object[] args) =>
        await (Task<JsonNode>)Invoke(target, name, args)!;

    static async Task CaptureWindow(Window window, string outputPath, int width, int height)
    {
        window.MaxWidth = double.PositiveInfinity;
        window.MaxHeight = double.PositiveInfinity;
        window.Left = -20000;
        window.Top = -20000;
        window.Width = width;
        window.Height = height;
        if (!window.IsVisible) window.Show();
        await window.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.Render);
        await Task.Delay(120);

        var visual = (FrameworkElement)window.Content;
        visual.Width = width;
        visual.Height = height;
        visual.Measure(new Size(width, height));
        visual.Arrange(new Rect(0, 0, width, height));
        visual.UpdateLayout();
        // Second layout pass so DataGrid FitPrimaryColumns & QuickView ResizeEmployeePreview settle at full width
        visual.Measure(new Size(width, height));
        visual.Arrange(new Rect(0, 0, width, height));
        visual.UpdateLayout();

        var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        var backdrop = new DrawingVisual();
        using (var dc = backdrop.RenderOpen())
            dc.DrawRectangle(window.Background ?? Brushes.White, null, new Rect(0, 0, width, height));
        bitmap.Render(backdrop);
        bitmap.Render(visual);

        visual.Width = double.NaN;
        visual.Height = double.NaN;

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = File.Create(outputPath);
        encoder.Save(stream);
    }
}
