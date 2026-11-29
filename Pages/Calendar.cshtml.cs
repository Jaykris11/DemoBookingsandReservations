using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WellRoundedHost.Data;
using WellRoundedHost.Models;

namespace WellRoundedHost.Pages
{
    public class CalendarModel : PageModel
    {
        private readonly HostDbContext _context;

        public CalendarModel(HostDbContext context)
        {
            _context = context;
        }

        public List<EventBooking> MonthEvents { get; set; } = new();
        public DateTime CurrentMonth { get; set; } = DateTime.Today;

        public void OnGet()
        {
            _context.SeedInitialData();
            MonthEvents = _context.Bookings
                .Include(b => b.Package)
                .OrderBy(b => b.EventDate)
                .ToList();
        }
    }
}
