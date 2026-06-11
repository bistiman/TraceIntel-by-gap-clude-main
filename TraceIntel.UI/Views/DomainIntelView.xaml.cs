using System.Windows.Controls;
using System.Windows.Input;

namespace TraceIntel.UI.Views
{
    public partial class DomainIntelView : UserControl
    {
        public DomainIntelView()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles keys that TextBox controls capture (Ctrl+Enter, Escape).
        /// Routes them to the appropriate ViewModel commands.
        /// </summary>
        private void UserControl_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            var vm = DataContext as ViewModels.DomainIntelViewModel;
            if (vm == null) return;

            // Ctrl+Enter → Start DNS scan
            if (e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.Control)
            {
                if (vm.StartDnsReconCommand.CanExecute(null))
                {
                    vm.StartDnsReconCommand.Execute(null);
                    e.Handled = true;
                }
                return;
            }

            // Escape → Stop DNS scan
            if (e.Key == Key.Escape)
            {
                if (vm.StopDnsReconCommand.CanExecute(null))
                {
                    vm.StopDnsReconCommand.Execute(null);
                    e.Handled = true;
                }
            }
        }
    }
}