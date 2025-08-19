using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using forsa_jadiduh.Models;

namespace NEW_Jobs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicantController : ControllerBase
    {
        private readonly NewForsaContext _context;

        public ApplicantController(NewForsaContext context)
        {
            _context = context;
        }
       
        // GET: api/Applicant
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Applicant>>> GetApplicants()
        {
            return await _context.Applicants.ToListAsync();
        }



        // GET: api/Applicant/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Applicant>> GetApplicant(int id)
        {
            var applicant = await _context.Applicants.FindAsync(id);

            if (applicant == null)
            {
                return NotFound();
            }

            return applicant;
        }

        // PUT: api/Applicant/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutApplicant(int id, Applicant applicant)
        {
            if (id != applicant.Aid)
            {
                return BadRequest();
            }

            _context.Entry(applicant).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ApplicantExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }
        [HttpGet("validateUser/{UserID}")]
        public async Task<ActionResult> ValidateUser(int UserID)
        {
            try
            {
                // التحقق من وجود المستخدم في جدول المستخدمين أولاً
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserId == UserID);

                if (user == null)
                {
                    Console.WriteLine($"User not found: {UserID}");
                    return BadRequest(new { message = "المستخدم غير موجود" });
                }

                try
                {
                    // التحقق من وجود المستخدم في جدول الكليات
                    var isCollege = await _context.Collage
                        .AnyAsync(c => c.Cid == UserID);

                    if (isCollege)
                    {
                        Console.WriteLine($"User {UserID} is a college user");
                        return BadRequest(new { message = "حسابات الكليات لا يمكنها التقديم على الوظائف" });
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error checking college: {ex.Message}");
                    // نتجاهل الخطأ ونستمر في التحقق
                }

                try
                {
                    // التحقق من وجود المستخدم في جدول جهات التوظيف
                    var isEmployer = await _context.Employments
                        .AnyAsync(e => e.UserID == UserID);

                    if (isEmployer)
                    {
                        Console.WriteLine($"User {UserID} is an employer");
                        return BadRequest(new { message = "حسابات جهات التوظيف لا يمكنها التقديم على الوظائف" });
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error checking employer: {ex.Message}");
                    // نتجاهل الخطأ ونستمر في التحقق
                }

                // إذا وصلنا إلى هنا، فهذا يعني أن المستخدم موجود في جدول المستخدمين
                // ولكنه غير موجود في جداول الكليات أو جهات التوظيف
                Console.WriteLine($"User {UserID} is valid for application");
                return Ok(new { isValid = true });
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ بتفاصيل أكثر
                Console.WriteLine($"Error in ValidateUser for UserID {UserID}:");
                Console.WriteLine($"Error Message: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");

                return StatusCode(500, new
                {
                    message = "حدث خطأ أثناء التحقق من صلاحية المستخدم",
                    error = ex.Message,
                    details = ex.InnerException?.Message
                });
            }
        }
        // Add this new endpoint to check if user has CV
        [HttpGet("checkCV/{userId}")]
        public async Task<ActionResult> CheckUserCV(int userId)
        {
            try
            {
                var student = await _context.Users
                    .FirstOrDefaultAsync(s => s.UserId == userId);

                if (student == null)
                {
                    return NotFound(new { message = "الطالب غير موجود" });
                }

                bool hasCV = !string.IsNullOrEmpty(student.Cv);
                return Ok(new { hasCV = hasCV });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء التحقق من السيرة الذاتية", error = ex.Message });
            }
        }
        // POST: api/Applicant
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpGet("checkApplication/{userId}/{jobId}")]
        public async Task<ActionResult> CheckPreviousApplication(int userId, int jobId)
        {
            try
            {
                // استعلام SQL مباشر للتحقق من وجود تقديم سابق
                string checkQuery = @"
            SELECT COUNT(1) 
            FROM Applicant
            WHERE UserId = @userId AND JID = @jobId";

                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = checkQuery;
                        var userIdParam = command.CreateParameter();
                        userIdParam.ParameterName = "@userId";
                        userIdParam.Value = userId;
                        command.Parameters.Add(userIdParam);

                        var jobIdParam = command.CreateParameter();
                        jobIdParam.ParameterName = "@jobId";
                        jobIdParam.Value = jobId;
                        command.Parameters.Add(jobIdParam);

                        var result = await command.ExecuteScalarAsync();
                        bool exists = Convert.ToInt32(result) > 0;

                        return Ok(new
                        {
                            exists = exists,
                            message = exists ? "لقد قمت بالتقديم على هذه الوظيفة مسبقاً" : "يمكنك التقديم على هذه الوظيفة"
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء التحقق من الطلب السابق", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Applicant>> PostApplicant(Applicant dto)
        {
            try
            {
                // استعلام SQL مباشر لإضافة التقديم
                string insertQuery = @"
            INSERT INTO Applicant (UserId, JID, status, AppliedDate)
            VALUES (@UserId, @JID, @status, @AppliedDate);
            SELECT CAST(SCOPE_IDENTITY() as int)";

                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = insertQuery;

                        var userIdParam = command.CreateParameter();
                        userIdParam.ParameterName = "@UserId";
                        userIdParam.Value = dto.UserId;
                        command.Parameters.Add(userIdParam);

                        var jidParam = command.CreateParameter();
                        jidParam.ParameterName = "@JID";
                        jidParam.Value = dto.JID;
                        command.Parameters.Add(jidParam);

                        var statusParam = command.CreateParameter();
                        statusParam.ParameterName = "@status";
                        statusParam.Value = dto.status ?? "0";
                        command.Parameters.Add(statusParam);

                        var dateParam = command.CreateParameter();
                        dateParam.ParameterName = "@AppliedDate";
                        dateParam.Value = dto.AppliedDate;
                        command.Parameters.Add(dateParam);

                        // تنفيذ الاستعلام والحصول على معرف السجل الجديد
                        var newId = await command.ExecuteScalarAsync();
                        dto.Aid = Convert.ToInt32(newId);

                        return CreatedAtAction("GetApplicant", new { id = dto.Aid }, dto);
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ... existing code ...
        // DELETE: api/Applicant/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteApplicant(int id)
        {
            var applicant = await _context.Applicants.FindAsync(id);
            if (applicant == null)
            {
                return NotFound();
            }

            _context.Applicants.Remove(applicant);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ApplicantExists(int id)
        {
            return _context.Applicants.Any(e => e.Aid == id);
        }
    }
}
