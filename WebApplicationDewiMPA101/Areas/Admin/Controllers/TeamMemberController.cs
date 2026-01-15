using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using WebApplicationDewiMPA101.Contexts;
using WebApplicationDewiMPA101.Helpers;
using WebApplicationDewiMPA101.Models;
using WebApplicationDewiMPA101.ViewModels.TeamMemberViewModels;

namespace WebApplicationDewiMPA101.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class TeamMemberController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string _folderPath;

        public TeamMemberController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
            _folderPath = Path.Combine(_environment.WebRootPath, "assets", "img", "team");
        }

        public async Task<IActionResult> Index()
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
        public async Task<IActionResult> Create()
        {
            await _SendPositionsWithViewBag();
            return View();
        }

        

        [HttpPost]
        public async Task<IActionResult> Create(TeamMemberCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                await _SendPositionsWithViewBag();
                return View(vm);
            }
            var isexistPosition = await _context.Positions.AnyAsync(x => x.Id == vm.PositionId);
            if(!isexistPosition)
            {
                ModelState.AddModelError("PositionId", "Bele bir id-li position movcud deyil");
                await _SendPositionsWithViewBag();
                return View(vm);
            }
            if(!vm.Image.CheckType("image"))
            {
                ModelState.AddModelError("image", "Bura sadece image tipinden data daxil ede bilersiniz");
                await _SendPositionsWithViewBag();
                return View(vm);
            }
            if (!vm.Image.CheckSize(2))
            {
                ModelState.AddModelError("image", "Bura sadece max 2mb-liq image tipinden data daxil ede bilersiniz");
                await _SendPositionsWithViewBag();
                return View(vm);
            }
            string uniqueImageName = await vm.Image.FileUploadAsync(_folderPath);
            TeamMember member = new()
            {
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                PositionId = vm.PositionId,
                ImagePath = uniqueImageName
            };
            await _context.TeamMembers.AddAsync(member);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int id)
        {
            var teamMember = await _context.TeamMembers.FindAsync(id);
            if(teamMember == null)
            {
                return NotFound();
            }
            _context.TeamMembers.Remove(teamMember);
            await _context.SaveChangesAsync();
            string deletedImagePath = Path.Combine(_folderPath, teamMember.ImagePath);
            ExtensionMethods.DeleteFile(deletedImagePath);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Update(int id)
        {
            var teamMember = await _context.TeamMembers.FindAsync(id);
            if (teamMember == null)
            {
                return NotFound();
            }
            TeamMemberUpdateVM updateVM = new()
            {
                Id = teamMember.Id,
                FirstName = teamMember.FirstName,
                LastName = teamMember.LastName,
                PositionId = teamMember.PositionId,
                
            };
            await _SendPositionsWithViewBag();
            return View(updateVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(TeamMemberUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                await _SendPositionsWithViewBag();
                return View(vm);
            }
            var isexistPosition = await _context.Positions.AnyAsync(x => x.Id == vm.PositionId);
            if (!isexistPosition)
            {
                ModelState.AddModelError("PositionId", "Bele bir id-li position movcud deyil");
                await _SendPositionsWithViewBag();
                return View(vm);
            }
            if (!vm.Image?.CheckType("image") ?? false)
            {
                ModelState.AddModelError("image", "Bura sadece image tipinden data daxil ede bilersiniz");
                await _SendPositionsWithViewBag();
                return View(vm);
            }
            if (!vm.Image?.CheckSize(2) ?? false)
            {
                ModelState.AddModelError("image", "Bura sadece max 2mb-liq image tipinden data daxil ede bilersiniz");
                await _SendPositionsWithViewBag();
                return View(vm);
            }
            var isexistTeamMember = await _context.TeamMembers.FindAsync(vm.Id);
            if(isexistTeamMember == null)
            {
                return BadRequest();
            }
            isexistTeamMember.FirstName = vm.FirstName;
            isexistTeamMember.LastName = vm.LastName;
            isexistTeamMember.PositionId = vm.PositionId;
            if(vm.Image is { })
            {
                string newImagePath = await vm.Image.FileUploadAsync(_folderPath);
                string oldImagePath = Path.Combine(_folderPath, isexistTeamMember.ImagePath);
                ExtensionMethods.DeleteFile(oldImagePath);
                isexistTeamMember.ImagePath = newImagePath;
            }
            _context.TeamMembers.Update(isexistTeamMember);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        private async Task _SendPositionsWithViewBag()
        {
            var positions = await _context.Positions.Select(x => new SelectListItem()
            {
                Value = x.Id.ToString(),
                Text = x.Name
            }).ToListAsync();
            ViewBag.Positions = positions;
        }
    }
}
