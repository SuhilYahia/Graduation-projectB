using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using forsa_jadiduh.Models;
using OfficeOpenXml;
using System.Security.Cryptography;
using System.Text;
using iTextSharp.text.pdf;
using iTextSharp.text;

namespace NEW_Jobs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly NewForsaContext _context;
        private readonly IWebHostEnvironment _environment;
        public UserController(NewForsaContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;

        }
       
        // GET: api/Users
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetUsers()
        {
            try
            {
                // التحقق من الاتصال بقاعدة البيانات
                if (_context.Users == null)
                {
                    return StatusCode(500, new { message = "خطأ في الاتصال بقاعدة البيانات" });
                }

                // جلب المستخدمين مع التأكد من وجود العلاقة مع الأقسام
                var users = await _context.Users
                    .AsNoTracking()  // لتحسين الأداء
                    .Select(user => new
                    {
                        id = user.UserId,
                        name = user.Username ?? "",
                        email = user.Email ?? "",
                        department = user.Majore_name ?? "",
                        phone = user.Phone ?? ""
                    })
                    .ToListAsync();

                // التحقق من وجود بيانات
                if (!users.Any())
                {
                    return Ok(new
                    {
                        success = true,
                        data = new List<object>(),
                        message = "لا يوجد مستخدمين"
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = users,
                    message = "تم جلب البيانات بنجاح"
                });
            }
            catch (Exception ex)
            {
                // تسجيل تفاصيل الخطأ
                Console.WriteLine($"Error in GetUsers: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }

                return StatusCode(500, new
                {
                    success = false,
                    message = "حدث خطأ أثناء جلب بيانات المستخدمين",
                    error = ex.Message
                });
            }
        }
        [HttpGet("print/{collegeId}")]
        public async Task<IActionResult> PrintStudents(int collegeId, [FromQuery] string department = null)
        {
            try
            {
                var college = await _context.Collage
                    .FirstOrDefaultAsync(c => c.Cid == collegeId);

                if (college == null)
                {
                    return NotFound("الكلية غير موجودة");
                }

                // Start with all students from the college
                var query = _context.Users
                    .Where(u => college.Cid == collegeId);  // First filter by college

                // Then filter by department if provided
                if (!string.IsNullOrEmpty(department))
                {
                    query = query.Where(u => u.Majore_name.ToLower() == department.ToLower());
                }

                var students = await query
                    .Select(u => new
                    {
                        u.UserId,
                        u.Username,
                        u.Email,
                        u.Phone,
                        Department = u.Majore_name
                    })
                    .ToListAsync();

                if (!students.Any())
                {
                    return NotFound("لا يوجد طلاب");
                }

                // Rest of your PDF generation code remains the same...
                // Create PDF document
                using (var memoryStream = new MemoryStream())
                {
                    Document document = new Document(PageSize.A4.Rotate(), 25, 25, 30, 30);
                    PdfWriter writer = PdfWriter.GetInstance(document, memoryStream);
                    document.Open();

                    try
                    {
                        // Add Arabic font support
                        string fontPath = Path.Combine(Directory.GetCurrentDirectory(), "Fonts", "ARIALUNI.TTF");
                        if (!System.IO.File.Exists(fontPath))
                        {
                            fontPath = @"C:\Windows\Fonts\ARIALUNI.TTF";
                            if (!System.IO.File.Exists(fontPath))
                            {
                                throw new FileNotFoundException("ملف الخط غير موجود في المسارين");
                            }
                        }

                        BaseFont baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                        Font arabicFont = new Font(baseFont, 12, Font.NORMAL, BaseColor.BLACK);
                        Font titleFont = new Font(baseFont, 18, Font.BOLD, BaseColor.BLACK);
                        Font headerFont = new Font(baseFont, 14, Font.BOLD, BaseColor.BLACK);

                        // Add title
                        PdfPTable titleTable = new PdfPTable(1);
                        titleTable.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                        titleTable.WidthPercentage = 100;

                        string title = string.IsNullOrEmpty(department)
                            ? "قائمة جميع الطلاب"
                            : $"قائمة طلاب قسم {department}";

                        PdfPCell titleCell = new PdfPCell(new Phrase(title, titleFont));
                        titleCell.HorizontalAlignment = Element.ALIGN_CENTER;
                        titleCell.Border = PdfPCell.NO_BORDER;
                        titleCell.PaddingBottom = 20;
                        titleTable.AddCell(titleCell);
                        document.Add(titleTable);

                        // Add college info and date
                        PdfPTable infoTable = new PdfPTable(1);
                        infoTable.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                        infoTable.WidthPercentage = 100;

                        // College name
                        PdfPCell collegeCell = new PdfPCell(new Phrase("الكلية: " + college.Collage_name, headerFont));
                        collegeCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                        collegeCell.Border = PdfPCell.NO_BORDER;
                        infoTable.AddCell(collegeCell);

                        // Print date
                        PdfPCell dateCell = new PdfPCell(new Phrase("تاريخ الطباعة: " + DateTime.Now.ToString("dd/MM/yyyy"), headerFont));
                        dateCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                        dateCell.Border = PdfPCell.NO_BORDER;
                        dateCell.PaddingBottom = 20;
                        infoTable.AddCell(dateCell);

                        document.Add(infoTable);

                        // Create main table
                        PdfPTable table = new PdfPTable(4);
                        table.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                        table.WidthPercentage = 100;
                        table.SetWidths(new float[] { 2f, 2f, 2f, 2f });
                        table.SpacingBefore = 20f;

                        // Add table headers
                        string[] headers = { "اسم الطالب", "القسم", "البريد الإلكتروني", "رقم الهاتف" };
                        foreach (var header in headers)
                        {
                            PdfPCell cell = new PdfPCell(new Phrase(header, headerFont));
                            cell.BackgroundColor = new BaseColor(240, 240, 240);
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            cell.VerticalAlignment = Element.ALIGN_MIDDLE;
                            cell.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            cell.Padding = 8;
                            table.AddCell(cell);
                        }

                        // Add data rows
                        foreach (var student in students)
                        {
                            AddCellRTL(table, student.Username ?? "", arabicFont);
                            AddCellRTL(table, student.Department ?? "", arabicFont);
                            AddCellRTL(table, student.Email ?? "", arabicFont);
                            AddCellRTL(table, student.Phone ?? "", arabicFont);
                        }

                        document.Add(table);
                        document.Close();

                        byte[] bytes = memoryStream.ToArray();
                        return File(bytes, "application/pdf", "students.pdf");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error generating PDF: {ex.Message}");
                        Console.WriteLine($"Stack trace: {ex.StackTrace}");
                        throw;
                    }
                    finally
                    {
                        if (document.IsOpen())
                        {
                            document.Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in PrintStudents: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return StatusCode(500, new { message = "حدث خطأ أثناء إنشاء ملف PDF", error = ex.Message });
            }
        }

        private void AddCellRTL(PdfPTable table, string text, Font font)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
            cell.Padding = 8;
            table.AddCell(cell);
        }
        // ... existing code ...
        [HttpPost("{userId}/cv")]
        public async Task<IActionResult> UploadCV(int userId, IFormFile file)
        {
            try
            {
                // البحث عن المستخدم
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserId == userId);

                if (user == null)
                    return NotFound(new { message = "لم يتم العثور على المستخدم" });

                if (file == null || file.Length == 0)
                    return BadRequest(new { message = "لم يتم اختيار ملف" });

                if (file.ContentType != "application/pdf")
                    return BadRequest(new { message = "يجب أن يكون الملف بصيغة PDF" });

                // إنشاء اسم فريد للملف الجديد
                var safeFileName = $"cv_{userId}_{DateTime.Now.Ticks}.pdf";
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "StudentCV");

                // التأكد من وجود المجلد
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var filePath = Path.Combine(uploadsFolder, safeFileName);

                // حفظ الملف الجديد
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // تحديث مسار الملف في قاعدة البيانات
                var dbPath = Path.Combine("uploads", "StudentCV", safeFileName)
                    .Replace("\\", "/"); // تحويل مسار Windows إلى مسار URL
                user.Cv = "/" + dbPath;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (Exception dbEx)
                {
                    // إذا فشل الحفظ في قاعدة البيانات، نحذف الملف المرفوع
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                    throw new Exception("فشل في حفظ البيانات في قاعدة البيانات", dbEx);
                }

                return Ok(new
                {
                    success = true,
                    message = "تم رفع السيرة الذاتية بنجاح",
                    fileName = safeFileName,
                    filePath = user.Cv
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "حدث خطأ أثناء رفع السيرة الذاتية",
                    error = ex.Message
                });
            }
        }

        [HttpPut("{userId}/cv")]
        public async Task<IActionResult> UpdateCV(int userId, IFormFile file)
        {
            try
            {
                // البحث عن المستخدم
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserId == userId);

                if (user == null)
                    return NotFound(new { message = "لم يتم العثور على المستخدم" });

                if (file == null || file.Length == 0)
                    return BadRequest(new { message = "لم يتم اختيار ملف" });

                if (file.ContentType != "application/pdf")
                    return BadRequest(new { message = "يجب أن يكون الملف بصيغة PDF" });

                try
                {
                    // حذف الملف القديم إذا وجد
                    if (!string.IsNullOrEmpty(user.Cv))
                    {
                        var oldFilePath = Path.Combine(_environment.WebRootPath, user.Cv.TrimStart('/'));
                        if (System.IO.File.Exists(oldFilePath))
                        {
                            System.IO.File.Delete(oldFilePath);
                        }
                    }
                }
                catch
                {
                    // تجاهل أخطاء حذف الملف القديم
                }

                // إنشاء اسم فريد للملف الجديد
                var safeFileName = $"cv_{userId}_{DateTime.Now.Ticks}.pdf";
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "StudentCV");

                // التأكد من وجود المجلد
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var filePath = Path.Combine(uploadsFolder, safeFileName);

                // حفظ الملف الجديد
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // تحديث مسار الملف في قاعدة البيانات
                var dbPath = Path.Combine("uploads", "StudentCV", safeFileName)
                    .Replace("\\", "/"); // تحويل مسار Windows إلى مسار URL
                user.Cv = "/" + dbPath;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (Exception dbEx)
                {
                    // إذا فشل الحفظ في قاعدة البيانات، نحذف الملف المرفوع
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                    throw new Exception("فشل في حفظ البيانات في قاعدة البيانات", dbEx);
                }

                return Ok(new
                {
                    success = true,
                    message = "تم تحديث السيرة الذاتية بنجاح",
                    fileName = safeFileName,
                    filePath = user.Cv
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "حدث خطأ أثناء تحديث السيرة الذاتية",
                    error = ex.Message
                });
            }
        }
        [HttpGet("{userId}/cv")]
        public async Task<IActionResult> DownloadCV(int userId)
        {
            try
            {
                // البحث عن المستخدم
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return NotFound("المستخدم غير موجود");
                }

                // التحقق من وجود السيرة الذاتية
                if (string.IsNullOrEmpty(user.Cv))
                {
                    return NotFound("لا توجد سيرة ذاتية مرفوعة");
                }

                // الحصول على المسار الكامل للملف
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", user.Cv.TrimStart('/'));

                // التحقق من وجود الملف
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound("ملف السيرة الذاتية غير موجود");
                }

                // قراءة الملف
                var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);

                // تحديد نوع الملف
                var fileName = Path.GetFileName(filePath);

                // إرجاع الملف
                return File(fileBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"حدث خطأ أثناء تحميل السيرة الذاتية: {ex.Message}");
            }
        }
        [HttpGet("{userId}/cv-status")]
        public async Task<IActionResult> GetCVStatus(int userId)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserId == userId);

                if (user == null)
                    return NotFound(new { message = "لم يتم العثور على المستخدم" });

                return Ok(new
                {
                    hasCV = !string.IsNullOrEmpty(user.Cv),
                    cvPath = user.Cv,
                    fileName = user.Cv != null ? Path.GetFileName(user.Cv) : null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }


        public class UserUpdateDto
        {
            public string Username { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            public string PasswordHash { get; set; }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UserUpdateDto userDto)
        {
            try
            {
                // التحقق من صحة البيانات
                if (userDto == null)
                {
                    return BadRequest("البيانات المرسلة غير صحيحة");
                }
                string hashedPassword;
                using (var md5 = MD5.Create())
                {
                    var bytes = Encoding.UTF8.GetBytes(userDto.PasswordHash);
                    var hash = md5.ComputeHash(bytes);
                    hashedPassword = Convert.ToBase64String(hash);
                }
                // التحقق من وجود المستخدم
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    return NotFound($"لم يتم العثور على مستخدم برقم {id}");
                }
            

                // تحديث بيانات المستخدم
                user.Username = userDto.Username ?? user.Username;
                user.Email = userDto.Email ?? user.Email;
                user.Phone = userDto.Phone ?? user.Phone;
                if (!string.IsNullOrEmpty(hashedPassword))
                {
                    user.PasswordHash = hashedPassword;
                }

                _context.Entry(user).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "تم تحديث البيانات بنجاح",
                    data = new
                    {
                        username = user.Username,
                        email = user.Email,
                        phone = user.Phone
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "حدث خطأ أثناء تحديث البيانات",
                    error = ex.Message
                });
            }
        }

        // ... rest of existing code ...
        // ... existing code ...

        // نموذج تحديث معلومات الطالب
        public class StudentInfoUpdateDto
        {
            public string Name { get; set; }
            public string Email { get; set; }
            public string Department { get; set; }
        }

        [HttpPut("student/{id}")]
        public async Task<IActionResult> UpdateStudentInfo(int id, [FromBody] StudentInfoUpdateDto userDto)
        {
            try
            {
                // التحقق من صحة البيانات
                if (userDto == null)
                {
                    return BadRequest("البيانات المرسلة غير صحيحة");
                }

                // التحقق من وجود المستخدم
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    return NotFound($"لم يتم العثور على مستخدم برقم {id}");
                }

                // تحديث بيانات المستخدم
                user.Username = userDto.Name ?? user.Username;
                user.Email = userDto.Email ?? user.Email;
                user.Majore_name = userDto.Department ?? user.Majore_name;

                _context.Entry(user).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "تم تحديث البيانات بنجاح",
                    data = user
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "حدث خطأ أثناء تحديث البيانات",
                    error = ex.Message,
                    details = ex.InnerException?.Message
                });
            }
        }

        // ... rest of existing code ...

        [HttpPost("uploadusers")]
        public async Task<IActionResult> UploadUsers(IFormFile file)
        {
            try
            {
                // ... existing validation code ...

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    stream.Position = 0;

                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets.FirstOrDefault();

                        if (worksheet == null || worksheet.Dimension == null)
                        {
                            return BadRequest(new { message = "الملف فارغ أو غير صالح" });
                        }

                        var rowCount = worksheet.Dimension.Rows;
                        var addedUsers = new List<User>();
                        var duplicateUsers = new List<string>();

                        for (int row = 2; row <= rowCount; row++)
                        {
                            try
                            {
                                var username = worksheet.Cells[row, 1].Value?.ToString()?.Trim();
                                var email = worksheet.Cells[row, 2].Value?.ToString()?.Trim();
                                var majoreName = worksheet.Cells[row, 3].Value?.ToString()?.Trim();

                                if (string.IsNullOrEmpty(username) ||
                                    string.IsNullOrEmpty(email) ||
                                    string.IsNullOrEmpty(majoreName))
                                {
                                    continue;
                                }

                                // التحقق من وجود القسم
                                var majore = await _context.Majores
                                    .FirstOrDefaultAsync(m => m.MajoreName.ToLower() == majoreName.ToLower());

                                if (majore == null)
                                {
                                    return BadRequest(new { message = $"القسم {majoreName} غير موجود في النظام" });
                                }

                                // التحقق من تكرار البريد الإلكتروني أو اسم المستخدم
                                var existingUser = await _context.Users
                                    .FirstOrDefaultAsync(u => u.Email == email || u.Username == username);

                                if (existingUser != null)
                                {
                                    duplicateUsers.Add(username);
                                    continue;
                                }

                                // إنشاء اسم مستخدم فريد إذا كان الاسم مكرراً
                                var uniqueUsername = username;
                                var counter = 1;
                                while (await _context.Users.AnyAsync(u => u.Username == uniqueUsername))
                                {
                                    uniqueUsername = $"{username}_{counter}";
                                    counter++;
                                }

                                var user = new User
                                {
                                    Username = uniqueUsername,
                                    Email = email,
                                    Majore_name = majoreName.ToLower(),
                                    PasswordHash = "ICy5YqxZB1uWSwcVLSNLcA==",
                                    Phone = "",
                                    Skills = "",
                                    Qualifications = "[]",
                                    Experiences = "[]"
                                };

                                _context.Users.Add(user);
                                addedUsers.Add(user);
                            }
                            catch (Exception ex)
                            {
                                return BadRequest(new { message = $"خطأ في معالجة الصف {row}: {ex.Message}" });
                            }
                        }

                        if (addedUsers.Count > 0)
                        {
                            try
                            {
                                await _context.SaveChangesAsync();
                                var message = duplicateUsers.Count > 0
                                    ? $"تم إضافة {addedUsers.Count} مستخدم بنجاح. تم تخطي {duplicateUsers.Count} مستخدم مكرر."
                                    : $"تم إضافة {addedUsers.Count} مستخدم بنجاح";

                                return Ok(new
                                {
                                    message = message,
                                    users = addedUsers.Select(u => new {
                                        userId = u.UserId,
                                        username = u.Username,
                                        email = u.Email,
                                        majore_name = u.Majore_name
                                    }),
                                    duplicateUsers = duplicateUsers
                                });
                            }
                            catch (Exception saveEx)
                            {
                                return BadRequest(new
                                {
                                    message = "حدث خطأ أثناء حفظ البيانات",
                                    error = saveEx.InnerException?.Message ?? saveEx.Message
                                });
                            }
                        }
                        else
                        {
                            return BadRequest(new { message = "لم يتم إضافة أي مستخدمين جدد - جميع المستخدمين مكررين" });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = "حدث خطأ أثناء معالجة الملف",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
        // GET: api/Users/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUsers(int id)
        {
            var users = await _context.Users.FindAsync(id);

            if (users == null)
            {
                return NotFound();
            }

            return users;
        }
        // ... existing code ...

        // GET: api/User/profile
        // ... existing code ...

        [HttpGet("{userId}/applications/details")]
        public async Task<ActionResult<IEnumerable<object>>> GetUserApplicationsWithDetails(int userId)
        {
            try
            {
                Console.WriteLine($"Fetching applications for userId: {userId}");

                var applications = await _context.Applicants
                    .Where(a => a.UserId == userId)
                    .Include(a => a.Job)
                        .ThenInclude(j => j.EidNavigation) // Include employer information
                    .Select(a => new
                    {
                        id = a.Aid,
                        status = a.status.ToLower(),
                        applyDate = a.AppliedDate,
                        job = new
                        {
                            job_name = a.Job.job_name,
                            workType = a.Job.WorkType,
                            minSalary = a.Job.Minsalary,
                            maxSalary = a.Job.Maxsalary,
                            RequiredNumber = a.Job.RequiredNumber,
                            description_Job = a.Job.Description_job,
                            EndDate = a.Job.EndDate,
                            AdditionalRequirements = a.Job.AdditionalRequirements,
                            StartDate = a.Job.StartDate,
                            location = a.Job.Location,
                            employer = new
                            {
                                name = a.Job.EidNavigation.Employment_name,
                                logo = a.Job.EidNavigation.E_profile,
                                description = a.Job.EidNavigation.E_information
                            }
                        }
                    })
                    .ToListAsync();

                // طباعة البيانات للتحقق
                foreach (var app in applications)
                {
                    Console.WriteLine($"Application {app.id}:");
                    Console.WriteLine($"Job Name: {app.job.job_name}");
                    Console.WriteLine($"Min Salary: {app.job.minSalary}");
                    Console.WriteLine($"Max Salary: {app.job.maxSalary}");
                    Console.WriteLine($"Required Number: {app.job.RequiredNumber}");
                    Console.WriteLine($"Description job: {app.job.description_Job}");
                    Console.WriteLine($"End Date: {app.job.EndDate}");
                    Console.WriteLine($"Additional Requirements: {app.job.AdditionalRequirements}");
                    Console.WriteLine($"Start Date: {app.job.StartDate}");
                    Console.WriteLine($"location: {app.job.location}");
                    Console.WriteLine($"Employer Name: {app.job.employer.name}");
                    Console.WriteLine($"Employer Logo: {app.job.employer.logo}");
                }

                return Ok(applications);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetUserApplicationsWithDetails: {ex.Message}");
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب البيانات", error = ex.Message });
            }
        }
        // ... existing code ...
        [HttpGet("profile")]
        public async Task<ActionResult<User>> GetUserProfile()
        {
            try
            {
                // الحصول على معرف المستخدم من التوكن (يجب إضافة منطق استخراج الـ ID من التوكن)
                var userId = GetUserIdFromToken(); // سنفترض أن هذه الدالة موجودة

                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "لم يتم العثور على المستخدم" });
                }

                // إخفاء كلمة المرور قبل إرجاع البيانات
                user.PasswordHash = null;

                return Ok(new
                {
                    name = user.Username,
                    email = user.Email,
                    phoneNumber = user.Phone
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات المستخدم", error = ex.Message });
            }
        }

        // PUT: api/User/update
        [HttpPut("update")]
        public async Task<IActionResult> UpdateUserProfile([FromBody] UpdateUserModel model)
        {
            try
            {
                // الحصول على معرف المستخدم من التوكن
                var userId = GetUserIdFromToken(); // سنفترض أن هذه الدالة موجودة

                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "لم يتم العثور على المستخدم" });
                }

                // تحديث البيانات
                user.Username = model.Name ?? user.Username;
                user.Email = model.Email ?? user.Email;
                user.Phone = model.PhoneNumber ?? user.Phone;

                // تحديث كلمة المرور فقط إذا تم توفيرها
                if (!string.IsNullOrEmpty(model.Password))
                {
                    user.PasswordHash = model.Password; // يفضل تشفير كلمة المرور قبل التخزين
                }

                _context.Entry(user).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return Ok(new { message = "تم تحديث البيانات بنجاح" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء تحديث البيانات", error = ex.Message });
            }
        }

        // نموذج لتحديث بيانات المستخدم
        public class UpdateUserModel
        {
            public string Name { get; set; }
            public string Email { get; set; }
            public string PhoneNumber { get; set; }
            public string Password { get; set; }
        }

        // دالة مساعدة للحصول على معرف المستخدم من التوكن
        private int GetUserIdFromToken()
        {
            // يجب تنفيذ هذه الدالة حسب نظام المصادقة المستخدم
            // مثال بسيط (يجب تعديله حسب التنفيذ الفعلي):
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "UserId");
            if (userIdClaim == null)
            {
                throw new UnauthorizedAccessException("Invalid token");
            }
            return int.Parse(userIdClaim.Value);
        }
        [HttpPost("{userId}/skills")]
        public async Task<IActionResult> AddSkill(int userId, [FromBody] SkillModel model)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "لم يتم العثور على المستخدم" });
                }

                // إذا كان لدى المستخدم مهارات سابقة، نضيف المهارة الجديدة إليها
                var currentSkills = string.IsNullOrEmpty(user.Skills)
                    ? new List<string>()
                    : user.Skills.Split(',').ToList();

                // التحقق من عدم وجود المهارة مسبقاً
                if (!currentSkills.Contains(model.SkillName))
                {
                    currentSkills.Add(model.SkillName);
                    user.Skills = string.Join(",", currentSkills);

                    await _context.SaveChangesAsync();

                    return Ok(new
                    {
                        message = "تم إضافة المهارة بنجاح",
                        skills = currentSkills
                    });
                }
                else
                {
                    return BadRequest(new { message = "هذه المهارة موجودة مسبقاً" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء إضافة المهارة", error = ex.Message });
            }
        }

        [HttpGet("{userId}/skills")]
        public async Task<ActionResult<IEnumerable<string>>> GetUserSkills(int userId)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "لم يتم العثور على المستخدم" });
                }

                var skills = string.IsNullOrEmpty(user.Skills)
                    ? new List<string>()
                    : user.Skills.Split(',').ToList();

                return Ok(skills);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب المهارات", error = ex.Message });
            }
        }

        [HttpDelete("{userId}/skills/{skillName}")]
        public async Task<IActionResult> DeleteSkill(int userId, string skillName)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "لم يتم العثور على المستخدم" });
                }

                var currentSkills = string.IsNullOrEmpty(user.Skills)
                    ? new List<string>()
                    : user.Skills.Split(',').ToList();

                if (currentSkills.Remove(skillName))
                {
                    user.Skills = string.Join(",", currentSkills);
                    await _context.SaveChangesAsync();
                    return Ok(new
                    {
                        message = "تم حذف المهارة بنجاح",
                        skills = currentSkills
                    });
                }
                else
                {
                    return NotFound(new { message = "لم يتم العثور على المهارة" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء حذف المهارة", error = ex.Message });
            }
        }

        public class SkillModel
        {
            public string SkillName { get; set; }
        }
   

        [HttpPost("signup")]
        public async Task<ActionResult<User>> SignUp([FromBody] LoginModel login)
        {
            try
            {
                var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == login.Email && u.PasswordHash == login.Password);

                if (user == null)
                {
                    return BadRequest(new { message = "الكلية لم ترفع بحسابك" });
                }

                return Ok(new { message = "تم تسجيل الدخول بنجاح", userId = user.UserId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء تسجيل الدخول", error = ex.Message });
            }
        }




        // POST: api/Users
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<User>> PostUsers(User users)
        {
            _context.Users.Add(users);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetUsers", new { id = users.UserId }, users);
        }

        // DELETE: api/Users/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsers(int id)
        {
            var users = await _context.Users.FindAsync(id);
            if (users == null)
            {
                return NotFound();
            }

            _context.Users.Remove(users);
            await _context.SaveChangesAsync();

            return NoContent();
        }
[HttpDelete("{userId}/qualifications/{index}")]
public async Task<IActionResult> DeleteQualification(int userId, int index)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "لم يتم العثور على المستخدم" });
                }

                // قراءة المؤهلات الحالية
                var currentQualifications = string.IsNullOrEmpty(user.Qualifications)
                    ? new List<object>()
                    : System.Text.Json.JsonSerializer.Deserialize<List<object>>(user.Qualifications);

                // التحقق من صحة الindex
                if (index < 0 || index >= currentQualifications.Count)
                {
                    return BadRequest(new { message = "مؤشر غير صالح" });
                }

                // حذف المؤهل
                currentQualifications.RemoveAt(index);

                // تحديث قاعدة البيانات
                user.Qualifications = System.Text.Json.JsonSerializer.Serialize(currentQualifications);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "تم حذف المؤهل بنجاح",
                    qualifications = currentQualifications
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
        // ... existing code ...

        [HttpPost("login")]
        public async Task<ActionResult<User>> Login([FromBody] LoginModel login)
        {
            try
            {
                string hashedInputPassword;
                using (var md5 = MD5.Create())
                {
                    var bytes = Encoding.UTF8.GetBytes(login.Password);
                    var hash = md5.ComputeHash(bytes);
                    hashedInputPassword = Convert.ToBase64String(hash);
                }
                var user = await _context.Users

                   .FirstOrDefaultAsync(u => u.Email == login.Email && u.PasswordHash == hashedInputPassword);

              

                // مقارنة كلمة المرور المشفرة
                if (user.PasswordHash != hashedInputPassword)
                {
                    Console.WriteLine($"Invalid password for email: {login.Email}");
                    return BadRequest(new { message = "كلمة المرور غير صحيحة" });
                }
               
                if (user == null)
                {
                    return BadRequest(new { message = "البريد الإلكتروني أو كلمة المرور غير صحيحة" });
                }

                // التحقق من حالة التفعيل
                if (user.IsActive == false)
                {
                    return BadRequest(new { message = "لم يتم تفعيل حسابك بعد" });
                }

                return Ok(new { message = "تم تسجيل الدخول بنجاح", userId = user.UserId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء تسجيل الدخول", error = ex.Message });
            }
        }
        // نموذج المؤهل

        public class QualificationModel
        {
            public string Degree { get; set; }
            public string Major { get; set; }
            public DateTime GraduationDate { get; set; }
        }

        [HttpPost("{userId}/qualifications")]
        public async Task<IActionResult> AddQualification(int userId, [FromBody] QualificationModel model)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "لم يتم العثور على المستخدم" });
                }

                // تحويل المؤهل الجديد إلى JSON
                var newQualification = new
                {
                    degree = model.Degree,
                    major = model.Major,
                    graduationDate = model.GraduationDate
                };

                // قراءة المؤهلات الحالية
                List<object> currentQualifications;
                try
                {
                    currentQualifications = string.IsNullOrEmpty(user.Qualifications)
                        ? new List<object>()
                        : System.Text.Json.JsonSerializer.Deserialize<List<object>>(user.Qualifications);
                }
                catch
                {
                    currentQualifications = new List<object>();
                }

                // إضافة المؤهل الجديد
                currentQualifications.Add(newQualification);

                // حفظ المؤهلات المحدثة
                user.Qualifications = System.Text.Json.JsonSerializer.Serialize(currentQualifications);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "تم إضافة المؤهل بنجاح",
                    qualifications = currentQualifications
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
        // إضافة مؤهل جديد
        

        // جلب المؤهلات
        [HttpGet("{userId}/qualifications")]
        public async Task<ActionResult<IEnumerable<object>>> GetUserQualifications(int userId)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "لم يتم العثور على المستخدم" });
                }

                if (string.IsNullOrEmpty(user.Qualifications))
                {
                    return Ok(new List<object>());
                }

                var qualifications = System.Text.Json.JsonSerializer.Deserialize<List<object>>(user.Qualifications);
                return Ok(qualifications);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب المؤهلات", error = ex.Message });
            }
        }

        // حذف مؤهل
      
        // ... existing code ...
        // نموذج الخبرة
        public class ExperienceModel
        {
            public string Title { get; set; }
            public string Company { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime? EndDate { get; set; }
            public string Description { get; set; }
        }

        [HttpDelete("{userId}/experiences/{index}")]
        public async Task<IActionResult> DeleteExperience(int userId, int index)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "لم يتم العثور على المستخدم" });
                }

                // قراءة الخبرات الحالية
                var currentExperiences = string.IsNullOrEmpty(user.Experiences)
                    ? new List<object>()
                    : System.Text.Json.JsonSerializer.Deserialize<List<object>>(user.Experiences);

                // التحقق من صحة الindex
                if (index < 0 || index >= currentExperiences.Count)
                {
                    return BadRequest(new { message = "مؤشر غير صالح" });
                }

                // حذف الخبرة
                currentExperiences.RemoveAt(index);

                // تحديث قاعدة البيانات
                user.Experiences = System.Text.Json.JsonSerializer.Serialize(currentExperiences);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "تم حذف الخبرة بنجاح",
                    experiences = currentExperiences
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
        // إضافة خبرة جديدة
        [HttpPost("{userId}/experiences")]
        public async Task<IActionResult> AddExperience(int userId, [FromBody] ExperienceModel model)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "لم يتم العثور على المستخدم" });
                }
    
                // تحويل الخبرة الجديدة إلى JSON
                var newExperience = new
                {
                    title = model.Title,
                    company = model.Company,
                    startDate = model.StartDate,
                    endDate = model.EndDate,
                    description = model.Description
                };

                // قراءة الخبرات الحالية
                var currentExperiences = new List<object>();
                if (!string.IsNullOrEmpty(user.Experiences))
                {
                    currentExperiences = System.Text.Json.JsonSerializer.Deserialize<List<object>>(user.Experiences);
                }

                // إضافة الخبرة الجديدة
                currentExperiences.Add(newExperience);

                // حفظ الخبرات المحدثة
                user.Experiences = System.Text.Json.JsonSerializer.Serialize(currentExperiences);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "تم إضافة الخبرة بنجاح",
                    experiences = currentExperiences
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء إضافة الخبرة", error = ex.Message });
            }
        }

        // جلب الخبرات
        [HttpGet("{userId}/experiences")]
        public async Task<ActionResult<IEnumerable<object>>> GetUserExperiences(int userId)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "لم يتم العثور على المستخدم" });
                }

                if (string.IsNullOrEmpty(user.Experiences))
                {
                    return Ok(new List<object>());
                }

                var experiences = System.Text.Json.JsonSerializer.Deserialize<List<object>>(user.Experiences);
                return Ok(experiences);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب الخبرات", error = ex.Message });
            }
        }
        // Add this class at the bottom of the file or in a separate models folder
        public class LoginModel
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }



        private bool UsersExists(int id)
        {
            return _context.Users.Any(e => e.UserId == id);
        }

        [HttpPost("{userId}/profile")]
        public async Task<IActionResult> UploadProfile(int userId, IFormFile file)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserId == userId);

                if (user == null)
                    return NotFound(new { message = "لم يتم العثور على المستخدم" });

                if (file == null || file.Length == 0)
                    return BadRequest(new { message = "لم يتم اختيار ملف" });

                // التحقق من نوع الملف
                var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif" };
                if (!allowedTypes.Contains(file.ContentType))
                    return BadRequest(new { message = "يجب أن يكون الملف صورة (JPEG, PNG, or GIF)" });

                // إنشاء اسم فريد للملف الجديد
                var extension = Path.GetExtension(file.FileName);
                var safeFileName = $"profile_{userId}_{DateTime.Now.Ticks}{extension}";
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "U_profile");

                // التأكد من وجود المجلد
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var filePath = Path.Combine(uploadsFolder, safeFileName);

                // حفظ الملف الجديد
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // تحديث مسار الملف في قاعدة البيانات
                var dbPath = Path.Combine("uploads", "U_profile", safeFileName)
                    .Replace("\\", "/");
                user.U_profile = "/" + dbPath;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (Exception dbEx)
                {
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                    throw new Exception("فشل في حفظ البيانات في قاعدة البيانات", dbEx);
                }

                return Ok(new
                {
                    success = true,
                    message = "تم رفع الصورة الشخصية بنجاح",
                    fileName = safeFileName,
                    filePath = user.U_profile
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "حدث خطأ أثناء رفع الصورة",
                    error = ex.Message
                });
            }
        }

        [HttpPut("{userId}/profile")]
        public async Task<IActionResult> UpdateProfile(int userId, IFormFile file)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserId == userId);

                if (user == null)
                    return NotFound(new { message = "لم يتم العثور على المستخدم" });

                if (file == null || file.Length == 0)
                    return BadRequest(new { message = "لم يتم اختيار ملف" });

                var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif" };
                if (!allowedTypes.Contains(file.ContentType))
                    return BadRequest(new { message = "يجب أن يكون الملف صورة (JPEG, PNG, or GIF)" });

                try
                {
                    // حذف الملف القديم إذا وجد
                    if (!string.IsNullOrEmpty(user.U_profile))
                    {
                        var oldFilePath = Path.Combine(_environment.WebRootPath, user.U_profile.TrimStart('/'));
                        if (System.IO.File.Exists(oldFilePath))
                        {
                            System.IO.File.Delete(oldFilePath);
                        }
                    }
                }
                catch
                {
                    // تجاهل أخطاء حذف الملف القديم
                }

                var extension = Path.GetExtension(file.FileName);
                var safeFileName = $"profile_{userId}_{DateTime.Now.Ticks}{extension}";
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "U_profile");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var filePath = Path.Combine(uploadsFolder, safeFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var dbPath = Path.Combine("uploads", "U_profile", safeFileName)
                    .Replace("\\", "/");
                user.U_profile = "/" + dbPath;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (Exception dbEx)
                {
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                    throw new Exception("فشل في حفظ البيانات في قاعدة البيانات", dbEx);
                }

                return Ok(new
                {
                    success = true,
                    message = "تم تحديث الصورة الشخصية بنجاح",
                    fileName = safeFileName,
                    filePath = user.U_profile
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "حدث خطأ أثناء تحديث الصورة",
                    error = ex.Message
                });
            }
        }

        [HttpGet("{userId}/profile-status")]
        public async Task<IActionResult> GetProfileStatus(int userId)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserId == userId);

                if (user == null)
                    return NotFound(new { message = "لم يتم العثور على المستخدم" });

                return Ok(new
                {
                    hasProfileImage = !string.IsNullOrEmpty(user.U_profile),
                    profilePath = user.U_profile,
                    fileName = user.U_profile != null ? Path.GetFileName(user.U_profile) : null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
