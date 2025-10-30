
namespace wsimbanaExamenS4.Views;

public partial class vDos : ContentPage
{
    public vDos(string usuario)
    {

        InitializeComponent();
        lblusuarioLog.Text = $"Usuario: {usuario}";

    }

    private async void btnCalcular_Clicked(object sender, EventArgs e)
    {
        
            DateTime fecha = pckFecha.Date;
            string Pais = pckPais.SelectedItem?.ToString();
            string ciudad = pckCiudad.SelectedItem?.ToString();
            string nombres = txtNombres.Text;
            string apellidos = txtApellidos.Text;
            string edad = txtedad.Text.ToString();
            string monto = txtMonto.ToString();
 
            
            await Navigation.PushAsync(new vTres(fecha, Pais, ciudad, nombres , apellidos, edad, monto));


       
     


    }



   


    private void pckFecha_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    private void btnCalularMonto_Clicked(object sender, EventArgs e)
    {
        double total = 1500;
        string monto = txtMonto.Text.ToString();
        double calculador = (total-Convert.ToDouble(monto)) / 4;
        double TotalCoutas = calculador+(total * 0.04);

        txtMontoCalculado.Text = TotalCoutas.ToString("F2");

    }
}