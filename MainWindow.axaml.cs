using Avalonia.Controls;

namespace AvaloniaApplication11
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoginButton.Click += Button_Click_Login;
        }

        private void Button_Click_Login(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            string login = LoginTextBox.Text?.Trim() ?? "";
            string password = PasswordTextBox.Text ?? "";

            if (login == "admin" && password == "admin")
            {
                Close(true);
            }
            else
            {
                ErrorTextBlock.Text = "Неверный логин или пароль.";
            }
        }

        private void Button_Click_Exit(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Close();
        }


    }
}