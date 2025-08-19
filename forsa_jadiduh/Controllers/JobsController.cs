using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using forsa_jadiduh.Models;
using iTextSharp.text.pdf;
using iTextSharp.text;

namespace NEW_Jobs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        private readonly NewForsaContext _context;
        public JobsController(NewForsaContext context)
        {
            _context = context;
        }

        // GET: api/Jobs
        [HttpGet("{id}")]
        public async Task<ActionResult<Job>> GetJob(int id)
        {
            var job = await _context.Jobs
                .Include(j => j.EidNavigation)
                .Include(j => j.CidNavigation)
                .FirstOrDefaultAsync(j => j.JID == id);

            if (job == null)
            {       
                return NotFound("الوظيفة غير موجودة");
            }


            return job;
        }
        [HttpGet("applications/{employmentId}/print")]
        public async Task<IActionResult> PrintApplications(int employmentId)
        {
            try
            {
                var employment = await _context.Employments
                    .FirstOrDefaultAsync(e => e.Eid == employmentId);

                if (employment == null)
                {
                    return NotFound("جهة التوظيف غير موجودة");
                }

                var applications = await _context.Applicants
                    .Include(a => a.User)
                    .Include(a => a.Job)
                    .Where(a => a.Job.Eid == employmentId && a.status == "1")
                    .Select(a => new
                    {
                        a.Aid,
                        a.AppliedDate,
                        User = new
                        {
                            a.User.UserId,
                            a.User.Username,
                            a.User.Email,
                            a.User.Phone,
                        },
                        Job = new
                        {
                            a.Job.JID,
                            a.Job.job_name,
                            a.Job.Location
                        }
                    })
                    .ToListAsync();

                if (!applications.Any())
                {
                    return NotFound("لا يوجد طلبات توظيف");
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

                        PdfPCell titleCell = new PdfPCell(new Phrase("قائمة طلبات التوظيف", titleFont));
                        titleCell.HorizontalAlignment = Element.ALIGN_CENTER;
                        titleCell.Border = PdfPCell.NO_BORDER;
                        titleCell.PaddingBottom = 20;
                        titleTable.AddCell(titleCell);
                        document.Add(titleTable);

                        // Add company info and date
                        PdfPTable infoTable = new PdfPTable(1);
                        infoTable.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                        infoTable.WidthPercentage = 100;

                        // Company name
                        PdfPCell companyCell = new PdfPCell(new Phrase("جهة التوظيف: " + employment.Employment_name, headerFont));
                        companyCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                        companyCell.Border = PdfPCell.NO_BORDER;
                        infoTable.AddCell(companyCell);

                        // Print date
                        PdfPCell dateCell = new PdfPCell(new Phrase("تاريخ الطباعة: " + DateTime.Now.ToString("dd/MM/yyyy"), headerFont));
                        dateCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                        dateCell.Border = PdfPCell.NO_BORDER;
                        dateCell.PaddingBottom = 20;
                        infoTable.AddCell(dateCell);

                        document.Add(infoTable);

                        // Create main table
                        PdfPTable table = new PdfPTable(5);
                        table.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                        table.WidthPercentage = 100;
                        table.SetWidths(new float[] { 2f, 2f, 2f, 2f, 2f });
                        table.SpacingBefore = 20f;

                        // Add table headers
                        string[] headers = { "اسم المتقدم", "الوظيفة", "الموقع", "البريد الإلكتروني", "رقم الهاتف" };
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
                        foreach (var app in applications)
                        {
                            AddCellRTL(table, app.User?.Username ?? "", arabicFont);
                            AddCellRTL(table, app.Job?.job_name ?? "", arabicFont);
                            AddCellRTL(table, app.Job?.Location ?? "", arabicFont);
                            AddCellRTL(table, app.User?.Email ?? "", arabicFont);
                            AddCellRTL(table, app.User?.Phone ?? "", arabicFont);
                        }

                        document.Add(table);
                        document.Close();

                        byte[] bytes = memoryStream.ToArray();
                        return File(bytes, "application/pdf", "job_applications.pdf");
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
                Console.WriteLine($"Error in PrintApplications: {ex.Message}");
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



        private void AddCell(PdfPTable table, string text, Font font)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell.Padding = 6;
            table.AddCell(cell);
        }


    
      

        // GET: api/Jobs/applications/{employmentId}

        [HttpGet("applications/{employmentId}")]
        public async Task<ActionResult<IEnumerable<object>>> GetEmploymentApplications(int employmentId)
        {
            var applications = await _context.Applicants
                .Include(a => a.User)
                .Include(a => a.Job)
                .Where(a => a.Job.Eid == employmentId)
                .Select(a => new
                {
                    id = a.Aid,
                    applyDate = a.AppliedDate,
                    status = a.status,
                    cv = a.User.Cv,
                    qualifications = a.User.Qualifications,
                    experiences = a.User.Experiences,
                    skills = a.User.Skills,
                    user = new
                    {
                        userid=a.User.UserId,
                        username=a.User.Username,
                        email = a.User.Email,
                        phone = a.User.Phone
                    },
                    job = new
                    {
                        job_name = a.Job.job_name
                    }
                })
                .OrderByDescending(a => a.applyDate)
                .ToListAsync();

            return Ok(applications);
        }
        // ... existing code ...
        [HttpPost("applications/{Aid}/accept")]
        public async Task<IActionResult> AcceptApplication(int Aid)
        {
            try
            {
                var result = await _context.Database.ExecuteSqlRawAsync(
                    "UPDATE Applicant SET status = '1' WHERE Aid = {0}",
                    Aid
                );

                if (result == 0)
                {
                    return NotFound(new { message = "طلب التوظيف غير موجود" });
                }

                return Ok(new { message = "تم قبول طلب التوظيف بنجاح" });
            }
            catch (Exception ex)
            {
                var errorMessage = $"خطأ في تحديث حالة الطلب: {ex.Message}";
                if (ex.InnerException != null)
                {
                    errorMessage += $"\nInner Exception: {ex.InnerException.Message}";
                }
                return StatusCode(500, new { message = "حدث خطأ أثناء معالجة الطلب" });
            }
        }

        [HttpPost("applications/{Aid}/reject")]
        public async Task<IActionResult> RejectApplication(int Aid)
        {
            try
            {
                var result = await _context.Database.ExecuteSqlRawAsync(
                    "UPDATE Applicant SET status = '2' WHERE Aid = {0}",
                    Aid
                );

                if (result == 0)
                {
                    return NotFound(new { message = "طلب التوظيف غير موجود" });
                }

                return Ok(new { message = "تم رفض الطلب بنجاح" });
            }
            catch (Exception ex)
            {
                var errorMessage = $"خطأ في تحديث حالة الطلب: {ex.Message}";
                if (ex.InnerException != null)
                {
                    errorMessage += $"\nInner Exception: {ex.InnerException.Message}";
                }
                return StatusCode(500, new { message = "حدث خطأ أثناء معالجة الطلب" });
            }
        }
        // ... existing code ...
        // ... existing code ...

        // POST: api/Jobs/applications/{id}/accept

        // ... rest of existing code ...
        // GET: api/Jobs/employer/{eid}
        // GET: api/Jobs/employer/{eid}
        [HttpGet("employer/{eid}")]
        public async Task<ActionResult<IEnumerable<object>>> GetEmployerJobs(int eid)
        {
            try
            {
                Console.WriteLine($"Received request for employer ID: {eid}"); // إضافة

                var jobs = await _context.Jobs
                    .Where(j => j.Eid == eid)
                    .Select(j => new
                    {
                        j.JID,
                        j.job_name,
                        j.RequiredNumber,
                        j.Description_job,
                        j.AdditionalRequirements,
                        j.Maxsalary,
                        j.Minsalary,
                        j.EndDate,
                        j.StartDate,
                        j.Location,
                        j.WorkType
                    })
                    .OrderByDescending(j => j.StartDate)
                    .ToListAsync();

                Console.WriteLine($"Found {jobs.Count} jobs for employer {eid}"); // إضافة

                // إذا لم يتم العثور على وظائف، نعيد مصفوفة فارغة مع رسالة توضيحية
                if (!jobs.Any())
                {
                    Console.WriteLine("No jobs found for this employer");
                    return Ok(new List<object>()); // إرجاع مصفوفة فارغة
                }

                return Ok(jobs);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}"); // إضافة
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب البيانات" });
            }
        }



        [HttpDelete("applications/{applicationId}/Del")]
        public async Task<IActionResult> DeleteApplication(int applicationId)
        {
            try
            {
                var result = await _context.Database.ExecuteSqlRawAsync(
                    "DELETE FROM Applicant WHERE Aid = {0}",
                    applicationId
                );

                if (result == 0)
                {
                    return NotFound(new { message = "طلب التوظيف غير موجود" });
                }

                return Ok(new { message = "تم حذف الطلب بنجاح" });
            }
            catch (Exception ex)
            {
                var errorMessage = $"خطأ في حذف الطلب: {ex.Message}";
                if (ex.InnerException != null)
                {
                    errorMessage += $"\nInner Exception: {ex.InnerException.Message}";
                }
                Console.WriteLine(errorMessage); // تسجيل الخطأ للمتابعة
                return StatusCode(500, new { message = "حدث خطأ أثناء حذف الطلب" });
            }
        }

        [HttpGet("Detail/{aid}")]
        public async Task<ActionResult<object>> GetViewJob(int aid)
        {
            try
            {
                Console.WriteLine($"Received request for application ID: {aid}");

                // البحث عن الطلب وتفاصيل الوظيفة المرتبطة به
                var application = await _context.Applicants
                    .Where(a => a.Aid == aid)
                    .Select(a => new { a.Aid, a.JID })
                    .FirstOrDefaultAsync();

                if (application == null)
                {
                    Console.WriteLine($"No application found with ID: {aid}");
                    return NotFound(new { message = "الطلب غير موجود" });
                }

                // البحث عن الوظيفة المطابقة في جدول Jobs
                var job = await _context.Jobs
                    .Where(j => j.JID == application.JID)
                    .Select(j => new
                    {
                        j.JID,
                        j.job_name,
                        j.RequiredNumber,
                        j.Description_job,
                        j.AdditionalRequirements,
                        j.Maxsalary,
                        j.Minsalary,
                        j.EndDate,
                        j.StartDate,
                        j.Location,
                        j.WorkType
                    })
                    .FirstOrDefaultAsync();

                if (job == null)
                {
                    Console.WriteLine($"No job found with ID: {application.JID}");
                    return NotFound(new { message = "الوظيفة غير موجودة" });
                }

                Console.WriteLine($"Found job: {job.job_name} for application: {aid}");
                return Ok(job);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب البيانات" });
            }
        }
        // GET: api/Jobs/active
        // GET: api/Jobs/active
        // GET: api/Jobs/active
        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<object>>> GetActiveJobs()
        {
            try
            {
                var allJobs = await _context.Jobs
                    .Select(j => new
                    {
                        jid = j.JID,
                        job_name = j.job_name,
                        description_job = j.Description_job,
                        requiredNumber = j.RequiredNumber,
                        location = j.Location,
                        workType = j.WorkType,
                        minsalary = j.Minsalary,
                        maxsalary = j.Maxsalary,
                        startDate = j.StartDate,        
                        endDate = j.EndDate,
                        additionalRequirements = j.AdditionalRequirements,
                        employer = new
                        {
                            name = j.EidNavigation.Employment_name,
                            logo = j.EidNavigation.E_profile // إضافة شعار الشركة
                        },
                        college = new
                        {
                            name = j.CidNavigation.Collage_name
                        }
                    })
                    .OrderByDescending(j => j.startDate)
                    .ToListAsync();

                if (!allJobs.Any())
                {
                    return Ok(new List<object>()); // إرجاع مصفوفة فارغة إذا لم يتم العثور على وظائف
                }

                // إضافة المسار الكامل للصور
                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                var jobsWithFullLogoPath = allJobs.Select(job => new
                {
                    jid = job.jid,
                    job_name = job.job_name,
                    description_job = job.description_job,
                    requiredNumber = job.requiredNumber,
                    location = job.location,
                    workType = job.workType,
                    minsalary = job.minsalary,
                    maxsalary = job.maxsalary,
                    startDate = job.startDate,
                    endDate = job.endDate,
                    additionalRequirements = job.additionalRequirements,
                    employer = new
                    {
                        name = job.employer.name,
                        logo = !string.IsNullOrEmpty(job.employer.logo) ? $"{baseUrl}{job.employer.logo}" : null
                    },
                    college = job.college
                });

                return Ok(jobsWithFullLogoPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetActiveJobs: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب الوظائف" });
            }
        }
        // GET: api/Jobs/active
        //[HttpGet("active")]
        //public async Task<ActionResult<IEnumerable<Job>>> GetActiveJobs()
        //{
        //    var today = DateOnly.FromDateTime(DateTime.Now);
        //    return await _context.Jobs
        //        .Where(j => j.EndDate >= today)
        //        .Include(j => j.EidNavigation)
        //        .Include(j => j.CidNavigation)
        //        .OrderByDescending(j => j.StartDate)
        //        .ToListAsync();
        //}

        // POST: api/Jobs
        [HttpPost]
        public async Task<ActionResult<Job>> PostJob(Job job)
        {
            try
            {
                // طباعة البيانات المستلمة
                Console.WriteLine($"Received job data: {System.Text.Json.JsonSerializer.Serialize(job)}");

                // التحقق من صحة البيانات
                if (string.IsNullOrEmpty(job.job_name))
                {
                    return BadRequest(new { message = "اسم الوظيفة مطلوب" });
                }
                if (job.RequiredNumber <= 0)
                {
                    return BadRequest(new { message = "عدد الوظائف المطلوبة يجب أن يكون أكبر من صفر" });
                }
                if (string.IsNullOrEmpty(job.Description_job))
                {
                    return BadRequest(new { message = "وصف الوظيفة مطلوب" });
                }
                if (job.Maxsalary <= job.Minsalary)
                {
                    return BadRequest(new { message = "الحد الأقصى للراتب يجب أن يكون أكبر من الحد الأدنى" });
                }
                if (string.IsNullOrEmpty(job.WorkType))
                {
                    return BadRequest(new { message = "نوع الوظيفة مطلوب" });
                }
                if (string.IsNullOrEmpty(job.Location))
                {
                    return BadRequest(new { message = "موقع العمل مطلوب" });
                }

                // تعيين تاريخ البدء
                job.StartDate = DateOnly.FromDateTime(DateTime.Now);

                // إضافة الوظيفة
                _context.Jobs.Add(job);
                await _context.SaveChangesAsync();

                // إرجاع استجابة نجاح
                return Ok(new
                {
                    message = "تم حفظ الوظيفة بنجاح",
                    job = job
                });
            }
            catch (Exception ex)
            {
                // تسجيل تفاصيل الخطأ
                Console.WriteLine($"Error in PostJob: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return StatusCode(500, new { message = $"حدث خطأ أثناء حفظ الوظيفة: {ex.Message}" });
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> PutJob(int id, Job job)
        {
            try
            {
                // تسجيل البيانات المستلمة للتحقق
                Console.WriteLine($"Received PUT request for job ID: {id}");
                Console.WriteLine($"Job data: {System.Text.Json.JsonSerializer.Serialize(job)}");

                if (id != job.JID)
                {
                    return BadRequest("معرف الوظيفة غير متطابق");
                }

                // التحقق من وجود الوظيفة
                var existingJob = await _context.Jobs.FindAsync(id);
                if (existingJob == null)
                {
                    return NotFound("الوظيفة غير موجودة");
                }

                // تحديث البيانات
                existingJob.job_name = job.job_name;
                existingJob.RequiredNumber = job.RequiredNumber;
                existingJob.Description_job = job.Description_job;
                existingJob.Maxsalary = job.Maxsalary;
                existingJob.Minsalary = job.Minsalary;
                existingJob.EndDate = job.EndDate;
                existingJob.WorkType = job.WorkType;
                existingJob.Location = job.Location;
                existingJob.AdditionalRequirements = job.AdditionalRequirements;

                _context.Entry(existingJob).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return Ok(new { message = "تم تحديث الوظيفة بنجاح", job = existingJob });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in PutJob: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return StatusCode(500, new { message = $"حدث خطأ أثناء تحديث الوظيفة: {ex.Message}" });
            }
        }

        // GET: api/Jobs/search
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Job>>> SearchJobs(
            [FromQuery] string? keyword,
            [FromQuery] decimal? minSalary,
            [FromQuery] decimal? maxSalary,
            [FromQuery] int? collegeId)
        {
            var query = _context.Jobs.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(j =>
                    j.job_name.Contains(keyword) ||
                    j.Description_job.Contains(keyword));
            }

            if (minSalary.HasValue)
            {
                query = query.Where(j => j.Maxsalary >= minSalary);
            }

            if (maxSalary.HasValue)
            {
                query = query.Where(j => j.Minsalary <= maxSalary);
            }

            if (collegeId.HasValue)
            {
                query = query.Where(j => j.Cid == collegeId);
            }

            return await query
                .Include(j => j.EidNavigation)
                .Include(j => j.CidNavigation)
                .OrderByDescending(j => j.StartDate)
                .ToListAsync();
        }

        // ... rest of existing code ...

        // POST: api/Jobs
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        // ... existing code ...

        // GET: api/Jobs/locations
        [HttpGet("locations")]
        public async Task<ActionResult<IEnumerable<string>>> GetUniqueLocations()
        {
            try
            {
                var locations = await _context.Jobs
                    .Select(j => j.Location)
                    .Distinct()
                    .Where(l => !string.IsNullOrEmpty(l))
                    .ToListAsync();

                return Ok(locations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب المواقع" });
            }
        }

        // ... rest of existing code ...

        // DELETE: api/Jobs/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJob(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
            {
                return NotFound();
            }

            _context.Jobs.Remove(job);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool JobExists(int id)
        {
            return _context.Jobs.Any(e => e.JID == id);
        }
    }
}
