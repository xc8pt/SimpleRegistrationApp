using System.Windows;
using System.Windows.Controls;


namespace SimpleRegistrationApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text.Trim();
            string ageText = AgeBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите имя", "Ошибка");
                return;
            }

            if (!int.TryParse(ageText, out int age) || age < 1 || age > 120)
            {
                MessageBox.Show("Введите корректный возраст (1–120)", "Ошибка");
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов", "Ошибка");
                return;
            }

            MessageBox.Show("Регистрация успешна!", "Готово");
        }
    }
}
