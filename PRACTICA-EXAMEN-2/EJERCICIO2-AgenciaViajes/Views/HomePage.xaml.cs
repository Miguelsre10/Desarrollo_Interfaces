namespace EJERCICIO2_AgenciaViajes.Views;

public partial class HomePage : ContentPage
{

    private int[] pricesDestiny = { 300, 350, 400, 250, 320 };
	public HomePage()
	{
		InitializeComponent();
	}

    private async void BtnOff_Clicked(object sender, EventArgs e)
    {
		await Navigation.PushAsync(new OffersPage());
    }

    private void StepViajeros_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        LblStepper.Text = ((int)e.NewValue).ToString();
    }

    private async void BtnCalc_Clicked(object sender, EventArgs e)
    {
        //vamos a calcular el presu

        if (PickerDestiny.SelectedIndex == -1)
        {
            await DisplayAlertAsync("Error", "Se debe seleccionar un destino", "OK");
            return;
        }

        //cogemos el preicon del destino de la lista
        var precio_persona = pricesDestiny[PickerDestiny.SelectedIndex];
        /*
        var extras = "";

        if (ChkInsurance.IsChecked)
        {
            precio_persona += 20;
            extras += "Seguro ";
        }
        if (ChkGuide.IsChecked)
        {
            precio_persona += 15;
            extras += "Guia ";
        }
        if (SwHotel.IsToggled)
        {
            precio_persona += 100;
            extras += "Hotel ";
        }

        if (extras.Equals(""))
        {
            extras = "Ninguno";
        }
        */


        // de esta forma podemos añadir comas entre los extras y no queda un espacio en blanco al final
        var extras_v = new List<string>();

        if (ChkInsurance.IsChecked) {
            precio_persona += 20;
            extras_v.Add("Seguro"); 
        }
        if (ChkGuide.IsChecked) { 
            precio_persona += 15;
            extras_v.Add("Guía"); 
        }
        if (SwHotel.IsToggled) { 
            precio_persona += 100;
            extras_v.Add("Hotel"); 
        }

        var extras = string.Join(", ",extras_v);

        

        //viajeros toatales
        var total_travelers = (int)StepViajeros.Value;

        //calulamo el preicio total
        var total_price = precio_persona * total_travelers;


        //ponemos los datos en el border
        LblDestiny.Text = $"Destino: {PickerDestiny.SelectedItem.ToString()}";
        LblTravelers.Text = $"Viajeros: {total_travelers} ({precio_persona}€ por persona)";
        LblExtras.Text = $"Extras: {extras}";
        LblTotal.Text = $"Total: {total_price}€";

        PanelCost.IsVisible = true;

    }

    private void BtnClose_Clicked(object sender, EventArgs e)
    {
        PanelCost.IsVisible = false;
    }
}