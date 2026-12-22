using Microsoft.EntityFrameworkCore;
using ProtectYou.API.Data;
using protectYou_API.Models;

namespace protectYou_API.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (await context.Claims.AnyAsync())
                return;

            var claims = new List<Claim>
            {
                new Claim
                {
                    ClaimNumber = "CLM-1001",
                    CustomerName = "Rahul Sharma",
                    CustomerEmail = "rahul@example.com",
                    PolicyNumber = "POL-5001",
                    ClaimType = "Motor",
                    Description = "Vehicle accident - front bumper damage",
                    IncidentDate = DateTime.UtcNow.AddDays(-10),
                    CreatedAt = DateTime.UtcNow.AddDays(-8),
                    Status = "Submitted"
                },
                new Claim
                {
                    ClaimNumber = "CLM-1002",
                    CustomerName = "Priya Verma",
                    CustomerEmail = "priya@example.com",
                    PolicyNumber = "POL-5002",
                    ClaimType = "Property",
                    Description = "Water leakage damage in kitchen",
                    IncidentDate = DateTime.UtcNow.AddDays(-15),
                    CreatedAt = DateTime.UtcNow.AddDays(-12),
                    Status = "UnderReview"
                },
                new Claim
                {
                    ClaimNumber = "CLM-1003",
                    CustomerName = "Amit Kumar",
                    CustomerEmail = "amit@example.com",
                    PolicyNumber = "POL-5003",
                    ClaimType = "Motor",
                    Description = "Car windshield damage",
                    IncidentDate = DateTime.UtcNow.AddDays(-5),
                    CreatedAt = DateTime.UtcNow.AddDays(-4),
                    Status = "Approved"
                },
                new Claim
                {
                    ClaimNumber = "CLM-1004",
                    CustomerName = "Neha Singh",
                    CustomerEmail = "neha@example.com",
                    PolicyNumber = "POL-5004",
                    ClaimType = "Property",
                    Description = "Fire damage to living room",
                    IncidentDate = DateTime.UtcNow.AddDays(-20),
                    CreatedAt = DateTime.UtcNow.AddDays(-18),
                    Status = "Rejected"
                },
                new Claim
                {
                    ClaimNumber = "CLM-1005",
                    CustomerName = "Vikas Gupta",
                    CustomerEmail = "vikas@example.com",
                    PolicyNumber = "POL-5005",
                    ClaimType = "Motor",
                    Description = "Vehicle rear-end collision",
                    IncidentDate = DateTime.UtcNow.AddDays(-3),
                    CreatedAt = DateTime.UtcNow.AddDays(-2),
                    Status = "Submitted"
                },
                new Claim
                {
                    ClaimNumber = "CLM-1006",
                    CustomerName = "Anjali Patel",
                    CustomerEmail = "anjali@example.com",
                    PolicyNumber = "POL-5006",
                    ClaimType = "Property",
                    Description = "Roof damage due to heavy rain",
                    IncidentDate = DateTime.UtcNow.AddDays(-30),
                    CreatedAt = DateTime.UtcNow.AddDays(-25),
                    Status = "UnderReview"
                },
                new Claim
                {
                    ClaimNumber = "CLM-1007",
                    CustomerName = "Suresh Yadav",
                    CustomerEmail = "suresh@example.com",
                    PolicyNumber = "POL-5007",
                    ClaimType = "Motor",
                    Description = "Vehicle theft claim",
                    IncidentDate = DateTime.UtcNow.AddDays(-7),
                    CreatedAt = DateTime.UtcNow.AddDays(-6),
                    Status = "Approved"
                },
                new Claim
                {
                    ClaimNumber = "CLM-1008",
                    CustomerName = "Pooja Mishra",
                    CustomerEmail = "pooja@example.com",
                    PolicyNumber = "POL-5008",
                    ClaimType = "Property",
                    Description = "Damage caused by electrical short circuit",
                    IncidentDate = DateTime.UtcNow.AddDays(-2),
                    CreatedAt = DateTime.UtcNow.AddDays(-1),
                    Status = "Submitted"
                }
            };

            await context.Claims.AddRangeAsync(claims);
            await context.SaveChangesAsync();
        }
    }
}