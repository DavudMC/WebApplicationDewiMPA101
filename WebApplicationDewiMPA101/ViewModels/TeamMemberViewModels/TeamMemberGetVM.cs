namespace WebApplicationDewiMPA101.ViewModels.TeamMemberViewModels
{
    public class TeamMemberGetVM
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public string PositionName { get; set; } = string.Empty;
    }
}
