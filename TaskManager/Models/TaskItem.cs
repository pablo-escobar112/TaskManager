using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TaskManager.Models.Enums;

namespace TaskManager.Models
{
    [Table("Tasks")]
    public class TaskItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        public int Priority { get; set; } = 1;

        public DateTime Deadline { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? CompletedAt { get; set; }

        public TaskState Status { get; set; } = TaskState.New;  // ← ИЗМЕНЕНО

        public int ProjectId { get; set; }

        public int? AssignedToId { get; set; }

        [ForeignKey("ProjectId")]
        public virtual Project? Project { get; set; }

        [ForeignKey("AssignedToId")]
        public virtual User? AssignedTo { get; set; }
    }
}