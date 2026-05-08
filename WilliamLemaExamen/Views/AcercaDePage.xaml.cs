namespace WilliamLemaExamen.Views;

public partial class AcercaDePage : ContentPage
{
    public AcercaDePage(string usuario)
    {
        InitializeComponent();
        lblUsuario.Text = string.IsNullOrWhiteSpace(usuario)
            ? "Usuario conectado: (no iniciado)"
            : $"Usuario conectado: {usuario}";
    }
}