using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ad_asg1_niveethita.Models
{
    [Table("Course")]
    public class Course
    {
        [Key]
        [StringLength(10)]
        public string id { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string coursename { get; set; } = string.Empty;

        [StringLength(50)]
        public string? lecturername { get; set; }

        // Navigation property (One Course has many Tasks)
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}