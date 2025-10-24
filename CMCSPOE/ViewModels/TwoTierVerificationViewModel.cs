using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CMCSPOE.Models;
using CMCSPOE.ViewModels;

namespace CMCSPOE.Models
{
    public class TwoTierVerificationViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Claim> CoordinatorPendingClaims { get; set; }
        public ObservableCollection<Claim> ManagerPendingClaims { get; set; }

        // Commands for Coordinator
        public ICommand CoordinatorApproveCommand { get; private set; }
        public ICommand CoordinatorRejectCommand { get; private set; }

        // Commands for Manager
        public ICommand ManagerApproveCommand { get; private set; }
        public ICommand ManagerRejectCommand { get; private set; }

        public TwoTierVerificationViewModel()
        {
            CoordinatorPendingClaims = new ObservableCollection<Claim>();
            ManagerPendingClaims = new ObservableCollection<Claim>();

            CoordinatorApproveCommand = new RelayCommand(CoordinatorApprove);
            CoordinatorRejectCommand = new RelayCommand(CoordinatorReject);
            ManagerApproveCommand = new RelayCommand(ManagerApprove);
            ManagerRejectCommand = new RelayCommand(ManagerReject);

            LoadPendingClaims();
        }

        private void LoadPendingClaims()
        {
            CoordinatorPendingClaims.Clear();
            ManagerPendingClaims.Clear();

            // Load claims for Coordinator review
            var coordClaims = DataService.GetCoordinatorPendingClaims();
            foreach (var claim in coordClaims) CoordinatorPendingClaims.Add(claim);

            // Load claims for Manager review
            var managerClaims = DataService.GetManagerPendingClaims();
            foreach (var claim in managerClaims) ManagerPendingClaims.Add(claim);
        }

        // COORDINATOR ACTIONS
        private void CoordinatorApprove(object parameter)
        {
            if (parameter is Claim claim)
            {
                DataService.UpdateCoordinatorStatus(claim.Id, "Approved");
                CoordinatorPendingClaims.Remove(claim);
                // Move the claim to the Manager's queue immediately for demo purposes
                ManagerPendingClaims.Add(claim);
                // ... (add try-catch for R5)
            }
        }
        private void CoordinatorReject(object parameter)
        {
            if (parameter is Claim claim)
            {
                DataService.UpdateCoordinatorStatus(claim.Id, "Rejected");
                CoordinatorPendingClaims.Remove(claim);
                // ... (add try-catch for R5)
            }
        }

        // MANAGER ACTIONS (Final Approval for Payment)
        private void ManagerApprove(object parameter)
        {
            if (parameter is Claim claim)
            {
                DataService.UpdateManagerStatus(claim.Id, "Approved for Payment");
                ManagerPendingClaims.Remove(claim);
                // ... (add try-catch for R5)
            }
        }
        private void ManagerReject(object parameter)
        {
            if (parameter is Claim claim)
            {
                DataService.UpdateManagerStatus(claim.Id, "Rejected");
                ManagerPendingClaims.Remove(claim);
                // ... (add try-catch for R5)
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
