namespace wsimbanaExamenS4.Views;

public partial class vLogin : ContentPage
{
	public vLogin()
	{
		InitializeComponent();
	}
    private void OnLoginClicked(object sender, EventArgs e)
    {
        string usuario = usuarioEntry.Text?.Trim();
        string clave = claveEntry.Text;

        if (usuario == "admin" && clave == "1234")
        {
            errorLabel.IsVisible = false;
            DisplayAlert("Bienvenido", $"Hola {usuario}", "OK");
            Navigation.PushAsync(new vDos(usuario));
        }
        else
        {
            errorLabel.IsVisible = true;
        }
    }
}