using WilliamLemaExamen.Models;

namespace WilliamLemaExamen.Views;

public partial class ResumenPage : ContentPage
{
    public ResumenPage(string usuario, string nombre, string apellido, string va,
                       DateTime fecha, string ciudad,
                       decimal montoInicial, decimal cuotaMensual)
    {
        InitializeComponent();

        lblUsuario.Text = $"Usuario conectado: {usuario}";
        lblNombre.Text = nombre;
        lblApellido.Text = apellido;
        lblVA.Text = va;
        lblFecha.Text = fecha.ToString("yyyy-MM-dd");
        lblCiudad.Text = ciudad;
        lblInicial.Text = montoInicial.ToString("0.00");
        lblCuota.Text = cuotaMensual.ToString("0.00");

        var total = new PagoModel().PagoTotal; // 345.00 según reglas
        lblTotal.Text = total.ToString("0.00");
    }

    private async void BtnCerrarSesion_Clicked(object sender, EventArgs e)
    {
        // Volver al inicio de la pila (Login)
        await Navigation.PopToRootAsync();
    }
}