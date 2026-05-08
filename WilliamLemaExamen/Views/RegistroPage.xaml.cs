using WilliamLemaExamen.Models;

namespace WilliamLemaExamen.Views;


public partial class RegistroPage : ContentPage
{
    private readonly string _usuario;
    private readonly PagoModel _pago = new();

    // Datos temporales para pasar a Resumen
    private string _nombre = "";
    private string _apellido = "";
    private string _va = "";
    private DateTime _fecha;
    private string _ciudad = "";
    private decimal _montoInicial = 0m;
    private decimal _cuotaMensual = 0m;

    public RegistroPage(string usuario)
    {
        InitializeComponent();
        _usuario = usuario;
        lblUsuario.Text = $"Usuario conectado: {usuario}";

        // Sugerencia: precargar el monto inicial esperado (15% de 300 = 45)
        txtInicial.Text = _pago.MontoInicial.ToString("0.00");
    }

    private async void BtnCalcular_Clicked(object sender, EventArgs e)
    {
        // Validaciones mínimas antes de calcular
        if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
            string.IsNullOrWhiteSpace(txtApellido.Text) ||
            pkVA.SelectedIndex < 0 ||
            pkCiudad.SelectedIndex < 0)
        {
            await DisplayAlert("Atención", "Complete Nombre, Apellido, VA y Ciudad.", "OK");
            return;
        }

        // Según la regla del problema, el monto inicial debe ser 15% de 300
        // Permitimos que el usuario lo edite, pero validamos que coincida
        if (!decimal.TryParse(txtInicial.Text?.Trim(), out var ini))
        {
            await DisplayAlert("Error", "Monto Inicial inválido.", "OK");
            return;
        }

        if (Math.Abs(ini - _pago.MontoInicial) > 0.01m)
        {
            await DisplayAlert("Atención", $"El Monto Inicial debe ser {(_pago.MontoInicial):0.00} (15% de 300). Se ajustará automáticamente.",
                               "OK");
            ini = _pago.MontoInicial;
            txtInicial.Text = ini.ToString("0.00");
        }

        var cuota = _pago.CuotaMensual; // = 100.00 con las reglas

        txtCuota.Text = cuota.ToString("0.00");

        // Guardar en variables para Resumen
        _nombre = txtNombre.Text.Trim();
        _apellido = txtApellido.Text.Trim();
        _va = pkVA.SelectedItem?.ToString() ?? "";
        _fecha = dpFecha.Date;
        _ciudad = pkCiudad.SelectedItem?.ToString() ?? "";
        _montoInicial = ini;
        _cuotaMensual = cuota;

        await DisplayAlert("Cálculo OK", $"Cuota mensual: {cuota:0.00}", "OK");
    }

    private async void BtnResumen_Clicked(object sender, EventArgs e)
    {
        // Asegurar que ya se haya calculado
        if (string.IsNullOrWhiteSpace(txtCuota.Text))
        {
            await DisplayAlert("Atención", "Primero calcule la cuota mensual.", "OK");
            return;
        }

        await Navigation.PushAsync(new ResumenPage(
            usuario: _usuario,
            nombre: _nombre,
            apellido: _apellido,
            va: _va,
            fecha: _fecha,
            ciudad: _ciudad,
            montoInicial: _montoInicial,
            cuotaMensual: _cuotaMensual
        ));
    }
}