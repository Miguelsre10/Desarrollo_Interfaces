namespace UD2_EJ6_PAGES_MAUI
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void IBtnTyre_Clicked(object sender, EventArgs e)
        {
            //Con shell
            //navegamos hacia la página de neumáticos
            await Shell.Current.GoToAsync(nameof(Views.TyrePage));

            // Navegar a TyrePAge usando la ruta registrada en Maiu Program
            //await Shell.Current.GoToAsync("paginaRuedas");


            // Con navigation
            // await Navigation.PushAsync(new TyrePage());
            // popAsync();
        }

        private async void IBtnDate_Clicked(object sender, EventArgs e)
        {
            //navegamos hacia la página de citas
            await Shell.Current.GoToAsync(nameof(Views.DatePage));
        }

        private async void IBtnContact_Clicked(object sender, EventArgs e)
        {
            //navegamos hacia la página de contactos
            await Shell.Current.GoToAsync(nameof(Views.ContactPage));
        }

    }
}
