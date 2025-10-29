namespace wsimbanaExamenS4.Views;

public partial class vTres : ContentPage
{
	public vTres(string tipo, string documento, string nombres, string apellidos, string correo, string salario, DateTime fechaNacimiento, double aporte)
    {
        InitializeComponent();
        lbltipoDocumento.Text = tipo;
        lblDocumento.Text = documento;
        lblNombres.Text = nombres;
        lblApellidos.Text = apellidos;
        lblCorreo.Text = correo;
        lblFechaNacimiento.Text = fechaNacimiento.ToString("dd/MM/yyyy");
        lblSalario.Text = salario;
        lblAporte.Text = aporte.ToString("F2");

    }

    private async void btnExportar_Clicked(object sender, EventArgs e)
    {
        string tipoDocumento = lbltipoDocumento.Text;
        string numeroDocumento = lblDocumento.Text;
        string nombres = lblNombres.Text;
        string apellidos = lblApellidos.Text;
        string correo = lblCorreo.Text;
        string fechaNacimiento = lblFechaNacimiento.Text;
        string salario = lblSalario.Text;
        string aporte = lblAporte.Text;

        string Exportar =
            $"Tipo de Documento: {tipoDocumento}\n" +
            $"Número de Documento: {numeroDocumento}\n" +
            $"Nombres: {nombres}\n" +
            $"Apellidos: {apellidos}\n" +
            $"Correo: {correo}\n" +
            $"Fecha de Nacimiento: {fechaNacimiento}\n" +
            $"Salario: {salario}\n" +
            $"Aporte: {aporte}\n\n";

        try
        {
            string rutaProyecto = Directory.GetParent(AppContext.BaseDirectory).Parent.Parent.Parent.FullName;
            string rutaArchivo = Path.Combine(rutaProyecto, "DatosExportados.txt");

            File.WriteAllText(rutaArchivo, Exportar);
            await DisplayAlert("Éxito", $"Archivo guardado en:\n{rutaArchivo}", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo guardar el archivo: {ex.Message}", "OK");
        }
    }

}