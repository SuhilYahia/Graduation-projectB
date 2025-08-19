using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using forsa_jadiduh.Models;
using iTextSharp.text.pdf;
using iTextSharp.text;

namespace NEW_Jobs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class systemAdminsController : ControllerBase
    {
        private readonly NewForsaContext _context;
        private readonly IWebHostEnvironment _environment;


        public systemAdminsController(NewForsaContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: api/SystemAdmins
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SystemAdmin>>> GetSystemAdmins()
        {
            return await _context.SystemAdmins.ToListAsync();
        }

        // GET: api/SystemAdmins/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SystemAdmin>> GetsystemAdmin(int id)
        {
            var systemAdmin = await _context.SystemAdmins.FindAsync(id);

            if (systemAdmin == null)
            {
                return NotFound();
            }

            return systemAdmin;
        }

        // PUT: api/SystemAdmins/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutsystemAdmin(int id, [FromBody] SystemAdminUpdateDto adminDto)
        {
            try
            {
                // التحقق من وجود المسؤول
                var admin = await _context.SystemAdmins.FindAsync(id);
                if (admin == null)
                {
                    return NotFound(new { success = false, message = $"لم يتم العثور على مسؤول برقم {id}" });
                }

                // تحديث بيانات المسؤول مع التعامل مع القيم الفارغة
                if (!string.IsNullOrWhiteSpace(adminDto.Name))
                    admin.Name = adminDto.Name.Trim();

                if (!string.IsNullOrWhiteSpace(adminDto.Email))
                    admin.Email = adminDto.Email.Trim();

                if (adminDto.Phone != null) // يمكن أن يكون فارغاً
                    admin.Phone = adminDto.Phone.Trim();

                if (!string.IsNullOrWhiteSpace(adminDto.Password))
                    admin.Password = adminDto.Password;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "تم تحديث البيانات بنجاح",
                    admin = new
                    {
                        id = admin.Id,
                        name = admin.Name,
                        email = admin.Email,
                        phone = admin.Phone
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "حدث خطأ في الخادم",
                    error = ex.Message
                });
            }
        }

        public class SystemAdminUpdateDto
        {
            public string Name { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            public string Password { get; set; }
        }

        [HttpGet("Employment/print")]
        public async Task<IActionResult> PrintEmployers()
        {
            try
            {
                var employers = await _context.Employments
                    .Select(e => new
                    {
                        e.Employment_name,
                        e.Email,
                        e.Phone,
                        e.Status
                    })
                    .ToListAsync();

                if (!employers.Any())
                {
                    return NotFound("لا توجد جهات توظيف");
                }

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
                            // Try alternative font path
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

                        PdfPCell titleCell = new PdfPCell(new Phrase("قائمة جهات التوظيف", titleFont));
                        titleCell.HorizontalAlignment = Element.ALIGN_CENTER;
                        titleCell.Border = PdfPCell.NO_BORDER;
                        titleCell.PaddingBottom = 20;
                        titleTable.AddCell(titleCell);
                        document.Add(titleTable);

                        // Add print date
                        PdfPTable infoTable = new PdfPTable(1);
                        infoTable.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                        infoTable.WidthPercentage = 100;

                        PdfPCell dateCell = new PdfPCell(new Phrase("تاريخ الطباعة: " + DateTime.Now.ToString("dd/MM/yyyy"), headerFont));
                        dateCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                        dateCell.Border = PdfPCell.NO_BORDER;
                        dateCell.PaddingBottom = 20;
                        infoTable.AddCell(dateCell);

                        document.Add(infoTable);

                        // Create main table
                        PdfPTable table = new PdfPTable(4); // Changed from 5 to 4 columns
                        table.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                        table.WidthPercentage = 100;
                        table.SetWidths(new float[] { 2f, 2f, 2f, 2f }); // Updated to 4 columns
                        table.SpacingBefore = 20f;

                        // Add table headers
                        string[] headers = { "الحالة", "رقم الهاتف", "البريد الإلكتروني", "اسم جهة التوظيف" }; // Removed "الرقم"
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
                        foreach (var emp in employers)
                        {
                            AddCellRTL(table, emp.Status.ToString(), arabicFont);
                            AddCellRTL(table, emp.Phone ?? "", arabicFont);
                            AddCellRTL(table, emp.Email ?? "", arabicFont);
                            AddCellRTL(table, emp.Employment_name ?? "", arabicFont);
                        }

                        document.Add(table);
                        document.Close();

                        byte[] bytes = memoryStream.ToArray();
                        return File(bytes, "application/pdf", "employers_list.pdf");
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
                Console.WriteLine($"Error in PrintEmployers: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return StatusCode(500, new { message = "حدث خطأ أثناء إنشاء ملف PDF", error = ex.Message });
            }
        }

        [HttpGet("colleges/print")]
        public async Task<IActionResult> PrintColleges()
        {
            try
            {
                var colleges = await _context.Collage
                    .Select(c => new
                    {
                        c.Collage_name,
                        c.Email,
                        c.status
                    })
                    .ToListAsync();

                if (!colleges.Any())
                {
                    return NotFound("لا توجد كليات");
                }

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
                            // Try alternative font path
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

                        PdfPCell titleCell = new PdfPCell(new Phrase("قائمة الكليات", titleFont));
                        titleCell.HorizontalAlignment = Element.ALIGN_CENTER;
                        titleCell.Border = PdfPCell.NO_BORDER;
                        titleCell.PaddingBottom = 20;
                        titleTable.AddCell(titleCell);
                        document.Add(titleTable);

                        // Add print date
                        PdfPTable infoTable = new PdfPTable(1);
                        infoTable.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                        infoTable.WidthPercentage = 100;

                        PdfPCell dateCell = new PdfPCell(new Phrase("تاريخ الطباعة: " + DateTime.Now.ToString("dd/MM/yyyy"), headerFont));
                        dateCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                        dateCell.Border = PdfPCell.NO_BORDER;
                        dateCell.PaddingBottom = 20;
                        infoTable.AddCell(dateCell);

                        document.Add(infoTable);

                        // Create main table
                        PdfPTable table = new PdfPTable(3);
                        table.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                        table.WidthPercentage = 100;
                        table.SetWidths(new float[] { 2f, 2f, 2f });
                        table.SpacingBefore = 20f;

                        // Add table headers
                        string[] headers = { "الحالة", "البريد الإلكتروني", "اسم الكلية" };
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
                        foreach (var college in colleges)
                        {
                            AddCellRTL(table, college.status.ToString(), arabicFont);
                            AddCellRTL(table, college.Email ?? "", arabicFont);
                            AddCellRTL(table, college.Collage_name ?? "", arabicFont);
                        }

                        document.Add(table);
                        document.Close();

                        byte[] bytes = memoryStream.ToArray();
                        return File(bytes, "application/pdf", "colleges_list.pdf");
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
                Console.WriteLine($"Error in PrintColleges: {ex.Message}");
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

        [HttpGet("users/print")]
        public async Task<IActionResult> PrintStudents()
        {
            try
            {
                var students = await _context.Users
                    .Select(u => new
                    {
                        u.Username,
                        u.Email,
                        u.Phone,
                        u.IsActive
                    })
                    .ToListAsync();

                if (!students.Any())
                {
                    return NotFound("لا توجد طلاب");
                }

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
                            // Try alternative font path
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

                        PdfPCell titleCell = new PdfPCell(new Phrase("قائمة الطلاب", titleFont));
                        titleCell.HorizontalAlignment = Element.ALIGN_CENTER;
                        titleCell.Border = PdfPCell.NO_BORDER;
                        titleCell.PaddingBottom = 20;
                        titleTable.AddCell(titleCell);
                        document.Add(titleTable);

                        // Add print date
                        PdfPTable infoTable = new PdfPTable(1);
                        infoTable.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                        infoTable.WidthPercentage = 100;

                        PdfPCell dateCell = new PdfPCell(new Phrase("تاريخ الطباعة: " + DateTime.Now.ToString("dd/MM/yyyy"), headerFont));
                        dateCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                        dateCell.Border = PdfPCell.NO_BORDER;
                        dateCell.PaddingBottom = 20;
                        infoTable.AddCell(dateCell);

                        document.Add(infoTable);

                        // Create main table
                        PdfPTable table = new PdfPTable(4); // Changed from 5 to 4 columns
                        table.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                        table.WidthPercentage = 100;
                        table.SetWidths(new float[] { 2f, 2f, 2f, 2f }); // Updated to 4 columns
                        table.SpacingBefore = 20f;

                        // Add table headers
                        string[] headers = { "الحالة", "رقم الهاتف", "البريد الإلكتروني", "اسم الطالب" }; // Removed "الرقم"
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
                            AddCellRTL(table, student.IsActive.ToString(), arabicFont);
                            AddCellRTL(table, student.Phone ?? "", arabicFont);
                            AddCellRTL(table, student.Email ?? "", arabicFont);
                            AddCellRTL(table, student.Username ?? "", arabicFont);
                        }

                        document.Add(table);
                        document.Close();

                        byte[] bytes = memoryStream.ToArray();
                        return File(bytes, "application/pdf", "students_list.pdf");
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


        // POST: api/SystemAdmins
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<SystemAdmin>> PostSystemAdmin(SystemAdmin systemAdmin)
        {
            _context.SystemAdmins.Add(systemAdmin);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetsystemAdmin", new { id = systemAdmin.Id }, systemAdmin);
        }

        // DELETE: api/SystemAdmins/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSystemAdmin(int id)
        {
            var systemAdmin = await _context.SystemAdmins.FindAsync(id);
            if (systemAdmin == null)
            {
                return NotFound();
            }

            _context.SystemAdmins.Remove(systemAdmin);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        // ... existing code ...

        // 1. دالة جلب جميع المستخدمين
        [HttpGet("users")]
        public async Task<ActionResult<IEnumerable<object>>> GetAllUsers()
        {
            try
            {
                var users = await _context.Users
                    .Select(u => new
                    {
                        id = u.UserId,
                        fullName = u.Username,
                        email = u.Email,
                        phone = u.Phone,
                        status = (bool)u.IsActive ? "فعال" : "معطل"
                    })
                    .ToListAsync();

                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ في الخادم", error = ex.Message });
            }
        }

        // 2. دالة تحديث حالة المستخدم (تفعيل/تعطيل)
        [HttpPut("users/{id}/status")]
        public async Task<IActionResult> UpdateUserActiveStatus(int id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    return NotFound(new { message = "المستخدم غير موجود" });
                }

                user.IsActive = !user.IsActive;
                await _context.SaveChangesAsync();

                return Ok(new { message = "تم تحديث حالة المستخدم بنجاح", status = (bool)user.IsActive ? "فعال" : "معطل" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ في الخادم", error = ex.Message });
            }
        }
        // ... existing code ...

        // GET: api/systemAdmins/colleges
        [HttpGet("colleges")]
        public async Task<ActionResult<IEnumerable<object>>> GetColleges()
        {
            try
            {
                var colleges = await _context.Collage
                    .Select(c => new
                    {
                        id = c.Cid,
                        name = c.Collage_name,
                        email = c.Email,
                        status = (bool)c.status ? "فعال" : "معطل"
                    })
                    .ToListAsync();

                return Ok(colleges);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ في جلب بيانات الكليات" });
            }
        }
        [HttpPut("colleges/{id}/status")]
        public async Task<IActionResult> UpdateCollegeStatus(int id)
        {
            try
            {
                var college = await _context.Collage.FindAsync(id);
                if (college == null)
                {
                    return NotFound(new { message = "college غير موجود" });
                }

                college.status = !college.status;
                await _context.SaveChangesAsync();

                return Ok(new { message = "تم تحديث حالة الكلية بنجاح", status = (bool)college.status ? "فعال" : "معطل" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ في الخادم", error = ex.Message });
            }
        }
        // PUT: api/systemAdmins/colleges/{id}/status
      
        // DELETE: api/systemAdmins/colleges/{id}
        [HttpDelete("colleges/{id}")]
        public async Task<IActionResult> DeleteCollege(int id)
        {
            try
            {
                var college = await _context.Collage.FindAsync(id);
                if (college == null)
                {
                    return NotFound(new { message = "الكلية غير موجودة" });
                }

                _context.Collage.Remove(college);
                await _context.SaveChangesAsync();

                return Ok(new { message = "تم حذف الكلية بنجاح" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ في حذف الكلية" });
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>        ///////////////////////////////////////////
        [HttpGet("Employment")]
        public async Task<ActionResult<IEnumerable<object>>> GetCEmployments()
        {
            try
            {
                var employment = await _context.Employments
                    .Select(e => new
                    {
                        id = e.Eid,
                        name = e.Employment_name,
                        email = e.Email,
                        phone = e.Phone,
                        status = (bool)e.Status ? "فعال" : "معطل"
                    })
                    .ToListAsync();

                return Ok(employment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ في جلب بيانات الكليات" });
            }
        }
        [HttpPut("Employment/{id}/Status")]
        public async Task<IActionResult> UpdateEmploymentsStatus(int id)
        {
            try
            {
                var employment = await _context.Employments.FindAsync(id);
                if (employment == null)
                {
                    return NotFound(new { message = "Employment غير موجود" });
                }

                employment.Status = !employment.Status;
                await _context.SaveChangesAsync();

                return Ok(new { message = "تم تحديث حالة الكلية بنجاح", status = (bool)employment.Status ? "فعال" : "معطل" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ في الخادم", error = ex.Message });
            }
        }
        // PUT: api/systemAdmins/colleges/{id}/status

        // DELETE: api/systemAdmins/colleges/{id}
        [HttpDelete("Employment/{id}")]
        public async Task<IActionResult> DeleteEmployments(int id)
        {
            try
            {
                var employment = await _context.Employments.FindAsync(id);
                if (employment == null)
                {
                    return NotFound(new { message = "جهة التوظيف غير موجودة" });
                }

                _context.Employments.Remove(employment);
                await _context.SaveChangesAsync();

                return Ok(new { message = "تم حذف جهة التوظيف بنجاح" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ في حذف جهة التوظيف" });
            }
        }
        // ... existing code ...
        // 3. دالة حذف المستخدم
        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUserById(int id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    return NotFound(new { message = "المستخدم غير موجود" });
                }

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();

                return Ok(new { message = "تم حذف المستخدم بنجاح" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ في الخادم", error = ex.Message });
            }
        }

        // ... existing code ...
        private bool systemAdminExists(int id)
        {
            return _context.SystemAdmins.Any(e => e.Id == id);
        }

        // Add this DTO class at the top of the file
        public class LoginDTO
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }

        [HttpPost("login")]
        public async Task<ActionResult<object>> Login([FromBody] LoginDTO loginData)
        {
            try
            {
                if (string.IsNullOrEmpty(loginData.Email) || string.IsNullOrEmpty(loginData.Password))
                {
                    return BadRequest(new { message = "الرجاء إدخال البريد الإلكتروني وكلمة المرور" });
                }

                var admin = await _context.SystemAdmins
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.Email.ToLower() == loginData.Email.ToLower());

                if (admin == null)
                {
                    return BadRequest(new { message = "البريد الإلكتروني غير صحيح" });
                }

                // في الإنتاج، يجب استخدام تشفير لكلمة المرور
                if (admin.Password != loginData.Password)
                {
                    return BadRequest(new { message = "كلمة المرور غير صحيحة" });
                }

                // إنشاء توكن (في الإنتاج، استخدم JWT)
                var token = Guid.NewGuid().ToString();

                var response = new
                {
                    adminId = admin.Id,
                    token = token,
                    name = admin.Name,
                    email = admin.Email,
                    message = "تم تسجيل الدخول بنجاح"
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ في السجلات
                return StatusCode(500, new { message = "حدث خطأ في الخادم" });
            }
        }

        [HttpPost("{adminId}/profile")]
        public async Task<IActionResult> UploadProfile(int adminId, IFormFile file)
        {
            try
            {
                var admin = await _context.SystemAdmins
                    .FirstOrDefaultAsync(a => a.Id == adminId);

                if (admin == null)
                    return NotFound(new { message = "لم يتم العثور على المشرف" });

                if (file == null || file.Length == 0)
                    return BadRequest(new { message = "لم يتم اختيار ملف" });

                // التحقق من نوع الملف
                var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif" };
                if (!allowedTypes.Contains(file.ContentType))
                    return BadRequest(new { message = "يجب أن يكون الملف صورة (JPEG, PNG, or GIF)" });

                // إنشاء اسم فريد للملف الجديد
                var extension = Path.GetExtension(file.FileName);
                var safeFileName = $"admin_profile_{adminId}_{DateTime.Now.Ticks}{extension}";
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "A_profile");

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
                var dbPath = Path.Combine("uploads", "A_profile", safeFileName)
                    .Replace("\\", "/");
                admin.A_profile = "/" + dbPath;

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
                    filePath = admin.A_profile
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

        [HttpPut("{adminId}/profile")]
        public async Task<IActionResult> UpdateProfile(int adminId, IFormFile file)
        {
            try
            {
                var admin = await _context.SystemAdmins
                    .FirstOrDefaultAsync(a => a.Id == adminId);

                if (admin == null)
                    return NotFound(new { message = "لم يتم العثور على المشرف" });

                if (file == null || file.Length == 0)
                    return BadRequest(new { message = "لم يتم اختيار ملف" });

                var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif" };
                if (!allowedTypes.Contains(file.ContentType))
                    return BadRequest(new { message = "يجب أن يكون الملف صورة (JPEG, PNG, or GIF)" });

                try
                {
                    // حذف الملف القديم إذا وجد
                    if (!string.IsNullOrEmpty(admin.A_profile))
                    {
                        var oldFilePath = Path.Combine(_environment.WebRootPath, admin.A_profile.TrimStart('/'));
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
                var safeFileName = $"admin_profile_{adminId}_{DateTime.Now.Ticks}{extension}";
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "A_profile");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var filePath = Path.Combine(uploadsFolder, safeFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var dbPath = Path.Combine("uploads", "A_profile", safeFileName)
                    .Replace("\\", "/");
                admin.A_profile = "/" + dbPath;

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
                    filePath = admin.A_profile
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

        [HttpGet("{adminId}/profile-status")]
        public async Task<IActionResult> GetProfileStatus(int adminId)
        {
            try
            {
                var admin = await _context.SystemAdmins
                    .FirstOrDefaultAsync(a => a.Id == adminId);

                if (admin == null)
                    return NotFound(new { message = "لم يتم العثور على المشرف" });

                return Ok(new
                {
                    hasProfileImage = !string.IsNullOrEmpty(admin.A_profile),
                    profilePath = admin.A_profile,
                    fileName = admin.A_profile != null ? Path.GetFileName(admin.A_profile) : null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
