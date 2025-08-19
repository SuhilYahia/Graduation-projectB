using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using forsa_jadiduh.Models;
using Dapper;
namespace forsa_jadiduh.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SavedJobsController : ControllerBase
    {
        private readonly NewForsaContext _context;
        public SavedJobsController(NewForsaContext context)
        {
            _context = context;
        }

        [HttpPost("AddSavedJob")]
        public async Task<ActionResult> AddSavedJob([FromBody] SavedJobDTO savedJobDTO)
        {
            try
            {
                var savedJob = new SavedJobs
                {
                    JID = savedJobDTO.JID,
                    UserID = savedJobDTO.UserID,
                    EID = savedJobDTO.EID,
                    CID = savedJobDTO.CID
                };

                string sql = @"
            INSERT INTO SavedJobs (JID, UserID, EID, CID)
            VALUES (@JID, @UserID, @EID, @CID)";

                await _context.Database.GetDbConnection().ExecuteAsync(sql, savedJob);

                return Ok(new { message = "تم حفظ الوظيفة بنجاح" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "خطأ في حفظ البيانات" });
            }
        }

        [HttpDelete("DeleteSavedJob")]
        public async Task<ActionResult> DeleteSavedJob([FromBody] SavedJobDTO savedJobDTO)
        {
            try
            {
                string sql = @"
            DELETE FROM SavedJobs 
            WHERE JID = @JID 
            AND (
                (@UserID IS NOT NULL AND UserID = @UserID) OR
                (@EID IS NOT NULL AND EID = @EID) OR
                (@CID IS NOT NULL AND CID = @CID)
            )";

                await _context.Database.GetDbConnection().ExecuteAsync(sql, savedJobDTO);

                return Ok(new { message = "تم إزالة الوظيفة من المحفوظة" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "خطأ في حذف البيانات" });
            }
        }
        // ... existing code ...

        [HttpGet("GetSavedJobs")]
        public async Task<ActionResult<IEnumerable<object>>> GetSavedJobs([FromQuery] int? userId, [FromQuery] int? employmentId, [FromQuery] int? collegeId)
        {
            try
            {
                var savedJobs = await _context.SavedJobs
                    .Where(sj =>
                        (userId == null || sj.UserID == userId) &&
                        (employmentId == null || sj.EID == employmentId) &&
                        (collegeId == null || sj.CID == collegeId))
                    .Join(
                        _context.Jobs,
                        savedJob => savedJob.JID,
                        job => job.JID,
                        (savedJob, job) => new {
                            jid = job.JID,
                            job_name = job.job_name,
                            workType = job.WorkType,
                            startDate = job.StartDate,
                            endDate = job.EndDate,
                            // يمكنك إضافة المزيد من المعلومات عن الوظيفة إذا كنت تحتاجها
                        })
                    .OrderByDescending(j => j.startDate)
                    .ToListAsync();

                return Ok(savedJobs);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "حدث خطأ أثناء جلب الوظائف المحفوظة", error = ex.Message });
            }
        }

        // ... rest of existing code ...
        public class SavedJobDTO
        {
            public int JID { get; set; }
            public int? UserID { get; set; }
            public int? EID { get; set; }
            public int? CID { get; set; }
        }
       
    }
}
