namespace T2_JARCOS.Views;

public partial class vLogin : ContentPage
{
    private readonly string[] _usuarios = { "Carlos", "Ana", "Jose" };
    private readonly string[] _passwords = { "carlos123", "ana123", "jose123" };

    public vLogin()
	{
		InitializeComponent();
	}
    private void btnIniciar_Clicked(object sender, EventArgs e)
    {
        LblErrUsuario.IsVisible = false;
        LblErrPassword.IsVisible = false;
        LblErrGeneral.IsVisible = false;

        string usuario = txtUsuario.Text?.Trim() ?? "";
        string password = txtPassword.Text ?? "";

        // Validar campos vacíos
        if (string.IsNullOrWhiteSpace(usuario))
        {
            LblErrUsuario.IsVisible = true;
            return;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            LblErrPassword.IsVisible = true;
            return;
        }

        // Buscar coincidencia usuario + contraseña
        int indice = Array.IndexOf(_usuarios, usuario);

        if (indice == -1 || _passwords[indice] != password)
        {
            LblErrGeneral.IsVisible = true;
            txtPassword.Text = "";
            return;
        }

        // Login correcto → navegar a la pantalla principal
        Navigation.PushAsync(new Views.PaginaPrincipal(usuario));
        DisplayAlertAsync("Bienvenido", $"¡Hola {usuario}! Has iniciado sesión correctamente.", "Aceptar");
    }

}