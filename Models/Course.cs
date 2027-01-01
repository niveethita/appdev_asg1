using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ad_asg1_niveethita.Models
{
    [Table("Course")]
    public class Course
    {
        [Key]
        public Guid id { get; set; } = Guid.NewGuid();

        [Required, StringLength(50)]
        public string coursename { get; set; } = string.Empty;

        [Required, StringLength(10)]
        public string coursecode { get; set; } = string.Empty;

        [StringLength(500)]
        public string? description { get; set; }

        [Required]
        [Range(1, 4, ErrorMessage = "Year must be between 1 and 4.")]
        public int year { get; set; }

        [Required]
        [Range(1, 2, ErrorMessage = "Semester must be between 1 and 2.")]
        public int semester { get; set; }

        [StringLength(50)]
        public string? lecturername { get; set; }

        // Navigation property (One Course has many Tasks)
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}