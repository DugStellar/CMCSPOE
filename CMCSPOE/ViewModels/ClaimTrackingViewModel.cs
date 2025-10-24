using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Linq; // Added for data operations, if needed
using CMCSPOE.Models; // CRITICAL: Reference to your Model and DataService

namespace CMCSPOE.ViewModels // CRITICAL: Must match clr-namespace
{
    public class ClaimTrackingViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Claim> LecturerClaims { get; set; }

        public ClaimTrackingViewModel()
        {
            LecturerClaims = new ObservableCollection<Claim>();
            LoadLecturerClaims();
        }

        private void LoadLecturerClaims()
        {
            // R4: Load claims submitted by the current user (Lecturer)

            // NOTE: We are using '1' as a placeholder for the logged-in LecturerId.
            // This method uses the DataService to get the claims.
            try
            {
                var claims = DataService.GetClaimsByLecturer(1);

                LecturerClaims.Clear();
                foreach (var claim in claims)
                {
                    // The Claim object is loaded here. No reference to the obsolete 'Status' property is needed here.
                    // The View (ClaimTrackingView.xaml) will bind to the claim's OverallStatus property.
                    LecturerClaims.Add(claim);
                }
            }
            catch (System.Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading claims: {ex.Message}", "Data Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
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