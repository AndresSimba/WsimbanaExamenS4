namespace wsimbanaExamenS4.Views;

public partial class vTres : ContentPage
{
	public vTres(DateTime fecha, string pais, string ciudad,string edad, string nombres, string apellidos, string monto)
    {
        InitializeComponent();


        lblNombres.Text = nombres;
        lblApellidos.Text = apellidos;
        lblEdad.Text = edad;
        lblFecha.Text = fecha.ToString("dd/MM/yyyy");
        lblPais.Text = pais ;
        lblCiudad.Text = ciudad;    
        lblMonto.Text = monto;
        double total = 1500;
        double montoDouble;

        if (double.TryParse(monto, out montoDouble))
        {
            double calculador = (total - montoDouble) / 4;
            double TotalCoutas = calculador + (total * 0.04);
            double suma = TotalCoutas * 4;

            lblMontoM.Text = TotalCoutas.ToString("F2");
            lblpt.Text = suma.ToString("F2");
        }
        else
        {
            lblMontoM.Text = "Error";
            lblpt.Text = "Monto inválido";
        }



    }

    //private async void btnExportar_Clicked(object sender, EventArgs e)
    //{
    //    string tipoDocumento = lbltipoDocumento.Text;
    //    string numeroDocumento = lblDocumento.Text;
    //    string nombres = lblNombres.Text;
    //    string apellidos = lblApellidos.Text;
    //    string correo = lblCorreo.Text;
    //    string fechaNacimiento = lblFechaNacimiento.Text;
    //    string salario = lblSalario.Text;
    //    string aporte = lblAporte.Text;

    //    string Exportar =
    //        $"Tipo de Documento: {tipoDocumento}\n" +
    //        $"Número de Documento: {numeroDocumento}\n" +
    //        $"Nombres: {nombres}\n" +
    //        $"Apellidos: {apellidos}\n" +
    //        $"Correo: {correo}\n" +
    //        $"Fecha de Nacimiento: {fechaNacimiento}\n" +
    //        $"Salario: {salario}\n" +
    //        $"Aporte: {aporte}\n\n";

    //    try
    //    {
    //        string rutaProyecto = Directory.GetParent(AppContext.BaseDirectory).Parent.Parent.Parent.FullName;
    //        string rutaArchivo = Path.Combine(rutaProyecto, "DatosExportados.txt");

    //        File.WriteAllText(rutaArchivo, Exportar);
    //        await DisplayAlert("Éxito", $"Archivo guardado en:\n{rutaArchivo}", "OK");
    //    }
    //    catch (Exception ex)
    //    {
    //        await DisplayAlert("Error", $"No se pudo guardar el archivo: {ex.Message}", "OK");
    //    }
    //}

}