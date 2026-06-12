using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManager.Models
{
    [Table("TaskDependencies")]
    public class TaskDependency
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int TaskId { get; set; }

        public int DependsOnTaskId { get; set; }

        public string DependencyType { get; set; } = "FS";

        [ForeignKey("TaskId")]
        public virtual TaskItem? Task { get; set; }

        [ForeignKey("DependsOnTaskId")]
        public virtual TaskItem? DependsOnTask { get; set; }
    }
}