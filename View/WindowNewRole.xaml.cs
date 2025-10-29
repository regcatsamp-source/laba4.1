using System.Windows;

namespace WpfApp.View
{
    public partial class WindowNewRole : Window
    {
        public WindowNewRole() => InitializeComponent();

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}
