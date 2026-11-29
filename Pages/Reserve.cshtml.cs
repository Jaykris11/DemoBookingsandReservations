using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WellRoundedHost.Data;
using WellRoundedHost.Models;

namespace WellRoundedHost.Pages
{
    [IgnoreAntiforgeryToken]
    public class ReserveModel : PageModel
    {
        private readonly HostDbContext _context;

        public ReserveModel(HostDbContext context)
        {
            _context = context;
        }

        public List<HostPackage> Packages { get; set; } = new();

        [BindProperty]
        public string ClientNames { get; set; } = string.Empty;

        [BindProperty]
        public string EventType { get; set; } = "Wedding Reception";

        [BindProperty]
        public string EventDateString { get; set; } = string.Empty;

        [BindProperty]
        public string TimeSlot { get; set; } = "05:00 PM to 10:00 PM";

        [BindProperty]
        public string VenueName { get; set; } = string.Empty;

        [BindProperty]
        public string CityLocation { get; set; } = string.Empty;

        [BindProperty]
        public int PackageId { get; set; } = 2; // The Well Rounded Wedding Bundle

        [BindProperty]
        public string ClientPhone { get; set; } = string.Empty;

        [BindProperty]
        public string ClientEmail { get; set; } = string.Empty;

        [BindProperty]
        public string SpecialRequests { get; set; } = string.Empty;

        public bool BookingSuccess { get; set; } = false;
        public string GeneratedBookingRef { get; set; } = string.Empty;

        public void OnGet()
        {
            _context.SeedInitialData();
            Packages = _context.Packages.ToList().OrderBy(p => p.Price).ToList();
        }

        public IActionResult OnPost()
        {
            _context.SeedInitialData();
            Packages = _context.Packages.ToList().OrderBy(p => p.Price).ToList();

            var selectedPkg = _context.Packages.FirstOrDefault(p => p.Id == PackageId)
                ?? _context.Packages.First();

            DateTime parsedDate = DateTime.Today.AddDays(14);
            if (!string.IsNullOrEmpty(EventDateString) && DateTime.TryParse(EventDateString, out var dt))
            {
                parsedDate = dt;
            }

            var rnd = new Random().Next(100, 999);
            GeneratedBookingRef = $"WRH {DateTime.Now.Year} {rnd}";

            var newBooking = new EventBooking
            {
                BookingReference = GeneratedBookingRef,
                ClientNames = string.IsNullOrWhiteSpace(ClientNames) ? "Special Couple Celebration" : ClientNames,
                EventType = EventType,
                EventDate = parsedDate,
                TimeSlot = string.IsNullOrWhiteSpace(TimeSlot) ? "05:00 PM to 10:00 PM" : TimeSlot,
                VenueName = string.IsNullOrWhiteSpace(VenueName) ? "Private Luxury Venue" : VenueName,
                CityLocation = string.IsNullOrWhiteSpace(CityLocation) ? "Metro Manila" : CityLocation,
                PackageId = selectedPkg.Id,
                TotalAmount = selectedPkg.Price,
                DepositPaid = selectedPkg.Price * 0.50m,
                BookingStatus = "Confirmed",
                ClientPhone = ClientPhone,
                ClientEmail = ClientEmail,
                SpecialRequests = SpecialRequests,
                CreatedAt = DateTime.Now
            };

            _context.Bookings.Add(newBooking);
            _context.SaveChanges();

            BookingSuccess = true;
            return Page();
        }
    }
}
