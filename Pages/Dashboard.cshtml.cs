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
    public class DashboardModel : PageModel
    {
        private readonly HostDbContext _context;

        public DashboardModel(HostDbContext context)
        {
            _context = context;
        }

        public decimal TotalGrossValue { get; set; } = 148500.00m;
        public int ConfirmedCount { get; set; }
        public decimal TotalCrewPayouts { get; set; } = 8400.00m;
        public decimal AvgEventValue { get; set; } = 1850.00m;
        public decimal PendingDeposits { get; set; } = 3625.00m;

        public List<EventBooking> Bookings { get; set; } = new();
        public List<CrewMember> AvailableCrew { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string SearchQuery { get; set; } = "";

        [BindProperty]
        public int AssignBookingId { get; set; }

        [BindProperty]
        public int AssignCrewId { get; set; }

        [BindProperty]
        public string AssignRole { get; set; } = "Lead Event Coordinator";

        public void OnGet()
        {
            _context.SeedInitialData();
            LoadData();
        }

        private void LoadData()
        {
            var query = _context.Bookings
                .Include(b => b.Package)
                .Include(b => b.Assignments)
                    .ThenInclude(a => a.CrewMember)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchQuery))
            {
                var term = SearchQuery.Trim().ToLower();
                query = query.Where(b => b.ClientNames.ToLower().Contains(term)
                    || b.VenueName.ToLower().Contains(term)
                    || b.BookingReference.ToLower().Contains(term)
                    || b.CityLocation.ToLower().Contains(term));
            }

            Bookings = query.OrderBy(b => b.EventDate).ToList();

            ConfirmedCount = _context.Bookings.Count(b => b.BookingStatus == "Confirmed");
            AvailableCrew = _context.Crew.ToList();
        }

        public IActionResult OnPostUpdateStatus(int id, string newStatus)
        {
            var booking = _context.Bookings.Find(id);
            if (booking != null)
            {
                booking.BookingStatus = newStatus;
                if (newStatus == "Confirmed" && booking.DepositPaid == 0)
                {
                    booking.DepositPaid = booking.TotalAmount * 0.50m;
                }
                _context.SaveChanges();
            }
            return RedirectToPage(new { SearchQuery });
        }

        public IActionResult OnPostAssignCrew()
        {
            var booking = _context.Bookings.Find(AssignBookingId);
            var crew = _context.Crew.Find(AssignCrewId);

            if (booking != null && crew != null)
            {
                var newAssign = new BookingAssignment
                {
                    BookingId = booking.Id,
                    CrewMemberId = crew.Id,
                    RoleInEvent = string.IsNullOrWhiteSpace(AssignRole) ? crew.RoleTitle : AssignRole,
                    Status = "Requested",
                    FeeOffered = crew.RatePerEvent,
                    RequestedAt = DateTime.Now,
                    NotificationSeen = false
                };

                _context.Assignments.Add(newAssign);
                _context.SaveChanges();
            }

            return RedirectToPage(new { SearchQuery });
        }
    }
}
