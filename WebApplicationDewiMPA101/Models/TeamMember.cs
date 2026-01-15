using WebApplicationDewiMPA101.Models.Common;

namespace WebApplicationDewiMPA101.Models
{
    public class TeamMember : BaseEntity    
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public int PositionId { get; set; }
        public Position Position { get; set; }
    }
}
