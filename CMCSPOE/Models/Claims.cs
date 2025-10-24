using System;
using System.Linq;

namespace CMCSPOE.Models // CRITICAL: Ensure this namespace matches your project name!
{
    public class Claim
    {
        // Primary Identifiers
        public int Id { get; set; } // Unique Claim ID
        public int LecturerId { get; set; }

        // Claim Details (R1)
        public decimal HoursWorked { get; set; }
        public decimal HourlyRate { get; set; }
        public string Notes { get; set; }

        // Financial Calculation
        public decimal TotalAmount => HoursWorked * HourlyRate;

        // Approval Status Fields (NEW for Two-Tier Workflow)
        // These replace the old 'Status' property.
        public string CoordinatorStatus { get; set; } // e.g., "Pending", "Approved", "Rejected"
        public string ManagerStatus { get; set; }     // e.g., "Pending", "Approved for Payment", "Rejected"

        // Computed property to show the combined status for the Lecturer Tracking View (R4)
        public string OverallStatus
        {
            get
            {
                // Highest status
                if (ManagerStatus == "Approved for Payment") return "Final Approved for Payment";

                // Rejection at any stage is final
                if (ManagerStatus == "Rejected" || CoordinatorStatus == "Rejected") return "Rejected";

                // Mid-level status
                if (CoordinatorStatus == "Approved") return "Coordinator Approved (Awaiting Final)";

                // Default initial status
                return "Pending Submission";
            }
        }

        // Tracking (R3, R4)
        public DateTime CreationDate { get; set; }
        public string DocumentFilePath { get; set; }

        public Claim()
        {
            // Initialize the ID and Creation Date upon object creation
            this.Id = new Random().Next(1000, 9999);
            this.CreationDate = DateTime.Now;

            // Default initial status for both stages
            this.CoordinatorStatus = "Pending";
            this.ManagerStatus = "Pending";
        }
    }
}