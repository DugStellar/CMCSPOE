using Microsoft.VisualStudio.TestTools.UnitTesting;
using CMCSPOE.ViewModels;
using System.ComponentModel;
using CMCSPOE.Models;
using System.Linq;

namespace CMCSPOE.Tests
{
    [TestClass]
    public class ClaimSubmissionTests
    {
        [TestMethod]
        public void CanSubmitClaim_ReturnsTrue_WhenHoursAndRateArePositive()
        {
            // Arrange
            var vm = new ClaimSubmissionViewModel();
            vm.HoursWorked = 10;
            vm.HourlyRate = 250;

            // Act
            bool canExecute = vm.SubmitClaimCommand.CanExecute(null);

            // Assert
            Assert.IsTrue(canExecute, "The command should execute when both hours and rate are positive.");
        }

        [TestMethod]
        public void CanSubmitClaim_ReturnsFalse_WhenHoursIsZero()
        {
            // Arrange
            var vm = new ClaimSubmissionViewModel();
            vm.HoursWorked = 0;
            vm.HourlyRate = 250;

            // Act
            bool canExecute = vm.SubmitClaimCommand.CanExecute(null);

            // Assert
            Assert.IsFalse(canExecute, "The command should NOT execute when hours worked is zero.");
        }

        [TestMethod]
        public void SubmitClaim_AddsClaimToDataService()
        {
            // Arrange
            int initialCount = DataService.GetClaimsByLecturer(1).Count;
            var vm = new ClaimSubmissionViewModel();
            vm.HoursWorked = 5;
            vm.HourlyRate = 400;

            // Act: Submit the claim
            if (vm.SubmitClaimCommand.CanExecute(null))
            {
                vm.SubmitClaimCommand.Execute(null);
            }

            // Assert
            int finalCount = DataService.GetClaimsByLecturer(1).Count;
            Assert.AreEqual(initialCount + 1, finalCount, "A new claim should be added to the DataService.");
        }
    }
}
