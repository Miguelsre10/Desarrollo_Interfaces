using Ex3MAUI_MSE.Models;
using System.Collections.ObjectModel;

namespace Ex3MAUI_MSE.Views;

public partial class MotoPage : ContentPage
{

    public ObservableCollection<Moto> ListMotos { get; set; } = new ObservableCollection<Moto>
    {
        new Moto() { nombre="Honda CB500F", foto="honda_cb500f.jpg", precio= 6500},
        new Moto() { nombre="Yamaha MT-07", foto="yamaha_mt07", precio=7200},
        new Moto() { nombre="Kawasaki Ninja 400", foto="kawasaki_ninja400", precio=5800 },
        new Moto() { nombre="Suzuki GSX-S7502", foto="suzuki_gsxs750", precio= 8300},
        new Moto() { nombre="BMW S1000R", foto="bmw_s1000rr", precio=18500 }

    };

    private Moto? _selectedMoto;

    public Moto? SelectedMoto
    {
        get { return _selectedMoto; }
        set
        {
            _selectedMoto = value;
            OnPropertyChanged(); 
        }
    }

    public MotoPage()
	{
		InitializeComponent();
        BindingContext = this;
	}

    private async void BtnMoto_Clicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("Moto Seleccionada",
            $"Modelo: {SelectedMoto.nombre}\n" +
            $"Precio: {SelectedMoto.precio}",
            "OK");
    }

    private async void BtnVovler_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}