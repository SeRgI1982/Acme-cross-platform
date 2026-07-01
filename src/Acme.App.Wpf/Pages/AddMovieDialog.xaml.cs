using Acme.Core.Services;
using Acme.Core.ViewModels;
using System.Windows;

namespace Acme.App.Wpf.Pages
{
    /// <summary>Interaction logic for AddMovieDialog.xaml</summary>
    public partial class AddMovieDialog : Window
    {
        private readonly AddMovieDialogVM _vm;

        public AddMovieDialog()
        {
            InitializeComponent();
            _vm = new AddMovieDialogVM();
            DataContext = _vm;
        }

        public bool WasOk => this.DialogResult == true && !string.IsNullOrWhiteSpace(_vm.Title);

        private void OnCancelClick(object sender, RoutedEventArgs e) => Close();

        private void OnOkClick(object sender, RoutedEventArgs e) => Close();
    }
}
