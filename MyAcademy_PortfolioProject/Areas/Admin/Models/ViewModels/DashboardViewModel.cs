using MyAcademy_PortfolioProject.Entities;

namespace MyAcademy_PortfolioProject.Areas.Admin.Models.ViewModels

{
    public class DashboardViewModel
    {
        public int ProjectCount { get; set; }
        public int ActiveProjectCount { get; set; }
        public int MessageCount { get; set; }
        public int UnreadMessageCount { get; set; }
        public int ExperienceCount { get; set; }
        public int TechnologyCount { get; set; }
        public List<Message> LatestMessages { get; set; }
        public List<Category> Categories { get; set; }
    }
}
