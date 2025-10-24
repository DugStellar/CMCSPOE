using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows; // Required for MessageBox
using CMCSPOE.Models; // CRITICAL: Reference to your Model and DataService

namespace CMCSPOE.ViewModels // CRITICAL: This is the namespace for BOTH the ViewModel and RelayCommand
{
    public class TwoTierVerificationViewModel : INotifyPropertyChanged
    {
        // Two separate lists for the two tiers of approval
        public ObservableCollection<Claim> CoordinatorPendingClaims { get; set; }
        public ObservableCollection<Claim> ManagerPendingClaims { get; set; }

        // Commands for Coordinator
        public ICommand CoordinatorApproveCommand { get; private set; }
        public ICommand CoordinatorRejectCommand { get; private set; }

        // Commands for Manager (Final Approval)
        public ICommand ManagerApproveCommand { get; private set; }
        public ICommand ManagerRejectCommand { get; private set; }

        public TwoTierVerificationViewModel()
        {
            // Initialization
            CoordinatorPendingClaims = new ObservableCollection<Claim>();
            ManagerPendingClaims = new ObservableCollection<Claim>();

            // Fixes RelayCommand Error: RelayCommand is defined in this same namespace
            CoordinatorApproveCommand = new RelayCommand(CoordinatorApprove);
            CoordinatorRejectCommand = new RelayCommand(CoordinatorReject);
            ManagerApproveCommand = new RelayCommand(ManagerApprove);
            ManagerRejectCommand = new RelayCommand(ManagerReject);

            LoadPendingClaims();
        }

        private void LoadPendingClaims()
        {
            // R4: Ensure lists are cleared before loading
            CoordinatorPendingClaims.Clear();
            ManagerPendingClaims.Clear();

            // Load claims for Coordinator review
            var coordClaims = DataService.GetCoordinatorPendingClaims();
            foreach (var claim in coordClaims) CoordinatorPendingClaims.Add(claim);

            // Load claims for Manager review
            var managerClaims = DataService.GetManagerPendingClaims();
            foreach (var claim in managerClaims) ManagerPendingClaims.Add(claim);
        }

        // ------------------------------------
        // COORDINATOR ACTIONS
        // ------------------------------------
        private void CoordinatorApprove(object parameter)
        {
            try // R5: Error Handling
            {
                if (parameter is Claim claim)
                {
                    DataService.UpdateCoordinatorStatus(claim.Id, "Approved");
                    CoordinatorPendingClaims.Remove(claim);

                    // Move the claim to the Manager's queue
                    ManagerPendingClaims.Add(claim);

                    MessageBox.Show($"Claim {claim.Id} approved by Coordinator. Moved to Manager queue.", "Success");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Coordinator Approval Failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CoordinatorReject(object parameter)
        {
            try // R5: Error Handling
            {
                if (parameter is Claim claim)
                {
                    // Fixes Status Error: Updates CoordinatorStatus
                    DataService.UpdateCoordinatorStatus(claim.Id, "Rejected");
                    CoordinatorPendingClaims.Remove(claim);

                    MessageBox.Show($"Claim {claim.Id} rejected by Coordinator.", "Success");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Coordinator Rejection Failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ------------------------------------
        // MANAGER ACTIONS (Final Approval for Payment)
        // ------------------------------------
        private void ManagerApprove(object parameter)
        {
            try // R5: Error Handling
            {
                if (parameter is Claim claim)
                {
                    // Fixes Status Error: Updates ManagerStatus
                    DataService.UpdateManagerStatus(claim.Id, "Approved for Payment");
                    ManagerPendingClaims.Remove(claim);

                    MessageBox.Show($"Claim {claim.Id} Final Approved for Payment.", "Success");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Manager Approval Failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ManagerReject(object parameter)
        {
            try // R5: Error Handling
            {
                if (parameter is Claim claim)
                {
                    // Fixes Status Error: Updates ManagerStatus
                    DataService.UpdateManagerStatus(claim.Id, "Rejected");
                    ManagerPendingClaims.Remove(claim);

                    MessageBox.Show($"Claim {claim.Id} Final Rejected by Manager.", "Success");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Manager Rejection Failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}