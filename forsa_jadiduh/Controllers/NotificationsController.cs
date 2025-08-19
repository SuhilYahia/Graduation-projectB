using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using forsa_jadiduh.Models;
using Dapper;
using static NEW_Jobs.Controllers.NotificationsController;
using System.Text.Json;

namespace NEW_Jobs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private readonly NewForsaContext _context;

        public NotificationsController(NewForsaContext context)
        {
            _context = context;
        }

        // GET: api/Notifications
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Notification>>> GetNotifications()
        {
            return await _context.Notifications.ToListAsync();
        }

        // GET: api/Notifications/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Notification>> GetNotification(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);

            if (notification == null)
            {
                return NotFound();
            }

            return notification;
        }

        // PUT: api/Notifications/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutNotification(int id, Notification notification)
        {
            if (id != notification.Nid)
            {
                return BadRequest();
            }

            _context.Entry(notification).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NotificationExists(id))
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

        // POST: api/Notifications
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        //[HttpPost]
        //public async Task<ActionResult<Notification>> PostNotification(Notification notification)
        //{
        //    _context.Notifications.Add(notification);
        //    await _context.SaveChangesAsync();

        //    return CreatedAtAction("GetNotification", new { id = notification.Nid }, notification);
        //}

        // DELETE: api/Notifications/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null)
            {
                return NotFound();
            }

            _context.Notifications.Remove(notification);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        // ... existing code ...
        // ... existing code ...

        // POST: api/Notifications/AddNotification
        /*********************************/
        [HttpPost("AddNotification")]
        public async Task<ActionResult<Notification>> PostNotification([FromBody] NotificationDTO notificationDTO)
        {
            try
            {
                // إنشاء كائن جديد للإشعار
                var notification = new Notification
                {
                    Content = notificationDTO.Content,
                    Eid = notificationDTO.Eid,
                    Cid = notificationDTO.Cid,
                    IsRead = "0",
                    CreatedAt = DateTime.Now
                };

                // استعلام SQL المباشر لإضافة الإشعار
                string sql = @"
            INSERT INTO Notification (Content, EID, CID, IsRead, CreatedAt)
            VALUES (@Content, @Eid, @Cid, @IsRead, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() as int)";

                var parameters = new
                {
                    notification.Content,
                    notification.Eid,
                    notification.Cid,
                    notification.IsRead,
                    notification.CreatedAt
                };

                // تنفيذ الاستعلام وإرجاع معرف الإشعار الجديد
                var nid = await _context.Database.GetDbConnection().QuerySingleAsync<int>(sql, parameters);

                return Ok(new
                {
                    message = "تم إضافة الإشعار بنجاح",
                    notification = new
                    {
                        id = nid,
                        content = notification.Content,
                        date = notification.CreatedAt,
                        isRead = notification.IsRead
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return BadRequest(new { message = "حدث خطأ أثناء إضافة الإشعار" });
            }
        }

        [HttpPost("AddNotificationtoStudent")]
        public async Task<ActionResult<Notification>> PostNotificationToStudent([FromBody] NotificationDTOEmp notificationDTO)
        {
            try
            {
                // إنشاء كائن جديد للإشعار
                var notification = new Notification
                {
                    Content = notificationDTO.Content,
                    Eid = notificationDTO.Eid,
                    IsRead = "1",
                    CreatedAt = DateTime.Now,
                    UserID = notificationDTO.UserID
                };

                // استعلام SQL المباشر لإضافة الإشعار
                string sql = @"
     INSERT INTO Notification (Content, EID, IsRead, CreatedAt,UserID)
     VALUES (@Content, @Eid, @IsRead, @CreatedAt,@UserID);
     SELECT CAST(SCOPE_IDENTITY() as int)";

                var parameters = new
                {
                    notification.Content,
                    notification.Eid,
                    notification.IsRead,
                    notification.CreatedAt,
                    notification.UserID
                };

                // تنفيذ الاستعلام وإرجاع معرف الإشعار الجديد
                var nid = await _context.Database.GetDbConnection().QuerySingleAsync<int>(sql, parameters);

                return Ok(new
                {
                    message = "تم إضافة الإشعار بنجاح",
                    notification = new
                    {
                        id = nid,
                        content = notification.Content,
                        date = notification.CreatedAt,
                        isRead = notification.IsRead
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return BadRequest(new { message = "حدث خطأ أثناء إضافة الإشعار" });
            }
        }


        [HttpPost("AddNotificationEmp")]
        public async Task<ActionResult<Notification>> PostNotificationEmp([FromBody] NotificationDTOEmp notificationDTO)
        {
            try
            {
                // إنشاء كائن جديد للإشعار
                var notification = new Notification
                {
                    Content = notificationDTO.Content,
                    Eid = notificationDTO.Eid,
                    Cid = 1,
                    IsRead = "1",
                    CreatedAt = DateTime.Now
                };

                // استعلام SQL المباشر لإضافة الإشعار
                string sql = @"
      INSERT INTO Notification (Content, EID, CID, IsRead, CreatedAt)
      VALUES (@Content, @Eid, @Cid, @IsRead, @CreatedAt);
      SELECT CAST(SCOPE_IDENTITY() as int)";

                var parameters = new
                {
                    notification.Content,
                    notification.Eid,
                    notification.Cid,
                    notification.IsRead,
                    notification.CreatedAt
                };

                // تنفيذ الاستعلام وإرجاع معرف الإشعار الجديد
                var nid = await _context.Database.GetDbConnection().QuerySingleAsync<int>(sql, parameters);

                return Ok(new
                {
                    message = "تم إضافة الإشعار بنجاح",
                    notification = new
                    {
                        id = nid,
                        content = notification.Content,
                        date = notification.CreatedAt,
                        isRead = notification.IsRead
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return BadRequest(new { message = "حدث خطأ أثناء إضافة الإشعار" });
            }
        }
        // ... existing code ...
        // ... existing code ...

        // GET: api/Notifications/GetEmploymentNotifications/{employmentId}
        [HttpGet("GetEmploymentNotifications/{employmentId}")]
        public async Task<ActionResult<IEnumerable<object>>> GetEmploymentNotifications(int employmentId)
        {
            try
            {
                var notifications = await _context.Notifications
                    .Where(n => n.Eid == employmentId)
                    .Select(notification => new {
                        id = notification.Nid,
                        cid = notification.Cid,
                        content = notification.Content,
                        date = notification.CreatedAt ?? DateTime.Now,
                        isRead = notification.IsRead,
                        aid = notification.Aid, 
                        userId = notification.UserID,
                        // إضافة اسم الطالب
                        userName = notification.UserID != null ?
                            _context.Users
                                .Where(u => u.UserId == notification.UserID)
                                .Select(u => u.Username)
                                .FirstOrDefault() : null,
                        // إضافة اسم الكلية
                        collegeName = notification.Cid != null ?
                            _context.Collage
                                .Where(c => c.Cid == notification.Cid)
                                .Select(c => c.Collage_name)
                                .FirstOrDefault() : null,
                        // إضافة اسم جهة التوظيف
                        companyName = _context.Employments
                            .Where(e => e.Eid == notification.Eid)
                            .Select(e => e.Employment_name)
                            .FirstOrDefault()
                    })
                    .OrderByDescending(n => n.date)
                    .ToListAsync();

                return Ok(notifications);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching notifications: {ex.Message}");
                return BadRequest(new { message = "حدث خطأ أثناء جلب الإشعارات", error = ex.Message });
            }
        }

        [HttpGet("GetUserNotifications/{userId}")]
        public async Task<ActionResult<IEnumerable<object>>> GetUserNotifications(int userId)
        {
            try
            {
                var notifications = await _context.Notifications
                    .Where(n => n.UserID == userId)
                    .Join(
                        _context.Employments,
                        notification => notification.Eid,
                        employment => employment.Eid,
                        (notification, employment) => new {
                            id = notification.Nid,
                            eid = notification.Eid,
                            companyName = employment.Employment_name,
                            content = notification.Content,
                            date = notification.CreatedAt ?? DateTime.Now,
                            isRead = notification.IsRead,
                            aid = notification.Aid
                        })
                    .OrderByDescending(n => n.date)
                    .ToListAsync();

                return Ok(notifications);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "حدث خطأ أثناء جلب الإشعارات", error = ex.Message });
            }
        }

        public class NotificationDTOEmp
        {
            public string? Content { get; set; }
            public int? Eid { get; set; }
            public int? UserID { get; set; }
            public int? Cid { get; set; }
            public int? Aid { get; set; }
            public string? IsRead { get; set; }
        }
        // ... existing code ...
        // GET: api/Notifications/GetCollegeNotifications/{collegeId}
        [HttpGet("GetCollegeNotifications/{collegeId}")]
        public async Task<ActionResult<IEnumerable<object>>> GetCollegeNotifications(int collegeId)
        {
            try
            {
                var college = await _context.Collage
                    .Where(c => c.Cid == collegeId)
                    .Select(c => c.Collage_name)
                    .FirstOrDefaultAsync();

                var notifications = await _context.Notifications
                    .Where(n => n.Cid == collegeId)
                    .Join(
                        _context.Employments,
                        notification => notification.Eid,
                        employment => employment.Eid,
                        (notification, employment) => new {
                            id = notification.Nid,
                            eid = notification.Eid,
                            companyName = employment.Employment_name,
                            collegeName = college, // إضافة اسم الكلية
                            content = notification.Content,
                            date = notification.CreatedAt ?? DateTime.Now,
                            isRead = notification.IsRead,
                            aid = notification.Aid
                        })
                    .OrderByDescending(n => n.date)
                    .ToListAsync();

                return Ok(notifications);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "حدث خطأ أثناء جلب الإشعارات", error = ex.Message });
            }
        }
        // ... existing code ...
        // ... existing code ...
        // GET: api/Notifications/GetEmploymentAgencies
        [HttpGet("GetEmploymentAgencies")]
        public async Task<ActionResult<IEnumerable<object>>> GetEmploymentAgencies()
        {
            var agencies = await _context.Employments
                .Select(c => new { id = c.Eid, name = c.Employment_name })
                .ToListAsync();
            return Ok(agencies);
        }
        // ... existing code ...
        // ... existing code ...
        // POST: api/Notifications/AddNotificationStudent

        [HttpPost("AddReplyUser")]
        public async Task<ActionResult<Notification>> AddReplyUser([FromBody] NotificationDTOUser notificationDTO)
        {
            try
            {
                // إنشاء كائن جديد للإشعار مع تعيين القيم الأساسية فقط
                var notification = new Notification
                {
                    Content = notificationDTO.Content,
                    Eid = notificationDTO.Eid,
                    Aid = notificationDTO.Aid,
                    IsRead = "2",
                    CreatedAt = DateTime.Now,
                    UserID = notificationDTO.UserID,
                };

                // استخدام طريقة مباشرة لإضافة السجل
                string sql = @"
            INSERT INTO Notification (content, EID, AID, IsRead, CreatedAt,UserID)
            VALUES (@Content, @Eid, @Aid, @IsRead, @CreatedAt, @UserID);
            SELECT CAST(SCOPE_IDENTITY() as int)";

                var parameters = new
                {
                    notification.Content,
                    notification.Eid,
                    notification.Aid,
                    notification.IsRead,
                    notification.CreatedAt,
                    notification.UserID
                };

                // تنفيذ الاستعلام مباشرة
                var nid = await _context.Database.GetDbConnection().QuerySingleAsync<int>(sql, parameters);

                return Ok(new
                {
                    message = "تم إضافة الرد بنجاح",
                    notification = new
                    {
                        id = nid,
                        content = notification.Content,
                        date = notification.CreatedAt,
                        isRead = notification.IsRead
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return BadRequest(new { message = "خطأ في حفظ البيانات في قاعدة البيانات" });
            }
        }
        public class NotificationDTOUser
        {
            public string? Content { get; set; }
            public int? Eid { get; set; }
            public int? UserID { get; set; }
            public int? Aid { get; set; }
            public string? IsRead { get; set; }
        }

        [HttpPost("AddNotificationStudent")]
        public async Task<ActionResult<Notification>> PostNotificationStudent([FromBody] NotificationDTOUser notificationDTO)
        {
            try
            {
                // إنشاء كائن جديد للإشعار
                var notification = new Notification
                {
                    Content = notificationDTO.Content,
                    Eid = notificationDTO.Eid,
                    IsRead = "2",
                    CreatedAt = DateTime.Now,
                    UserID = notificationDTO.UserID
                };

                // استعلام SQL المباشر لإضافة الإشعار
                string sql = @"
            INSERT INTO Notification (Content, EID, IsRead, CreatedAt, UserID)
            VALUES (@Content, @Eid, @IsRead, @CreatedAt, @UserID);
            SELECT CAST(SCOPE_IDENTITY() as int)";

                var parameters = new
                {
                    notification.Content,
                    notification.Eid,
                    notification.IsRead,
                    notification.CreatedAt,
                    notification.UserID
                };

                // تنفيذ الاستعلام وإرجاع معرف الإشعار الجديد
                var nid = await _context.Database.GetDbConnection().QuerySingleAsync<int>(sql, parameters);

                return Ok(new
                {
                    message = "تم إضافة الإشعار بنجاح",
                    notification = new
                    {
                        id = nid,
                        content = notification.Content,
                        date = notification.CreatedAt,
                        isRead = notification.IsRead
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return BadRequest(new { message = "حدث خطأ أثناء إضافة الإشعار" });
            }
        }
        // ... existing code ...

        [HttpPost("AddReply")]
        public async Task<ActionResult<Notification>> AddReply([FromBody] NotificationDTO notificationDTO)
        {
            try
            {
                // إنشاء كائن جديد للإشعار مع تعيين القيم الأساسية فقط
                var notification = new Notification
                {
                    Content = notificationDTO.Content,
                    Eid = notificationDTO.Eid,
                    Cid = notificationDTO.Cid,
                    Aid = notificationDTO.Aid,
                    IsRead = "0",
                    CreatedAt = DateTime.Now,
                    UserID = null  // تأكد من أن هذا الحقل null
                };

                // استخدام طريقة مباشرة لإضافة السجل
                string sql = @"
            INSERT INTO Notification (content, EID, CID, AID, IsRead, CreatedAt)
            VALUES (@Content, @Eid, @Cid, @Aid, @IsRead, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() as int)";

                var parameters = new
                {
                    notification.Content,
                    notification.Eid,
                    notification.Cid,
                    notification.Aid,
                    notification.IsRead,
                    notification.CreatedAt
                };

                // تنفيذ الاستعلام مباشرة
                var nid = await _context.Database.GetDbConnection().QuerySingleAsync<int>(sql, parameters);

                return Ok(new
                {
                    message = "تم إضافة الرد بنجاح",
                    notification = new
                    {
                        id = nid,
                        content = notification.Content,
                        date = notification.CreatedAt,
                        isRead = notification.IsRead
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return BadRequest(new { message = "خطأ في حفظ البيانات في قاعدة البيانات" });
            }
        }
        public class NotificationDTO
        {
            public string? Content { get; set; }
            public int? Eid { get; set; }
            public int? Cid { get; set; }
            public int? Aid { get; set; }
            public string? IsRead { get; set; }
        }
        // ... existing code ...


        [HttpPost("AddReplyEmp")]
        public async Task<ActionResult<Notification>> AddReplyEmp([FromBody] NotificationDTOEmp notificationDTO)
        {
            try
            {
                var notification = new Notification
                {
                    Content = notificationDTO.Content,
                    Eid = notificationDTO.Eid,
                    Cid = 1,
                    Aid = notificationDTO.Aid,  // تأكد من أن اسم العمود هو Aid وليس ApplicantAid
                    IsRead = "1",
                    CreatedAt = DateTime.Now,
                    UserID = notificationDTO.UserID
                };

                // تعديل استعلام SQL للتأكد من استخدام الأسماء الصحيحة للأعمدة
                string sql = @"
            INSERT INTO Notification (Content, EID, CID, AID, IsRead, CreatedAt, UserID)
            VALUES (@Content, @Eid, @Cid, @Aid, @IsRead, @CreatedAt, @UserID);
            SELECT CAST(SCOPE_IDENTITY() as int)";

                var parameters = new
                {
                    notification.Content,
                    notification.Eid,
                    notification.Cid,
                    notification.Aid,  // تأكد من استخدام Aid
                    notification.IsRead,
                    notification.CreatedAt,
                    notification.UserID
                };

                // طباعة الاستعلام والمعلمات للتحقق
                Console.WriteLine($"SQL Query: {sql}");
                Console.WriteLine($"Parameters: {JsonSerializer.Serialize(parameters)}");

                using (var connection = _context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();
                    var nid = await connection.QuerySingleAsync<int>(sql, parameters);

                    return Ok(new
                    {
                        message = "تم إضافة الرد بنجاح",
                        notification = new
                        {
                            id = nid,
                            content = notification.Content,
                            date = notification.CreatedAt,
                            isRead = notification.IsRead
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return BadRequest(new { message = $"خطأ في حفظ البيانات: {ex.Message}" });
            }
        }
        // ... existing code ...

        [HttpGet("GetNotificationReplies/{notificationId}")]
        public async Task<ActionResult<IEnumerable<object>>> GetNotificationReplies(int notificationId)
        {
            try
            {
                var replies = await _context.Notifications
                    .Where(n => n.Aid == notificationId)
                    .Join(
                        _context.Employments,
                        notification => notification.Eid,
                        employment => employment.Eid,
                        (notification, employment) => new {
                            id = notification.Nid,
                            companyName = employment.Employment_name,
                            content = notification.Content,
                            date = notification.CreatedAt ?? DateTime.Now,
                            isRead = notification.IsRead,
                            aid = notification.Aid,
                            // إضافة الردود الفرعية
                            subReplies = _context.Notifications
                                .Where(sr => sr.Aid == notification.Nid)
                                .Select(sr => new {
                                    id = sr.Nid,
                                    content = sr.Content,
                                    date = sr.CreatedAt ?? DateTime.Now,
                                    isRead = sr.IsRead,
                                    aid = sr.Aid
                                })
                                .ToList()
                        })
                    .OrderBy(n => n.date)
                    .ToListAsync();

                return Ok(replies);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "حدث خطأ أثناء جلب الردود", error = ex.Message });
            }
        }

        // ... existing code ...
        // ... existing code ...
        // GET: api/Notifications/GetNotificationReplies/{notificationId}

        // ... existing code ...

        // GET: api/Notifications/GetColleges
        [HttpGet("GetColleges")]
        public async Task<ActionResult<IEnumerable<object>>> GetColleges()
        {
            try
            {
                var colleges = await _context.Collage
                    .Select(c => new { id = c.Cid, name = c.Collage_name })
                    .ToListAsync();
                return Ok(colleges);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "حدث خطأ أثناء جلب قائمة الكليات", error = ex.Message });
            }
        }

        // ... existing code ...
        // ... existing code ...
        // ... existing code ...
        private bool NotificationExists(int id)
        {
            return _context.Notifications.Any(e => e.Nid == id);
        }
    }
}
