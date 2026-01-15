using WebApplicationDewiMPA101.Models.Common;

namespace WebApplicationDewiMPA101.Models
{
    public class Position : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<TeamMember> TeamMembers { get; set; } = [];
    }
}
