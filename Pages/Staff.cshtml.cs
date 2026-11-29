using System;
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
    public class StaffModel : PageModel
    {
        private readonly HostDbContext _context;

        public StaffModel(HostDbContext context)
        {
            _context = context;
        }

        public List<CrewMember> AllCrew { get; set; } = new();
        public CrewMember? CurrentCrew { get; set; }

        [BindProperty(SupportsGet = true)]
        public int CrewId { get; set; } = 1; // Default to Angela Santos

        public List<BookingAssignment> PendingInvitations { get; set; } = new();
        public List<BookingAssignment> ConfirmedSchedule { get; set; } = new();
        public List<BookingAssignment> CompletedHistory { get; set; } = new();

        public void OnGet()
        {
            _context.SeedInitialData();
            LoadStaffData();
        }

        private void LoadStaffData()
        {
            AllCrew = _context.Crew.ToList();
            CurrentCrew = AllCrew.FirstOrDefault(c => c.Id == CrewId) ?? AllCrew.FirstOrDefault();

            if (CurrentCrew != null)
            {
                var assignments = _context.Assignments
                    .Include(a => a.Booking)
                        .ThenInclude(b => b!.Package)
                    .Where(a => a.CrewMemberId == CurrentCrew.Id)
                    .ToList();

                PendingInvitations = assignments.Where(a => a.Status == "Requested").ToList();
                ConfirmedSchedule = assignments.Where(a => a.Status == "Accepted").OrderBy(a => a.Booking?.EventDate).ToList();
                CompletedHistory = assignments.Where(a => a.Status == "Completed" || a.Status == "Accepted").ToList();
            }
        }

        public IActionResult OnPostRespond(int assignmentId, string decision)
        {
            var assignment = _context.Assignments.Find(assignmentId);
            if (assignment != null)
            {
                if (decision == "Accept")
                {
                    assignment.Status = "Accepted";
                    assignment.NotificationSeen = true;

                    // Increment completed / joined count on member
                    var member = _context.Crew.Find(assignment.CrewMemberId);
                    if (member != null)
                    {
                        member.TotalEarnings += assignment.FeeOffered;
                    }
                }
                else
                {
                    assignment.Status = "Declined";
                    assignment.NotificationSeen = true;
                }
                _context.SaveChanges();
            }

            return RedirectToPage(new { CrewId });
        }
    }
}
