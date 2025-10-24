using Microsoft.VisualStudio.TestTools.UnitTesting;
using CMCSPOE.ViewModels;
using CMCSPOE.Models; // Reference the Model class
using System.Linq;

namespace CMCSPOE.Tests
{
    [TestClass]
    public class ClaimVerificationTests
    {
        [TestMethod]
        public void ApproveClaim_ChangesStatusToApproved_AndRemovesFromList()
        {
            // Arrange
            var vm = new ClaimVerificationViewModel();
            // We assume LoadPendingClaims populated the list with at least one claim
            var claimToTest = vm.PendingClaims.FirstOrDefault();
            string initialStatus = claimToTest.Status;
            int initialCount = vm.PendingClaims.Count;

            // Act
            vm.ApproveClaimCommand.Execute(claimToTest);

            // Assert
            // 1. Check if the status updated (R2, R4)
            Assert.AreEqual("Approved", claimToTest.CoordinatorStatus, "The claim status should be 'Approved' after execution.");

            // 2. Check if the claim was removed from the pending list (R2)
            Assert.AreEqual(initialCount - 1, vm.PendingClaims.Count, "The approved claim should be removed from the PendingClaims list.");
        }

        [TestMethod]
        public void RejectClaim_ChangesStatusToRejected_AndRemovesFromList()
        {
            // Arrange
            var vm = new ClaimVerificationViewModel();
            var claimToTest = vm.PendingClaims.FirstOrDefault();
            int initialCount = vm.PendingClaims.Count;

            // Act
            vm.RejectClaimCommand.Execute(claimToTest);

            // Assert
            // 1. Check if the status updated (R2, R4)
            Assert.AreEqual("Rejected", claimToTest.Status, "The claim status should be 'Rejected' after execution.");

            // 2. Check if the claim was removed from the pending list (R2)
            Assert.AreEqual(initialCount - 1, vm.PendingClaims.Count, "The rejected claim should be removed from the PendingClaims list.");
        }
    }
}
