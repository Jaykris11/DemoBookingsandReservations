using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using WellRoundedHost.Models;

namespace WellRoundedHost.Data
{
    public class HostDbContext : DbContext
    {
        public HostDbContext(DbContextOptions<HostDbContext> options) : base(options)
        {
        }

        public DbSet<HostPackage> Packages => Set<HostPackage>();
        public DbSet<EventBooking> Bookings => Set<EventBooking>();
        public DbSet<CrewMember> Crew => Set<CrewMember>();
        public DbSet<BookingAssignment> Assignments => Set<BookingAssignment>();

        public void SeedInitialData()
        {
            if (Packages.Any()) return;

            var pkg1 = new HostPackage
            {
                Name = "Signature Master of Ceremonies",
                Tagline = "Solo Hosting by Sir Jeff for Wedding Receptions",
                Price = 850.00m,
                Duration = "5 Hours",
                Inclusions = "Full reception hosting, personalized love story script, reception games, audio technician coordination",
                IsPopular = false
            };

            var pkg2 = new HostPackage
            {
                Name = "The Well Rounded Wedding Bundle",
                Tagline = "Host Sir Jeff + 3 On The Day Coordinators",
                Price = 1450.00m,
                Duration = "Full Day",
                Inclusions = "Host Sir Jeff, 3 professional event coordinators, bridal assistance, supplier turnovers, reception program flow",
                IsPopular = true
            };

            var pkg3 = new HostPackage
            {
                Name = "Grand Luxury Celebration Production",
                Tagline = "Premium Complete Hosting and Event Team",
                Price = 2200.00m,
                Duration = "Full Day and Rehearsal",
                Inclusions = "Sir Jeff hosting, 5 coordinators, sound engineer liaison, bridal arrival escort, rehearsal direction, RSVP tracking",
                IsPopular = false
            };

            var pkg4 = new HostPackage
            {
                Name = "Debut and Corporate Gala Hosting",
                Tagline = "Formals, 18 Roses, Awards and Corporate Dinners",
                Price = 750.00m,
                Duration = "4 Hours",
                Inclusions = "Formal program moderation, executive speaker introductions, raffle games, countdown pacing",
                IsPopular = false
            };

            Packages.AddRange(pkg1, pkg2, pkg3, pkg4);
            SaveChanges();

            var b1 = new EventBooking
            {
                BookingReference = "WRH_000076",
                ClientNames = "Gabriel and Christine Wedding",
                EventType = "Grand Wedding Reception",
                EventDate = DateTime.Today.AddDays(2),
                TimeSlot = "05:00 PM to 10:00 PM",
                VenueName = "The Glass Garden Events Pavilion",
                CityLocation = "Pasig City",
                PackageId = pkg2.Id,
                TotalAmount = 1450.00m,
                DepositPaid = 1450.00m,
                BookingStatus = "Confirmed",
                ClientPhone = "+63 917 842 1902",
                ClientEmail = "gabriel.christine@weddingmail.com",
                SpecialRequests = "Couple requested fun bilingual hosting, custom audio entrance cues, and surprise trivia game for principal sponsors."
            };

            var b2 = new EventBooking
            {
                BookingReference = "WRH_000075",
                ClientNames = "Kenneth and Alyssa Sunset Nuptials",
                EventType = "Garden Wedding",
                EventDate = DateTime.Today.AddDays(7),
                TimeSlot = "04:00 PM to 10:00 PM",
                VenueName = "Hillcreek Gardens Tagaytay",
                CityLocation = "Tagaytay City",
                PackageId = pkg3.Id,
                TotalAmount = 2200.00m,
                DepositPaid = 1100.00m,
                BookingStatus = "Confirmed",
                ClientPhone = "+63 928 551 4091",
                ClientEmail = "kenneth.alyssa@gmail.com",
                SpecialRequests = "Outdoor sunset ceremony followed by formal ballroom banquet and string quartet pacing."
            };

            var b3 = new EventBooking
            {
                BookingReference = "WRH_000074",
                ClientNames = "Marcus and Samantha Cathedral Rites",
                EventType = "Cathedral Wedding",
                EventDate = DateTime.Today.AddDays(14),
                TimeSlot = "06:00 PM to 11:00 PM",
                VenueName = "Palacio de Memoria",
                CityLocation = "Paranaque City",
                PackageId = pkg1.Id,
                TotalAmount = 850.00m,
                DepositPaid = 425.00m,
                BookingStatus = "In Progress",
                ClientPhone = "+63 905 119 3320",
                ClientEmail = "marcus.sam@outlook.com",
                SpecialRequests = "Romantic waltz entrance, audio clip introductions for parents, cake cutting ceremony."
            };

            var b4 = new EventBooking
            {
                BookingReference = "WRH_000073",
                ClientNames = "Nexus Holdings Annual Awards",
                EventType = "Corporate Annual Gala",
                EventDate = DateTime.Today.AddDays(18),
                TimeSlot = "06:30 PM to 10:30 PM",
                VenueName = "Grand Ballroom Shangri La",
                CityLocation = "BGC Taguig",
                PackageId = pkg4.Id,
                TotalAmount = 750.00m,
                DepositPaid = 750.00m,
                BookingStatus = "Confirmed",
                ClientPhone = "+63 918 349 0081",
                ClientEmail = "events@nexusholdings.com",
                SpecialRequests = "Pacing for 12 corporate awards, raffle presentation, and CEO keynote address."
            };

            var b5 = new EventBooking
            {
                BookingReference = "WRH_000072",
                ClientNames = "Danielle Reign 18th Debut",
                EventType = "Grand Debut Celebration",
                EventDate = DateTime.Today.AddDays(22),
                TimeSlot = "05:00 PM to 10:00 PM",
                VenueName = "Fernwood Gardens Tagaytay",
                CityLocation = "Tagaytay City",
                PackageId = pkg2.Id,
                TotalAmount = 1450.00m,
                DepositPaid = 500.00m,
                BookingStatus = "Pending Deposit",
                ClientPhone = "+63 916 220 9410",
                ClientEmail = "debut.danielle@gmail.com",
                SpecialRequests = "18 Roses, 18 Candles, cotillion dance sequence direction, and grand entrance fanfare."
            };

            var b6 = new EventBooking
            {
                BookingReference = "WRH_000071",
                ClientNames = "Julian and Bea Intimate Reception",
                EventType = "Intimate Church Wedding",
                EventDate = DateTime.Today.AddDays(29),
                TimeSlot = "03:00 PM to 08:00 PM",
                VenueName = "Pinto Art Museum Gallery",
                CityLocation = "Antipolo Rizal",
                PackageId = pkg2.Id,
                TotalAmount = 1450.00m,
                DepositPaid = 1450.00m,
                BookingStatus = "Completed",
                ClientPhone = "+63 920 883 4519",
                ClientEmail = "julian.bea@gmail.com",
                SpecialRequests = "Acoustic ceremony transitions, lively party atmosphere, cocktail hour facilitation."
            };

            Bookings.AddRange(b1, b2, b3, b4, b5, b6);
            SaveChanges();

            var c1 = new CrewMember
            {
                Name = "Angela Santos",
                RoleTitle = "Head Event Coordinator",
                Phone = "+63 928 440 1209",
                Email = "angela.santos@wellroundedcrew.com",
                RatePerEvent = 220.00m,
                CompletedEventsCount = 84,
                TotalEarnings = 18480.00m,
                PerformanceScore = "99.4%",
                Status = "Active Available",
                AvatarInitials = "AS"
            };

            var c2 = new CrewMember
            {
                Name = "Dominic Cruz",
                RoleTitle = "Technical and Sound Director",
                Phone = "+63 917 339 6711",
                Email = "dominic.cruz@wellroundedcrew.com",
                RatePerEvent = 190.00m,
                CompletedEventsCount = 62,
                TotalEarnings = 11780.00m,
                PerformanceScore = "98.7%",
                Status = "Active Available",
                AvatarInitials = "DC"
            };

            var c3 = new CrewMember
            {
                Name = "Patricia Gomez",
                RoleTitle = "Bridal Flow and VIP Escort",
                Phone = "+63 905 889 1243",
                Email = "patricia.gomez@wellroundedcrew.com",
                RatePerEvent = 160.00m,
                CompletedEventsCount = 49,
                TotalEarnings = 7840.00m,
                PerformanceScore = "99.1%",
                Status = "Active Available",
                AvatarInitials = "PG"
            };

            var c4 = new CrewMember
            {
                Name = "Marco Valenzuela",
                RoleTitle = "Program Flow and Stage Marshall",
                Phone = "+63 916 712 5504",
                Email = "marco.valenzuela@wellroundedcrew.com",
                RatePerEvent = 150.00m,
                CompletedEventsCount = 38,
                TotalEarnings = 5700.00m,
                PerformanceScore = "97.9%",
                Status = "Active Available",
                AvatarInitials = "MV"
            };

            Crew.AddRange(c1, c2, c3, c4);
            SaveChanges();

            // Seed initial assignments
            var a1 = new BookingAssignment
            {
                BookingId = b1.Id,
                CrewMemberId = c1.Id,
                RoleInEvent = "Head Event Coordinator",
                Status = "Accepted",
                FeeOffered = 220.00m,
                RequestedAt = DateTime.Now.AddDays(-3),
                NotificationSeen = true
            };

            var a2 = new BookingAssignment
            {
                BookingId = b1.Id,
                CrewMemberId = c2.Id,
                RoleInEvent = "Technical and Sound Director",
                Status = "Accepted",
                FeeOffered = 190.00m,
                RequestedAt = DateTime.Now.AddDays(-3),
                NotificationSeen = true
            };

            var a3 = new BookingAssignment
            {
                BookingId = b2.Id,
                CrewMemberId = c1.Id,
                RoleInEvent = "Head Event Coordinator",
                Status = "Requested", // Pending acceptance by Angela!
                FeeOffered = 220.00m,
                RequestedAt = DateTime.Now.AddHours(-2),
                NotificationSeen = false
            };

            var a4 = new BookingAssignment
            {
                BookingId = b2.Id,
                CrewMemberId = c3.Id,
                RoleInEvent = "Bridal Flow and VIP Escort",
                Status = "Requested", // Pending acceptance by Patricia!
                FeeOffered = 160.00m,
                RequestedAt = DateTime.Now.AddHours(-1),
                NotificationSeen = false
            };

            Assignments.AddRange(a1, a2, a3, a4);
            SaveChanges();
        }
    }
}
