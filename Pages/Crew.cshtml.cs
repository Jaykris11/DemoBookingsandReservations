using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WellRoundedHost.Data;
using WellRoundedHost.Models;

namespace WellRoundedHost.Pages
{
    [IgnoreAntiforgeryToken]
    public class CrewModel : PageModel
    {
        private readonly HostDbContext _context;

        public CrewModel(HostDbContext context)
        {
            _context = context;
        }

        public List<CrewMember> CrewList { get; set; } = new();
        public List<BookingAssignment> UpcomingAssignments { get; set; } = new();
        public decimal TotalPayrollLiability { get; set; }
        public int TotalEventsStaffed { get; set; }

        public void OnGet()
        {
            _context.SeedInitialData();
            LoadData();
        }

        private void LoadData()
        {
            CrewList = _context.Crew.ToList();
            TotalPayrollLiability = CrewList.Sum(c => c.RatePerEvent * c.CompletedEventsCount);
            TotalEventsStaffed = CrewList.Sum(c => c.CompletedEventsCount);

            UpcomingAssignments = _context.Assignments
                .Include(a => a.Booking)
                .Include(a => a.CrewMember)
                .OrderBy(a => a.Booking!.EventDate)
                .ToList();
        }

        public IActionResult OnPostAddBonus(int id)
        {
            var member = _context.Crew.Find(id);
            if (member != null)
            {
                member.CompletedEventsCount += 1;
                member.TotalEarnings += member.RatePerEvent;
                _context.SaveChanges();
            }
            return RedirectToPage();
        }
    }
}
