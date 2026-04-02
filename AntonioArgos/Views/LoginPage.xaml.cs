using AntonioArgos.Data;
using AntonioArgos.Models;

namespace AntonioArgos.Views
{
    public partial class LoginPage : ContentPage
    {
        private readonly ArgosDatabase _db = new ArgosDatabase();

        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string username = UsernameEntry.Text;
            string password = PasswordEntry.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("Error", "Rellena todos los campos", "OK");
                return;
            }

            var user = await _db.GetUserAsync(username);

            if (user == null || user.Password != password)
            {
                await DisplayAlert("Error", "Usuario o contraseña incorrectos", "OK");
                return;
            }

            Application.Current.MainPage = new AppShell();
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            string username = UsernameEntry.Text;
            string password = PasswordEntry.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("Error", "Rellena todos los campos", "OK");
                return;
            }

            var existing = await _db.GetUserAsync(username);

            if (existing != null)
            {
                await DisplayAlert("Error", "Ese usuario ya existe", "OK");
                return;
            }

            var newUser = new User
            {
                Username = username,
                Password = password
            };

            await _db.SaveUserAsync(newUser);

            await DisplayAlert("OK", "Usuario registrado", "OK");
        }
    }
}
