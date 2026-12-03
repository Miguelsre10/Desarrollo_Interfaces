namespace Ex3MAUI_MSE.Views;

public partial class HomePage : ContentPage
{
	public HomePage()
	{
		InitializeComponent();
	}

    private async void BtnDatosMoto_Clicked(object sender, EventArgs e)
    {
        string motor = "";
        PanelDatosMoto.IsVisible = false;
        if (PickerMoto.SelectedIndex == -1)
        {
            await DisplayAlertAsync("Error", "Se debe seleccionar una moto", "OK");
            return;
        }
        if (PickerProvincia.SelectedIndex == -1)
        {
            await DisplayAlertAsync("Error", "Se debe seleccionar una provincia", "OK");
            return;
        }
        if (!RbtnGasolina.IsChecked && !RbtnElectrica.IsChecked && !RbtnHibrida.IsChecked)
        {
            await DisplayAlertAsync("Error", "Se debe seleccionar un tipo de motor", "OK");
            return;
        }
        else
        {
            if (RbtnGasolina.IsChecked)
            {
                motor = "Gasolina";
            }
            if (RbtnElectrica.IsChecked)
            {
                motor = "Electrica";
            }
            if (RbtnHibrida.IsChecked)
            {
                motor = "Hibrida";
            }
        }

        LblModelo.Text = $"Modelo: {PickerMoto.SelectedItem.ToString()}";
        LblProvincia.Text = $"Provincia: {PickerProvincia.SelectedItem.ToString()}";
        LblMotor.Text = $"Motor: {motor}";

        PanelDatosMoto.IsVisible = true;
    }

    private void BtnClose_Clicked(object sender, EventArgs e)
    {
        PanelDatosMoto.IsVisible = false;
    }

    private async void BtnVender_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MotoPage());
    }

    private async void BtnContacto_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ContactPage());
    }
}