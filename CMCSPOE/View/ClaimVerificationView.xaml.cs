using System.Windows.Controls;
using CMCSPOE.Models;
using CMCSPOE.ViewModels; // CRITICAL: Ensure this is present

namespace CMCSPOE.Views
{
    public partial class ClaimVerificationView : UserControl
    {
        public ClaimVerificationView()
        {
            InitializeComponent();

            // CRITICAL FIX: Set the DataContext to the new ViewModel
            this.DataContext = new Models.TwoTierVerificationViewModel();
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }
    }
}