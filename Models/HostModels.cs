using System;
using System.Collections.Generic;

namespace WellRoundedHost.Models
{
    public class HostPackage
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Tagline { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Duration { get; set; } = "5 Hours";
        public string Inclusions { get; set; } = string.Empty;
        public bool IsPopular { get; set; } = false;

        public List<EventBooking> Bookings { get; set; } = new();
    }

    public class EventBooking
    {
        public int Id { get; set; }
        public string BookingReference { get; set; } = string.Empty;
        public string ClientNames { get; set; } = string.Empty;
        public string EventType { get; set; } = "Wedding Reception";
        public DateTime EventDate { get; set; }
        public string TimeSlot { get; set; } = "05:00 PM to 10:00 PM";
        public string VenueName { get; set; } = string.Empty;
        public string CityLocation { get; set; } = string.Empty;
        
        public int PackageId { get; set; }
        public HostPackage? Package { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal DepositPaid { get; set; }
        public decimal BalanceDue => TotalAmount - DepositPaid;

        public string BookingStatus { get; set; } = "Confirmed"; // Confirmed, Pending Deposit, Completed, In Progress
        public string ClientPhone { get; set; } = string.Empty;
        public string ClientEmail { get; set; } = string.Empty;
        public string SpecialRequests { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<BookingAssignment> Assignments { get; set; } = new();
    }

    public class CrewMember
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string RoleTitle { get; set; } = "Event Coordinator";
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public decimal RatePerEvent { get; set; }
        public int CompletedEventsCount { get; set; }
        public decimal TotalEarnings { get; set; }
        public string PerformanceScore { get; set; } = "99.4%";
        public string Status { get; set; } = "Active Available";
        public string AvatarInitials { get; set; } = "AS";

        public List<BookingAssignment> Assignments { get; set; } = new();
    }

    public class BookingAssignment
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public EventBooking? Booking { get; set; }

        public int CrewMemberId { get; set; }
        public CrewMember? CrewMember { get; set; }

        public string RoleInEvent { get; set; } = "Lead Coordinator";
        public string Status { get; set; } = "Requested"; // Requested, Accepted, Declined, Completed
        public decimal FeeOffered { get; set; }
        public DateTime RequestedAt { get; set; } = DateTime.Now;
        public bool NotificationSeen { get; set; } = false;
    }
}
