namespace ProyectoMaui;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnButtonClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Mensaje", "Has presionado el botón!", "OK");
    }
}
