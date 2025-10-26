using System.Security.Principal;
using System.Threading.Tasks;

namespace jcaillaguaS2.Views;

public partial class vLogin : ContentPage
{
	public vLogin()
	{
		InitializeComponent();
	}
    string[] usuario = { "Carlos", "Ana", "Jose" };
    string[] contrasena = { "carlos123", "ana123", "jose123" };

    private async Task btnIniciar_Clicked(object sender, EventArgs e)
    {
        
        
    }

    private async void btnIniciar_Clicked_1(object sender, EventArgs e)
    {
        string usuarioIngresado = txtUsuario.Text;
        string contrasenaIngresada = txtContrasena.Text;
        bool ingresoCorrecto = false;

        for (int i = 0; i < usuario.Length; i++)
        {
            if (usuarioIngresado == usuario[i] && contrasenaIngresada == contrasena[i])
            {
                ingresoCorrecto = true;
                await DisplayAlert("Acceso correcto", $"Hola {usuario[i]}", "Acceder");
                await Navigation.PushAsync(new vInicio()); //Abre ventana Pricipal
                break;
            }

        }
        if (!ingresoCorrecto)
        {
            await DisplayAlert("Acceso incorrecto", $"Vuelva a intentarlo", "Salir");
            txtContrasena.Text = string.Empty;
            txtUsuario.Text = string.Empty;
        }
        
    }
}