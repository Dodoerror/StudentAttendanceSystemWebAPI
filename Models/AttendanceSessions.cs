using System.ComponentModel.DataAnnotations; // ဒီစာကြောင်းတွေက namespace ရဲ့ အပြင်မှာ ရှိရမယ်
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentAttendanceSystemWebAPI.Models // namespace က အောက်မှာ ရှိရမယ်
{
    [Table("AttendanceSessions")]
    public class AttendanceSession
    {
        [Key]
        public int Id { get; set; }
        public int ClassId { get; set; }
        public DateTime SessionDate { get; set; }
        public bool IsActive { get; set; }
    }
}