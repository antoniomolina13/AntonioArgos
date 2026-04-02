using AntonioArgos.Data;
using AntonioArgos.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace AntonioArgos.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _auth;

        public string Username { get; set; }
        public string Password { get; set; }

        public string ErrorMessage { get; set; }

        public LoginViewModel()
        {
            _auth = new AuthService(new ArgosDatabase());
        }

        public async Task<bool> LoginAsync()
        {
            IsBusy = true;

            var ok = await _auth.LoginAsync(Username, Password);

            if (!ok)
                ErrorMessage = "Credenciales incorrectas";

            IsBusy = false;
            return ok;
        }

        public async Task<bool> RegisterAsync()
        {
            IsBusy = true;

            var ok = await _auth.RegisterAsync(Username, Password);

            if (!ok)
                ErrorMessage = "El usuario ya existe";

            IsBusy = false;
            return ok;
        }
    }

}
