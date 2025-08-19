using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using forsa_jadiduh.Data;
using forsa_jadiduh.Models;
using Microsoft.Extensions.Hosting;
using static NEW_Jobs.Controllers.UserController;
using System.Security.Cryptography;
using System.Text;
using static NEW_Jobs.Controllers.EmploymentsController;
using Azure.Core;

namespace NEW_Jobs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmploymentsController : ControllerBase
    {
        private readonly NewForsaContext _context;
        private readonly IWebHostEnvironment _environment;

        public EmploymentsController(NewForsaContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // نموذج بيانات التسجيل
        public class SignupRequest
        {
            public string Employment_name { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            public string Employment_location { get; set; }
            public string E_information { get; set; }
            public string Password { get; set; }
        }
        // ... existing code ...

        // GET: api/Employments/{id}

        [HttpPost("{employmentId}/logo")]
        public async Task<IActionResult> UploadLogo(int employmentId, IFormFile file)
        {
            try
            {
                var employment = await _context.Employments
                    .FirstOrDefaultAsync(e => e.Eid == employmentId);

                if (employment == null)
                    return NotFound(new { message = "لم يتم العثور على المؤسسة" });

                if (file == null || file.Length == 0)
                    return BadRequest(new { message = "لم يتم اختيار ملف" });

                // التحقق من نوع الملف
                var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif" };
                if (!allowedTypes.Contains(file.ContentType))
                    return BadRequest(new { message = "يجب أن يكون الملف صورة (JPEG, PNG, or GIF)" });

                // إنشاء اسم فريد للملف الجديد
                var extension = Path.GetExtension(file.FileName);
                var safeFileName = $"logo_{employmentId}_{DateTime.Now.Ticks}{extension}";
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "E_profile");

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
                var dbPath = Path.Combine("uploads", "E_profile", safeFileName)
                    .Replace("\\", "/");
                employment.E_profile = "/" + dbPath;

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
                    message = "تم رفع الشعار بنجاح",
                    fileName = safeFileName,
                    filePath = employment.E_profile
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "حدث خطأ أثناء رفع الشعار",
                    error = ex.Message
                });
            }
        }

        [HttpPut("{employmentId}/logo")]
        public async Task<IActionResult> UpdateLogo(int employmentId, IFormFile file)
        {
            try
            {
                var employment = await _context.Employments
                    .FirstOrDefaultAsync(e => e.Eid == employmentId);

                if (employment == null)
                    return NotFound(new { message = "لم يتم العثور على المؤسسة" });

                if (file == null || file.Length == 0)
                    return BadRequest(new { message = "لم يتم اختيار ملف" });

                var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif" };
                if (!allowedTypes.Contains(file.ContentType))
                    return BadRequest(new { message = "يجب أن يكون الملف صورة (JPEG, PNG, or GIF)" });

                try
                {
                    // حذف الملف القديم إذا وجد
                    if (!string.IsNullOrEmpty(employment.E_profile))
                    {
                        var oldFilePath = Path.Combine(_environment.WebRootPath, employment.E_profile.TrimStart('/'));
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
                var safeFileName = $"logo_{employmentId}_{DateTime.Now.Ticks}{extension}";
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "E_profile");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var filePath = Path.Combine(uploadsFolder, safeFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var dbPath = Path.Combine("uploads", "E_profile", safeFileName)
                    .Replace("\\", "/");
                employment.E_profile = "/" + dbPath;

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
                    message = "تم تحديث الشعار بنجاح",
                    fileName = safeFileName,
                    filePath = employment.E_profile
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "حدث خطأ أثناء تحديث الشعار",
                    error = ex.Message
                });
            }
        }

        [HttpGet("{employmentId}/logo-status")]
        public async Task<IActionResult> GetLogoStatus(int employmentId)
        {
            try
            {
                var employment = await _context.Employments
                    .FirstOrDefaultAsync(e => e.Eid == employmentId);

                if (employment == null)
                    return NotFound(new { message = "لم يتم العثور على المؤسسة" });

                return Ok(new
                {
                    hasLogo = !string.IsNullOrEmpty(employment.E_profile),
                    logoPath = employment.E_profile,
                    fileName = employment.E_profile != null ? Path.GetFileName(employment.E_profile) : null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Employment>> GetEmployment(int id)
        {
            var employment = await _context.Employments.FindAsync(id);

            if (employment == null)
            {
                return NotFound();
            }

            // إضافة المسار الكامل للصورة إذا كانت موجودة
            if (!string.IsNullOrEmpty(employment.E_profile))
            {
                employment.E_profile = $"{Request.Scheme}://{Request.Host}{employment.E_profile}";
            }

            return employment;
        }
        // ... existing code ...
   

[HttpPost("signup")]
    public async Task<ActionResult<Employment>> Signup(SignupRequest request)
    {
        try
        {
            // التحقق من عدم وجود بريد إلكتروني مسجل مسبقاً
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            {
                return BadRequest(new { message = "البريد الإلكتروني مسجل مسبقاً" });
            }

            // تشفير كلمة المرور باستخدام MD5
            string hashedPassword;
            using (var md5 = MD5.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(request.Password);
                var hash = md5.ComputeHash(bytes);
                hashedPassword = Convert.ToBase64String(hash);
            }

            // إنشاء حساب شركة جديد
            var employment = new Employment
            {
                Employment_name = request.Employment_name,
                Email = request.Email,
                Phone = request.Phone,
                Employment_location = request.Employment_location,
                E_information = request.E_information,
                Password = hashedPassword
            };

            _context.Employments.Add(employment);
            await _context.SaveChangesAsync();

            return Ok(new { message = "تم إنشاء الحساب بنجاح", employmentId = employment.Eid });
        }
        catch (Exception ex)
        {
            // تسجيل تفاصيل الخطأ للتشخيص
            Console.WriteLine($"Error details: {ex.ToString()}");
            return StatusCode(500, new { message = "حدث خطأ أثناء إنشاء الحساب", error = ex.Message });
        }
    }
    // GET: api/Employments
    [HttpGet]
        public async Task<ActionResult<IEnumerable<Employment>>> GetEmployments()
        {
            return await _context.Employments.ToListAsync();
        }

        // ... باقي الكود الموجود ...


        // PUT: api/Employments/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmployment(int id, Employment employment)
        {
            if (id != employment.Eid)
            {
                return BadRequest();
            }

            _context.Entry(employment).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmploymentExists(id))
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

        // POST: api/Employments
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Employment>> PostEmployment(Employment employment)
        {
            _context.Employments.Add(employment);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEmployment", new { id = employment.Eid }, employment);
        }

        // DELETE: api/Employments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployment(int id)
        {
            var employment = await _context.Employments.FindAsync(id);
            if (employment == null)
            {
                return NotFound();
            }

            _context.Employments.Remove(employment);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        // ... existing code ...

        // نموذج بيانات تسجيل الدخول
        // نموذج بيانات تسجيل الدخول
        public class LoginRequest
        {
            public string Email { get; set; }
            public string Password { get; set; }  // تم تصحيح التعريف
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login(LoginRequest request)
        {
            try
            {
                Console.WriteLine($"Received login request - Email: {request.Email}");

                if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
                {
                    return BadRequest(new { message = "الرجاء إدخال البريد الإلكتروني وكلمة المرور" });
                }

                var employment = await _context.Employments
                    .FirstOrDefaultAsync(e => e.Email.ToLower() == request.Email.ToLower());

                if (employment == null)
                {
                    Console.WriteLine($"User not found for email: {request.Email}");
                    return BadRequest(new { message = "البريد الإلكتروني غير مسجل" });
                }

                // تشفير كلمة المرور المدخلة للمقارنة
                string hashedInputPassword;
                using (var md5 = MD5.Create())
                {
                    var bytes = Encoding.UTF8.GetBytes(request.Password);
                    var hash = md5.ComputeHash(bytes);
                    hashedInputPassword = Convert.ToBase64String(hash);
                }

                // مقارنة كلمة المرور المشفرة
                if (employment.Password != hashedInputPassword)
                {
                    Console.WriteLine($"Invalid password for email: {request.Email}");
                    return BadRequest(new { message = "كلمة المرور غير صحيحة" });
                }

                if (employment.Status == false)
                {
                    return BadRequest(new { message = "لم يتم تفعيل حسابك بعد" });
                }

                Console.WriteLine($"Successful login for email: {request.Email}");
                return Ok(new
                {
                    message = "تم تسجيل الدخول بنجاح",
                    employmentId = employment.Eid
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Login error: {ex.Message}");
                return StatusCode(500, new { message = "حدث خطأ أثناء تسجيل الدخول", error = ex.Message });
            }
        }

        public class EmpUpdateDto
        {
            public string Employment_name { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            public string Password { get; set; }
            public string E_information { get; set; }
            public string Employment_location { get; set; }
        }
  
        [HttpPut("update")]
        public async Task<IActionResult> EmpUpdate(int id, [FromBody] EmpUpdateDto EmpDto)
        {
            try
            {
                // التحقق من صحة البيانات
                if (EmpDto == null)
                {
                    return BadRequest("البيانات المرسلة غير صحيحة");
                }
                string hashedPassword;
                using (var md5 = MD5.Create())
                {
                    var bytes = Encoding.UTF8.GetBytes(EmpDto.Password);
                    var hash = md5.ComputeHash(bytes);
                    hashedPassword = Convert.ToBase64String(hash);
                }
                // التحقق من وجود المستخدم
                var employee = await _context.Employments.FindAsync(id);
                if (employee == null)
                {
                    return NotFound($"لم يتم العثور على مستخدم برقم {id}");
                }

                // تحديث بيانات المستخدم
                employee.Employment_name = EmpDto.Employment_name ?? employee.Employment_name;
                employee.Email = EmpDto.Email ?? employee.Email;
                employee.Phone = EmpDto.Phone ?? employee.Phone;
                employee.E_information = EmpDto.E_information ?? employee.E_information;
                employee.Employment_location = EmpDto.Employment_location ?? employee.Employment_location;
                if (!string.IsNullOrEmpty(hashedPassword))
                {
                    employee.Password = hashedPassword;
                }

                _context.Entry(employee).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "تم تحديث البيانات بنجاح",
                    data = new
                    {
                        employment_name = employee.Employment_name,
                        email = employee.Email,
                        phone = employee.Phone,
                        employment_location = employee.Employment_location,
                        e_information = employee.E_information,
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
        // ... existing code ...
        private bool EmploymentExists(int id)
        {
            return _context.Employments.Any(e => e.Eid == id);
        }
    }
}
