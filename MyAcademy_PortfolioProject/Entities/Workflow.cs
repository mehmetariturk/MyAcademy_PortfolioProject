using System.ComponentModel.DataAnnotations;

namespace MyAcademy_PortfolioProject.Entities
{
    public class Workflow
    {
        public int WorkflowId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Step number is required")]
        [Range(1, 20, ErrorMessage = "Step number must be between 1 and 20")]
        public int StepOrder { get; set; }

        [StringLength(100)]
        public string? IconUrl { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(500)]
        public string Description { get; set; }
    }
}