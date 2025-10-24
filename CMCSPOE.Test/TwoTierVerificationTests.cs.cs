using Microsoft.VisualStudio.TestTools.UnitTesting;
using CMCSPOE.ViewModels;
using CMCSPOE.Models;
using System.Linq;
using System.Collections.ObjectModel;

namespace CMCSPOE.Tests
{
    [TestClass]
    public class TwoTierVerificationTests
    {
        [TestMethod]
        public void CoordinatorApprove_MovesClaimToManagerQueueAndUpdatesStatus()
        {
            // ARRANGE
            // 1. Manually add a pending claim to test against
            var pendingClaim = new Claim { LecturerId = 99, HoursWorked = 1, HourlyRate = 100 };
            DataService.AddClaim(pendingClaim);

            var vm = new TwoTierVerificationViewModel();
            var claimToApprove = vm.CoordinatorPendingClaims.FirstOrDefault(c => c.Id == pendingClaim.Id);

            // ACT
            vm.CoordinatorApproveCommand.Execute(claimToApprove);

            // ASSERT
            // 1. Check if the claim left the Coordinator's queue
            Assert.IsFalse(vm.CoordinatorPendingClaims.Any(c => c.Id == pendingClaim.Id), "Claim should be removed from Coordinator's pending list.");

            // 2. Check if the Coordinator status was updated (CRITICAL FIX)
            Assert.AreEqual("Approved", pendingClaim.CoordinatorStatus, "Coordinator status must be set to 'Approved'.");

            // 3. Check if the claim appeared in the Manager's queue
            Assert.IsTrue(vm.ManagerPendingClaims.Any(c => c.Id == pendingClaim.Id), "Claim must move to the Manager's pending list.");
        }

        [TestMethod]
        public void ManagerFinalApprove_UpdatesManagerStatusToApprovedForPayment()
        {
            // ARRANGE
            // 1. Manually create a claim that has been approved by the Coordinator
            var managerPendingClaim = new Claim { LecturerId = 99, HoursWorked = 2, HourlyRate = 200, CoordinatorStatus = "Approved", ManagerStatus = "Pending" };
            DataService.AddClaim(managerPendingClaim);

            var vm = new TwoTierVerificationViewModel();
            var claimToFinalApprove = vm.ManagerPendingClaims.FirstOrDefault(c => c.Id == managerPendingClaim.Id);

            // ACT
            vm.ManagerApproveCommand.Execute(claimToFinalApprove);

            // ASSERT
            // 1. Check if the Manager status was updated (CRITICAL FIX)
            Assert.AreEqual("Approved for Payment", managerPendingClaim.ManagerStatus, "Manager status must be 'Approved for Payment'.");

            // 2. Check if the claim left the Manager's queue
            Assert.IsFalse(vm.ManagerPendingClaims.Any(c => c.Id == managerPendingClaim.Id), "Claim should be removed from Manager's pending list after final approval.");
        }
    }
}
