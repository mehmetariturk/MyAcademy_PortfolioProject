using System.ComponentModel.DataAnnotations;

namespace MyAcademy_PortfolioProject.Entities
{
    public class Skill
    {
        public int SkillId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100)]
        public string SkillTitle { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(300)]
        public string SkillDescription { get; set; }

        public string? IconUrl { get; set; }

        public bool IsActive { get; set; }

        public List<TechnicalSkill>? TechnicalSkills { get; set; }
    }
}