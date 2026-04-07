using ConstructionLib.Models;
using ConstructionLib.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ConstructionWPF.Dialogs
{
    public partial class LoginDialog : Window
    {
        private readonly UserService _userService;

        public LoginDialog(UserService userService)
        {
            InitializeComponent();
            _userService = userService;
            UsernameTextBox.Focus();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            LoginAsync();
        }

        private async void LoginAsync()
        {
            var username = UsernameTextBox.Text.Trim();
            var password = PasswordTextBox.Password;

            System.Diagnostics.Debug.WriteLine($"🔐 Попытка входа: {username}");

            // Валидация
            if (string.IsNullOrWhiteSpace(username))
            {
                ShowError("Введите имя пользователя");
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("Введите пароль");
                return;
            }

            try
            {
                // Блокируем кнопку на время проверки
                BtnLogin.IsEnabled = false;
                BtnLogin.Content = "⏳ Проверка...";
                HideError();

                System.Diagnostics.Debug.WriteLine($"🔄 Вызов AuthenticateAsync...");
                // Аутентификация
                var user = await _userService.AuthenticateAsync(username, password);

                System.Diagnostics.Debug.WriteLine($"✅ AuthenticateAsync вернул: {user?.FullName ?? "null"}");

                if (user != null)
                {
                    System.Diagnostics.Debug.WriteLine($"✅ Успешный вход: {user.FullName} ({user.Role})");
                    // Успешный вход
                    SessionManager.Login(user);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"❌ Неверный логин или пароль");
                    ShowError("❌ Неверное имя пользователя или пароль\n\nПопробуйте:\n• admin / admin123\n• client / client123");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Ошибка входа: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"   Стек: {ex.StackTrace}");
                ShowError($"❌ Ошибка: {ex.Message}");
            }
            finally
            {
                BtnLogin.IsEnabled = true;
                BtnLogin.Content = "Войти";
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorMessage.Visibility = Visibility.Visible;
        }

        private void HideError()
        {
            ErrorMessage.Text = "";
            ErrorMessage.Visibility = Visibility.Collapsed;
        }

        private void PasswordTextBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                LoginAsync();
            }
        }
    }
}
