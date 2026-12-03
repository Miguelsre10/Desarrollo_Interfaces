namespace Ex3MAUI_MSE.Views;

public partial class ContactPage : ContentPage
{
	public ContactPage()
	{
		InitializeComponent();
	}

    private async void BtnSend_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtbNombre.Text) ||
            string.IsNullOrWhiteSpace(TxtbEmail.Text) ||
            string.IsNullOrWhiteSpace(TxtbMensaje.Text))
        {
            await DisplayAlertAsync("Error", "Por favor completa todos los campos", "OK");
            return;
        }

        await DisplayAlertAsync("!Enviado¡", $"Gracias {TxtbNombre.Text.Trim()}, hemos recibido tu  mensaje. Te contactaremos pronto", "OK");

        TxtbNombre.Text = "";
        TxtbEmail.Text = "";
        TxtbMensaje.Text = "";
    }

    private async void BtnVovler_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}