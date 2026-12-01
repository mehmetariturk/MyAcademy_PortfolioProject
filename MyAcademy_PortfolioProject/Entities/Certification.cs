using System.ComponentModel.DataAnnotations;

namespace MyAcademy_PortfolioProject.Entities
{
    public class Certification
    {
        public int CertificationId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(150)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Issuer is required")]
        [StringLength(100)]
        public string Description { get; set; }
        public DateTime DateTime { get; set; }
        public string? IconUrl { get; set; }

        [StringLength(300)]
        public string? CertificateUrl { get; set; }
    }
}