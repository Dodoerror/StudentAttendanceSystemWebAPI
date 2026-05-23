using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentAttendanceSystemWebAPI.Models
{
    [Table("AttendanceRecords")]
    public class AttendanceRecord
    {
        [Key]
        public int Id { get; set; }         
        public int SessionId { get; set; }
   
        public int StudentId { get; set; }
        public string Status { get; set; } = string.Empty; // 'Present' or 'Absent'
    }
}