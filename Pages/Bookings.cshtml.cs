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
    public class BookingsModel : PageModel
    {
        private readonly HostDbContext _context;

        public BookingsModel(HostDbContext context)
        {
            _context = context;
        }

        public List<EventBooking> Bookings { get; set; } = new();
        public List<CrewMember> AvailableCrew { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? FilterStatus { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchQuery { get; set; }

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

            if (!string.IsNullOrWhiteSpace(FilterStatus) && FilterStatus != "All")
            {
                query = query.Where(b => b.BookingStatus == FilterStatus);
            }

            if (!string.IsNullOrWhiteSpace(SearchQuery))
            {
                var q = SearchQuery.ToLower();
                query = query.Where(b => b.ClientNames.ToLower().Contains(q) || 
                                         b.VenueName.ToLower().Contains(q) || 
                                         b.BookingReference.ToLower().Contains(q));
            }

            Bookings = query.OrderBy(b => b.EventDate).ToList();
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
                    booking.DepositPaid = booking.TotalAmount * 0.5m;
                }
                _context.SaveChanges();
            }
            return RedirectToPage(new { FilterStatus, SearchQuery });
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

            return RedirectToPage(new { FilterStatus, SearchQuery });
        }
    }
}
