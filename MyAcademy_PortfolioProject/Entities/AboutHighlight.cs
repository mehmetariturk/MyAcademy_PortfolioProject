using System.ComponentModel.DataAnnotations;

namespace MyAcademy_PortfolioProject.Entities
{
    public class AboutHighlight
    {
        public int AboutHighlightId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(300)]
        public string Description { get; set; }

        [StringLength(100)]
        public string? IconUrl { get; set; }
    }
}