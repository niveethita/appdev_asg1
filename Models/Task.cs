using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ad_asg1_niveethita.Models
{
    public enum TaskStatusOption {Pending, Ongoing, Completed}
    public enum UrgencyLevel {Low, Medium, High}

    [Table("Task")]
    public class TaskItem
    {
        [Key]
        [StringLength(10)]
        public string id { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string taskname { get; set; } = string.Empty;

        [Required, StringLength(10)]
        public string courseid { get; set; } = string.Empty;

        public string? description { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime duedate { get; set; }

        [Required]
        public TaskStatusOption status { get; set; } = TaskStatusOption.Pending;

        [Required]
        public UrgencyLevel urgency { get; set; } = UrgencyLevel.Medium;

        // Navigation property (Foreign key relationship to Course)
        [ForeignKey("courseid")]
        public Course? Course { get; set; }
    }
}