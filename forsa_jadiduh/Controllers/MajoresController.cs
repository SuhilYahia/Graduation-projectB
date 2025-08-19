using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using forsa_jadiduh.Data;
using forsa_jadiduh.Models;
using OfficeOpenXml;
using Microsoft.AspNetCore.Http;
using System.IO;


namespace NEW_Jobs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MajoresController : ControllerBase
    {
        private readonly NewForsaContext _context;

        public MajoresController(NewForsaContext context)
        {
            _context = context;
        }

        // GET: api/Majores
        // ... existing code ...

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Majore>>> GetMajores([FromQuery] int cid)
        {
            try
            {
                var majores = await _context.Majores
                    .Where(m => m.Cid == cid) // تصفية حسب CID
                    .Select(m => new
                    {
                        mid = m.Mid,
                        majoreName = m.MajoreName
                    })
                    .ToListAsync();

                return Ok(majores);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب التخصصات", error = ex.Message });
            }
        }
        [HttpGet("GetMajoresdept")]
        public async Task<ActionResult<IEnumerable<Majore>>> GetMajoresdept([FromQuery] int cid)
        {
            try
            {
                var majores = await _context.Majores
                    .Select(m => new
                    {
                        majoreName = m.MajoreName
                    })
                    .ToListAsync();

                return Ok(majores);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب التخصصات", error = ex.Message });
            }
        }
        // ... existing code ...

        // GET: api/Majores/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Majore>> GetMajore(int id)
        {
            var majore = await _context.Majores.FindAsync(id);

            if (majore == null)
            {
                return NotFound();
            }

            return majore;
        }

        // PUT: api/Majores/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMajore(int id, Majore majore)
        {
            if (id != majore.Mid)
            {
                return BadRequest();
            }

            _context.Entry(majore).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MajoreExists(id))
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

        // ... existing code ...
        public class MajoreDto
        {
            // تغيير اسم الخاصية لتتطابق مع البيانات المرسلة من الواجهة الأمامية
            public string majoreName { get; set; }
            public int Cid { get; set; }
        }
        [HttpPost("add")]
        public async Task<ActionResult<Majore>> Add([FromBody] MajoreDto request)
        {
            try
            {
                var majore = new Majore
                {
                    MajoreName = request.majoreName,
                    Cid = request.Cid  // إضافة CID للقسم
                };

                _context.Majores.Add(majore);
                await _context.SaveChangesAsync();

                return Ok(new { message = "تم إضافة القسم بنجاح" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding major: {ex.Message}");
                return BadRequest(new { message = "حدث خطأ أثناء إضافة القسم" });
            }
        }

        // ... rest of existing code ...

        // إضافة class للـ DTO


        // POST: api/Majores
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Majore>> PostMajore(Majore majore)
        {
            _context.Majores.Add(majore);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetMajore", new { id = majore.Mid }, majore);
        }
        // ... existing code ...

        // Add these using statements at the top


        // ... existing code ...
        // DELETE: api/Majores/5
        [HttpDelete("{majoreName}")]
        public async Task<IActionResult> DeleteMajore(string majoreName)
        {
            var majore = await _context.Majores.FirstOrDefaultAsync(m => m.MajoreName.ToLower() == majoreName.ToLower());
            if (majore == null)
            {
                return NotFound();
            }

            _context.Majores.Remove(majore);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MajoreExists(int id)
        {
            return _context.Majores.Any(e => e.Mid== id);
        }
    }
}
