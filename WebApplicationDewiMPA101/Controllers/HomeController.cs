using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebApplicationDewiMPA101.Contexts;
using WebApplicationDewiMPA101.ViewModels.TeamMemberViewModels;


namespace WebApplicationDewiMPA101.Controllers
{
    public class HomeController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> IndexAsync()
        {
            var teamMembers = await _context.TeamMembers.Select(x => new TeamMemberGetVM()
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                ImagePath = x.ImagePath,
                PositionName = x.Position.Name
            }).ToListAsync();
            return View(teamMembers);
        }
    }
}
