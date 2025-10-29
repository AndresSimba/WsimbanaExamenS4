namespace wsimbanaExamenS4.Views;

public partial class vDos : ContentPage
{
    int maxTipoDocumento = 0;
    public vDos(string usuario)
    {

        InitializeComponent();
        lblusuarioLog.Text = $"Usuario: {usuario}";

    }

    private async void btnCalcular_Clicked(object sender, EventArgs e)
    {
        try
        {
            string tipo = pckIdentificacion.SelectedItem?.ToString();
            string numero = txtDocumento.Text?.Trim();
            string nombres = txtNombres.Text;
            string apellidos = txtApellidos.Text;
            string correo = txtCorreo.Text;
            string salario = txtSalario.Text.ToString();
            DateTime fechaNacimiento = pckdFecha.Date;


            if (string.IsNullOrEmpty(tipo))
            {
                await DisplayAlert("Error", "Seleccione un tipo de identificación", "OK");
                return;
            }

            if (string.IsNullOrEmpty(numero))
            {
                await DisplayAlert("Error", "Ingrese el número de identificación", "OK");
                return;
            }

            if (maxTipoDocumento > 0 && numero.Length != maxTipoDocumento)
            {
                await DisplayAlert("Error", $"El {tipo} debe tener exactamente {maxTipoDocumento} dígitos.", "OK");
                return;
            }

            await DisplayAlert("Correcto", $"Identificación válida:\nTipo: {tipo}\nNúmero: {numero}", "OK");

            double aporte = 0;

            aporte = Convert.ToDouble(salario) * 0.0945;

            await Navigation.PushAsync(new vTres(tipo, numero, nombres, apellidos, correo, salario, fechaNacimiento, aporte));


        }
        catch (Exception ex)
        {


            Console.WriteLine(ex.Message);
        }


    }



    private void pckIdentificacion_SelectedIndexChanged(object sender, EventArgs e)
    {

        string tipo = pckIdentificacion.SelectedItem?.ToString();

        if (tipo == "CI")
        {
            maxTipoDocumento = 10;
            txtDocumento.Keyboard = Keyboard.Numeric;
        }
        else if (tipo == "RUC")
        {
            maxTipoDocumento = 13;
            txtDocumento.Keyboard = Keyboard.Numeric;
        }
        else
        {
            maxTipoDocumento = 0;
            txtDocumento.Keyboard = Keyboard.Default;
        }

        txtDocumento
            .Text = string.Empty;
    }

    private void txtDocumento_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (maxTipoDocumento > 0 && txtDocumento.Text.Length > maxTipoDocumento)
        {
            txtDocumento.Text = txtDocumento.Text.Substring(0, maxTipoDocumento);

        }

    }


}