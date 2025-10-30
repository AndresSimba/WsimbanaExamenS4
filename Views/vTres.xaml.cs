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

    private void btnCerrar_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new vLogin());
    }


}