using System.Windows;
using System.Windows.Input;

namespace CybersecurityChatbotGUI
{
    public partial class NameDialog : Window
    {
        public string UserName { get; private set; } = "";

        public NameDialog() => InitializeComponent();

        private void Start_Click(object sender, RoutedEventArgs e) => Confirm();
        private void NameInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) Confirm();
        }

        private void Confirm()
        {
            UserName = NameInput.Text.Trim();
            DialogResult = true;
            Close();
        }
    }
}