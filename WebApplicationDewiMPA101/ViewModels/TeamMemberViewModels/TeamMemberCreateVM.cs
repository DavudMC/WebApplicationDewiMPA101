using System.ComponentModel.DataAnnotations;

namespace WebApplicationDewiMPA101.ViewModels.TeamMemberViewModels
{
    public class TeamMemberCreateVM
    {
        [Required,MaxLength(256),MinLength(3)]
        public string FirstName { get; set; } = string.Empty;
        [Required, MaxLength(256), MinLength(3)]
        public string LastName { get; set; } = string.Empty;
        [Required]
        public IFormFile Image { get; set; }
        [Required]
        public int PositionId { get; set; }
    }
}
