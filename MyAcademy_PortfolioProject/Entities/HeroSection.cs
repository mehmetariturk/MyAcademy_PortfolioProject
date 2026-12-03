using System.ComponentModel.DataAnnotations;

namespace MyAcademy_PortfolioProject.Entities
{
    public class HeroSection
    {
        public int HeroSectionId { get; set; }

        [Required(ErrorMessage = "Badge text is required")]
        [StringLength(100)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100)]
        public string SubTitle { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(300)]
        public string Description { get; set; }

        [StringLength(200)]
        public string? ImageUrl { get; set; }
    }
}