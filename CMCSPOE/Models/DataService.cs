using System.Collections.Generic;
using System.Linq;
using CMCSPOE.Models;
using Microsoft.EntityFrameworkCore; // Needed for ToListAsync, etc., if going async, but here for general context usage

namespace CMCSPOE.Models
{
    // The DataService now acts as the Repository pattern
    public static class DataService
    {
        // 1. ADDS A NEW CLAIM 
        public static void AddClaim(Claim claim)
        {
            using (var context = new CMCSPOEContext())
            {
                // Let the database handle the ID generation for new claims
                claim.Id = 0;
                context.Claims.Add(claim);
                context.SaveChanges();
            }
        }

        // 2. Retrieves claims for the PROGRAM COORDINATOR
        public static List<Claim> GetCoordinatorPendingClaims()
        {
            using (var context = new CMCSPOEContext())
            {
                return context.Claims.Where(c => c.CoordinatorStatus == "Pending").ToList();
            }
        }

        // 3. Retrieves claims for the ACADEMIC MANAGER
        public static List<Claim> GetManagerPendingClaims()
        {
            using (var context = new CMCSPOEContext())
            {
                return context.Claims
                    .Where(c => c.CoordinatorStatus == "Approved" && c.ManagerStatus == "Pending")
                    .ToList();
            }
        }

        // 4. Retrieves claims for a specific lecturer
        public static List<Claim> GetClaimsByLecturer(int lecturerId)
        {
            using (var context = new CMCSPOEContext())
            {
                // Fetches claims for the specific lecturer (Placeholder 1)
                return context.Claims.Where(c => c.LecturerId == 1).ToList();
            }
        }

        // 5. Updates the Coordinator's status
        public static void UpdateCoordinatorStatus(int claimId, string newStatus)
        {
            using (var context = new CMCSPOEContext())
            {
                var claim = context.Claims.FirstOrDefault(c => c.Id == claimId);
                if (claim != null)
                {
                    claim.CoordinatorStatus = newStatus;
                    // If rejected, reject overall
                    if (newStatus == "Rejected") claim.ManagerStatus = "Rejected";
                    context.SaveChanges();
                }
            }
        }

        // 6. Updates the Manager's status
        public static void UpdateManagerStatus(int claimId, string newStatus)
        {
            using (var context = new CMCSPOEContext())
            {
                var claim = context.Claims.FirstOrDefault(c => c.Id == claimId);
                if (claim != null)
                {
                    claim.ManagerStatus = newStatus;
                    context.SaveChanges();
                }
            }
        }
    }
}