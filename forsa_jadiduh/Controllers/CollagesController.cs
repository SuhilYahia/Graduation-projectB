using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using forsa_jadiduh.Models;
using System.IO;
using static NEW_Jobs.Controllers.UserController;

namespace NEW_Jobs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CollagesController : ControllerBase
    {
        private readonly NewForsaContext _context;
        private readonly IWebHostEnvironment _environment;

        public CollagesController(NewForsaContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: api/Collage
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Collage>>> GetCollage()
        {
            return await _context.Collage.ToListAsync();
        }

        [HttpPost("login")]
        public async Task<ActionResult<Collage>> Login([FromBody] LoginModel login)
        {
            try
            {
                var collage = await _context.Collage
                    .FirstOrDefaultAsync(c => c.Email == login.Email && c.Password == login.Password);

                if (collage == null)
                {
                    return BadRequest(new { message = "البريد الإلكتروني أو كلمة المرور غير صحيحة" });
                }

                if (collage.status == false)
                {
                    return BadRequest(new { message = "لم يتم تفعيل حسابك بعد" });
                }

                return Ok(new { message = "تم تسجيل الدخول بنجاح", CID = collage.Cid });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء تسجيل الدخول", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Collage>> GetCollage(int id)
        {
            var collage = await _context.Collage.FindAsync(id);

            if (collage == null)
            {
                return NotFound();
            }

            // Map the C_profile to description for frontend compatibility
            var response = new
            {
                collage.Cid,
                name = collage.Collage_name,
                collage.Phone,
                collage.Email,
                website = "", // Since website is not in DB schema
                logoPath = "" // Since logo is not in DB schema
            };

            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCollage(int id, [FromForm] IFormCollection form)
        {
            var collage = await _context.Collage.FindAsync(id);
            if (collage == null)
            {
                return NotFound();
            }

            try
            {
                // Update basic information
                collage.Collage_name = form["name"];
                collage.Phone = form["phone"];
                collage.Email = form["email"];
                // Note: Website is not stored in database

                await _context.SaveChangesAsync();
                return Ok(new { message = "تم تحديث معلومات الكلية بنجاح" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء تحديث معلومات الكلية", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Collage>> PostCollage([FromBody] Collage collage)
        {
            try
            {
                if (string.IsNullOrEmpty(collage.Collage_name))
                {
                    return BadRequest("اسم الكلية مطلوب");
                }

                collage.status = false;
                _context.Collage.Add(collage);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetCollage), new { id = collage.Cid }, collage);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "حدث خطأ في الخادم: " + ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCollage(int id)
        {
            var collage = await _context.Collage.FindAsync(id);
            if (collage == null)
            {
                return NotFound();
            }

            _context.Collage.Remove(collage);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("signup")]
        public async Task<ActionResult<Collage>> SignupCollage([FromBody] Collage collage)
        {
            try
            {
                if (string.IsNullOrEmpty(collage.Collage_name))
                {
                    return BadRequest(new { message = "اسم الكلية مطلوب" });
                }

                collage.status = false;
                _context.Collage.Add(collage);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "تم التسجيل بنجاح",
                    college = new
                    {
                        collage.Cid,
                        name = collage.Collage_name,
                        collage.Email,
                        collage.Phone,
                    }
                });
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, new { message = "خطأ في حفظ البيانات في قاعدة البيانات" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ في النظام" });
            }
        }



        private bool CollageExists(int id)
        {
            return _context.Collage.Any(e => e.Cid == id);
        }




        [HttpPost("{Cid}/profile")]
        public async Task<IActionResult> UploadProfile(int Cid, IFormFile file)
        {
            try
            {
                var collage = await _context.Collage
                    .FirstOrDefaultAsync(a => a.Cid == Cid);

                if (collage == null)
                    return NotFound(new { message = "لم يتم العثور على الكلية" });

                if (file == null || file.Length == 0)
                    return BadRequest(new { message = "لم يتم اختيار ملف" });

                // التحقق من نوع الملف
                var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif" };
                if (!allowedTypes.Contains(file.ContentType))
                    return BadRequest(new { message = "يجب أن يكون الملف صورة (JPEG, PNG, or GIF)" });

                // إنشاء اسم فريد للملف الجديد
                var extension = Path.GetExtension(file.FileName);
                var safeFileName = $"collage_profile_{Cid}_{DateTime.Now.Ticks}{extension}";
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "C_profile");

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
                var dbPath = Path.Combine("uploads", "C_profile", safeFileName)
                    .Replace("\\", "/");
                collage.C_profile = "/" + dbPath;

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
                    filePath = collage.C_profile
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

        [HttpPut("{Cid}/profile")]
        public async Task<IActionResult> UpdateProfile(int Cid, IFormFile file)
        {
            try
            {
                var collage = await _context.Collage
                    .FirstOrDefaultAsync(a => a.Cid == Cid);

                if (collage == null)
                    return NotFound(new { message = "لم يتم العثور على المشرف" });

                if (file == null || file.Length == 0)
                    return BadRequest(new { message = "لم يتم اختيار ملف" });

                var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif" };
                if (!allowedTypes.Contains(file.ContentType))
                    return BadRequest(new { message = "يجب أن يكون الملف صورة (JPEG, PNG, or GIF)" });

                try
                {
                    // حذف الملف القديم إذا وجد
                    if (!string.IsNullOrEmpty(collage.C_profile))
                    {
                        var oldFilePath = Path.Combine(_environment.WebRootPath, collage.C_profile.TrimStart('/'));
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
                var safeFileName = $"collage_profile_{Cid}_{DateTime.Now.Ticks}{extension}";
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "C_profile");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var filePath = Path.Combine(uploadsFolder, safeFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var dbPath = Path.Combine("uploads", "C_profile", safeFileName)
                    .Replace("\\", "/");
                collage.C_profile = "/" + dbPath;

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
                    filePath = collage.C_profile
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

        [HttpGet("{Cid}/profile-status")]
        public async Task<IActionResult> GetProfileStatus(int Cid)
        {
            try
            {
                var collage = await _context.Collage
                    .FirstOrDefaultAsync(a => a.Cid == Cid);

                if (collage == null)
                    return NotFound(new { message = "لم يتم العثور على المشرف" });

                return Ok(new
                {
                    hasProfileImage = !string.IsNullOrEmpty(collage.C_profile),
                    profilePath = collage.C_profile,
                    fileName = collage.C_profile != null ? Path.GetFileName(collage.C_profile) : null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}