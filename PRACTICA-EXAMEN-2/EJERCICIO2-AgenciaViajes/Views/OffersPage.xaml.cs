using EJERCICIO2_AgenciaViajes.Models;

namespace EJERCICIO2_AgenciaViajes.Views;

public partial class OffersPage : ContentPage
{

    public List<Offer> Offers { get; } = new()
    {
        new Offer { Destiny = "Roma", Price = 450, Days = 4, Image = "roma.png" },
        new Offer { Destiny = "París", Price = 520, Days = 5, Image = "paris.png" },
        new Offer { Destiny = "Londres", Price = 610, Days = 5, Image = "londres.png" },
        new Offer { Destiny = "Lisboa", Price = 320, Days = 3, Image = "lisboa.png" },
        new Offer { Destiny = "Berlín", Price = 580, Days = 6, Image = "berlin.png" }
    };
    public OffersPage()
	{
		InitializeComponent();
        BindingContext = this;
	}


    /*
    private async void OnOfertaSeleccionada(object sender, SelectionChangedEventArgs e)
    {
        await DisplayAlertAsync(offer.Destiny, $"Destino: {offer.Destiny}\n" +
            $"Precio: {offer.Price} €\n" +
            $"Precio por dia: {offer.DailyPrice:F2} €", 
            "OK");
    }
    */

    
    // este cumple con el enunciado:
    // Al tocar una oferta (selección del CollectionView) se muestra un mensaje con el
    // destino, el precio y el precio por día (con 2 decimales), y después se quita la selección


    private async void OnOfertaSeleccionada(object? sender, SelectionChangedEventArgs e)
    {
        // evita la excepción al quitar la selección
        if (e.CurrentSelection.Count == 0) return;

        var offer = (Offer)e.CurrentSelection[0];

        await DisplayAlertAsync(offer.Destiny, $"Destino: {offer.Destiny}\n" +
                $"Precio: {offer.Price} €\n" +
                $"Precio por dia: {offer.DailyPrice:F2} €",
                "OK");

        collection.SelectedItem = null; // quita la selección
    }
    

    private async void BtnReturn_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}