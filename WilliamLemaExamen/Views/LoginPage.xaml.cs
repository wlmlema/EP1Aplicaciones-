using WilliamLemaExamen.Models;

namespace WilliamLemaExamen.Views;

public partial class LoginPage : ContentPage
{
    private readonly (string user, string pass)[] _credenciales =
   {
        ("estudiante2025", "moviles"),
        ("uisrael", "2025"),
        ("sistemas", "2025_1")
    };

    public LoginPage()
    {
        InitializeComponent();
    }

    private async void BtnLogin_Clicked(object sender, EventArgs e)
    {
        var u = txtUsuario.Text?.Trim() ?? string.Empty;
        var p = txtPassword.Text ?? string.Empty;

        bool ok = _credenciales.Any(c => c.user.Equals(u, StringComparison.OrdinalIgnoreCase)
                                      && c.pass == p);

        if (!ok)
        {
            await DisplayAlert("Error", "Usuario o contraseña incorrectos.", "OK");
            return;
        }


        await Navigation.PushAsync(new RegistroPage(u));
    }

    private async void BtnAcercaDe_Clicked(object sender, EventArgs e)
    {
        // Si quieres mostrar también el usuario si ya lo llenó:
        var u = txtUsuario.Text?.Trim() ?? string.Empty;
        await Navigation.PushAsync(new AcercaDePage(u));
    }
}