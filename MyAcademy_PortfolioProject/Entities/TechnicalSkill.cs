using System.ComponentModel.DataAnnotations;

namespace MyAcademy_PortfolioProject.Entities
{
    public class TechnicalSkill
    {
        public int TechnicalSkillId { get; set; }

        [Required(ErrorMessage = "Technology name is required")]
        [StringLength(50)]
        public string TechnicalSkillName { get; set; }

        [Range(0, 100, ErrorMessage = "Level must be between 0 and 100")]
        public int Percentage { get; set; }

        public List<Skill>? Skills { get; set; }
        public List<Experience>? Experiences { get; set; }
        public List<Project>? Projects { get; set; }
    }
}