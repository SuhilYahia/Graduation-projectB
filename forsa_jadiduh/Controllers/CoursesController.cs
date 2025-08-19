using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using forsa_jadiduh.Models;
using Microsoft.Extensions.Hosting;

namespace NEW_Jobs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly NewForsaContext _context;
        private readonly IWebHostEnvironment _environment;
        public CoursesController(NewForsaContext context , IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: api/Courses
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Course>>> GetCourses()
        {
            return await _context.Courses.ToListAsync();
        }

        // GET: api/Courses/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Course>> GetCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null)
            {
                return NotFound();
            }

            return course;
        }
        [HttpGet("download/{majorId}")]
        public async Task<IActionResult> DownloadPlan(int majorId)
        {
            try
            {
                var course = await _context.Courses
                    .FirstOrDefaultAsync(c => c.Mid == majorId);

                if (course == null)
                {
                    return NotFound("لا توجد خطة دراسية لهذا التخصص");
                }

                // الحصول على المسار الكامل للملف
                var filePath = Path.Combine(_environment.WebRootPath, course.CourseName.TrimStart('/'));

                // التحقق من وجود الملف
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound("الملف غير موجود");
                }

                // قراءة الملف
                var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);

                // إرجاع الملف
                return File(fileBytes, "application/pdf", $"study-plan.pdf");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"حدث خطأ أثناء تحميل الملف: {ex.Message}");
            }
        }
        [HttpPut("update-plan/{majorId}")]
        public async Task<IActionResult> UpdateCoursePlan(int majorId, IFormFile file)
        {
            try
            {
                // البحث عن الخطة الحالية
                var existingCourse = await _context.Courses
                    .FirstOrDefaultAsync(c => c.Mid == majorId);

                if (existingCourse == null)
                    return NotFound("لم يتم العثور على خطة دراسية لهذا التخصص");

                if (file == null || file.Length == 0)
                    return BadRequest("لم يتم اختيار ملف");

                if (file.ContentType != "application/pdf")
                    return BadRequest("يجب أن يكون الملف بصيغة PDF");

                // حذف الملف القديم
                if (!string.IsNullOrEmpty(existingCourse.CourseName))
                {
                    var oldFilePath = Path.Combine(_environment.WebRootPath, existingCourse.CourseName.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                // حفظ الملف الجديد
                var fileName = $"{Guid.NewGuid()}.pdf";
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "studyplans");
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // تحديث مسار الملف في قاعدة البيانات
                existingCourse.CourseName = $"/uploads/studyplans/{fileName}";
                await _context.SaveChangesAsync();

                return Ok(new { courseName = existingCourse.CourseName });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"حدث خطأ أثناء تحديث الخطة: {ex.Message}");
            }
        }
        // GET: api/Courses/major/{majorId}
        [HttpGet("major/{majorId}")]
        public async Task<ActionResult<Course>> GetCourseByMajor(int majorId)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Mid == majorId);

            if (course == null)
            {
                return NotFound();
            }

            return course;
        }
        // PUT: api/Courses/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCourse(int id, Course course)
        {
            if (id != course.Coid)
            {
                return BadRequest();
            }

            _context.Entry(course).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CourseExists(id))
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
        // POST: api/Courses/upload
        [HttpPost("upload")]
        public async Task<ActionResult<Course>> UploadCourse(IFormFile file, [FromForm] int majorId)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest("لم يتم اختيار ملف");

                if (file.ContentType != "application/pdf")
                    return BadRequest("يجب أن يكون الملف بصيغة PDF");

                // إنشاء اسم فريد للملف
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

                // الحصول على مسار المجلد
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "studyplans");

                // المسار الكامل للملف
                var filePath = Path.Combine(uploadsFolder, fileName);

                // حفظ الملف
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // إنشاء كائن Course جديد
                var course = new Course
                {
                    Mid = majorId,
                    CourseName = $"/uploads/studyplans/{fileName}" // تخزين المسار النسبي
                };

                _context.Courses.Add(course);
                await _context.SaveChangesAsync();

                return CreatedAtAction("GetCourse", new { id = course.Coid }, course);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"حدث خطأ أثناء رفع الملف: {ex.Message}");
            }
        }
        // POST: api/Courses
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Course>> PostCourse(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCourse", new { id = course.Coid }, course);
        }

        // DELETE: api/Courses/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CourseExists(int id)
        {
            return _context.Courses.Any(e => e.Coid == id);
        }
    }
}
