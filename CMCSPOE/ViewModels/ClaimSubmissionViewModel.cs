using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CMCSPOE.Models; // CRITICAL: Reference to your Model and DataService

namespace CMCSPOE.ViewModels // CRITICAL: Must match clr-namespace
{
    public class ClaimTrackingViewModels : INotifyPropertyChanged
    {
        public ObservableCollection<Claim> LecturerClaims { get; set; }

        public ClaimTrackingViewModels()
        {
            LecturerClaims = new ObservableCollection<Claim>();
            LoadLecturerClaims();
        }

        private void LoadLecturerClaims()
        {
            // R4: Load claims submitted by the current user (Lecturer)

            // NOTE: We are using '1' as a placeholder for the logged-in LecturerId.
            // In a real application, this ID would come from a login service.
            var claims = DataService.GetClaimsByLecturer(1);

            LecturerClaims.Clear();
            foreach (var claim in claims)
            {
                // The Claim object now correctly reports the OverallStatus 
                // (Pending, Coordinator Approved, Rejected, Final Approved for Payment)
                LecturerClaims.Add(claim);
            }
        }

        // INotifyPropertyChanged Implementation
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}