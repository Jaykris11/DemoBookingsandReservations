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
        public DateTime CurrentMonth { get; set; }
        public DateTime PreviousMonth { get; set; }
        public DateTime NextMonth { get; set; }
        public DateTime StartCalendarDate { get; set; }
        public int TotalCalendarDays { get; set; } = 35;

        public void OnGet(int? year, int? month)
        {
            _context.SeedInitialData();

            var today = DateTime.Today;
            int targetYear = year ?? today.Year;
            int targetMonth = month ?? today.Month;

            CurrentMonth = new DateTime(targetYear, targetMonth, 1);
            PreviousMonth = CurrentMonth.AddMonths(-1);
            NextMonth = CurrentMonth.AddMonths(1);

            var firstDayOfMonth = new DateTime(CurrentMonth.Year, CurrentMonth.Month, 1);
            int startOffset = (int)firstDayOfMonth.DayOfWeek;
            StartCalendarDate = firstDayOfMonth.AddDays(-startOffset);

            int daysInMonth = DateTime.DaysInMonth(CurrentMonth.Year, CurrentMonth.Month);
            int totalNeeded = startOffset + daysInMonth;
            TotalCalendarDays = totalNeeded > 35 ? 42 : 35;

            var endCalendarDate = StartCalendarDate.AddDays(TotalCalendarDays);

            MonthEvents = _context.Bookings
                .Include(b => b.Package)
                .Include(b => b.Assignments)
                    .ThenInclude(a => a.CrewMember)
                .Where(b => b.EventDate >= StartCalendarDate && b.EventDate < endCalendarDate)
                .OrderBy(b => b.EventDate)
                .ToList();
        }
    }
}
